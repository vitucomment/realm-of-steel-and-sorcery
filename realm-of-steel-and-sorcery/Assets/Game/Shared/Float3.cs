namespace Realm.Shared
{
    /// <summary>
    /// Vetor de três floats com operações próprias, sem engine (ADR-010, emenda ao ADR-007). Substitui
    /// <c>Vector3</c> nos módulos puros; a conversão para tipos da engine fica do lado com engine.
    /// </summary>
    /// <example>
    /// <code>
    /// Float3 d = b - a;
    /// bool inside = d.SqrMagnitude &lt;= radius * radius;
    /// </code>
    /// </example>
    public readonly struct Float3
    {
        /// <summary>Vetor (0, 0, 0).</summary>
        public static readonly Float3 Zero = default;

        /// <summary>Componente X.</summary>
        public readonly float X;

        /// <summary>Componente Y.</summary>
        public readonly float Y;

        /// <summary>Componente Z.</summary>
        public readonly float Z;

        /// <summary>Cria o vetor (x, y, z).</summary>
        /// <param name="x">Componente X.</param>
        /// <param name="y">Componente Y.</param>
        /// <param name="z">Componente Z.</param>
        public Float3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>Quadrado do comprimento (evita a raiz).</summary>
        public float SqrMagnitude => X * X + Y * Y + Z * Z;

        /// <summary>Produto escalar.</summary>
        public static float Dot(Float3 a, Float3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

        /// <summary>Produto vetorial.</summary>
        public static Float3 Cross(Float3 a, Float3 b) =>
            new Float3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);

        /// <summary>Soma componente a componente.</summary>
        public static Float3 operator +(Float3 a, Float3 b) => new Float3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        /// <summary>Subtração componente a componente.</summary>
        public static Float3 operator -(Float3 a, Float3 b) => new Float3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

        /// <summary>Escala pelo fator.</summary>
        public static Float3 operator *(Float3 v, float s) => new Float3(v.X * s, v.Y * s, v.Z * s);
    }
}
