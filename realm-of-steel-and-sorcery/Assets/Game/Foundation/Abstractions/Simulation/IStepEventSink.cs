using System;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Recebe o lote de eventos de passo do tipo <typeparamref name="T"/> (ADR-008, Key Interfaces).
    /// </summary>
    /// <typeparam name="T">Evento não gerenciado.</typeparam>
    /// <example>
    /// <code>
    /// sealed class Hud : IStepEventSink&lt;ResourceChanged&gt; { public void OnEvents(ReadOnlySpan&lt;ResourceChanged&gt; e) { } }
    /// </code>
    /// </example>
    public interface IStepEventSink<T> where T : unmanaged
    {
        /// <summary>Chamado na subetapa 6b, ou no LateUpdate se nenhum passo rodou. Não guarde o span.</summary>
        /// <param name="events">Eventos do passo, em ordem.</param>
        void OnEvents(ReadOnlySpan<T> events);
    }
}
