using System;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Shared;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    public sealed class LateFrameOrchestratorTests
    {
        private sealed class Trace : IInterpolated, IActorQueue, IDiagnosticSink
        {
            internal int[] Calls = new int[32];
            internal int Count;
            internal float Alpha;
            internal int Captures;
            public void Capture() => Captures++;
            public void Interpolate(float alpha)
            {
                Alpha = alpha;
                Calls[Count++] = 1;
            }
            public void ApplyPending()
            {
                Calls[Count++] = 52;
                Calls[Count++] = 53;
            }
            internal void Flush() => Calls[Count++] = 51;
            public void Report(DiagnosticCode code, ActorId actor, int detail) { }
        }

        private sealed class Participant : ILateFrameParticipant
        {
            private readonly Trace _trace;
            public LateStage Stage { get; }
            internal Participant(Trace trace, LateStage stage)
            {
                _trace = trace;
                Stage = stage;
            }
            public void LateTick() => _trace.Calls[_trace.Count++] = (int)Stage;
        }

        private static LateFrameOrchestrator Compose(Trace trace, SimulationLoop loop)
        {
            var participants = new ILateFrameParticipant[]
            {
                new Participant(trace, LateStage.Ui), new Participant(trace, LateStage.Camera),
                new Participant(trace, LateStage.Attachments), new Participant(trace, LateStage.Pose),
                new Participant(trace, LateStage.Presentation)
            };
            var orchestrator = new LateFrameOrchestrator(loop, participants);
            Array.Clear(participants, 0, participants.Length);
            return orchestrator;
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void LateTick_OnlyFlushesAndAppliesQueueIfNoStepRan(int steps)
        {
            var trace = new Trace();
            var loop = new SimulationLoop(new GameClock(), 4, interpolated: new[] { trace },
                flushChannels: new Action[] { trace.Flush }, actorQueue: trace);
            var orchestrator = Compose(trace, loop);
            loop.Advance((steps + 0.5) * SimulationLoop.StepSeconds);
            Assert.That(trace.Captures, Is.EqualTo(steps));
            Assert.That(trace.Count, Is.EqualTo(steps * 3));
            trace.Count = 0;

            orchestrator.LateTick();

            var expected = steps == 0 ? new[] { 1, 2, 3, 4, 51, 52, 53, 6, 7 } : new[] { 1, 2, 3, 4, 6, 7 };
            CollectionAssert.AreEqual(expected, new ArraySegment<int>(trace.Calls, 0, trace.Count));
            Assert.That(trace.Alpha, Is.EqualTo(0.5f));
        }

        [Test]
        public void Paused_KeepsAccumulatorAndRunsPresentationEveryFrame()
        {
            var first = new Trace();
            var second = new Trace();
            var clock = new GameClock();
            var state = new GameStateMachine(GameStateId.Playing, clock, first);
            var loop = new SimulationLoop(clock, 4, interpolated: new[] { first, second });
            var orchestrator = Compose(first, loop);
            loop.Advance(SimulationLoop.StepSeconds / 2);
            using var pause = clock.RequestPause(PauseReason.Debug);
            state.ResolvePending();

            for (int i = 0; i < 2; i++)
            {
                loop.Advance(1.0 / 30);
                orchestrator.LateTick();
            }

            Assert.That(loop.TickIndex, Is.Zero);
            Assert.That(loop.Accumulator, Is.EqualTo(SimulationLoop.StepSeconds / 2));
            Assert.That(first.Alpha, Is.EqualTo(0.5f));
            Assert.That(second.Alpha, Is.EqualTo(first.Alpha));
            Assert.That(second.Count, Is.EqualTo(2));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 6, 7, 1, 2, 3, 4, 6, 7 },
                new ArraySegment<int>(first.Calls, 0, first.Count));
        }

        [TestCase(LateStage.Camera)]
        [TestCase(LateStage.Ui)]
        public void UniqueStages_RejectDuplicateParticipants(LateStage stage)
        {
            var item = new Participant(new Trace(), stage);
            var loop = new SimulationLoop(new GameClock(), 4);
            Assert.Throws<ArgumentException>(() => new LateFrameOrchestrator(loop, new[] { item, item }));
        }

        [Test]
        public void EmptyStages_AreOptional()
        {
            var orchestrator = new LateFrameOrchestrator(new SimulationLoop(new GameClock(), 4));
            Assert.DoesNotThrow(orchestrator.LateTick);
        }

        [Test]
        public void LateTick_WarmedUp_AllocatesNothing()
        {
            var trace = new Trace();
            var loop = new SimulationLoop(new GameClock(), 4, interpolated: new[] { trace },
                flushChannels: new Action[] { trace.Flush }, actorQueue: trace);
            var orchestrator = Compose(trace, loop);
            loop.Advance(0);
            orchestrator.LateTick();

            Assert.That(() => orchestrator.LateTick(), Is.Not.AllocatingGCMemory());
        }
    }
}
