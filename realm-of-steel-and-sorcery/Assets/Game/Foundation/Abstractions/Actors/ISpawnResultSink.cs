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
        /// <summary>Chamado quando a fila é aplicada. <c>ActorId.None</c> se recusado (max_atores).</summary>
        /// <param name="ticket">Ticket do pedido.</param>
        /// <param name="actor">Ator criado, ou <c>ActorId.None</c>.</param>
        void OnSpawnResolved(SpawnTicket ticket, ActorId actor);
    }
}
