using System;

namespace Realm.Shared
{
    /// <summary>
    /// Chave de recurso: densa atribuída a cada recurso (<c>vida</c>, <c>mana</c>, <c>postura</c>) na montagem do catálogo (ADR-008). Nenhuma busca por texto acontece durante o jogo.
    /// </summary>
    /// <example>
    /// <code>
    /// ResourceValue hp = resources.Get(actor, keys.Health);
    /// </code>
    /// </example>
    public readonly struct ResourceKey : IEquatable<ResourceKey>
    {
        /// <summary>Índice denso da chave.</summary>
        public readonly int Index;

        /// <summary>Cria uma chave. Uso esperado: a montagem do catálogo e os testes.</summary>
        /// <param name="index">Índice denso.</param>
        public ResourceKey(int index) => Index = index;

        /// <inheritdoc/>
        public bool Equals(ResourceKey other) => Index == other.Index;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is ResourceKey other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Index;

        /// <summary>Igualdade por índice.</summary>
        public static bool operator ==(ResourceKey left, ResourceKey right) => left.Index == right.Index;

        /// <summary>Desigualdade por índice.</summary>
        public static bool operator !=(ResourceKey left, ResourceKey right) => left.Index != right.Index;
    }
}
