namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Participante genérico do LateUpdate, chamado pelo orquestrador do Bootstrap na etapa
    /// <see cref="Stage"/> (lote do TD 2026-12-25, decisão 18). <c>IUiFrameDriver</c> o estende.
    /// </summary>
    /// <example>
    /// <code>
    /// sealed class FakeUi : ILateFrameParticipant { public LateStage Stage =&gt; LateStage.Ui; public void LateTick() { } }
    /// </code>
    /// </example>
    public interface ILateFrameParticipant
    {
        /// <summary>Etapa do LateUpdate em que o participante roda.</summary>
        LateStage Stage { get; }

        /// <summary>Executa o trabalho de fim de quadro.</summary>
        void LateTick();
    }
}
