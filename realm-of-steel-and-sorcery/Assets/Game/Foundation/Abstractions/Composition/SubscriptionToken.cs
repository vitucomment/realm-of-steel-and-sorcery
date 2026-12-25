namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Token de uma inscrição num <see cref="IStepEventSource{T}"/>; descarte ao sair do contexto (ADR-008).
    /// </summary>
    /// <remarks>Uso: <c>SubscriptionToken token = source.Subscribe(sink);</c></remarks>
    public readonly struct SubscriptionToken
    {
        // assinatura: story do épico estrutura (story-003, Realm.Foundation.Events)
    }
}
