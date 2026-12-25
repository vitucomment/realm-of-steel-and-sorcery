namespace Realm.Shared
{
    /// <summary>Tipo de fonte de um modificador ou de uma escrita de recurso (ADR-008).</summary>
    /// <example>
    /// <code>
    /// var source = new SourceId(SourceKind.Item, itemInstance);
    /// </code>
    /// </example>
    public enum SourceKind : byte
    {
        /// <summary>Item equipado.</summary>
        Item,
        /// <summary>Efeito ativo.</summary>
        Effect,
        /// <summary>Percentuais derivados dos atributos primários.</summary>
        Primaries,
        /// <summary>Bônus de conjunto.</summary>
        Set,
        /// <summary>Canal declarado de debug (GDD 56).</summary>
        Debug,
        /// <summary>Ambiente.</summary>
        Environment,
    }
}
