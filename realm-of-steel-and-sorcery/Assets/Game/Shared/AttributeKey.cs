using System;

namespace Realm.Shared
{
    /// <summary>
    /// Chave de atributo: densa (0..N−1) atribuída na montagem do catálogo a cada definição <c>atributo.&lt;nome&gt;</c> (ADR-008). Nenhuma busca por texto acontece durante o jogo.
    /// </summary>
    /// <example>
    /// <code>
    /// float max = attributes.Get(actor, keys.HealthMax);
    /// </code>
    /// </example>
    public readonly struct AttributeKey : IEquatable<AttributeKey>
    {
        /// <summary>Índice denso da chave.</summary>
        public readonly int Index;

        /// <summary>Cria uma chave. Uso esperado: a montagem do catálogo e os testes.</summary>
        /// <param name="index">Índice denso.</param>
        public AttributeKey(int index) => Index = index;

        /// <inheritdoc/>
        public bool Equals(AttributeKey other) => Index == other.Index;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is AttributeKey other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Index;

        /// <summary>Igualdade por índice.</summary>
        public static bool operator ==(AttributeKey left, AttributeKey right) => left.Index == right.Index;

        /// <summary>Desigualdade por índice.</summary>
        public static bool operator !=(AttributeKey left, AttributeKey right) => left.Index != right.Index;
    }
}
