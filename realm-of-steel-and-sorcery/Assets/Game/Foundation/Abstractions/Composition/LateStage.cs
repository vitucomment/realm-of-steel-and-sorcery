namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Etapa do LateUpdate de um <see cref="ILateFrameParticipant"/> (lote do TD, decisão 18).
    /// </summary>
    /// <remarks>Uso: <c>public LateStage Stage =&gt; LateStage.Ui;</c></remarks>
    public enum LateStage
    {
        /// <summary>Pose após interpolação do filho visual.</summary>
        Pose = 2,
        /// <summary>Peças e efeitos presos aos ossos.</summary>
        Attachments = 3,
        /// <summary>Câmera antes da atualização sem passo.</summary>
        Camera = 4,
        /// <summary>Despachante de apresentação.</summary>
        Presentation = 6,
        /// <summary>Interface de runtime (ADR-003 §4, ADR-013).</summary>
        Ui = 7
    }
}
