using System;
using NUnit.Framework;
using Realm.Core.Locomotion;
using Realm.Shared;

namespace Realm.Tests.EditMode.Core.Locomotion
{
    /// <summary>
    /// Story locomocao-006: F2, parado chega ao trote em 0,24 s, para em 0,16 s e inverte em 0,40 s (GDD 3,
    /// critério 3; ADR-003).
    /// </summary>
    public class AccelerationTests
    {
        // Definição padrão do GDD 3 (Tuning Knobs): aceleracao 16, desaceleracao 24, vel_trote 3,8, vel_andar 1,6.
        private static readonly AccelerationRates Rates = new AccelerationRates(16f, 24f);
        private const float Trot = 3.8f;
        private const float Walk = 1.6f;
        private const float Dt60 = 1f / 60f;
        private const float Dt30 = 1f / 30f;
        private const float Tol = 1e-4f;
        private const int MaxSteps = 200;

        private static readonly Float2 PlusX = new Float2(1f, 0f);
        private static readonly Float2 MinusX = new Float2(-1f, 0f);
        private static readonly Float2 PlusZ = new Float2(0f, 1f);

        /// <summary>Um passo, conferindo a garantia de F2 |v_nova| ≤ max(|v|, |v_alvo|).</summary>
        private static Float2 Step(Float2 v, Float2 target, float dt)
        {
            Float2 next = LocomotionSolver.Accelerate(v, target, Rates, dt);
            float bound = Math.Max(LocomotionSolver.Length(v), LocomotionSolver.Length(target));
            Assert.That(LocomotionSolver.Length(next), Is.LessThanOrEqualTo(bound + Tol), "garantia de F2");
            return next;
        }

        private static int StepsUntil(ref Float2 v, Float2 target, float dt, Func<Float2, bool> done)
        {
            for (int i = 1; i <= MaxSteps; i++)
            {
                v = Step(v, target, dt);
                if (done(v)) return i;
            }

            Assert.Fail("Condição não alcançada em " + MaxSteps + " passos.");
            return -1;
        }

        private static int Steps(double seconds, float dt) => (int)Math.Round(seconds / dt);

        [Test]
        public void FromRest_TrotIntent_Reaches38In024sWithinOneStepAndNeverExceeds()
        {
            Float2 v = Float2.Zero;
            Float2 target = PlusX * Trot;

            int steps = StepsUntil(ref v, target, Dt60, x => Math.Abs(LocomotionSolver.Length(x) - Trot) <= Tol);

            Assert.That(steps, Is.InRange(Steps(0.24, Dt60) - 1, Steps(0.24, Dt60) + 1));
            for (int i = 0; i < 30; i++) v = Step(v, target, Dt60);
            Assert.That(LocomotionSolver.Length(v), Is.EqualTo(Trot).Within(Tol));
        }

        [Test]
        public void AtTrot_IntentZero_StopsIn016sWithinOneStep()
        {
            Float2 v = PlusX * Trot;

            int steps = StepsUntil(ref v, Float2.Zero, Dt60, x => LocomotionSolver.Length(x) == 0f);

            Assert.That(steps, Is.InRange(Steps(0.16, Dt60) - 1, Steps(0.16, Dt60) + 1));
        }

        [Test]
        public void AtTrot_IntentReverses_CrossesZeroAt016sAndReachesOppositeTrotAt040s()
        {
            Float2 v = PlusX * Trot;
            Float2 target = MinusX * Trot;
            int crossStep = -1;
            int arriveStep = -1;

            for (int i = 1; i <= MaxSteps && arriveStep < 0; i++)
            {
                v = Step(v, target, Dt60);
                Assert.That(v.Y, Is.EqualTo(0f), "a inversão fica no eixo X");
                if (crossStep < 0 && v.X <= 0f) crossStep = i;
                if (v.X <= -Trot + Tol) arriveStep = i;
            }

            Assert.That(crossStep, Is.InRange(Steps(0.16, Dt60) - 1, Steps(0.16, Dt60) + 1));
            Assert.That(arriveStep, Is.InRange(Steps(0.40, Dt60) - 1, Steps(0.40, Dt60) + 1));
        }

        [Test]
        public void Reversal_BrakingNeverPointsVectorBackwardsBeforeZero()
        {
            Float2 v = PlusX * Trot;
            Float2 target = MinusX * Trot;

            for (int i = 0; i < 9; i++)
            {
                v = Step(v, target, Dt60);
                Assert.That(v.X, Is.GreaterThan(0f), "passo " + (i + 1) + " ainda freando");
            }
        }

        [Test]
        public void TurnOf90Degrees_NeverExceedsTrot()
        {
            Float2 v = PlusX * Trot;
            Float2 target = PlusZ * Trot;

            for (int i = 0; i < 60; i++)
            {
                v = Step(v, target, Dt60);
                Assert.That(LocomotionSolver.Length(v), Is.LessThanOrEqualTo(Trot + Tol));
            }

            Assert.That(v.Y, Is.EqualTo(Trot).Within(Tol));
        }

        [Test]
        public void AtTrot_WalkIntent_DeceleratesAt24()
        {
            Float2 v = PlusX * Trot;

            v = Step(v, PlusX * Walk, Dt60);

            Assert.That(v.X, Is.EqualTo(Trot - 24f * Dt60).Within(Tol));
        }

        [Test]
        public void StepOf30th_SameTimesWithinOneCoarseStep()
        {
            Float2 v = Float2.Zero;
            int accel = StepsUntil(ref v, PlusX * Trot, Dt30, x => Math.Abs(LocomotionSolver.Length(x) - Trot) <= Tol);
            Assert.That(accel, Is.InRange(Steps(0.24, Dt30) - 1, Steps(0.24, Dt30) + 1));

            int stop = StepsUntil(ref v, Float2.Zero, Dt30, x => LocomotionSolver.Length(x) == 0f);
            Assert.That(stop, Is.InRange(Steps(0.16, Dt30) - 1, Steps(0.16, Dt30) + 1));

            v = PlusX * Trot;
            int reverse = StepsUntil(ref v, MinusX * Trot, Dt30, x => x.X <= -Trot + Tol);
            Assert.That(reverse, Is.InRange(Steps(0.40, Dt30) - 1, Steps(0.40, Dt30) + 1));
        }

        [Test]
        public void TargetFollowsIntentImmediately_OnlyCurrentVelocityHasInertia()
        {
            Float2 v = Float2.Zero;

            v = Step(v, PlusX * Trot, Dt60);

            Assert.That(v.X, Is.EqualTo(16f * Dt60).Within(Tol));
        }
    }
}
