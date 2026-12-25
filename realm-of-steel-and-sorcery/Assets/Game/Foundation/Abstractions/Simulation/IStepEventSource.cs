namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Canal de eventos de passo do tipo <typeparamref name="T"/> (ADR-008, Key Interfaces).
    /// </summary>
    /// <typeparam name="T">Evento não gerenciado.</typeparam>
    /// <example>
    /// <code>SubscriptionToken token = resolver.Resolve&lt;IStepEventSource&lt;ResourceChanged&gt;&gt;().Subscribe(hud);</code>
    /// </example>
    public interface IStepEventSource<T> where T : unmanaged
    {
        /// <summary>Só na composição. Descarte o token ao sair do contexto.</summary>
        /// <param name="sink">Assinante.</param>
        /// <returns>Token da inscrição.</returns>
        SubscriptionToken Subscribe(IStepEventSink<T> sink);
    }
}
