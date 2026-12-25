using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Intenção de movimento de um passo; vale só no passo em que foi dada (lote do TD, decisão 19).
    /// </summary>
    /// <example>
    /// <code>sink.SetIntent(actor, new MoveIntent { DirectionWorldXZ = dir, Intensity = 1f, FacingTarget = ActorId.None });</code>
    /// </example>
    public struct MoveIntent
    {
        /// <summary>Direção no plano XZ do mundo, unitária ou zero.</summary>
        public Float2 DirectionWorldXZ;

        /// <summary>Intensidade de 0 a 1.</summary>
        public float Intensity;

        /// <summary>Correndo.</summary>
        public bool Running;

        /// <summary>Alvo a encarar (<c>ActorId.None</c> = sem alvo).</summary>
        public ActorId FacingTarget;
    }
}
