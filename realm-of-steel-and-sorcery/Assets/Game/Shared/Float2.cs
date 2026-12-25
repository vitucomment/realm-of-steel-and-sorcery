namespace Realm.Shared
{
    /// <summary>
    /// Vetor de dois floats sem engine (ADR-007 emenda C2), usado onde módulos puros trocam direções ou
    /// deslocamentos no plano (ex.: <c>RootMotionDelta.PlanarXZ</c>, <c>SetLocomotionIntent</c>).
    /// </summary>
    /// <example>
    /// <code>
    /// var step = new Float2(0.1f, 0.2f) * 2f;
    /// float lenSq = Float2.Dot(step, step);
    /// </code>
    /// </example>
    public readonly struct Float2
    {
        /// <summary>Vetor (0, 0).</summary>
        public static readonly Float2 Zero = default;

        /// <summary>Componente X.</summary>
        public readonly float X;

        /// <summary>Componente Y.</summary>
        public readonly float Y;

        /// <summary>Cria o vetor (x, y).</summary>
        /// <param name="x">Componente X.</param>
        /// <param name="y">Componente Y.</param>
        public Float2(float x, float y)
        {
            X = x;
            Y = y;
        }

        /// <summary>Produto escalar.</summary>
        public static float Dot(Float2 a, Float2 b) => a.X * b.X + a.Y * b.Y;

        /// <summary>Soma componente a componente.</summary>
        public static Float2 operator +(Float2 a, Float2 b) => new Float2(a.X + b.X, a.Y + b.Y);

        /// <summary>Subtração componente a componente.</summary>
        public static Float2 operator -(Float2 a, Float2 b) => new Float2(a.X - b.X, a.Y - b.Y);

        /// <summary>Escala pelo fator.</summary>
        public static Float2 operator *(Float2 v, float s) => new Float2(v.X * s, v.Y * s);
    }
}
