using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Entrada de órbita de um quadro (lote do TD, decisão 27).
    /// </summary>
    /// <example>
    /// <code>float yaw = orbit.PointerDelta.X + orbit.StickValue.X * speed * uiDelta;</code>
    /// </example>
    public struct CameraOrbitInput
    {
        /// <summary>Delta de ponteiro acumulado no quadro.</summary>
        public Float2 PointerDelta;

        /// <summary>Valor atual do stick, integrado pelo rig com <c>uiDelta</c>.</summary>
        public Float2 StickValue;
    }
}
