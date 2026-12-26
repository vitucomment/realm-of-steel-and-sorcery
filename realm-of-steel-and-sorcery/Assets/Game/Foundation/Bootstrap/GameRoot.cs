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

        /// <summary>Resolvedor do contexto global, para o SceneContext das cenas aditivas.</summary>
        public IServiceResolver Services => _services;

        /// <summary>Estado atual, ou Inicialização antes da composição.</summary>
        public GameStateId State => _machine?.Current ?? GameStateId.Initializing;

        /// <summary>Só para testes: define o config antes de ativar o objeto.</summary>
        internal void SetConfig(BootstrapConfig config) => _config = config;

        private void Awake()
        {
            if (_config == null)
            {
                Debug.LogError("GameRoot sem BootstrapConfig.", this);
                enabled = false;
                return;
            }

            var runner = new CompositionRunner(_config, message => Debug.Log(message, this));
            _services = runner.Services;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            bool ok = runner.Run(DiscoverDevInstallers());
#else
            bool ok = runner.Run();
#endif
            _machine = runner.Machine;
            _loop = _services.Resolve<SimulationLoop>();
            _late = _services.Resolve<LateFrameOrchestrator>();
            _focus = new FocusPauseAdapter(_services.Resolve<IGameClock>(), _machine, _config);
            if (!ok) Debug.LogError("[Bootstrap] Falha ao iniciar: " + runner.FailedService, this);
        }

        private void Update()
        {
            _machine.ResolvePending();
            _loop.Advance(Time.unscaledDeltaTime);
        }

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
#endif
    }
}
