using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Animation;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Animation
{
    /// <summary>
    /// Story animacao-002: eventos de quadro nunca pulam, com queda de quadros e em loop (GDD 4, F4, critério 2;
    /// ADR-002).
    /// </summary>
    public class FrameEventCursorTests
    {
        private const int ClipFrames = 24;
        private const float ClipFps = 30f;
        private const int LoopFrames = 48;
        private const double Frame = 1.0 / 60.0;

        private static readonly ActorId Actor = new ActorId(2, 1);
        private static readonly ActionId Action = new ActionId(4);

        /// <summary>Grava a ordem das entregas de eventos e de fins. Aloca: só para teste.</summary>
        private sealed class RecordingSinks : IFrameEventSink, IActionFinishedSink
        {
            public readonly List<FrameEvent> Events = new List<FrameEvent>();
            public readonly List<string> Order = new List<string>();
            public int EventBatches;

            public void OnFrameEvents(ReadOnlySpan<FrameEvent> orderedBatch)
            {
                EventBatches++;
                Order.Add("events");
                foreach (FrameEvent e in orderedBatch) Events.Add(e);
            }

            public void OnActionsFinished(ReadOnlySpan<ActionFinished> orderedBatch) => Order.Add("finished");

            public int[] Frames()
            {
                var r = new int[Events.Count];
                for (int i = 0; i < r.Length; i++) r[i] = Events[i].ReferenceFrame;
                return r;
            }

            public int[] Ids()
            {
                var r = new int[Events.Count];
                for (int i = 0; i < r.Length; i++) r[i] = Events[i].Id.Index;
                return r;
            }

            public void Reset()
            {
                Events.Clear();
                Order.Clear();
                EventBatches = 0;
            }
        }

        private static ActionFrameEvent Ev(int frame, int id) => new ActionFrameEvent(frame, new EventId(id));

        private static ActionPlayerCore Play(bool loop, params ActionFrameEvent[] events)
        {
            var core = new ActionPlayerCore(Actor);
            core.Play(Action, ActionPlayback.Create(ClipFrames, ClipFps, loop, 1f, events));
            return core;
        }

        private static void Step(ActionPlayerCore core, RecordingSinks sinks, double delta)
        {
            core.Tick(delta, out _);
            core.FlushStep(sinks, sinks);
        }

        [Test]
        public void FrameDrop10To14_Fires0First_Then12And14InSameBatchInOrder()
        {
            var core = Play(false, Ev(0, 100), Ev(12, 112), Ev(14, 114));
            var sinks = new RecordingSinks();

            Step(core, sinks, Frame);
            Assert.That(sinks.Frames(), Is.EqualTo(new[] { 0 }));
            sinks.Reset();

            Step(core, sinks, 9 * Frame);
            Assert.That(core.ReferenceFrame, Is.EqualTo(10));
            Assert.That(sinks.Events, Is.Empty);

            Step(core, sinks, 4 * Frame);
            Assert.That(core.ReferenceFrame, Is.EqualTo(14));
            Assert.That(sinks.EventBatches, Is.EqualTo(1));
            Assert.That(sinks.Frames(), Is.EqualTo(new[] { 12, 14 }));
            Assert.That(sinks.Ids(), Is.EqualTo(new[] { 112, 114 }));
            Assert.That(sinks.Events[0].Actor, Is.EqualTo(Actor));
            Assert.That(sinks.Events[0].Action, Is.EqualTo(Action));
        }

        [Test]
        public void WholeAction_EachEventFiresExactlyOnce()
        {
            var core = Play(false, Ev(0, 100), Ev(12, 112), Ev(14, 114));
            var sinks = new RecordingSinks();

            for (int i = 0; i < 80; i++) Step(core, sinks, Frame);

            Assert.That(sinks.Frames(), Is.EqualTo(new[] { 0, 12, 14 }));
        }

        [Test]
        public void Loop48_FrozenAt46ThenAdvanceTo50_SilentWhilePausedThen47_0_2Once()
        {
            var core = Play(true, Ev(47, 147), Ev(0, 100), Ev(2, 102));
            var sinks = new RecordingSinks();
            for (int i = 0; i < 46; i++) Step(core, sinks, Frame);
            Assert.That(core.ReferenceFrame, Is.EqualTo(46));
            sinks.Reset();

            for (int i = 0; i < 10; i++) Step(core, sinks, 0.0);
            Assert.That(sinks.Events, Is.Empty);
            Assert.That(core.ReferenceFrame, Is.EqualTo(46));

            Step(core, sinks, 4 * Frame);

            Assert.That(sinks.EventBatches, Is.EqualTo(1));
            Assert.That(sinks.Frames(), Is.EqualTo(new[] { 47, 0, 2 }));
            Assert.That(sinks.Ids(), Is.EqualTo(new[] { 147, 100, 102 }));
            Assert.That(core.ReferenceFrame, Is.EqualTo(2));
        }

        [Test]
        public void Loop_StepCrossingTwoCycles_EmitsEveryOccurrenceInOrder()
        {
            var core = Play(true, Ev(47, 147), Ev(0, 100), Ev(2, 102));
            var sinks = new RecordingSinks();
            for (int i = 0; i < 46; i++) Step(core, sinks, Frame);
            sinks.Reset();

            Step(core, sinks, 100 * Frame);

            Assert.That(sinks.Frames(), Is.EqualTo(new[] { 47, 0, 2, 47, 0, 2, 47, 0, 2 }));
            Assert.That(core.ReferenceFrame, Is.EqualTo(146 % LoopFrames));
        }

        [Test]
        public void TwoEventsSameFrame_FireInListOrder()
        {
            var core = Play(false, Ev(5, 2), Ev(3, 9), Ev(5, 1));
            var sinks = new RecordingSinks();

            Step(core, sinks, 6 * Frame);

            Assert.That(sinks.Ids(), Is.EqualTo(new[] { 9, 2, 1 }));
        }

        [Test]
        public void HalfOpenInterval_EventOnCurrentFiresAndOnPreviousDoesNot()
        {
            var batch = new FrameEventBatch(8);
            var events = new[] { Ev(10, 10), Ev(14, 14) };

            FrameEventCursor.Collect(events, 0, 10, 14, Actor, Action, batch);

            Assert.That(batch.Count, Is.EqualTo(1));
            Assert.That(batch.AsSpan()[0].ReferenceFrame, Is.EqualTo(14));
        }

        [Test]
        public void EventOnLastFrame_DeliveredBeforeActionFinishedInSameStep()
        {
            var core = Play(false, Ev(48, 148));
            var sinks = new RecordingSinks();

            for (int i = 0; i < 48; i++) Step(core, sinks, Frame);

            Assert.That(sinks.Frames(), Is.EqualTo(new[] { 48 }));
            Assert.That(sinks.Order, Is.EqualTo(new[] { "events", "finished" }));
        }

        [Test]
        public void EventsCollectedInTick_NotDeliveredUntilFlush()
        {
            var core = Play(false, Ev(0, 100));
            var sinks = new RecordingSinks();

            core.Tick(Frame, out _);

            Assert.That(sinks.EventBatches, Is.EqualTo(0));
            Assert.That(core.PendingFrameEvents.Length, Is.EqualTo(1));
            Assert.That(core.FlushFrameEvents(sinks), Is.True);
            Assert.That(core.FlushFrameEvents(sinks), Is.False);
        }

        [Test]
        public void BatchFull_ExtraEventDroppedAndCounted()
        {
            var core = new ActionPlayerCore(Actor, eventCapacity: 2);
            core.Play(Action, ActionPlayback.Create(ClipFrames, ClipFps, false, 1f, new[] { Ev(1, 1), Ev(2, 2), Ev(3, 3) }));

            core.Tick(3 * Frame, out _);

            Assert.That(core.PendingFrameEvents.Length, Is.EqualTo(2));
            Assert.That(core.DroppedFrameEvents, Is.EqualTo(1));
        }

        [Test]
        public void LoopEventOutsideCycle_Rejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                ActionPlayback.Create(ClipFrames, ClipFps, true, 1f, new[] { Ev(LoopFrames, 1) }));
        }

        [Test]
        public void ReplayAction_Event0FiresAgainOnFirstStep()
        {
            var core = Play(false, Ev(0, 100));
            var sinks = new RecordingSinks();
            Step(core, sinks, Frame);

            core.Play(Action, ActionPlayback.Create(ClipFrames, ClipFps, false, 1f, new[] { Ev(0, 100) }));
            Step(core, sinks, Frame);

            Assert.That(sinks.Frames(), Is.EqualTo(new[] { 0, 0 }));
        }
    }
}
