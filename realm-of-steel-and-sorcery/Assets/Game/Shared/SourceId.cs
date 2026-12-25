using System;

namespace Realm.Shared
{
    /// <summary>
    /// Fonte de um modificador ou de uma escrita de recurso (ADR-008): tipo mais instância.
    /// Igualdade por (Kind, Instance), sem alocar.
    /// </summary>
    /// <example>
    /// <code>
    /// writer.SetFloor(actor, health, 1f, SourceId.Debug);   // único canal aceito por SetFloor
    /// modifiers.RemoveSource(actor, SourceId.Primaries);
    /// </code>
    /// </example>
    public readonly struct SourceId : IEquatable<SourceId>
    {
        /// <summary>Fonte do canal de debug (ADR-008 §8).</summary>
        public static SourceId Debug => new SourceId(SourceKind.Debug, 0);

        /// <summary>Fonte dos percentuais derivados dos primários (ADR-008).</summary>
        public static SourceId Primaries => new SourceId(SourceKind.Primaries, 0);

        /// <summary>Tipo da fonte.</summary>
        public readonly SourceKind Kind;

        /// <summary>Instância dentro do tipo (ex.: instância do item).</summary>
        public readonly long Instance;

        /// <summary>Cria uma fonte.</summary>
        /// <param name="kind">Tipo da fonte.</param>
        /// <param name="instance">Instância dentro do tipo.</param>
        public SourceId(SourceKind kind, long instance)
        {
            Kind = kind;
            Instance = instance;
        }

        /// <inheritdoc/>
        public bool Equals(SourceId other) => Kind == other.Kind && Instance == other.Instance;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is SourceId other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => unchecked((Instance.GetHashCode() * 397) ^ (int)Kind);

        /// <summary>Igualdade por (Kind, Instance).</summary>
        public static bool operator ==(SourceId left, SourceId right) => left.Equals(right);

        /// <summary>Desigualdade por (Kind, Instance).</summary>
        public static bool operator !=(SourceId left, SourceId right) => !left.Equals(right);
    }
}
