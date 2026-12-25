using System;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Estado público da câmera; implementado pelo CameraRig (ADR-005, emenda C3).
    /// </summary>
    /// <example>
    /// <code>camera.LockChanged += target =&gt; { /* null = destravou */ };</code>
    /// </example>
    public interface ICameraState
    {
        /// <summary>Yaw em graus de mundo.</summary>
        float Yaw { get; }

        /// <summary>Alvo travado, ou <c>null</c>.</summary>
        LockTarget? LockedTarget { get; }

        /// <summary>Distância jogador–alvo, em metros.</summary>
        float LockedDistance { get; }

        /// <summary>Disparado quando a trava muda.</summary>
        event Action<LockTarget?> LockChanged;
    }
}
