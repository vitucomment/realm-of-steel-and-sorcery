using UnityEngine;

namespace Realm.Core.Input
{
    /// <summary>
    /// F4 do GDD 1, movimento pelo teclado: <c>d = normalizar((D − A), (W − S))</c> e
    /// <c>m = d ≠ 0 ? (andar ? intensidade_andar : 1) : 0</c>. Diagonal não é mais rápida. Pura e sem estado.
    /// </summary>
    public static class KeyboardIntentMath
    {
        /// <summary>Intenção a partir das quatro teclas.</summary>
        public static ScreenMoveIntent Compute(bool up, bool left, bool down, bool right, bool walking, float walkIntensity)
        {
            var raw = new Vector2((right ? 1f : 0f) - (left ? 1f : 0f), (up ? 1f : 0f) - (down ? 1f : 0f));
            if (raw == Vector2.zero) return ScreenMoveIntent.None;
            return new ScreenMoveIntent(raw.normalized, walking ? walkIntensity : 1f);
        }
    }

    /// <summary>
    /// Leitor do teclado com o estado da alternância "andar" (Ctrl esquerdo, toque alterna). O estado vive na instância
    /// e nasce desligado (regra 15).
    /// </summary>
    public sealed class KeyboardIntentReader
    {
        private readonly float _walkIntensity;

        /// <summary>Cria o leitor com a intensidade de andar da definição.</summary>
        public KeyboardIntentReader(InputTuning tuning)
        {
            _walkIntensity = tuning != null ? tuning.WalkIntensity : throw new System.ArgumentNullException(nameof(tuning));
        }

        /// <summary>"Andar" alternado.</summary>
        public bool Walking { get; private set; }

        /// <summary>Um toque no Ctrl esquerdo alterna "andar".</summary>
        public void ToggleWalk() => Walking = !Walking;

        /// <summary>Intenção a partir das teclas apertadas neste passo.</summary>
        public ScreenMoveIntent Read(bool up, bool left, bool down, bool right) =>
            KeyboardIntentMath.Compute(up, left, down, right, Walking, _walkIntensity);
    }
}
