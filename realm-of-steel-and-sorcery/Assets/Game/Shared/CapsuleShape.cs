namespace Realm.Shared
{
    /// <summary>
    /// Cápsula matemática em espaço de mundo: dois centros e raio (ADR-010 §5). Hurtboxes e hitboxes usam
    /// este tipo; não é collider.
    /// </summary>
    /// <example>
    /// <code>
    /// var hitbox = new CapsuleShape(handPos, tipPos, 0.08f);
    /// </code>
    /// </example>
    public readonly struct CapsuleShape
    {
        /// <summary>Centro da primeira semiesfera.</summary>
        public readonly Float3 A;

        /// <summary>Centro da segunda semiesfera.</summary>
        public readonly Float3 B;

        /// <summary>Raio da cápsula.</summary>
        public readonly float Radius;

        /// <summary>Cria a cápsula.</summary>
        /// <param name="a">Centro da primeira semiesfera.</param>
        /// <param name="b">Centro da segunda semiesfera.</param>
        /// <param name="radius">Raio.</param>
        public CapsuleShape(Float3 a, Float3 b, float radius)
        {
            A = a;
            B = b;
            Radius = radius;
        }
    }
}
