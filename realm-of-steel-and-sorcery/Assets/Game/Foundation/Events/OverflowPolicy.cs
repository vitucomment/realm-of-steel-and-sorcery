namespace Realm.Foundation.Events
{
    /// <summary>
    /// O que um canal de eventos de passo faz quando o lote está cheio e chega mais um evento (ADR-008 §5).
    /// </summary>
    /// <remarks>
    /// A escolha por tipo de build (<see cref="Throw"/> em Editor e desenvolvimento, <see cref="DropNewest"/> no
    /// build final) é do instalador (épico <c>bootstrap</c>). Nos dois casos o evento recusado não entra no lote
    /// e não consome <c>Sequence</c>. Transbordo é defeito de capacidade a corrigir nos dados.
    /// </remarks>
    /// <example>
    /// <code>
    /// var policy = isDevelopmentBuild ? OverflowPolicy.Throw : OverflowPolicy.DropNewest;
    /// var channel = new StepEventChannel&lt;ItemChanged&gt;(capacity: 32, policy, diagnosticSink);
    /// </code>
    /// </example>
    public enum OverflowPolicy
    {
        /// <summary>
        /// O "assert" de desenvolvimento: <c>Publish</c> lança <see cref="System.InvalidOperationException"/>.
        /// O lote já gravado fica intacto e sai no próximo flush. Só o caminho de erro aloca (a exceção).
        /// </summary>
        Throw = 0,

        /// <summary>
        /// Build final: descarta o evento novo, relata
        /// <see cref="Realm.Foundation.Abstractions.DiagnosticCode.EventChannelOverflow"/> ao
        /// <see cref="Realm.Foundation.Abstractions.IDiagnosticSink"/> e <c>Publish</c> devolve <c>false</c>. Não aloca.
        /// </summary>
        DropNewest = 1,
    }
}
