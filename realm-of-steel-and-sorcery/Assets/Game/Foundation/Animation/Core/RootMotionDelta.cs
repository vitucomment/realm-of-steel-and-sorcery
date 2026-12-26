using Realm.Shared;

namespace Realm.Foundation.Animation
{
    /// <summary>
    /// Deslocamento de raiz do passo, local à raiz (ADR-002, emenda C4; decisão 11). Sem tipos da engine. O
    /// conteúdo vem nas stories de root motion (animacao-010); até lá é sempre zero.
    /// </summary>
    /// <example>
    /// <code>core.Tick(dt, out RootMotionDelta delta); locomotion.Apply(delta.PlanarXZ, delta.YawDegrees);</code>
    /// </example>
    public readonly struct RootMotionDelta
    {
        /// <summary>Deslocamento nulo.</summary>
        public static readonly RootMotionDelta Zero = default;

        /// <summary>Deslocamento no plano XZ, local à raiz, em metros.</summary>
        public readonly Float2 PlanarXZ;

        /// <summary>Giro em graus em torno do eixo vertical.</summary>
        public readonly float YawDegrees;

        /// <summary>Cria o deslocamento.</summary>
        /// <param name="planarXZ">Deslocamento no plano.</param>
        /// <param name="yawDegrees">Giro em graus.</param>
        public RootMotionDelta(Float2 planarXZ, float yawDegrees)
        {
            PlanarXZ = planarXZ;
            YawDegrees = yawDegrees;
        }
    }
}
