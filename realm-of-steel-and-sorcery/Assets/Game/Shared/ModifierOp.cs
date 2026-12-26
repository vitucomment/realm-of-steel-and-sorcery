namespace Realm.Shared
{
    /// <summary>Operação de um modificador de atributo (ADR-008 §3; F1 dos Atributos 58).</summary>
    public enum ModifierOp : byte
    {
        /// <summary>Soma direta ao valor base.</summary>
        Flat,
        /// <summary>Percentual somado aos outros percentuais.</summary>
        Percent,
        /// <summary>Multiplicador aplicado em cadeia.</summary>
        Multiplier,
    }
}
