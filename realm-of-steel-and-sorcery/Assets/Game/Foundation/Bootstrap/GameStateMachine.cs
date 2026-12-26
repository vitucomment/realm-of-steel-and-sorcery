using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Dono do estado global na thread principal (ADR-003 §2). Ex.: <c>machine.ResolvePending();</c>
    /// antes do laço de simulação. Pedidos dos ouvintes ficam para o próximo quadro.
    /// </summary>
    public sealed class GameStateMachine : IGameState
    {
        private readonly GameClock _clock;
        private readonly IDiagnosticSink _diagnostics;
        private TransitionRequest[] _requests;
        private TransitionRequest[] _batch;
        private int _count;
        private bool _resolving;

        /// <summary>Cria a fila fixa. Ex.: <c>new GameStateMachine(GameStateId.Initializing, clock, diagnostics)</c>.</summary>
        public GameStateMachine(GameStateId initial, GameClock clock, IDiagnosticSink diagnostics, int capacity = 32)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _diagnostics = diagnostics ?? throw new ArgumentNullException(nameof(diagnostics));
            _requests = new TransitionRequest[capacity];
            _batch = new TransitionRequest[capacity];
            Current = initial;
            _clock.ResolvePauses(initial == GameStateId.Playing, diagnostics);
        }

        /// <inheritdoc/>
        public GameStateId Current { get; private set; }

        /// <inheritdoc/>
        public event Action<GameStateId, GameStateId, TransitionReason> StateChanged;

        /// <inheritdoc/>
        /// <remarks>Fila cheia preserva os pedidos de maior prioridade e, no empate, o mais antigo.</remarks>
        public void RequestTransition(TransitionRequest request)
        {
            if (_count < _requests.Length)
            {
                _requests[_count++] = request;
                return;
            }

            int weakest = 0;
            for (int i = 1; i < _count; i++)
                if (Priority(_requests[i]) <= Priority(_requests[weakest])) weakest = i;

            if (Priority(request) > Priority(_requests[weakest]))
            {
                TransitionRequest displaced = _requests[weakest];
                Array.Copy(_requests, weakest + 1, _requests, weakest, _count - weakest - 1);
                _requests[_count - 1] = request;
                request = displaced;
            }
            if (request.Reason != TransitionReason.Quit)
                _diagnostics.Report(DiagnosticCode.TransitionQueueFull, ActorId.None, request.DiagnosticDetail);
        }

        /// <summary>Aplica no máximo uma transição e resolve as pausas. Ex.: <c>machine.ResolvePending();</c></summary>
        public void ResolvePending()
        {
            if (_resolving) throw new InvalidOperationException("Resolução recursiva das transições.");
            _resolving = true;
            try
            {
                GameStateId previous = Current;
                int winner = SelectWinner();
                TransitionRequest request = winner < 0 ? default : _requests[winner];
                int count = _count;
                (_batch, _requests) = (_requests, _batch);
                _count = 0;
                for (int i = 0; i < count; i++)
                {
                    if (i != winner && _batch[i].Reason != TransitionReason.Quit)
                        _diagnostics.Report(DiagnosticCode.TransitionRejected, ActorId.None, _batch[i].DiagnosticDetail);
                }

                if (winner >= 0)
                {
                    Current = request.Target;
                    if (previous == GameStateId.Playing) _clock.ClearPauses();
                }
                _clock.ResolvePauses(Current == GameStateId.Playing, _diagnostics);
                if (Current != previous) StateChanged?.Invoke(previous, Current, request.Reason);
            }
            finally
            {
                _resolving = false;
            }
        }

        private int SelectWinner()
        {
            int winner = -1;
            int highest = 0;
            for (int i = 0; i < _count; i++)
            {
                int priority = Priority(_requests[i]);
                if (priority <= highest) continue;
                highest = priority;
                winner = i;
            }
            return winner;
        }

        // Prioridade zero significa transição inválida no estado de origem (GDD 59, regras 6 e 7).
        private int Priority(TransitionRequest request) => request.Reason switch
        {
            TransitionReason.Quit => 4,
            TransitionReason.Failure when Current == GameStateId.Initializing || Current == GameStateId.Loading => 3,
            TransitionReason.PlayerDeath when Current == GameStateId.Playing => 2,
            TransitionReason.LoadScene when CanLoadScene() => 1,
            TransitionReason.ServicesReady when Current == GameStateId.Initializing => 1,
            TransitionReason.LoadComplete when Current == GameStateId.Loading => 1,
            _ => 0
        };

        private bool CanLoadScene() =>
            Current == GameStateId.Playing || Current == GameStateId.Defeat ||
            Current == GameStateId.MainMenu || Current == GameStateId.Error;
    }
}
