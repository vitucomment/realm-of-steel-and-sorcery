using System;
using NUnit.Framework;
using Realm.Core.Locomotion;
using Realm.Shared;

namespace Realm.Tests.EditMode.Core.Locomotion
{
    /// <summary>
    /// Story locomocao-007: F3, o corpo completa 180° em 0,25 s e o movimento já aponta para a direção nova
    /// (GDD 3, critério 4; ADR-010 §2).
    /// </summary>
    public class FreeTurnTests
    {
        // Definição padrão do GDD 3 (Tuning Knobs): vel_giro_livre 720 °/s, aceleracao 16, desaceleracao 24, trote 3,8.
        private const float TurnSpeed = 720f;
        private static readonly AccelerationRates Rates = new AccelerationRates(16f, 24f);
        private const float Trot = 3.8f;
        private const float Dt = 1f / 60f;
        private const float MaxPerStep = TurnSpeed * Dt;
        private const float AngleTol = 0.01f;

        private static readonly Float2 North = new Float2(0f, 1f);
        private static readonly Float2 South = new Float2(0f, -1f);

        private static float AbsDelta(float a, float b) => (float)Math.Abs(LocomotionSolver.DeltaDegrees(a, b));

        private static int TurnNorthToSouth(out float[] yaws)
        {
            float yaw = 0f;
            yaws = new float[30];
            int reached = -1;
            for (int i = 0; i < yaws.Length; i++)
            {
                float next = LocomotionSolver.Turn(yaw, South, TurnSpeed, Dt);
                Assert.That(AbsDelta(yaw, next), Is.LessThanOrEqualTo(MaxPerStep + AngleTol));
                yaw = next;
                yaws[i] = yaw;
                if (reached < 0 && AbsDelta(yaw, 180f) <= AngleTol) reached = i + 1;
            }

            return reached;
        }

        [Test]
        public void FacingNorth_IntentSouth_Completes180In025sWithinOneStepAtMost12PerStep()
        {
            int reached = TurnNorthToSouth(out float[] yaws);

            Assert.That(reached, Is.InRange(14, 16));
            Assert.That(AbsDelta(yaws[yaws.Length - 1], 180f), Is.LessThanOrEqualTo(AngleTol));
        }

        [Test]
        public void Exact180_AlwaysTurnsSameWay()
        {
            TurnNorthToSouth(out float[] first);
            TurnNorthToSouth(out float[] second);

            Assert.That(second, Is.EqualTo(first));
            Assert.That(first[0], Is.EqualTo(MaxPerStep).Within(AngleTol), "sentido horário: yaw crescente");
        }

        [Test]
        public void TurnAndVelocity_Independent_VelocityPointsSouthWhenSpeedRisesAgain()
        {
            float yaw = 0f;
            Float2 v = North * Trot;
            Float2 target = South * Trot;
            bool crossedZero = false;
            bool checkedRise = false;

            for (int i = 0; i < 40 && !checkedRise; i++)
            {
                float prevSpeed = LocomotionSolver.Length(v);
                yaw = LocomotionSolver.Turn(yaw, South, TurnSpeed, Dt);
                v = LocomotionSolver.Accelerate(v, target, Rates, Dt);
                float speed = LocomotionSolver.Length(v);
                if (v.Y <= 0f) crossedZero = true;
                if (crossedZero && speed > prevSpeed)
                {
                    double angleToSouth = Math.Acos(Math.Max(-1.0, Math.Min(1.0, -v.Y / speed))) * 180.0 / Math.PI;
                    Assert.That(angleToSouth, Is.LessThanOrEqualTo(0.5));
                    checkedRise = true;
                }
            }

            Assert.That(checkedRise, Is.True, "a velocidade voltou a subir");
        }

        [Test]
        public void NullIntent_KeepsYaw()
        {
            Assert.That(LocomotionSolver.Turn(37f, Float2.Zero, TurnSpeed, Dt), Is.EqualTo(37f));
        }

        [Test]
        public void IntentAt10Degrees_Turns10InOneStepWithoutOvershoot()
        {
            double radians = 10.0 * Math.PI / 180.0;
            var intent = new Float2((float)Math.Sin(radians), (float)Math.Cos(radians));

            float yaw = LocomotionSolver.Turn(0f, intent, TurnSpeed, Dt);
            float again = LocomotionSolver.Turn(yaw, intent, TurnSpeed, Dt);

            Assert.That(yaw, Is.EqualTo(10f).Within(AngleTol));
            Assert.That(again, Is.EqualTo(10f).Within(AngleTol));
        }

        [Test]
        public void YawCrossingPlusMinus180_TakesShortWay()
        {
            double radians = -170.0 * Math.PI / 180.0;
            var intent = new Float2((float)Math.Sin(radians), (float)Math.Cos(radians));

            float yaw = LocomotionSolver.Turn(170f, intent, TurnSpeed, Dt);

            Assert.That(yaw, Is.EqualTo(-178f).Within(AngleTol));
            Assert.That(LocomotionSolver.Turn(yaw, intent, TurnSpeed, Dt), Is.EqualTo(-170f).Within(AngleTol));
        }
    }
}
