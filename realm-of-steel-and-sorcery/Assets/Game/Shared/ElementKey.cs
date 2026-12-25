using System;

namespace Realm.Shared
{
    /// <summary>
    /// Chave de elemento: densa de elemento de dano, lida por Atributos (58), Dano (15), Ataque (12) e itens (ADR-008, decisão 2 do lote do TD). Nenhuma busca por texto acontece durante o jogo.
    /// </summary>
    /// <example>
    /// <code>
    /// float mult = attributes.GetDamageTakenMultiplier(actor, fire);
    /// </code>
    /// </example>
    public readonly struct ElementKey : IEquatable<ElementKey>
    {
        /// <summary>Índice denso da chave.</summary>
        public readonly int Index;

        /// <summary>Cria uma chave. Uso esperado: a montagem do catálogo e os testes.</summary>
        /// <param name="index">Índice denso.</param>
        public ElementKey(int index) => Index = index;

        /// <inheritdoc/>
        public bool Equals(ElementKey other) => Index == other.Index;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is ElementKey other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Index;

        /// <summary>Igualdade por índice.</summary>
        public static bool operator ==(ElementKey left, ElementKey right) => left.Index == right.Index;

        /// <summary>Desigualdade por índice.</summary>
        public static bool operator !=(ElementKey left, ElementKey right) => left.Index != right.Index;
    }
}
