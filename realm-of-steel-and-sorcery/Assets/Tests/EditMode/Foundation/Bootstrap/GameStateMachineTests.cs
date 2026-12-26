using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Foundation.Bootstrap;
using Realm.Shared;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>Bootstrap 001. Observa o evento usado pelo transicionador e o diagnóstico de cada descarte.</summary>
    public sealed class GameStateMachineTests
    {
        private sealed class Probe : IDiagnosticSink, ISpawnResultSink
        {
            internal int Rejections, Loads, Changes, Detail;
            internal DiagnosticCode Code;
            internal (GameStateId, GameStateId, TransitionReason) Last;

            /// <inheritdoc/>
            public void Report(DiagnosticCode code, ActorId actor, int detail)
            {
                Rejections++;
                Code = code;
                Detail = detail;
            }

            /// <inheritdoc/>
            public void OnSpawnResolved(SpawnTicket ticket, ActorId actor) { }

            internal void Changed(GameStateId previous, GameStateId current, TransitionReason reason)
            {
                Changes++;
                Last = (previous, current, reason);
                if (current == GameStateId.Loading) Loads++;
            }
        }

        [TestCase(false, 1)]
        [TestCase(true, 1)]
        [TestCase(false, 2)]
        public void PlayerDeath_BeatsEveryLoadRegardlessOfOrder(bool deathFirst, int loads)
        {
            var probe = new Probe();
            var machine = new GameStateMachine(GameStateId.Playing, new GameClock(), probe);
            machine.StateChanged += probe.Changed;
            IGameOutcomeSink outcome = new GameOutcomeSink(machine);
            var load = new TransitionRequest(TransitionReason.LoadScene);

            if (deathFirst) outcome.ReportDefeat();
            for (int i = 0; i < loads; i++) machine.RequestTransition(load);
            if (!deathFirst) outcome.ReportDefeat();
            Assert.AreEqual(GameStateId.Playing, machine.Current);
            Assert.AreEqual(0, probe.Changes);
            machine.ResolvePending();

            Assert.AreEqual(GameStateId.Defeat, machine.Current);
            Assert.AreEqual((GameStateId.Playing, GameStateId.Defeat, TransitionReason.PlayerDeath), probe.Last);
            Assert.AreEqual(0, probe.Loads);
            Assert.AreEqual(loads, probe.Rejections);
            Assert.AreEqual(DiagnosticCode.TransitionRejected, probe.Code);
            Assert.AreEqual(load.DiagnosticDetail, probe.Detail);

            machine.ResolvePending();
            Assert.AreEqual(1, probe.Changes);
            machine.RequestTransition(load);
            machine.ResolvePending();
            Assert.AreEqual(GameStateId.Loading, machine.Current);
            Assert.AreEqual(1, probe.Loads);
            Assert.AreEqual(loads, probe.Rejections);
        }

        [Test]
        public void GenericDeath_OnlyCurrentPlayerCanCauseDefeat()
        {
            var probe = new Probe();
            var registry = new ActorRegistry(3, probe);
            registry.RequestSpawn(new SpawnRequest(ActorKind.Player, new DefHandle(1), FactionId.Neutral, probe));
            registry.RequestSpawn(new SpawnRequest(ActorKind.Enemy, new DefHandle(2), FactionId.Enemy, probe));
            registry.ApplyPending();
            var machine = new GameStateMachine(GameStateId.Playing, new GameClock(), probe);
            var outcome = new GameOutcomeSink(machine);

            outcome.ReportDeath(registry.FromSlot(2), registry);
            outcome.ReportDeath(default, registry);
            machine.ResolvePending();
            Assert.AreEqual(GameStateId.Playing, machine.Current);

            outcome.ReportDeath(registry.FromSlot(1), registry);
            machine.ResolvePending();
            Assert.AreEqual(GameStateId.Defeat, machine.Current);
        }

        [TestCase(GameStateId.Initializing, TransitionReason.LoadScene)]
        [TestCase(GameStateId.ShuttingDown, TransitionReason.LoadScene)]
        [TestCase(GameStateId.Loading, TransitionReason.PlayerDeath)]
        [TestCase(GameStateId.Defeat, TransitionReason.PlayerDeath)]
        [TestCase(GameStateId.MainMenu, TransitionReason.PlayerDeath)]
        [TestCase(GameStateId.Error, TransitionReason.PlayerDeath)]
        public void InvalidRequest_ReportsAndPreservesState(GameStateId initial, TransitionReason reason)
        {
            var probe = new Probe();
            var machine = new GameStateMachine(initial, new GameClock(), probe);
            machine.StateChanged += probe.Changed;
            var request = new TransitionRequest(reason);

            machine.RequestTransition(request);
            machine.ResolvePending();

            Assert.AreEqual(initial, machine.Current);
            Assert.AreEqual(0, probe.Changes);
            Assert.AreEqual(1, probe.Rejections);
            Assert.AreEqual(DiagnosticCode.TransitionRejected, probe.Code);
            Assert.AreEqual(request.DiagnosticDetail, probe.Detail);
        }

        [Test]
        public void Failure_BeatsStartupAndRetryListenerWaitsForNextFrame()
        {
            var probe = new Probe();
            var machine = new GameStateMachine(GameStateId.Initializing, new GameClock(), probe);
            machine.StateChanged += (previous, next, reason) =>
            {
                if (next == GameStateId.Error)
                    machine.RequestTransition(new TransitionRequest(TransitionReason.LoadScene));
            };

            machine.RequestTransition(new TransitionRequest(TransitionReason.ServicesReady));
            machine.RequestTransition(new TransitionRequest(TransitionReason.Failure));
            machine.ResolvePending();
            Assert.AreEqual(GameStateId.Error, machine.Current);

            machine.ResolvePending();
            Assert.AreEqual(GameStateId.Loading, machine.Current);
            Assert.AreEqual(1, probe.Rejections);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void FullQueue_QuitAlwaysSurvives(bool quitFirst)
        {
            var probe = new Probe();
            var machine = new GameStateMachine(GameStateId.Initializing, new GameClock(), probe, capacity: 1);
            var quit = new TransitionRequest(TransitionReason.Quit);
            var error = new TransitionRequest(TransitionReason.Failure);

            machine.RequestTransition(quitFirst ? quit : error);
            machine.RequestTransition(quitFirst ? error : quit);
            machine.RequestTransition(quit);
            machine.ResolvePending();

            Assert.AreEqual(GameStateId.ShuttingDown, machine.Current);
            Assert.AreEqual(1, probe.Rejections);
            Assert.AreEqual(DiagnosticCode.TransitionQueueFull, probe.Code);
            Assert.AreEqual(error.DiagnosticDetail, probe.Detail);
        }

        [Test]
        public void Resolve_WithLoadAndRejection_AllocatesNothing()
        {
            var probe = new Probe();
            var machine = new GameStateMachine(GameStateId.Playing, new GameClock(), probe);
            machine.StateChanged += probe.Changed;
            TestDelegate cycle = () =>
            {
                machine.RequestTransition(new TransitionRequest(TransitionReason.LoadScene));
                machine.RequestTransition(new TransitionRequest(TransitionReason.LoadScene));
                machine.ResolvePending();
                machine.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
                machine.ResolvePending();
            };
            cycle();

            Assert.That(cycle, Is.Not.AllocatingGCMemory());
            Assert.AreEqual(2, probe.Loads);
            Assert.AreEqual(2, probe.Rejections);
        }
    }
}
