namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Tipo de sinal visual pedido a <see cref="IPresentationQueue.RequestSignal"/> (ADR-006, emenda C11).
    /// </summary>
    /// <remarks>Uso: <c>queue.RequestSignal(type, actor, endFrame)</c>.</remarks>
    public enum SignalType
    {
        /// <summary>Sem sinal.</summary>
        None = 0,
        /// <summary>Golpe imbloqueável.</summary>
        Unblockable,
        /// <summary>Golpe aparável.</summary>
        Parry,
    }
}
