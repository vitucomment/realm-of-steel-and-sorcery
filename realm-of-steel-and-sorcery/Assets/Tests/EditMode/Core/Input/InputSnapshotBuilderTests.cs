using System;
using NUnit.Framework;
using Realm.Core.Input;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>
    /// Story input-009: na etapa 1 de cada passo o Input monta um único instantâneo com intenção, correndo, yaw e
    /// alvo travado, e todo leitor do passo vê os mesmos valores (ADR-005 emenda C12; ADR-003 §4; GDD 1 regras 4–5).
    /// </summary>
    public class InputSnapshotBuilderTests
    {
        private const float Tol = 1e-4f;
        private static readonly ActorId Player = new ActorId(1, 1);
        private static readonly ActorId Boss = new ActorId(7, 1);

        private sealed class CountingCamera : ICameraState
        {
            public float YawValue;
            public LockTarget? Lock;
            public int YawReads;
            public int LockReads;

            public float Yaw
            {
                get
                {
                    YawReads++;
                    return YawValue;
                }
            }

            public LockTarget? LockedTarget
            {
                get
                {
                    LockReads++;
                    return Lock;
                }
            }

            public float LockedDistance => 0f;

            public event Action<LockTarget?> LockChanged { add { } remove { } }
        }

        private sealed class RecordingIntentSink : IMoveIntentSink
        {
            public int Calls;
            public ActorId LastActor;
            public MoveIntent Last;

            public void SetIntent(ActorId actor, in MoveIntent intent)
            {
                Calls++;
                LastActor = actor;
                Last = intent;
            }
        }

        private sealed class FakeSource : IPlayerInputSource
        {
            public PlayerInputFrame Frame;

            public void Read(out PlayerInputFrame frame) => frame = Frame;
        }

        /// <summary>Leitor da etapa 3 (Locomoção ou Frame data falsos): copia o que vê.</summary>
        private static InputStepSnapshot ReadInStage3(IInputSnapshotReader reader) => reader.Current;

        private static ScreenMoveIntent W => new ScreenMoveIntent(new Vector2(0f, 1f), 1f);

        private static InputSnapshotBuilder NewBuilder(CountingCamera cam, RecordingIntentSink sink, bool toggleRun = false) =>
            new InputSnapshotBuilder(cam, sink, toggleRun) { PlayerActor = Player };

        [Test]
        public void Stage1_Yaw30Locked7WAndShift_PublishesIntentRunningYawAndLockReadingCameraOnce()
        {
            var cam = new CountingCamera { YawValue = 30f, Lock = new LockTarget(Boss, 0) };
            var sink = new RecordingIntentSink();
            var source = new FakeSource { Frame = new PlayerInputFrame { Keyboard = W, RunHeld = true } };
            var builder = NewBuilder(cam, sink);
            var step = new InputSimulationStep(source, builder);

            step.Step(new SimTick(5, 1f / 60f));

            ref readonly InputStepSnapshot s = ref builder.Current;
            Assert.That(step.Stage, Is.EqualTo(SimStage.Input));
            Assert.That(s.StepIndex, Is.EqualTo(5));
            Assert.That(s.CameraYawDeg, Is.EqualTo(30f));
            Assert.That(s.LockTarget, Is.EqualTo(Boss));
            Assert.That(s.PlayerIntent.Running, Is.True);
            Assert.That(s.PlayerIntent.Intensity, Is.EqualTo(1f));
            Assert.That(s.PlayerIntent.DirectionWorldXZ.X, Is.EqualTo(0.5f).Within(Tol));
            Assert.That(s.PlayerIntent.DirectionWorldXZ.Y, Is.EqualTo(0.8660254f).Within(Tol));
            Assert.That(s.PlayerIntent.FacingTarget, Is.EqualTo(Boss));
            Assert.That(cam.YawReads, Is.EqualTo(1));
            Assert.That(cam.LockReads, Is.EqualTo(1));
            Assert.That(sink.Calls, Is.EqualTo(1));
            Assert.That(sink.LastActor, Is.EqualTo(Player));
            Assert.That(sink.Last.Running, Is.True);
        }

        [Test]
        public void CameraYawChangesAfterStage1_Stage3ReadersSeeCopiedValueUntilNextStage1()
        {
            var cam = new CountingCamera { YawValue = 30f, Lock = new LockTarget(Boss, 0) };
            var builder = NewBuilder(cam, new RecordingIntentSink());
            builder.Build(1, new PlayerInputFrame { Keyboard = W });

            cam.YawValue = 60f;
            InputStepSnapshot locomotion = ReadInStage3(builder);
            InputStepSnapshot frameData = ReadInStage3(builder);

            Assert.That(locomotion.CameraYawDeg, Is.EqualTo(30f));
            Assert.That(frameData.CameraYawDeg, Is.EqualTo(30f));
            Assert.That(frameData.PlayerIntent.DirectionWorldXZ.X, Is.EqualTo(locomotion.PlayerIntent.DirectionWorldXZ.X));
            Assert.That(cam.YawReads, Is.EqualTo(1));

            builder.Build(2, new PlayerInputFrame { Keyboard = W });

            Assert.That(builder.Current.CameraYawDeg, Is.EqualTo(60f));
            Assert.That(cam.YawReads, Is.EqualTo(2));
        }

        [Test]
        public void NoLock_LockTargetIsNone()
        {
            var cam = new CountingCamera { YawValue = 0f, Lock = null };
            var builder = NewBuilder(cam, new RecordingIntentSink());

            builder.Build(1, new PlayerInputFrame { Keyboard = W });

            Assert.That(builder.Current.LockTarget, Is.EqualTo(ActorId.None));
            Assert.That(builder.Current.PlayerIntent.FacingTarget, Is.EqualTo(ActorId.None));
        }

        [Test]
        public void L3_TogglesRunningUntilIntensityReachesZero()
        {
            var builder = NewBuilder(new CountingCamera(), new RecordingIntentSink());

            builder.Build(1, new PlayerInputFrame { Stick = W, RunTogglePressed = true });
            Assert.That(builder.Current.PlayerIntent.Running, Is.True);

            builder.Build(2, new PlayerInputFrame { Stick = W });
            Assert.That(builder.Current.PlayerIntent.Running, Is.True, "segue alternado sem segurar");

            builder.Build(3, new PlayerInputFrame());
            Assert.That(builder.Current.PlayerIntent.Running, Is.False, "intenção parou");

            builder.Build(4, new PlayerInputFrame { Stick = W });
            Assert.That(builder.Current.PlayerIntent.Running, Is.False, "alternância desligada pela parada");
        }

        [Test]
        public void L3_PressedAgain_TurnsRunningOff()
        {
            var builder = NewBuilder(new CountingCamera(), new RecordingIntentSink());
            builder.Build(1, new PlayerInputFrame { Stick = W, RunTogglePressed = true });

            builder.Build(2, new PlayerInputFrame { Stick = W, RunTogglePressed = true });

            Assert.That(builder.Current.PlayerIntent.Running, Is.False);
        }

        [Test]
        public void ShiftHeld_RunsOnlyWhileHeld()
        {
            var builder = NewBuilder(new CountingCamera(), new RecordingIntentSink());

            builder.Build(1, new PlayerInputFrame { Keyboard = W, RunHeld = true, RunKeyPressed = true });
            Assert.That(builder.Current.PlayerIntent.Running, Is.True);

            builder.Build(2, new PlayerInputFrame { Keyboard = W });
            Assert.That(builder.Current.PlayerIntent.Running, Is.False);
        }

        [Test]
        public void ToggleRunSetting_ShiftToggles()
        {
            var builder = NewBuilder(new CountingCamera(), new RecordingIntentSink(), toggleRun: true);

            builder.Build(1, new PlayerInputFrame { Keyboard = W, RunHeld = true, RunKeyPressed = true });
            builder.Build(2, new PlayerInputFrame { Keyboard = W });
            Assert.That(builder.Current.PlayerIntent.Running, Is.True, "Shift alterna e segue sem segurar");

            builder.Build(3, new PlayerInputFrame { Keyboard = W, RunHeld = true, RunKeyPressed = true });
            Assert.That(builder.Current.PlayerIntent.Running, Is.False);
        }

        [Test]
        public void TwoStepsInSameFrame_ReadCameraOncePerStep()
        {
            var cam = new CountingCamera { YawValue = 10f };
            var source = new FakeSource { Frame = new PlayerInputFrame { Keyboard = W } };
            var step = new InputSimulationStep(source, NewBuilder(cam, new RecordingIntentSink()));

            step.Step(new SimTick(1, 1f / 60f));
            step.Step(new SimTick(2, 1f / 60f));

            Assert.That(cam.YawReads, Is.EqualTo(2));
        }

        [Test]
        public void NoPlayerActor_NoIntentDelivered()
        {
            var sink = new RecordingIntentSink();
            var builder = new InputSnapshotBuilder(new CountingCamera(), sink, false);

            builder.Build(1, new PlayerInputFrame { Keyboard = W });

            Assert.That(sink.Calls, Is.EqualTo(0));
            Assert.That(builder.Current.PlayerIntent.Intensity, Is.EqualTo(1f));
        }

        [Test]
        public void WarmedStage1_DoesNotAllocate()
        {
            var cam = new CountingCamera { YawValue = 30f, Lock = new LockTarget(Boss, 0) };
            var source = new FakeSource { Frame = new PlayerInputFrame { Keyboard = W, RunHeld = true } };
            var step = new InputSimulationStep(source, NewBuilder(cam, new RecordingIntentSink()));
            var tick = new SimTick(1, 1f / 60f);
            step.Step(tick);

            Assert.That(() => step.Step(tick), Is.Not.AllocatingGCMemory());
        }
    }
}
