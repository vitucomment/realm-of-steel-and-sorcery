using System;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Ticket de um pedido de nascimento, devolvido por <see cref="IActorRegistry.RequestSpawn"/> (ADR-009).
    /// Sequencial por registro; igualdade por valor, sem alocar. <c>default</c> (0) nunca é emitido.
    /// </summary>
    /// <example>
    /// <code>
    /// SpawnTicket t = registry.RequestSpawn(in request);
    /// public void OnSpawnResolved(SpawnTicket ticket, ActorId actor) { if (ticket == t) { /* meu pedido */ } }
    /// </code>
    /// </example>
    public readonly struct SpawnTicket : IEquatable<SpawnTicket>
    {
        /// <summary>Número sequencial do pedido; ≥ 1 para tickets emitidos.</summary>
        public readonly int Value;

        /// <summary>Cria um ticket. Uso esperado: só o registro de atores e os testes.</summary>
        /// <param name="value">Número do pedido.</param>
        public SpawnTicket(int value) => Value = value;

        /// <inheritdoc/>
        public bool Equals(SpawnTicket other) => Value == other.Value;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is SpawnTicket other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Value;

        /// <summary>Igualdade por valor.</summary>
        public static bool operator ==(SpawnTicket left, SpawnTicket right) => left.Value == right.Value;

        /// <summary>Desigualdade por valor.</summary>
        public static bool operator !=(SpawnTicket left, SpawnTicket right) => left.Value != right.Value;
    }
}
