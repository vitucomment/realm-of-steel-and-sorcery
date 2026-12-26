using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>Tempo real da interface e duração em segundos simulados são independentes.</summary>
    public sealed class SlowdownDurationTests
    {
        private const double Frame = 1d / 60d;

        private sealed class Diagnostics : IDiagnosticSink
        {
            public void Report(DiagnosticCode code, ActorId actor, int detail) => Assert.Fail(code.ToString());
        }

        // Relógio de teste a 60 Hz. Com escala 0,5, dois quadros reais produzem um passo.
        private static void RunHalfSpeed(GameClock clock, int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                clock.BeginFrame(Frame);
                Assert.AreEqual(0.5f, clock.GameScale);
                clock.BeginFrame(Frame);
                Assert.AreEqual(0.5f, clock.GameScale);
                clock.AdvanceGameTime(Frame);
            }
        }

        [Test]
        public void FiveRealSecondsPaused_LeaveSixMoreSlowStepsBeforeExpiration()
        {
            var clock = new GameClock();
            var machine = new GameStateMachine(GameStateId.Playing, clock, new Diagnostics());
            using var slow = clock.RequestSlowdown(0.5f, 0.2f);
            RunHalfSpeed(clock, 6);
            Assert.AreEqual(0.1d, clock.GameTime, 1e-12d);
            double before = clock.UiTime;

            var pause = clock.RequestPause(PauseReason.Menu);
            machine.ResolvePending();
            for (int frame = 0; frame < 300; frame++)
            {
                clock.BeginFrame(Frame);
                Assert.AreEqual(0f, clock.GameScale);
            }

            Assert.AreEqual(before + 5d, clock.UiTime, 1e-12d);
            Assert.AreEqual(0.1d, clock.GameTime, 1e-12d);
            pause.Dispose();
            RunHalfSpeed(clock, 6);
            Assert.AreEqual(0.2d, clock.GameTime, 1e-12d);
            clock.BeginFrame(Frame);
            Assert.AreEqual(1f, clock.GameScale);
        }

        [Test]
        public void EarlyDisposal_ImmediatelyRestoresNextSlowestRequest()
        {
            var clock = new GameClock();
            using var first = clock.RequestSlowdown(0.5f, 1f);
            var second = clock.RequestSlowdown(0.1f, 1f);
            Assert.AreEqual(0.1f, clock.GameScale);

            second.Dispose();
            second.Dispose();

            Assert.AreEqual(0.5f, clock.GameScale);
        }

        [Test]
        public void PauseOnExpirationFrame_DoesNotExtendSlowdown()
        {
            var clock = new GameClock();
            var machine = new GameStateMachine(GameStateId.Playing, clock, new Diagnostics());
            using var slow = clock.RequestSlowdown(0.5f, 0.2f);
            RunHalfSpeed(clock, 12);

            var pause = clock.RequestPause(PauseReason.Menu);
            machine.ResolvePending();
            clock.BeginFrame(Frame);

            Assert.AreEqual(0f, clock.GameScale);
            pause.Dispose();
            Assert.AreEqual(1f, clock.GameScale);
        }
    }
}
