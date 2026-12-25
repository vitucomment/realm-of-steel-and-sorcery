using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Recebe diagnósticos de runtime (ADR-008, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>diagnostics.Report(code, actor, detail: count);</code>
    /// </example>
    public interface IDiagnosticSink
    {
        /// <summary>Relata um diagnóstico.</summary>
        /// <param name="code">Código do diagnóstico.</param>
        /// <param name="actor">Ator envolvido, ou <c>ActorId.None</c>.</param>
        /// <param name="detail">Detalhe numérico.</param>
        void Report(DiagnosticCode code, ActorId actor, int detail);
    }
}
