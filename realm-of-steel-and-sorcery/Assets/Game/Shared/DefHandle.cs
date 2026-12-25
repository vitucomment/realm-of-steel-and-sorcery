using System;

namespace Realm.Shared
{
    /// <summary>
    /// Handle de definição do catálogo de conteúdo (ADR-004): int interno, estável durante a execução e
    /// preservado em recargas. Valores ≤ 0 são inválidos, então <c>default(DefHandle)</c> é inválido.
    /// </summary>
    /// <example>
    /// <code>
    /// DefHandle h = catalog.Resolve("arma.espada_longa", "Ataque");   // fora do laço de combate
    /// if (h.IsValid) { var def = catalog.Get&lt;WeaponDefinition&gt;(h); }
    /// </code>
    /// </example>
    public readonly struct DefHandle : IEquatable<DefHandle>
    {
        /// <summary>Valor interno atribuído pelo catálogo.</summary>
        public readonly int Value;

        /// <summary>Cria um handle. Uso esperado: só o catálogo e os testes.</summary>
        /// <param name="value">Valor interno; ≤ 0 significa inválido.</param>
        public DefHandle(int value) => Value = value;

        /// <summary>Verdadeiro quando o handle aponta para uma definição atribuída.</summary>
        public bool IsValid => Value > 0;

        /// <inheritdoc/>
        public bool Equals(DefHandle other) => Value == other.Value;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is DefHandle other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Value;

        /// <summary>Igualdade por valor.</summary>
        public static bool operator ==(DefHandle left, DefHandle right) => left.Value == right.Value;

        /// <summary>Desigualdade por valor.</summary>
        public static bool operator !=(DefHandle left, DefHandle right) => left.Value != right.Value;
    }
}
