namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Esquema de entrada ativo (ADR-013).
    /// </summary>
    /// <remarks>Uso: <c>if (ui.ActiveScheme == InputSchemeKind.Gamepad) { }</c></remarks>
    public enum InputSchemeKind : byte
    {
        /// <summary>Teclado e mouse.</summary>
        KeyboardMouse,

        /// <summary>Controle.</summary>
        Gamepad,
    }
}
