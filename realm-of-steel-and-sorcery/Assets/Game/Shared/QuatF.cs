namespace Realm.Shared
{
    /// <summary>
    /// Quaternion unitário como 4 floats, sem engine (ADR-002 emenda C4). As operações de rotação entram
    /// com o módulo que as usar primeiro.
    /// </summary>
    /// <example>
    /// <code>
    /// var pose = new PoseF(Float3.Zero, QuatF.Identity);
    /// </code>
    /// </example>
    public readonly struct QuatF
    {
        /// <summary>Rotação nula (0, 0, 0, 1).</summary>
        public static readonly QuatF Identity = new QuatF(0f, 0f, 0f, 1f);

        /// <summary>Componente X.</summary>
        public readonly float X;

        /// <summary>Componente Y.</summary>
        public readonly float Y;

        /// <summary>Componente Z.</summary>
        public readonly float Z;

        /// <summary>Componente W (escalar).</summary>
        public readonly float W;

        /// <summary>Cria o quaternion (x, y, z, w); quem chama garante que é unitário.</summary>
        /// <param name="x">Componente X.</param>
        /// <param name="y">Componente Y.</param>
        /// <param name="z">Componente Z.</param>
        /// <param name="w">Componente W.</param>
        public QuatF(float x, float y, float z, float w)
        {
            X = x;
            Y = y;
            Z = z;
            W = w;
        }
    }
}
