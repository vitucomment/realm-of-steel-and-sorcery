using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Dono do estado global na thread principal (ADR-003 §2). Ex.: <c>machine.ResolvePending();</c>
    /// antes do laço de simulação. Pedidos dos ouvintes ficam para o próximo quadro.
    /// </summary>
    /// <remarks>
    /// Em Carregando a carga em curso nunca é abortada: Carregar cena ocupa uma vaga única (vale o mais
    /// recente) e Encerrar fica guardado até a carga terminar, falhar ou estourar o timeout (GDD 59,
    /// Edge Cases de Carregando).
    /// </remarks>
    public sealed class GameStateMachine : IGameState
    {
        private readonly GameClock _clock;
        private readonly IDiagnosticSink _diagnostics;
        private ISceneTransitioner _transitioner;
        private readonly IApplicationQuitter _quitter;
        private readonly double _loadTimeout;
        private TransitionRequest[] _requests;
        private TransitionRequest[] _batch;
        private int _count;
        private bool _resolving;
        private TransitionRequest _pendingLoad;
        private bool _hasPendingLoad;
        private bool _quitHeld;
        private double _loadStart;
        private readonly double _defeatFreeze;

        /// <summary>Cria a fila fixa. Ex.: <c>new GameStateMachine(GameStateId.Initializing, clock, diagnostics)</c>.</summary>
        /// <param name="initial">Estado inicial.</param>
        /// <param name="clock">Relógio cujas pausas a máquina resolve.</param>
        /// <param name="diagnostics">Destino dos registros de pedidos descartados.</param>
        /// <param name="capacity">Tamanho da fila de pedidos por quadro.</param>
        /// <param name="transitioner">Executor das cargas; nulo em testes sem cena.</param>
        /// <param name="quitter">Fecha o processo no Encerrar durante a Inicialização.</param>
        /// <param name="loadTimeoutSeconds">timeout_carregamento, em segundos reais de interface.</param>
        /// <param name="defeatFreezeSeconds">t_congelar_derrota: o mundo corre a 1× esse tempo ao entrar em Derrota.</param>
        public GameStateMachine(GameStateId initial, GameClock clock, IDiagnosticSink diagnostics, int capacity = 32,
            ISceneTransitioner transitioner = null, IApplicationQuitter quitter = null,
            float loadTimeoutSeconds = BootstrapConfig.DefaultLoadTimeoutSeconds,
            float defeatFreezeSeconds = BootstrapConfig.DefaultDefeatFreezeSeconds)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            if (!(loadTimeoutSeconds > 0f)) throw new ArgumentOutOfRangeException(nameof(loadTimeoutSeconds));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _diagnostics = diagnostics ?? throw new ArgumentNullException(nameof(diagnostics));
            _transitioner = transitioner;
            _quitter = quitter;
            _loadTimeout = loadTimeoutSeconds;
            _defeatFreeze = defeatFreezeSeconds;
            _requests = new TransitionRequest[capacity];
            _batch = new TransitionRequest[capacity];
            Current = initial;
            _loadStart = clock.UiTime;
            _clock.ResolvePauses(initial == GameStateId.Playing, diagnostics);
        }

        /// <inheritdoc/>
        public GameStateId Current { get; private set; }

        /// <summary>Mensagem do último Erro, para a tela de erro. Ex.: "Falha ao iniciar: Catalogo".</summary>
        public string ErrorMessage { get; private set; }

        /// <summary>Liga o transicionador na composição, antes do primeiro quadro.</summary>
        internal void AttachTransitioner(ISceneTransitioner transitioner) => _transitioner = transitioner;

        /// <summary>Há um Encerrar esperando o fim da carga.</summary>
        public bool QuitPending => _quitHeld;

        /// <summary>Cena que espera a carga atual terminar, ou nulo.</summary>
        public string PendingLoadScene => _hasPendingLoad ? _pendingLoad.Scene : null;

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
                if (QueuePriority(_requests[i]) <= QueuePriority(_requests[weakest])) weakest = i;

            if (QueuePriority(request) > QueuePriority(_requests[weakest]))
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
                int count = _count;
                (_batch, _requests) = (_requests, _batch);
                _count = 0;

                TransitionReason reason = Current == GameStateId.Loading
                    ? ResolveLoading(count)
                    : ResolveSettled(count);

                if (previous == GameStateId.Playing && Current != GameStateId.Playing) _clock.ClearPauses();
                if (Current != previous && (Current == GameStateId.Defeat || previous == GameStateId.Defeat))
                    _clock.SetDefeatFreeze(Current == GameStateId.Defeat ? _defeatFreeze : 0);
                _clock.ResolvePauses(Current == GameStateId.Playing, _diagnostics);
                if (Current != previous) StateChanged?.Invoke(previous, Current, reason);
            }
            finally
            {
                _resolving = false;
            }
        }

        // Fora de Carregando: vence a maior prioridade; os demais são descartados com registro.
        private TransitionReason ResolveSettled(int count)
        {
            int winner = -1;
            int highest = 0;
            for (int i = 0; i < count; i++)
            {
                int priority = Priority(_batch[i]);
                if (priority <= highest) continue;
                highest = priority;
                winner = i;
            }
            for (int i = 0; i < count; i++)
                if (i != winner) Reject(_batch[i]);
            if (winner < 0) return TransitionReason.None;

            TransitionRequest request = _batch[winner];
            GameStateId previous = Current;
            if (request.Target == GameStateId.Loading && !CanLoad(request.Scene))
            {
                // Checagem antes do fade de saída: o jogo nunca carrega uma cena em branco (GDD 59, Edge Cases).
                Current = GameStateId.Error;
                ErrorMessage = UnknownScene(request.Scene);
                _diagnostics.Report(DiagnosticCode.TransitionRejected, ActorId.None, request.DiagnosticDetail);
                return TransitionReason.Failure;
            }
            Current = request.Target;
            if (Current == GameStateId.Error) ErrorMessage = request.Message;
            if (Current == GameStateId.Loading) BeginLoad(request.Scene);
            // Fechar a janela na Inicialização fecha o processo direto, sem ouvintes (GDD 59, Edge Cases).
            if (request.Reason == TransitionReason.Quit && previous == GameStateId.Initializing) _quitter?.Quit();
            return request.Reason;
        }

        // Em Carregando: Encerrar é guardado, Carregar cena vai para a vaga única e só o fim da carga,
        // a falha ou o timeout (com Encerrar guardado) mudam o estado.
        private TransitionReason ResolveLoading(int count)
        {
            int outcome = -1;
            for (int i = 0; i < count; i++)
            {
                TransitionReason reason = _batch[i].Reason;
                if (reason == TransitionReason.Quit) _quitHeld = true;
                else if (reason == TransitionReason.LoadComplete || reason == TransitionReason.Failure)
                {
                    if (outcome < 0 || Priority(_batch[i]) > Priority(_batch[outcome])) outcome = i;
                }
            }
            if (_quitHeld) DiscardPendingLoad();

            for (int i = 0; i < count; i++)
            {
                TransitionRequest request = _batch[i];
                switch (request.Reason)
                {
                    case TransitionReason.Quit:
                        break;
                    case TransitionReason.LoadScene:
                        if (_quitHeld)
                        {
                            _diagnostics.Report(DiagnosticCode.PendingLoadDiscarded, ActorId.None, request.DiagnosticDetail);
                            break;
                        }
                        DiscardPendingLoad();
                        _pendingLoad = request;
                        _hasPendingLoad = true;
                        break;
                    case TransitionReason.LoadComplete:
                    case TransitionReason.Failure:
                        if (i != outcome) Reject(request);
                        break;
                    default:
                        Reject(request);
                        break;
                }
            }

            bool timedOut = _clock.UiTime - _loadStart >= _loadTimeout;
            if (_quitHeld && (outcome >= 0 || timedOut))
            {
                _quitHeld = false;
                Current = GameStateId.ShuttingDown;
                return TransitionReason.Quit;
            }
            if (outcome < 0) return TransitionReason.None;

            TransitionRequest finished = _batch[outcome];
            if (finished.Reason == TransitionReason.Failure)
            {
                DiscardPendingLoad();
                Current = GameStateId.Error;
                ErrorMessage = finished.Message;
                return TransitionReason.Failure;
            }
            if (_hasPendingLoad && !CanLoad(_pendingLoad.Scene))
            {
                _hasPendingLoad = false;
                Current = GameStateId.Error;
                ErrorMessage = UnknownScene(_pendingLoad.Scene);
                _pendingLoad = default;
                return TransitionReason.Failure;
            }
            if (_hasPendingLoad)
            {
                // A nova carga começa no mesmo ponto da fila, sem passar por Jogando.
                _hasPendingLoad = false;
                BeginLoad(_pendingLoad.Scene);
                _pendingLoad = default;
                return TransitionReason.None;
            }
            Current = GameStateId.Playing;
            return TransitionReason.LoadComplete;
        }

        private bool CanLoad(string scene) => _transitioner == null || _transitioner.CanLoad(scene);

        private static string UnknownScene(string scene) => "Cena desconhecida: " + (scene ?? string.Empty);

        private void BeginLoad(string scene)
        {
            _loadStart = _clock.UiTime;
            _transitioner?.BeginLoad(scene);
        }

        private void DiscardPendingLoad()
        {
            if (!_hasPendingLoad) return;
            _diagnostics.Report(DiagnosticCode.PendingLoadDiscarded, ActorId.None, _pendingLoad.DiagnosticDetail);
            _hasPendingLoad = false;
            _pendingLoad = default;
        }

        private void Reject(TransitionRequest request)
        {
            if (request.Reason != TransitionReason.Quit)
                _diagnostics.Report(DiagnosticCode.TransitionRejected, ActorId.None, request.DiagnosticDetail);
        }

        // Na fila cheia, Carregar cena em Carregando vale como pedido válido (vai para a vaga).
        private int QueuePriority(TransitionRequest request) =>
            Current == GameStateId.Loading && request.Reason == TransitionReason.LoadScene ? 1 : Priority(request);

        // Prioridade zero significa transição inválida no estado de origem (GDD 59, regras 6 e 7).
        private int Priority(TransitionRequest request) => request.Reason switch
        {
            TransitionReason.Quit when Current != GameStateId.ShuttingDown => 4,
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
