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
        private double _loadStart;
        private bool _timedOut;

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
        public bool CanLoad(string scene) => !string.IsNullOrEmpty(scene) && !string.IsNullOrEmpty(_config.PathOf(scene));

        /// <inheritdoc/>
        public void BeginLoad(string scene)
        {
            _targetPath = _config.PathOf(scene);
            if (string.IsNullOrEmpty(_targetPath))
            {
                // A máquina já recusa cena desconhecida antes do fade (bootstrap-020); isto só protege chamadas diretas.
                _phase = Phase.Idle;
                _state.RequestTransition(TransitionRequest.Fail("Cena desconhecida: " + scene));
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
                    _loadStart = _clock.UiTime;
                    _timedOut = false;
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
                    else CheckTimeout();
                    return;
                case Phase.Loading:
                    if (!_operation.IsDone)
                    {
                        CheckTimeout();
                        return;
                    }
                    CurrentScenePath = _targetPath;
                    _participants = _ops.Activate(_targetPath, _services) ?? None;
                    Enter(Phase.Readiness);
                    goto case Phase.Readiness;
                case Phase.Readiness:
                    for (int i = 0; i < _participants.Count; i++)
                    {
                        if (_participants[i].IsReady) continue;
                        CheckTimeout();
                        return;
                    }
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

        /// <summary>t_carga: tempo real desde o fim do fade de saída (descarga, carga e prontidão; GDD 59 F2 e F4).</summary>
        public double LoadSeconds => _clock.UiTime - _loadStart;

        // F4: falha_carga = t_carga > timeout_carregamento. O Erro entra pela fila, uma vez por carga.
        private void CheckTimeout()
        {
            if (_timedOut || !(LoadSeconds > _config.LoadTimeoutSeconds)) return;
            _timedOut = true;
            _state.RequestTransition(TransitionRequest.Fail("Carregamento não concluído: " + PendingNames()));
        }

        private string PendingNames()
        {
            if (_phase != Phase.Readiness) return _targetPath;
            var names = new System.Text.StringBuilder();
            for (int i = 0; i < _participants.Count; i++)
            {
                if (_participants[i].IsReady) continue;
                if (names.Length > 0) names.Append(", ");
                names.Append(_participants[i].ParticipantName);
            }
            return names.ToString();
        }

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
