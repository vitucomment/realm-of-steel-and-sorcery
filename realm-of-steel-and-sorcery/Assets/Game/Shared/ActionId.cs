using System;

namespace Realm.Shared
{
    /// <summary>
    /// ID de ação: índice denso atribuído na montagem do catálogo (ADR-002, ADR-009). Índices válidos vão
    /// de 0 a N−1; <see cref="None"/> (−1) representa "sem ação" (decisão 9 do lote do TD).
    /// </summary>
    /// <example>
    /// <code>
    /// if (finished.ActionId != currentAction) return;   // ignora fim de ação que não é a corrente
    /// state.CurrentAction = ActionId.None;              // ator foi para Livre
    /// </code>
    /// </example>
    public readonly struct ActionId : IEquatable<ActionId>
    {
        /// <summary>Nenhuma ação (índice −1).</summary>
        public static readonly ActionId None = new ActionId(-1);

        /// <summary>Índice denso da ação.</summary>
        public readonly int Index;

        /// <summary>Cria um ID a partir do índice denso.</summary>
        /// <param name="index">Índice da ação; −1 é <see cref="None"/>.</param>
        public ActionId(int index) => Index = index;

        /// <inheritdoc/>
        public bool Equals(ActionId other) => Index == other.Index;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is ActionId other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Index;

        /// <summary>Igualdade por índice.</summary>
        public static bool operator ==(ActionId left, ActionId right) => left.Index == right.Index;

        /// <summary>Desigualdade por índice.</summary>
        public static bool operator !=(ActionId left, ActionId right) => left.Index != right.Index;
    }
}
