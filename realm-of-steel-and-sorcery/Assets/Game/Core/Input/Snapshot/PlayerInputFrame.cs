namespace Realm.Core.Input
{
    /// <summary>
    /// Valores de entrada do jogador já lidos no passo (ADR-003 §5: <c>ReadValue</c> dentro do <c>Step</c>), entregues
    /// ao <see cref="InputSnapshotBuilder"/>. Só campos, para não haver cópia defensiva.
    /// </summary>
    /// <example>
    /// <code>var frame = new PlayerInputFrame { Keyboard = kb, Stick = stick, RunHeld = shift.IsPressed() };</code>
    /// </example>
    public struct PlayerInputFrame
    {
        /// <summary>Intenção de tela do teclado (stories 005–006).</summary>
        public ScreenMoveIntent Keyboard;

        /// <summary>Intenção de tela do analógico (story 007).</summary>
        public ScreenMoveIntent Stick;

        /// <summary>Shift esquerdo segurado neste passo.</summary>
        public bool RunHeld;

        /// <summary>Shift esquerdo apertado neste passo (borda), usado com <c>alternar_correr</c>.</summary>
        public bool RunKeyPressed;

        /// <summary>L3 apertado neste passo (borda): alterna <c>correndo</c>.</summary>
        public bool RunTogglePressed;
    }
}
