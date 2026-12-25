using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Resultado de um pedido de nascimento (ADR-009, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>public void OnSpawnResolved(SpawnTicket t, ActorId a) { if (a == ActorId.None) { /* recusado */ } }</code>
    /// </example>
    public interface ISpawnResultSink
    {
        /// <summary>Recebe <c>ActorId.None</c> na recusa. Ver <see cref="IActorRegistry.RequestSpawn"/> para o prazo.</summary>
        /// <param name="ticket">Ticket do pedido.</param>
        /// <param name="actor">Ator criado, ou <c>ActorId.None</c>.</param>
        void OnSpawnResolved(SpawnTicket ticket, ActorId actor);
    }
}
