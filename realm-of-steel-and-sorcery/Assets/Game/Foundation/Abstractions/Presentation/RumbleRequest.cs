using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Pedido de vibração feito pela simulação; intensidade já normalizada por quem pede (ADR-015).
    /// </summary>
    /// <example>
    /// <code>queue.RequestRumble(new RumbleRequest(0.6f, 0.15f, ActorId.None));</code>
    /// </example>
    public readonly struct RumbleRequest
    {
        /// <summary>0–1, antes da escala do jogador.</summary>
        public readonly float Intensity;

        /// <summary>Segundos de tempo de jogo, contados no relógio do dono.</summary>
        public readonly float Duration;

        /// <summary>Dono do relógio; <c>ActorId.None</c> = só GameTime.</summary>
        public readonly ActorId ClockOwner;

        /// <summary>Cria um pedido de vibração.</summary>
        /// <param name="intensity">Intensidade 0–1.</param>
        /// <param name="duration">Duração em segundos de jogo.</param>
        /// <param name="clockOwner">Dono do relógio.</param>
        public RumbleRequest(float intensity, float duration, ActorId clockOwner)
        {
            Intensity = intensity;
            Duration = duration;
            ClockOwner = clockOwner;
        }
    }
}
