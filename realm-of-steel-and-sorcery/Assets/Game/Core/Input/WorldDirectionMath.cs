using System;
using Realm.Shared;

namespace Realm.Core.Input
{
    /// <summary>
    /// F2 do GDD 1, direção no mundo relativa à câmera:
    /// <c>(d.x·cos ψ + d.y·sin ψ, 0, −d.x·sin ψ + d.y·cos ψ)</c>, com ψ em graus e 0 = +Z. Devolve o plano XZ
    /// (<see cref="Float2"/> X = mundo X, Y = mundo Z), unitário; direção nula continua nula. Pura.
    /// </summary>
    public static class WorldDirectionMath
    {
        /// <summary>Converte a direção de tela pelo giro da câmera.</summary>
        public static Float2 ToWorld(in Float2 screen, float yawDegrees)
        {
            if (screen.X == 0f && screen.Y == 0f) return default;
            double radians = yawDegrees * (Math.PI / 180.0);
            float cos = (float)Math.Cos(radians), sin = (float)Math.Sin(radians);
            float x = screen.X * cos + screen.Y * sin;
            float z = -screen.X * sin + screen.Y * cos;
            float length = (float)Math.Sqrt(x * x + z * z);
            return length > 0f ? new Float2(x / length, z / length) : default;
        }
    }
}
