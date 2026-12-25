using System;
using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Recebe o lote de fins naturais de ação, no fim da etapa 3, ordenado por <c>ActorId</c> (lote do TD, decisão 7).
    /// </summary>
    /// <example>
    /// <code>sealed class FrameData : IActionFinishedSink { public void OnActionsFinished(ReadOnlySpan&lt;ActionFinished&gt; b) { } }</code>
    /// </example>
    public interface IActionFinishedSink
    {
        /// <summary>Lote ordenado de ações terminadas. Não guarde o span.</summary>
        /// <param name="orderedBatch">Fins de ação, ordenados por ator.</param>
        void OnActionsFinished(ReadOnlySpan<ActionFinished> orderedBatch);
    }
}
