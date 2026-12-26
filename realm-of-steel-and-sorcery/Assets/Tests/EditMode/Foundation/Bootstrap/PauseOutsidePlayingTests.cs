using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>Bootstrap 003. A pausa considera o estado resultante do quadro.</summary>
    public sealed class PauseOutsidePlayingTests
    {
        private sealed class Log : IDiagnosticSink
        {
            internal int Count;
            internal DiagnosticCode Code;
            internal int Detail;

            /// <inheritdoc/>
            public void Report(DiagnosticCode code, ActorId actor, int detail)
            {
                Count++;
                Code = code;
                Detail = detail;
            }
        }

        [TestCase(GameStateId.Loading)]
        [TestCase(GameStateId.Defeat)]
        [TestCase(GameStateId.MainMenu)]
        public void PauseOutsidePlaying_IsRejectedAndNeverRevives(GameStateId initial)
        {
            var log = new Log();
            var clock = new GameClock();
            var machine = new GameStateMachine(initial, clock, log);
            float scale = clock.GameScale;

            var token = clock.RequestPause(PauseReason.Menu);
            machine.ResolvePending();

            Assert.AreEqual(0, clock.PauseCount);
            Assert.AreEqual(scale, clock.GameScale);
            Assert.AreEqual(1, log.Count);
            Assert.AreEqual(DiagnosticCode.PauseRejected, log.Code);
            Assert.AreEqual((int)PauseReason.Menu, log.Detail);

            if (initial != GameStateId.Loading)
            {
                machine.RequestTransition(new TransitionRequest(TransitionReason.LoadScene));
                machine.ResolvePending();
            }
            machine.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
            machine.ResolvePending();
            Assert.AreEqual(GameStateId.Playing, machine.Current);
            Assert.AreEqual(0, clock.PauseCount);
            token.Dispose();
            token.Dispose();
            Assert.AreEqual(0, clock.PauseCount);
            Assert.AreEqual(1, log.Count);
        }

        [Test]
        public void PauseAlongsideCompletedLoad_UsesResultingPlayingState()
        {
            var log = new Log();
            var clock = new GameClock();
            var machine = new GameStateMachine(GameStateId.Loading, clock, log);

            var token = clock.RequestPause(PauseReason.Menu);
            machine.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
            machine.ResolvePending();

            Assert.AreEqual(GameStateId.Playing, machine.Current);
            Assert.AreEqual(1, clock.PauseCount);
            Assert.AreEqual(0f, clock.GameScale);
            Assert.AreEqual(0, log.Count);
            token.Dispose();
            Assert.AreEqual(0, clock.PauseCount);
        }

        [Test]
        public void LeavingPlaying_ClearsExistingPauseAndRejectsPendingPause()
        {
            var log = new Log();
            var clock = new GameClock();
            var machine = new GameStateMachine(GameStateId.Playing, clock, log);
            var existing = clock.RequestPause(PauseReason.Menu);
            machine.ResolvePending();
            Assert.AreEqual(1, clock.PauseCount);

            var pending = clock.RequestPause(PauseReason.Debug);
            machine.RequestTransition(new TransitionRequest(TransitionReason.PlayerDeath));
            machine.ResolvePending();

            Assert.AreEqual(GameStateId.Defeat, machine.Current);
            Assert.AreEqual(0, clock.PauseCount);
            Assert.AreEqual(1, log.Count);
            Assert.AreEqual(DiagnosticCode.PauseRejected, log.Code);
            Assert.AreEqual((int)PauseReason.Debug, log.Detail);
            pending.Dispose();
            existing.Dispose();
            Assert.AreEqual(0, clock.PauseCount);
        }
    }
}
