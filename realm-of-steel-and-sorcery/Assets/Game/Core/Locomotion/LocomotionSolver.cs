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
