namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Fase da ação atual, calculada pelo Frame data (lote do TD, decisão 23).
    /// </summary>
    /// <remarks>Uso: <c>if (arbiter.GetPhase(a) == ActionPhase.Preparacao) { /* contra */ }</c></remarks>
    public enum ActionPhase
    {
        /// <summary>Sem ação.</summary>
        None,

        /// <summary>Preparação (antecipação).</summary>
        Preparacao,

        /// <summary>Ativa.</summary>
        Ativa,

        /// <summary>Recuperação.</summary>
        Recuperacao,
    }
}
