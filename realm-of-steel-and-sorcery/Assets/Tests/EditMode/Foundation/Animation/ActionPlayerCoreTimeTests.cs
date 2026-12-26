using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Animation;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Animation
{
    /// <summary>
    /// Story animacao-001: ação de 24 quadros a 30 fps termina em 0,8 s com último quadro_ref 48 (GDD 4, F1, F2,
    /// critério 1; ADR-002).
    /// </summary>
    public class ActionPlayerCoreTimeTests
    {
        private const int ClipFrames = 24;
        private const float ClipFps = 30f;
        private const double ExpectedEnd = 0.8;
        private const int ExpectedLastFrame = 48;
        private const double Step60 = 1.0 / 60.0;
        private const int MaxSteps = 1000;

        private static readonly ActorId Actor = new ActorId(0, 1);
        private static readonly ActionId Action = new ActionId(7);

        /// <summary>Grava cada lote recebido. Aloca: só para teste.</summary>
        private sealed class RecordingFinishedSink : IActionFinishedSink
        {
            public readonly List<ActionFinished> Received = new List<ActionFinished>();
            public int Batches;

            public void OnActionsFinished(ReadOnlySpan<ActionFinished> orderedBatch)
            {
                Batches++;
                foreach (ActionFinished f in orderedBatch) Received.Add(f);
            }
        }

        private static ActionPlayerCore NewPlaying()
        {
            var core = new ActionPlayerCore(Actor);
            core.Play(Action, ActionPlayback.Create(ClipFrames, ClipFps));
            return core;
        }

        /// <summary>
        /// Avança em passos fixos (Tick e depois flush do fim da etapa 3) até o fim chegar ao sink.
        /// Devolve o t_acao no passo da entrega e o maior quadro_ref visto.
        /// </summary>
        private static (double EndTime, int MaxFrame, int Steps) RunUntilFinished(
            ActionPlayerCore core, RecordingFinishedSink sink, double step)
        {
            int maxFrame = 0;
            for (int i = 1; i <= MaxSteps; i++)
            {
                core.Tick(step, out _);
                maxFrame = Math.Max(maxFrame, core.ReferenceFrame);
                if (core.FlushFinished(sink)) return (core.ActionTime, maxFrame, i);
            }

            Assert.Fail("ActionFinished não chegou em " + MaxSteps + " passos.");
            return default;
        }

        [Test]
        public void Clip24FramesAt30Fps_StepsOf60th_FinishesAt08sOnFrame48Once()
        {
            var core = NewPlaying();
            var sink = new RecordingFinishedSink();

            var (endTime, maxFrame, steps) = RunUntilFinished(core, sink, Step60);

            Assert.That(endTime, Is.EqualTo(ExpectedEnd).Within(Step60));
            Assert.That(steps, Is.EqualTo(48));
            Assert.That(core.ReferenceFrame, Is.EqualTo(ExpectedLastFrame));
            Assert.That(maxFrame, Is.EqualTo(ExpectedLastFrame));
            Assert.That(sink.Batches, Is.EqualTo(1));
            Assert.That(sink.Received.Count, Is.EqualTo(1));
            Assert.That(sink.Received[0].ActorId, Is.EqualTo(Actor));
            Assert.That(sink.Received[0].ActionId, Is.EqualTo(Action));
        }

        [Test]
        public void AfterEnd_MoreSteps_TimeStaysAtDurationAndNoSecondFinish()
        {
            var core = NewPlaying();
            var sink = new RecordingFinishedSink();
            RunUntilFinished(core, sink, Step60);

            for (int i = 0; i < 30; i++)
            {
                core.Tick(Step60, out _);
                core.FlushFinished(sink);
            }

            Assert.That(core.ActionTime, Is.EqualTo(ExpectedEnd));
            Assert.That(core.ReferenceFrame, Is.EqualTo(ExpectedLastFrame));
            Assert.That(core.HasEnded, Is.True);
            Assert.That(sink.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void FinishRegisteredInTick_NotDeliveredUntilFlush()
        {
            var core = NewPlaying();
            var sink = new RecordingFinishedSink();
            for (int i = 0; i < 48; i++) core.Tick(Step60, out _);

            Assert.That(core.HasEnded, Is.True);
            Assert.That(sink.Batches, Is.EqualTo(0));
            Assert.That(core.FlushFinished(sink), Is.True);
            Assert.That(core.FlushFinished(sink), Is.False);
            Assert.That(sink.Batches, Is.EqualTo(1));
        }

        [TestCase(1.0 / 30.0, 24)]
        [TestCase(1.0 / 20.0, 16)]
        public void CoarserSteps_FinishAt08sWithinOneStepAndNeverPastFrame48(double step, int expectedSteps)
        {
            var core = NewPlaying();
            var sink = new RecordingFinishedSink();

            var (endTime, maxFrame, steps) = RunUntilFinished(core, sink, step);

            Assert.That(endTime, Is.EqualTo(ExpectedEnd).Within(step));
            Assert.That(steps, Is.InRange(expectedSteps, expectedSteps + 1));
            Assert.That(maxFrame, Is.EqualTo(ExpectedLastFrame));
            Assert.That(sink.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void FifteenFloatSteps_ReferenceFrameIs15()
        {
            var core = NewPlaying();
            float step = 1f / 60f;
            float floatSum = 0f;
            for (int i = 0; i < 15; i++)
            {
                core.Tick(step, out _);
                floatSum += step;
            }

            Assert.That(core.ReferenceFrame, Is.EqualTo(15));
            Assert.That(ActionTimeMath.ReferenceFrame(floatSum), Is.EqualTo(15));
        }

        [Test]
        public void ActionTime025s_ReferenceFrame15AndClipFrame7()
        {
            Assert.That(ActionTimeMath.ReferenceFrame(0.25), Is.EqualTo(15));
            Assert.That(ActionTimeMath.ClipFrame(0.25, ClipFps), Is.EqualTo(7));
        }

        [Test]
        public void Clip24FramesAt30Fps_DurationIs08sAnd48ReferenceFrames()
        {
            var playback = ActionPlayback.Create(ClipFrames, ClipFps);

            Assert.That(playback.Duration, Is.EqualTo(ExpectedEnd).Within(1e-12));
            Assert.That(ActionTimeMath.ReferenceFrame(playback.Duration), Is.EqualTo(ExpectedLastFrame));
        }

        [Test]
        public void NoAction_Tick_ClockFrozenAtFrame0()
        {
            var core = new ActionPlayerCore(Actor);
            var sink = new RecordingFinishedSink();

            core.Tick(Step60, out RootMotionDelta delta);

            Assert.That(core.CurrentAction, Is.EqualTo(ActionId.None));
            Assert.That(core.ReferenceFrame, Is.EqualTo(0));
            Assert.That(core.IsFrozen, Is.True);
            Assert.That(core.FlushFinished(sink), Is.False);
            Assert.That(delta.PlanarXZ.X, Is.EqualTo(0f));
        }

        [Test]
        public void PlayingAtSpeed1_ClockReportsSpeed1AndNotFrozen()
        {
            var core = NewPlaying();

            core.Tick(Step60, out _);

            Assert.That(core.EffectiveSpeed, Is.EqualTo(1f));
            Assert.That(core.IsFrozen, Is.False);
            Assert.That(core.CurrentAction, Is.EqualTo(Action));
        }

        [Test]
        public void LoopingAction_PassesDuration_NoFinishRegistered()
        {
            var core = new ActionPlayerCore(Actor);
            core.Play(Action, ActionPlayback.Create(ClipFrames, ClipFps, loop: true));
            var sink = new RecordingFinishedSink();

            for (int i = 0; i < 60; i++)
            {
                core.Tick(Step60, out _);
                core.FlushFinished(sink);
            }

            Assert.That(sink.Batches, Is.EqualTo(0));
            Assert.That(core.HasEnded, Is.False);
        }

        [Test]
        public void ReplayBeforeFlush_DiscardsPreviousPendingFinish()
        {
            var core = NewPlaying();
            var sink = new RecordingFinishedSink();
            for (int i = 0; i < 48; i++) core.Tick(Step60, out _);

            core.Play(new ActionId(8), ActionPlayback.Create(ClipFrames, ClipFps));

            Assert.That(core.FlushFinished(sink), Is.False);
            Assert.That(core.ReferenceFrame, Is.EqualTo(0));
        }
    }
}
