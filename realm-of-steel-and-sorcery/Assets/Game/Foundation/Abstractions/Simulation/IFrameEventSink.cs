using System;
using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Recebe os eventos de quadro do passo, em ordem (ADR-002; lote do TD, decisão 6).
    /// </summary>
    /// <example>
    /// <code>sealed class Presenter : IFrameEventSink { public void OnFrameEvents(ReadOnlySpan&lt;FrameEvent&gt; b) { } }</code>
    /// </example>
    public interface IFrameEventSink
    {
        /// <summary>Lote ordenado dos eventos de quadro do passo. Não guarde o span.</summary>
        /// <param name="orderedBatch">Eventos em ordem.</param>
        void OnFrameEvents(ReadOnlySpan<FrameEvent> orderedBatch);
    }
}
