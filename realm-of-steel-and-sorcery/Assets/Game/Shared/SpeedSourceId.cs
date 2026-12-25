using System;

namespace Realm.Shared
{
    /// <summary>
    /// Fonte de um pedido de velocidade local de ação (<c>RequestLocalSpeed</c>, ADR-002). Pedidos da mesma
    /// fonte se substituem; o significado de cada valor é do módulo que pede.
    /// </summary>
    /// <example>
    /// <code>
    /// player.RequestLocalSpeed(new SpeedSourceId(1), 0.5f, 0.2f);
    /// </code>
    /// </example>
    public readonly struct SpeedSourceId : IEquatable<SpeedSourceId>
    {
        /// <summary>Valor da fonte.</summary>
        public readonly int Value;

        /// <summary>Cria uma fonte.</summary>
        /// <param name="value">Valor da fonte.</param>
        public SpeedSourceId(int value) => Value = value;

        /// <inheritdoc/>
        public bool Equals(SpeedSourceId other) => Value == other.Value;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is SpeedSourceId other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Value;

        /// <summary>Igualdade por valor.</summary>
        public static bool operator ==(SpeedSourceId left, SpeedSourceId right) => left.Value == right.Value;

        /// <summary>Desigualdade por valor.</summary>
        public static bool operator !=(SpeedSourceId left, SpeedSourceId right) => left.Value != right.Value;
    }
}
