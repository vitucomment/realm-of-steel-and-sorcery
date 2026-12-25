using System;
using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Registro de atores: slots, gerações e fila de nascimento (ADR-009, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>foreach (int slot in registry.ActiveSlots) { ActorId id = registry.FromSlot(slot); }</code>
    /// </example>
    public interface IActorRegistry
    {
        /// <summary>Slots vivos em ordem crescente; refeito só quando a fila é aplicada.</summary>
        ReadOnlySpan<int> ActiveSlots { get; }

        /// <summary>Slot ocupado e geração igual.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns><c>true</c> se vivo.</returns>
        bool IsAlive(ActorId actor);

        /// <summary>Tipo do ator.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>Environment, Player, Enemy ou Boss. None se o ID não estiver vivo.</returns>
        ActorKind GetKind(ActorId actor);

        /// <summary>Identidade atual de um slot.</summary>
        /// <param name="slot">Slot denso.</param>
        /// <returns>O <c>ActorId</c> do slot.</returns>
        ActorId FromSlot(int slot);

        /// <summary>Enfileira um nascimento; o <c>ActorId</c> chega pelo <see cref="ISpawnResultSink"/>.</summary>
        /// <remarks>Se a fila e a reserva de recusas estiverem esgotadas, a recusa chega
        /// antes do retorno. Não repetir o pedido dentro do callback de recusa.</remarks>
        /// <param name="request">Pedido, que inclui o sink.</param>
        /// <returns>Ticket do pedido.</returns>
        SpawnTicket RequestSpawn(in SpawnRequest request);

        /// <summary>Enfileira a liberação do ator.</summary>
        /// <param name="actor">Ator liberado.</param>
        void RequestRelease(ActorId actor);
    }
}
