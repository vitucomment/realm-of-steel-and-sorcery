namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Entrada de quadro da câmera; implementada pelo Input, consumida pelo CameraRig no LateUpdate
    /// (ADR-005 emenda C3; lote do TD, decisão 27).
    /// </summary>
    /// <example>
    /// <code>CameraOrbitInput orbit = input.ConsumeOrbit(); if (input.ConsumeLockPressed()) { /* trava */ }</code>
    /// </example>
    public interface ICameraInputSource
    {
        /// <summary>Delta de ponteiro acumulado no quadro e valor atual do stick; zera o delta ao ler.</summary>
        /// <returns>A entrada de órbita.</returns>
        CameraOrbitInput ConsumeOrbit();

        /// <summary>Borda de pressão da tecla de trava, consumida uma vez.</summary>
        /// <returns><c>true</c> se houve borda.</returns>
        bool ConsumeLockPressed();

        /// <summary>Borda de soltura da tecla de trava, consumida uma vez.</summary>
        /// <returns><c>true</c> se houve borda.</returns>
        bool ConsumeLockReleased();

        /// <summary>Tecla de trava segurada agora.</summary>
        bool IsLockHeld { get; }
    }
}
