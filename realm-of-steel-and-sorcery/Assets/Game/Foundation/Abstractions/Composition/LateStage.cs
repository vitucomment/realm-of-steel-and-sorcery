namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Etapa do LateUpdate de um <see cref="ILateFrameParticipant"/> (lote do TD, decisão 18).
    /// </summary>
    /// <remarks>Uso: <c>public LateStage Stage =&gt; LateStage.Ui;</c></remarks>
    public enum LateStage
    {
        /// <summary>Etapa 7: interface de runtime (ADR-003 §4, ADR-013). Demais etapas: story do épico bootstrap.</summary>
        Ui,
    }
}
