namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Código de um diagnóstico relatado a <see cref="IDiagnosticSink"/> (ADR-008; ADR-001 cita <c>HitBatchFull</c>).
    /// </summary>
    /// <remarks>Uso: <c>sink.Report(code, actor, detail)</c>.</remarks>
    public enum DiagnosticCode
    {
        // demais valores: story do épico bootstrap

        /// <summary>
        /// Canal fundido (<c>MergingStepEventChannel</c>, estrutura-004): a chave do evento tem slot negativo ou
        /// ≥ atores do canal; o evento foi descartado. <c>detail</c> = slot recebido.
        /// </summary>
        EventKeySlotOutOfRange = 1,

        /// <summary>
        /// Canal fundido (<c>MergingStepEventChannel</c>, estrutura-004): a chave do evento tem índice negativo ou
        /// ≥ chaves por ator do canal; o evento foi descartado. <c>detail</c> = índice recebido.
        /// </summary>
        EventKeyIndexOutOfRange = 2,
    }
}
