using System;
using System.Collections.Generic;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Sequência de carga (GDD 59, regra 12): fade de saída → descarregar a cena anterior → carregar a nova,
    /// aditiva → esperar a prontidão → fade de entrada → pedido LoadComplete. Os tempos são em UiTime. O
    /// GameRoot chama <see cref="Tick"/> a cada quadro, depois da fila de transições. Thread principal.
    /// </summary>
    /// <remarks>Nesta versão o fade é só tempo (o véu visual é da bootstrap-028) e não há tela de carga (016).</remarks>
    public sealed class SceneTransitioner : ISceneTransitioner
    {
        private enum Phase { Idle, FadeOut, Unloading, Loading, Readiness, FadeIn }

        private static readonly IReadOnlyList<IReadinessParticipant> None = Array.Empty<IReadinessParticipant>();

        private readonly BootstrapConfig _config;
        private readonly IGameClock _clock;
        private readonly IGameState _state;
        private readonly ISceneOps _ops;
        private readonly ServiceRegistry _services;
        private Phase _phase;
        private double _phaseStart;
        private string _targetPath;
        private ISceneOperation _operation;
        private IReadOnlyList<IReadinessParticipant> _participants = None;

        /// <summary>Cria o transicionador da composição.</summary>
        public SceneTransitioner(BootstrapConfig config, IGameClock clock, IGameState state, ISceneOps ops, ServiceRegistry services)
        {
            _config = config ? config : throw new ArgumentNullException(nameof(config));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _ops = ops ?? throw new ArgumentNullException(nameof(ops));
            _services = services ?? throw new ArgumentNullException(nameof(services));
        }

        /// <summary>Caminho da cena de conteúdo carregada, ou nulo.</summary>
        public string CurrentScenePath { get; private set; }

        /// <summary>Há uma carga em andamento.</summary>
        public bool IsBusy => _phase != Phase.Idle;

        /// <inheritdoc/>
        public void BeginLoad(string scene)
        {
            _targetPath = _config.PathOf(scene);
            if (string.IsNullOrEmpty(_targetPath))
            {
                // Tratamento completo de cena inexistente: bootstrap-020.
                _phase = Phase.Idle;
                _state.RequestTransition(TransitionRequest.Fail("Cena inexistente: " + scene));
                return;
            }
            Enter(Phase.FadeOut);
        }

        /// <summary>Avança a sequência. Ex.: <c>transitioner.Tick();</c> no Update do GameRoot.</summary>
        public void Tick()
        {
            switch (_phase)
            {
                case Phase.FadeOut:
                    if (Elapsed < _config.FadeOutSeconds) return;
                    if (CurrentScenePath != null)
                    {
                        _operation = _ops.Unload(CurrentScenePath);
                        CurrentScenePath = null;
                        _participants = None;
                        Enter(Phase.Unloading);
                    }
                    else StartLoad();
                    return;
                case Phase.Unloading:
                    if (_operation == null || _operation.IsDone) StartLoad();
                    return;
                case Phase.Loading:
                    if (!_operation.IsDone) return;
                    CurrentScenePath = _targetPath;
                    _participants = _ops.Activate(_targetPath, _services) ?? None;
                    Enter(Phase.Readiness);
                    goto case Phase.Readiness;
                case Phase.Readiness:
                    for (int i = 0; i < _participants.Count; i++)
                        if (!_participants[i].IsReady) return;
                    Enter(Phase.FadeIn);
                    return;
                case Phase.FadeIn:
                    if (Elapsed < _config.FadeInSeconds) return;
                    Enter(Phase.Idle);
                    _state.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
                    return;
            }
        }

        private double Elapsed => _clock.UiTime - _phaseStart;

        private void StartLoad()
        {
            _operation = _ops.LoadAdditive(_targetPath);
            if (_operation == null)
            {
                Enter(Phase.Idle);
                _state.RequestTransition(TransitionRequest.Fail("Cena fora do build: " + _targetPath));
                return;
            }
            Enter(Phase.Loading);
        }

        private void Enter(Phase phase)
        {
            _phase = phase;
            _phaseStart = _clock.UiTime;
        }
    }
}
