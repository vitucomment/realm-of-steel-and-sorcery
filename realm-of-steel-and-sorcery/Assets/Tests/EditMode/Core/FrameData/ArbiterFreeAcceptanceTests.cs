using NUnit.Framework;
using Realm.Core.FrameData;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using Realm.Tests.EditMode.Core.FrameData.Fakes;

namespace Realm.Tests.EditMode.Core.FrameData
{
    /// <summary>frame-data-004: em Livre o pedido sai na etapa 2 e o fim natural volta a Livre (ADR-009 §3–4).</summary>
    public sealed class ArbiterFreeAcceptanceTests
    {
        private static readonly ActorId Actor = new ActorId(1, 1);
        private static readonly ActionId Slash = new ActionId(10);
        private static readonly ActionId Heavy = new ActionId(11);

        private FakeRegistry _registry;
        private FakeCommands _commands;
        private FrameDataArbiter _arbiter;

        [SetUp]
        public void SetUp()
        {
            _registry = new FakeRegistry();
            _commands = new FakeCommands();
            _arbiter = new FrameDataArbiter(new FakeLimits(), _registry, _commands);
            _registry.Occupy(Actor);
            _arbiter.OnSpawned(Actor, ActorKind.Enemy, new DefHandle(1));
        }

        private void Request(ActionId action) =>
            _arbiter.Request(Actor, new ActionRequest(ActionCategory.LightAttack, action, RequestSource.Input));

        private void Finish(ActionId action) =>
            _arbiter.OnActionsFinished(new[] { new ActionFinished(Actor, action) });

        [Test]
        public void FreeWithValidRequest_PlaysSameStepAndClearsBuffer()
        {
            Request(Slash);

            _arbiter.Arbitrate();

            CollectionAssert.AreEqual(new[] { (Actor, Slash, false) }, _commands.Calls);
            Assert.AreEqual(CombatState.InAction, _arbiter.GetState(Actor));
            Assert.AreEqual(Slash, _arbiter.GetCurrentAction(Actor));
            Assert.IsFalse(_arbiter.Slot(Actor.Slot).Buffer.Valid);
        }

        [Test]
        public void FinishedCurrentAction_ReturnsToFreeAndPendingLeavesNextStage2()
        {
            Request(Slash);
            _arbiter.Arbitrate();
            Request(Heavy);
            _arbiter.Arbitrate();
            Assert.AreEqual(1, _commands.Calls.Count, "em EmAcao o pedido espera");

            Finish(Slash);
            Assert.AreEqual(CombatState.Free, _arbiter.GetState(Actor));
            _arbiter.Arbitrate();

            Assert.AreEqual(2, _commands.Calls.Count);
            Assert.AreEqual(Heavy, _commands.Calls[1].action);
            Assert.AreEqual(Heavy, _arbiter.GetCurrentAction(Actor));
        }

        [Test]
        public void FinishedOtherAction_ChangesNothing()
        {
            Request(Slash);
            _arbiter.Arbitrate();

            Finish(Heavy);

            Assert.AreEqual(CombatState.InAction, _arbiter.GetState(Actor));
            Assert.AreEqual(Slash, _arbiter.GetCurrentAction(Actor));
        }

        [Test]
        public void ActionEndsInStepRequestArrives_RequestAcceptedNextStage2()
        {
            Request(Slash);
            _arbiter.Arbitrate();

            Request(Heavy);
            Finish(Slash);
            _arbiter.Arbitrate();

            Assert.AreEqual(Heavy, _arbiter.GetCurrentAction(Actor));
        }

        [Test]
        public void RejectedPlay_StaysFreeAndClearsBuffer()
        {
            _commands.Result = PlayResult.UnknownAction;
            Request(Slash);

            _arbiter.Arbitrate();

            Assert.AreEqual(CombatState.Free, _arbiter.GetState(Actor));
            Assert.IsFalse(_arbiter.Slot(Actor.Slot).Buffer.Valid);
        }

        [Test]
        public void ArbitrationStep_RunsInStage2()
        {
            var step = new ArbitrationStep(_arbiter);
            Request(Slash);

            step.Step(default);

            Assert.AreEqual(SimStage.Arbitration, step.Stage);
            Assert.AreEqual(Slash, _arbiter.GetCurrentAction(Actor));
        }
    }
}
