using NUnit.Framework;
using Realm.Core.FrameData;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using Realm.Tests.EditMode.Core.FrameData.Fakes;

namespace Realm.Tests.EditMode.Core.FrameData
{
    /// <summary>frame-data-005 (AC 1, F1) e frame-data-006 (AC 15, avaliação por intervalo).</summary>
    public sealed class ArbiterWindowTests
    {
        private static readonly ActorId Actor = new ActorId(1, 1);
        private static readonly ActionId Dodge = new ActionId(3);
        private static readonly ActionId Blink = new ActionId(4);

        private FakeRegistry _registry;
        private FakeActionClockProvider _clocks;
        private FrameDataArbiter _arbiter;
        private FakeClock _clock;

        [SetUp]
        public void SetUp()
        {
            _registry = new FakeRegistry();
            _clocks = new FakeActionClockProvider();
            var sheets = new FakeSheetTable()
                .Add(Dodge, Action(2, 18))
                .Add(Blink, Action(5, 5));
            _arbiter = new FrameDataArbiter(new FakeLimits(), _registry, new FakeCommands(), sheets);
            _registry.Occupy(Actor);
            _arbiter.OnSpawned(Actor, ActorKind.Player, new DefHandle(1));
            _clock = new FakeClock();
            _clocks.Clocks[Actor] = _clock;
        }

        private static ActionFrameData Action(int invulnStart, int invulnEnd) => new ActionFrameData
        {
            actionEnd = 30,
            category = ActionCategory.Dodge,
            windows = new[] { new FrameWindowData { kind = WindowKind.Invulnerability, start = invulnStart, end = invulnEnd } },
        };

        private void Play(ActionId action)
        {
            _arbiter.Request(Actor, new ActionRequest(ActionCategory.Dodge, action, RequestSource.Input));
            _arbiter.Arbitrate();
            AdvanceTo(0);
        }

        private void AdvanceTo(int frame)
        {
            _clock.ReferenceFrame = frame;
            _arbiter.ReadClocks(_clocks);
        }

        [Test]
        public void DodgeInvuln2To18_FrameByFrame_MatchesF1()
        {
            Play(Dodge);

            for (int frame = 1; frame <= 19; frame++)
            {
                AdvanceTo(frame);
                bool expected = frame >= 2 && frame <= 18;
                Assert.AreEqual(expected, _arbiter.IsInvulnerable(Actor), "IsInvulnerable no quadro " + frame);
                Assert.AreEqual(expected, _arbiter.IsWindowActive(Actor, WindowKind.Invulnerability), "IsWindowActive no quadro " + frame);
            }
        }

        [Test]
        public void OneFrameInvuln_SkippedFrom4To7_IsInvulnerable()
        {
            Play(Blink);
            AdvanceTo(4);
            Assert.IsFalse(_arbiter.IsInvulnerable(Actor));

            AdvanceTo(7);

            Assert.IsTrue(_arbiter.IsInvulnerable(Actor));
        }

        [Test]
        public void OneFrameInvuln_StepAfterSkip_NoLongerInvulnerable()
        {
            Play(Blink);
            AdvanceTo(4);
            AdvanceTo(7);

            AdvanceTo(8);

            Assert.IsFalse(_arbiter.IsInvulnerable(Actor));
        }

        [Test]
        public void FrozenClock_UsesPointAtCurFrame()
        {
            Play(Blink);
            AdvanceTo(5);

            AdvanceTo(5);

            Assert.IsTrue(_arbiter.IsInvulnerable(Actor), "hit-stop no quadro 5 mantém a janela");
        }

        [Test]
        public void WindowAtFrameZero_DetectedOnSwitch()
        {
            var sheets = new FakeSheetTable().Add(Dodge, Action(0, 0));
            _arbiter = new FrameDataArbiter(new FakeLimits(), _registry, new FakeCommands(), sheets);
            _arbiter.OnSpawned(Actor, ActorKind.Player, new DefHandle(1));

            Play(Dodge);

            Assert.IsTrue(_arbiter.IsInvulnerable(Actor));
        }

        [Test]
        public void NoCurrentAction_NotInvulnerable()
        {
            AdvanceTo(3);

            Assert.IsFalse(_arbiter.IsInvulnerable(Actor));
        }

        [TestCase(5, 5, 4, 7, true)]
        [TestCase(5, 5, 5, 7, false)]
        [TestCase(5, 5, 3, 4, false)]
        [TestCase(2, 18, -1, 0, false)]
        [TestCase(0, 0, -1, 0, true)]
        [TestCase(5, 9, 6, 6, true)]
        [TestCase(5, 9, 10, 10, false)]
        public void IntervalPredicate_Table(int start, int end, int prev, int cur, bool expected)
        {
            Assert.AreEqual(expected, FrameDataArbiter.IntervalActive(start, end, prev, cur));
        }
    }
}
