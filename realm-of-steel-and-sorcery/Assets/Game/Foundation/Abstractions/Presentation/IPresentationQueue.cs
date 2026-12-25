using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Fila de pedidos de apresentação (VFX, sinais, som, vibração); despachada no LateUpdate (ADR-006, ADR-015).
    /// </summary>
    /// <example>
    /// <code>queue.RequestSound(som, in anchor); queue.RequestRumble(new RumbleRequest(0.5f, 0.2f, ActorId.None));</code>
    /// </example>
    public interface IPresentationQueue
    {
        /// <summary>Pede um VFX; com <paramref name="handle"/>, é contínuo até <see cref="StopVfx"/>.</summary>
        /// <param name="vfx">Definição do VFX.</param>
        /// <param name="anchor">Âncora.</param>
        /// <param name="handle">Handle do contínuo, ou <c>null</c>.</param>
        void RequestVfx(DefHandle vfx, in Anchor anchor, ContinuousId? handle = null);

        /// <summary>Para um VFX contínuo.</summary>
        /// <param name="handle">Handle do contínuo.</param>
        void StopVfx(ContinuousId handle);

        /// <summary>Pede um sinal visual até o quadro de referência final.</summary>
        /// <param name="type">Tipo do sinal.</param>
        /// <param name="source">Ator de origem.</param>
        /// <param name="endReferenceFrame">Quadro de referência final.</param>
        void RequestSignal(SignalType type, ActorId source, int endReferenceFrame);

        /// <summary>Pede um som.</summary>
        /// <param name="som">Definição do som.</param>
        /// <param name="anchor">Âncora.</param>
        void RequestSound(DefHandle som, in Anchor anchor);

        /// <summary>Pede vibração do controle (ADR-015).</summary>
        /// <param name="request">Pedido.</param>
        void RequestRumble(in RumbleRequest request);
    }
}
