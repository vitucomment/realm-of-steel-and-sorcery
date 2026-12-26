using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using UnityEngine.Scripting;

namespace Realm.Foundation.Bootstrap.Arena
{
    /// <summary>
    /// Instalador de cena da arena: o registro de atores é do SceneContext, com o ActorGenerationStore do
    /// contexto persistente (ADR-009 §1), e fica preso ao pré-passo enquanto a arena existe.
    /// </summary>
    [Preserve]
    public sealed class ArenaActorsInstaller : IServiceInstaller
    {
        /// <summary>Construtor vazio exigido pela composição.</summary>
        [Preserve] public ArenaActorsInstaller() { }

        /// <inheritdoc/>
        public void Install(IServiceRegistry registry)
        {
            registry.Register(r => new ActorRegistry(r.Resolve<IArenaLimits>().MaxActors, r.Resolve<IDiagnosticSink>(),
                r.Resolve<ActorGenerationStore>()));
            registry.Register<IActorRegistry>(r => r.Resolve<ActorRegistry>());
            registry.Register<IFactionQuery>(r => r.Resolve<ActorRegistry>());
            registry.Register(r => new ActorRegistryPreStep(r.Resolve<ActorQueueSlot>(), r.Resolve<ActorRegistry>()));
        }
    }

    /// <summary>Instalador global: o contador de gerações por slot vive no processo, não na arena.</summary>
    [Preserve]
    public sealed class ActorGenerationInstaller : IServiceInstaller
    {
        /// <summary>Construtor vazio exigido pela composição.</summary>
        [Preserve] public ActorGenerationInstaller() { }

        /// <inheritdoc/>
        public void Install(IServiceRegistry registry) => registry.Register(_ => new ActorGenerationStore());
    }
}
