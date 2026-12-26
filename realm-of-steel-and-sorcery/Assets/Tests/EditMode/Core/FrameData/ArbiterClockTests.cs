using NUnit.Framework;
using Realm.Core.FrameData;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using Realm.Tests.EditMode.Core.FrameData.Fakes;

namespace Realm.Tests.EditMode.Core.FrameData
{
    /// <summary>frame-data-003: depois do Tick, prevFrame e curFrame vêm do relógio do ator (ADR-009 §2 e §5).</summary>
    public sealed class ArbiterClockTests
    {
        private static readonly ActorId Actor = new ActorId(2, 1);
        private static readonly ActionId Slash = new ActionId(10);

        private FakeRegistry _registry;
        private FakeActionClockProvider _clocks;
        private FakeCommands _commands;
        private FrameDataArbiter _arbiter;
        private FakeClock _clock;

        [SetUp]
        public void SetUp()
        {
            _registry = new FakeRegistry();
            _clocks = new FakeActionClockProvider();
            _commands = new FakeCommands();
            _arbiter = new FrameDataArbiter(new FakeLimits(), _registry, _commands);
            _registry.Occupy(Actor);
            _arbiter.OnSpawned(Actor, ActorKind.Enemy, new DefHandle(1));
            _clock = new FakeClock();
            _clocks.Clocks[Actor] = _clock;
        }

        [Test]
        public void AfterTick_CurFrameFromClockAndPrevFrameFromLastCur()
        {
            _clock.ReferenceFrame = 3;
            _arbiter.ReadClocks(_clocks);

            _clock.ReferenceFrame = 4;
            _arbiter.ReadClocks(_clocks);

            ref ArbiterSlot s = ref _arbiter.Slot(Actor.Slot);
            Assert.AreEqual(4, s.CurFrame);
            Assert.AreEqual(3, s.PrevFrame);
            Assert.AreEqual(4, _arbiter.GetReferenceFrame(Actor));
        }

        [Test]
        public void StepWherePlayActionWasCalled_PrevFrameIsMinusOne()
        {
            _clock.ReferenceFrame = 7;
            _arbiter.ReadClocks(_clocks);
            _arbiter.Request(Actor, new ActionRequest(ActionCategory.LightAttack, Slash, RequestSource.Input));

            _arbiter.Arbitrate();
            _clock.ReferenceFrame = 0;
            _arbiter.ReadClocks(_clocks);

            ref ArbiterSlot s = ref _arbiter.Slot(Actor.Slot);
            Assert.AreEqual(-1, s.PrevFrame);
            Assert.AreEqual(0, s.CurFrame);
        }

        [Test]
        public void SwitchBit_IsConsumedOnce()
        {
            _arbiter.Request(Actor, new ActionRequest(ActionCategory.LightAttack, Slash, RequestSource.Input));
            _arbiter.Arbitrate();
            _clock.ReferenceFrame = 0;
            _arbiter.ReadClocks(_clocks);

            _clock.ReferenceFrame = 1;
            _arbiter.ReadClocks(_clocks);

            Assert.AreEqual(0, _arbiter.Slot(Actor.Slot).PrevFrame);
            Assert.AreEqual(1, _arbiter.Slot(Actor.Slot).CurFrame);
        }

        [Test]
        public void FrozenClock_PrevFrameEqualsCurFrame()
        {
            _clock.ReferenceFrame = 5;
            _arbiter.ReadClocks(_clocks);

            _clock.EffectiveSpeed = 0f;
            _arbiter.ReadClocks(_clocks);

            Assert.AreEqual(5, _arbiter.Slot(Actor.Slot).PrevFrame);
            Assert.AreEqual(5, _arbiter.Slot(Actor.Slot).CurFrame);
        }

        [Test]
        public void ClockStep_RunsInStage3AndReadsClocks()
        {
            var step = new FrameClockStep(_arbiter, _clocks);
            _clock.ReferenceFrame = 9;

            step.Step(default);

            Assert.AreEqual(SimStage.Movement, step.Stage);
            Assert.AreEqual(9, _arbiter.Slot(Actor.Slot).CurFrame);
        }
    }
}
