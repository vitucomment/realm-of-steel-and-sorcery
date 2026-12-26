using Realm.Foundation.Abstractions;
using UnityEngine;

namespace Realm.Core.Input
{
    /// <summary>
    /// F1 do GDD 1, zona morta radial do analógico: <c>m = clamp((|v| − zm) / (1 − zm − ze), 0, 1)</c> e direção
    /// <c>v / |v|</c> só quando <c>m &gt; 0</c>. Radial: a mesma magnitude dá a mesma intensidade em qualquer ângulo.
    /// Pura e sem estado.
    /// </summary>
    public static class StickIntentMath
    {
        /// <summary>Intenção do analógico com os ajustes dados.</summary>
        public static ScreenMoveIntent Compute(Vector2 stick, float deadZone, float outerZone, IDiagnosticSink diagnostics = null)
        {
            float span = 1f - deadZone - outerZone;
            if (span <= 0f)
            {
                diagnostics?.Report(DiagnosticCode.InputTuningInvalid, default, 0);
                return ScreenMoveIntent.None;
            }

            float magnitude = stick.magnitude;
            float intensity = Mathf.Clamp01((magnitude - deadZone) / span);
            return intensity > 0f ? new ScreenMoveIntent(stick / magnitude, intensity) : ScreenMoveIntent.None;
        }

        /// <summary>Intenção do analógico com os ajustes da definição.</summary>
        public static ScreenMoveIntent Compute(Vector2 stick, InputTuning tuning, IDiagnosticSink diagnostics = null) =>
            Compute(stick, tuning.DeadZone, tuning.OuterZone, diagnostics);
    }
}
