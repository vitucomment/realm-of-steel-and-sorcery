namespace Realm.Shared
{
    /// <summary>
    /// Resultado de <c>IActionCommandSink.PlayAction</c> (ADR-002 emenda C2). Toda ordem válida toca; só
    /// ator Morto ou ID inexistente é recusado.
    /// </summary>
    /// <example>
    /// <code>
    /// if (sink.PlayAction(actor, action, false) != PlayResult.Played) diagnostics.Report(...);
    /// </code>
    /// </example>
    public enum PlayResult
    {
        /// <summary>A ação foi tocada.</summary>
        Played,
        /// <summary>Ignorada: o ator está Morto.</summary>
        IgnoredDead,
        /// <summary>Ignorada: o ID de ação não existe.</summary>
        UnknownAction,
    }
}
