using System;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>F1 do GDD Bootstrap. O piso vale para a lentidão, antes do fator de debug.</summary>
    internal static class GameScaleFormula
    {
        internal const float Maximum = 4f;
        internal const float MinimumDebug = 0.1f;

        internal static float Evaluate(bool stopped, float slowest, float floor, float debug) =>
            stopped ? 0f : Math.Clamp(Math.Clamp(slowest, floor, 1f) * debug, 0f, Maximum);
    }
}
