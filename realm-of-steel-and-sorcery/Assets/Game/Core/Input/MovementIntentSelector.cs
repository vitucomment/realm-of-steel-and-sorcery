namespace Realm.Core.Input
{
    /// <summary>
    /// Teclado e analógico no mesmo quadro (borda do GDD 1, critério 13): vence a maior intensidade final; empate fica
    /// com o teclado. Nunca soma os vetores (somar deixaria andar mais rápido).
    /// </summary>
    public static class MovementIntentSelector
    {
        /// <summary>Escolhe a intenção publicada entre as duas fontes, ainda na tela.</summary>
        public static ScreenMoveIntent Select(in ScreenMoveIntent keyboard, in ScreenMoveIntent stick) =>
            stick.Intensity > keyboard.Intensity ? stick : keyboard;
    }
}
