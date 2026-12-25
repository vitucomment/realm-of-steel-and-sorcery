namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Escuta do distribuidor de diagnósticos; o anel dos últimos 64 é reenviado no Attach (lote do TD, decisão 13a).
    /// </summary>
    /// <example>
    /// <code>resolver.Resolve&lt;IDiagnosticTap&gt;().Attach(devConsole);</code>
    /// </example>
    public interface IDiagnosticTap
    {
        /// <summary>Anexa um ouvinte.</summary>
        /// <param name="listener">Ouvinte.</param>
        void Attach(IDiagnosticSink listener);

        /// <summary>Desanexa um ouvinte.</summary>
        /// <param name="listener">Ouvinte.</param>
        void Detach(IDiagnosticSink listener);
    }
}
