using System;
using Realm.Foundation.Actors;

namespace Realm.Foundation.Bootstrap.Arena
{
    /// <summary>
    /// Prende o registro de atores da arena à vaga do pré-passo enquanto a cena existe (ADR-009 §1). Criado
    /// pelo SceneContext da arena e descartado com ela. Ex.: <c>new ActorRegistryPreStep(slot, registry)</c>.
    /// </summary>
    public sealed class ActorRegistryPreStep : IDisposable
    {
        private readonly ActorQueueSlot _slot;
        private ActorRegistry _registry;

        /// <summary>Prende o registro.</summary>
        public ActorRegistryPreStep(ActorQueueSlot slot, ActorRegistry registry)
        {
            _slot = slot ?? throw new ArgumentNullException(nameof(slot));
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            _slot.Bind(registry);
        }

        /// <summary>Solta o registro na descarga da arena.</summary>
        public void Dispose()
        {
            if (_registry == null) return;
            _slot.Unbind(_registry);
            _registry = null;
        }
    }
}
