using System;

namespace Realm.Shared
{
    /// <summary>
    /// ID de evento de quadro (ADR-002, decisão 6 do lote do TD): índice resolvido fora do passo a partir do
    /// ID textual do evento (ex.: <c>som.passo</c>). O significado de cada valor é dos dados.
    /// </summary>
    /// <example>
    /// <code>
    /// if (frameEvent.Id == hitWindowOpen) { /* abre a janela */ }
    /// </code>
    /// </example>
    public readonly struct EventId : IEquatable<EventId>
    {
        /// <summary>Índice do evento.</summary>
        public readonly int Index;

        /// <summary>Cria um ID a partir do índice.</summary>
        /// <param name="index">Índice do evento.</param>
        public EventId(int index) => Index = index;

        /// <inheritdoc/>
        public bool Equals(EventId other) => Index == other.Index;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is EventId other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => Index;

        /// <summary>Igualdade por índice.</summary>
        public static bool operator ==(EventId left, EventId right) => left.Index == right.Index;

        /// <summary>Desigualdade por índice.</summary>
        public static bool operator !=(EventId left, EventId right) => left.Index != right.Index;
    }
}
