using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Raiz única da cena Bootstrap (ADR-003 §1). Awake compõe os serviços; Update resolve a fila e avança
    /// o laço; LateUpdate chama o orquestrador. Nenhum estado estático.
    /// </summary>
    [DefaultExecutionOrder(-10000)]
    [DisallowMultipleComponent]
    public sealed class GameRoot : MonoBehaviour
    {
        [SerializeField] private BootstrapConfig _config;

        private ServiceRegistry _services;
        private GameStateMachine _machine;
        private SimulationLoop _loop;
        private LateFrameOrchestrator _late;
        private FocusPauseAdapter _focus;
        private ShutdownSequence _shutdown;
        private DefeatController _defeat;
        private SceneTransitioner _transitioner;
        private ISceneOps _sceneOps;

        /// <summary>Resolvedor do contexto global, para o SceneContext das cenas aditivas.</summary>
        public IServiceResolver Services => _services;

        /// <summary>Estado atual, ou Inicialização antes da composição.</summary>
        public GameStateId State => _machine?.Current ?? GameStateId.Initializing;

        /// <summary>Só para testes: define o config antes de ativar o objeto.</summary>
        internal void SetConfig(BootstrapConfig config) => _config = config;

        /// <summary>Só para testes: troca as operações de cena antes de ativar o objeto.</summary>
        internal void SetSceneOps(ISceneOps ops) => _sceneOps = ops;

        /// <summary>Transicionador de cenas da sessão.</summary>
        public SceneTransitioner Transitioner => _transitioner;

        private void Awake()
        {
            if (_config == null)
            {
                Debug.LogError("GameRoot sem BootstrapConfig.", this);
                enabled = false;
                return;
            }

            ISceneOps ops = _sceneOps ?? new UnitySceneOps();
            var runner = new CompositionRunner(_config, message => Debug.Log(message, this), r =>
                _transitioner = new SceneTransitioner(_config, r.Services.Resolve<IGameClock>(), r.Machine, ops, r.Services)
                {
                    Log = message => Debug.Log(message, this)
                });
            runner.Warn = message => Debug.LogWarning(message, this);
            _services = runner.Services;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
#if UNITY_EDITOR
            runner.InitialScene = new EditorSessionSceneProvider();
#endif
            bool ok = runner.Run(DiscoverDevInstallers());
#else
            bool ok = runner.Run();
#endif
            _machine = runner.Machine;
            _loop = _services.Resolve<SimulationLoop>();
            _late = _services.Resolve<LateFrameOrchestrator>();
            _focus = new FocusPauseAdapter(_services.Resolve<IGameClock>(), _machine, _config);
            _services.Resolve<ApplicationQuitAdapter>().Attach(_machine);
            _shutdown = _services.Resolve<ShutdownSequence>();
            _shutdown.Log = message => Debug.LogWarning(message, this);
            // A tela de derrota (bootstrap-030) chama Defeat.Continue(); até lá só o automático age.
            _defeat = new DefeatController(_services.Resolve<IGameClock>(), _machine,
                () => _config.IdOfPath(_transitioner?.CurrentScenePath), _config.DefeatMinSeconds,
                Mathf.Max(_config.DefeatMinSeconds, _config.DefeatAutoSeconds));
            if (!ok) Debug.LogError("[Bootstrap] Falha ao iniciar: " + runner.FailedService, this);
        }

        private void Update()
        {
            _machine.ResolvePending();
            _transitioner?.Tick();
            _shutdown.Tick();
            _defeat.Tick();
            _loop.Advance(Time.unscaledDeltaTime);
        }

        /// <summary>Timers da Derrota; a tela de derrota envia "continuar" por aqui.</summary>
        internal DefeatController Defeat => _defeat;

        private void LateUpdate() => _late.LateTick();

        private void OnApplicationFocus(bool hasFocus) => _focus?.OnApplicationFocus(hasFocus);

        private void OnDestroy()
        {
            _focus?.Dispose();
            _focus = null;
            _services?.Dispose();
            _services = null;
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Única exceção a #if em runtime (ADR-003 §1): só assemblies *.DevTools declaram instaladores de dev.
        private static List<DevInstallerEntry> DiscoverDevInstallers()
        {
            var found = new List<DevInstallerEntry>();
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                string name = assembly.GetName().Name;
                if (!name.EndsWith(".DevTools", StringComparison.Ordinal)) continue;
                foreach (DevInstallerAttribute attribute in assembly.GetCustomAttributes(typeof(DevInstallerAttribute), false))
                    found.Add(new DevInstallerEntry(attribute.InstallerType, attribute.Order, name));
            }
            return found;
        }

#if UNITY_EDITOR
        // Lê a cena guardada pelo gancho de Editor (Realm.Foundation.Bootstrap.Editor); não existe em build.
        private sealed class EditorSessionSceneProvider : IInitialSceneProvider
        {
            public string ScenePath => UnityEditor.SessionState.GetString(PlayModeSceneKeys.OpenScene, string.Empty);
        }
#endif
#endif
    }
}
