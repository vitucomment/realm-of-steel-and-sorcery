using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Instantâneo de entrada do passo, montado pelo Input na etapa 1 (lote do TD, decisão 29).
    /// </summary>
    /// <example>
    /// <code>ref readonly InputStepSnapshot s = ref reader.Current; float yaw = s.CameraYawDeg;</code>
    /// </example>
    public struct InputStepSnapshot
    {
        /// <summary>Índice do passo do instantâneo.</summary>
        public long StepIndex;

        /// <summary>Yaw da câmera, em graus de mundo.</summary>
        public float CameraYawDeg;

        /// <summary>Alvo travado (<c>ActorId.None</c> sem trava).</summary>
        public ActorId LockTarget;

        /// <summary>Intenção de movimento do jogador neste passo.</summary>
        public MoveIntent PlayerIntent;
    }
}
