using System;
using Realm.Shared;

namespace Realm.Core.Locomotion
{
    /// <summary>
    /// Contas puras da velocidade livre da Locomoção (GDD 3). Sem estado, sem engine e sem alocação: o passo de
    /// locomoção chama uma vez por ator e por passo fixo de simulação (ADR-003).
    /// </summary>
    /// <example>
    /// <code>velocity = LocomotionSolver.Accelerate(velocity, targetVelocity, rates, 1f / 60f);</code>
    /// </example>
    public static class LocomotionSolver
    {
        /// <summary>
        /// F2: <c>v_nova = v + limitar(v_alvo − v, taxa × dt)</c>, com <c>taxa = aceleracao</c> se |v_alvo| ≥ |v|,
        /// senão <c>desaceleracao</c>. Se v e v_alvo apontam para lados opostos (produto escalar negativo), freia
        /// até zero por <c>min(dt, |v| / desaceleracao)</c> sem inverter o vetor e usa o resto do passo para
        /// acelerar do repouso na direção nova. Garante <c>|v_nova| ≤ max(|v|, |v_alvo|)</c>.
        /// </summary>
        /// <param name="velocity">v, velocidade atual no plano XZ, m/s.</param>
        /// <param name="target">v_alvo_vetor, velocidade alvo no plano XZ, m/s (segue a intenção sem inércia).</param>
        /// <param name="rates">aceleracao e desaceleracao da definição.</param>
        /// <param name="dt">Passo fixo de simulação, s.</param>
        /// <returns>v_nova.</returns>
        public static Float2 Accelerate(Float2 velocity, Float2 target, AccelerationRates rates, float dt)
        {
            if (dt <= 0f) return velocity;

            if (Float2.Dot(velocity, target) < 0f)
            {
                float speed = Length(velocity);
                float stopTime = Math.Min(dt, speed / rates.Deceleration);
                if (stopTime < dt)
                    return MoveTowards(Float2.Zero, target, rates.Acceleration * (dt - stopTime));
                float braked = speed - rates.Deceleration * dt;
                return braked > 0f ? velocity * (braked / speed) : Float2.Zero;
            }

            float rate = Length(target) >= Length(velocity) ? rates.Acceleration : rates.Deceleration;
            return MoveTowards(velocity, target, rate * dt);
        }

        /// <summary>
        /// F3: <c>Δψ = clamp(ângulo(frente, direção_intenção), ±vel_giro × dt)</c>. Yaw em graus de mundo, 0 = +Z e
        /// 90 = +X (mesma convenção do Input, <c>WorldDirectionMath</c>), devolvido em (−180, 180]. Intenção nula
        /// mantém o yaw. Em 180° exatos gira sempre no sentido horário visto de cima (yaw crescente), para
        /// trajetórias idênticas. Não passa do alvo e não dá volta inteira ao cruzar ±180°.
        /// </summary>
        /// <param name="yawDegrees">Yaw atual do corpo.</param>
        /// <param name="intentDirection">Direção da intenção no plano XZ (X = mundo X, Y = mundo Z); módulo qualquer.</param>
        /// <param name="turnSpeedDegrees">vel_giro, °/s (vel_giro_livre no regime Livre).</param>
        /// <param name="dt">Passo fixo de simulação, s.</param>
        /// <returns>Yaw novo, em (−180, 180].</returns>
        public static float Turn(float yawDegrees, Float2 intentDirection, float turnSpeedDegrees, float dt)
        {
            if (intentDirection.X == 0f && intentDirection.Y == 0f) return NormalizeDegrees(yawDegrees);

            double target = Math.Atan2(intentDirection.X, intentDirection.Y) * (180.0 / Math.PI);
            double delta = DeltaDegrees(yawDegrees, target);
            double max = (double)turnSpeedDegrees * dt;
            if (delta > max) delta = max;
            else if (delta < -max) delta = -max;
            return NormalizeDegrees((float)(yawDegrees + delta));
        }

        /// <summary>Menor diferença de <paramref name="from"/> até <paramref name="to"/>, em (−180, 180].</summary>
        /// <param name="from">Ângulo de partida, graus.</param>
        /// <param name="to">Ângulo de chegada, graus.</param>
        /// <returns>Diferença em graus; 180° exatos dão +180 (sentido horário).</returns>
        public static double DeltaDegrees(double from, double to)
        {
            double d = (to - from) % 360.0;
            if (d <= -180.0) d += 360.0;
            else if (d > 180.0) d -= 360.0;
            return d;
        }

        /// <summary>Leva o ângulo para (−180, 180].</summary>
        /// <param name="degrees">Ângulo em graus.</param>
        /// <returns>Ângulo equivalente.</returns>
        public static float NormalizeDegrees(float degrees)
        {
            double d = degrees % 360.0;
            if (d <= -180.0) d += 360.0;
            else if (d > 180.0) d -= 360.0;
            return (float)d;
        }

        /// <summary>Módulo do vetor.</summary>
        /// <param name="v">Vetor.</param>
        /// <returns>|v|.</returns>
        public static float Length(Float2 v) => (float)Math.Sqrt(Float2.Dot(v, v));

        private static Float2 MoveTowards(Float2 from, Float2 to, float maxDelta)
        {
            Float2 diff = to - from;
            float distance = Length(diff);
            if (distance <= maxDelta || distance == 0f) return to;
            return from + diff * (maxDelta / distance);
        }
    }
}
