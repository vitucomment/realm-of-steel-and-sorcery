namespace Realm.Shared
{
    /// <summary>
    /// Posição mais rotação, sem engine (ADR-002 emenda C4). <c>ICombatSkeleton</c> devolve poses locais à
    /// raiz neste tipo; a conversão para <c>UnityEngine.Pose</c> fica do lado com engine.
    /// </summary>
    /// <example>
    /// <code>
    /// PoseF bone = skeleton.GetBone(CombatBoneId.RightHand);
    /// Float3 local = bone.Position;
    /// </code>
    /// </example>
    public readonly struct PoseF
    {
        /// <summary>Posição.</summary>
        public readonly Float3 Position;

        /// <summary>Rotação.</summary>
        public readonly QuatF Rotation;

        /// <summary>Cria a pose.</summary>
        /// <param name="position">Posição.</param>
        /// <param name="rotation">Rotação (quaternion unitário).</param>
        public PoseF(Float3 position, QuatF rotation)
        {
            Position = position;
            Rotation = rotation;
        }
    }
}
