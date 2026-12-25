using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Sistema com estado por ator; chamado na ordem dos dados (ADR-009, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>public void OnSpawned(ActorId a, ActorKind k, DefHandle arch) =&gt; slots[a.Slot] = Init(arch);</code>
    /// </example>
    public interface IActorLifecycleParticipant
    {
        /// <summary>Ator nasceu.</summary>
        /// <param name="actor">Novo ator.</param>
        /// <param name="kind">Tipo do ator.</param>
        /// <param name="archetype">Arquétipo do ator.</param>
        void OnSpawned(ActorId actor, ActorKind kind, DefHandle archetype);

        /// <summary>Ator foi liberado.</summary>
        /// <param name="actor">Ator liberado.</param>
        void OnReleased(ActorId actor);
    }
}
