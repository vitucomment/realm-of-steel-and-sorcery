using Realm.Foundation.Abstractions;
using UnityEngine.Scripting;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Registra os serviços do próprio Bootstrap antes dos instaladores do BootstrapConfig. Espera um
    /// BootstrapConfig já registrado. Ex.: <c>new BootstrapInstaller().Install(registry);</c>
    /// </summary>
    [Preserve]
    public sealed class BootstrapInstaller : IServiceInstaller
    {
        /// <summary>Construtor vazio exigido pela composição.</summary>
        [Preserve] public BootstrapInstaller() { }

        /// <inheritdoc/>
        public void Install(IServiceRegistry registry)
        {
            registry.Register(_ => new DiagnosticHub());
            registry.Register<IDiagnosticSink>(r => r.Resolve<DiagnosticHub>());
            registry.Register<IDiagnosticTap>(r => r.Resolve<DiagnosticHub>());
            registry.Register(_ => new ApplicationQuitAdapter());
            registry.Register<IApplicationQuitter>(r => r.Resolve<ApplicationQuitAdapter>());
            registry.Register(_ => new ShutdownListenerSet());
            registry.Register(r => new GameClock(r.Resolve<BootstrapConfig>()));
            registry.Register<IGameClock>(r => r.Resolve<GameClock>());
            registry.Register(r => new GameStateMachine(GameStateId.Initializing, r.Resolve<GameClock>(),
                r.Resolve<IDiagnosticSink>(), quitter: r.Resolve<IApplicationQuitter>(),
                loadTimeoutSeconds: r.Resolve<BootstrapConfig>().LoadTimeoutSeconds,
                defeatFreezeSeconds: r.Resolve<BootstrapConfig>().DefeatFreezeSeconds));
            registry.Register<IGameState>(r => r.Resolve<GameStateMachine>());
            registry.Register(r => new ShutdownSequence(r.Resolve<IGameClock>(), r.Resolve<IGameState>(),
                r.Resolve<IApplicationQuitter>(), r.Resolve<ShutdownListenerSet>(),
                r.Resolve<BootstrapConfig>().ShutdownTimeoutSeconds));
            registry.Register(_ => new ActorQueueSlot());
            registry.Register(r => new SimulationLoop(r.Resolve<GameClock>(), r.Resolve<BootstrapConfig>().MaxStepsPerFrame,
                new ISimulationStep[] { new PhysicsSyncStep() }, diagnostics: r.Resolve<IDiagnosticSink>(),
                actorQueue: r.Resolve<ActorQueueSlot>()));
            registry.Register<ISimulationDebugControl>(r => r.Resolve<SimulationLoop>());
            registry.Register(r => new GameTimeBridge(r.Resolve<IGameClock>()));
            registry.Register(r => new LateFrameOrchestrator(r.Resolve<SimulationLoop>(), timeBridge: r.Resolve<GameTimeBridge>()));
        }
    }
}
