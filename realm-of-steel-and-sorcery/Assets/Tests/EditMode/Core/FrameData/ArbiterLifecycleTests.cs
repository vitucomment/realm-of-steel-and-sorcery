using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Core.FrameData;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Core.FrameData
{
    /// <summary>frame-data-002: estado por slot nasce zerado, volta zerado e ignora geração antiga.</summary>
    public sealed class ArbiterLifecycleTests
    {
        private const int MaxActors = 8;

        private sealed class FakeLimits : IArenaLimits
        {
            public int MaxActors => ArbiterLifecycleTests.MaxActors;
            public int MaxActiveHitWindows => 16;
            public int MaxTargets => 8;
        }

        private sealed class FakeRegistry : IActorRegistry
        {
            private readonly Dictionary<int, int> _generationBySlot = new Dictionary<int, int>();
            public void Occupy(ActorId actor) => _generationBySlot[actor.Slot] = actor.Generation;
            public void Free(int slot) => _generationBySlot.Remove(slot);
            public ReadOnlySpan<int> ActiveSlots => ReadOnlySpan<int>.Empty;
            public bool IsAlive(ActorId actor) => _generationBySlot.TryGetValue(actor.Slot, out int g) && g == actor.Generation;
            public ActorKind GetKind(ActorId actor) => ActorKind.Enemy;
            public ActorId FromSlot(int slot) => new ActorId(slot, _generationBySlot.TryGetValue(slot, out int g) ? g : 0);
            public SpawnTicket RequestSpawn(in SpawnRequest request) => default;
            public void RequestRelease(ActorId actor) { }
        }

        private FakeRegistry _registry;
        private FrameDataArbiter _arbiter;

        [SetUp]
        public void SetUp()
        {
            _registry = new FakeRegistry();
            _arbiter = new FrameDataArbiter(new FakeLimits(), _registry);
        }

        private ActorId Spawn(int slot, int generation)
        {
            var actor = new ActorId(slot, generation);
            _registry.Occupy(actor);
            _arbiter.OnSpawned(actor, ActorKind.Enemy, new DefHandle(1));
            return actor;
        }

        private static void AssertZeroed(FrameDataArbiter arbiter, int slot)
        {
            ref ArbiterSlot s = ref arbiter.Slot(slot);
            Assert.AreEqual(CombatState.Free, s.State);
            Assert.AreEqual(ActionId.None, s.CurrentAction);
            Assert.IsFalse(s.Buffer.Valid);
            Assert.AreEqual(ForcedKind.None, s.ForcedNext.Kind);
            Assert.AreEqual(ForcedKind.None, s.ForcedNow.Kind);
            Assert.AreEqual(0, s.CurFrame);
        }

        private void Dirty(ActorId actor)
        {
            ref ArbiterSlot s = ref _arbiter.Slot(actor.Slot);
            s.State = CombatState.InAction;
            s.CurrentAction = new ActionId(3);
            s.CurFrame = 12;
            s.ForcedNow = new ForcedRequest(ForcedKind.HitReaction, new ActionId(5), 1);
            _arbiter.Request(actor, new ActionRequest(ActionCategory.LightAttack, ActionId.None, RequestSource.Input));
            _arbiter.RequestForced(actor, new ForcedRequest(ForcedKind.Death, new ActionId(9), 0));
        }

        [Test]
        public void OnSpawned_LeavesSlotFreeWithEmptyBufferAndForced()
        {
            // Act
            ActorId actor = Spawn(2, 1);

            // Assert
            AssertZeroed(_arbiter, 2);
            Assert.AreEqual(CombatState.Free, _arbiter.GetState(actor));
            Assert.AreEqual(ActionId.None, _arbiter.GetCurrentAction(actor));
        }

        [Test]
        public void OnReleased_ReturnsDirtySlotToZeroAndNextSpawnStartsClean()
        {
            // Arrange
            ActorId actor = Spawn(3, 1);
            Dirty(actor);
            Assert.IsTrue(_arbiter.Slot(3).Buffer.Valid);
            Assert.AreEqual(ForcedKind.Death, _arbiter.Slot(3).ForcedNext.Kind);

            // Act
            _arbiter.OnReleased(actor);
            _registry.Free(3);

            // Assert
            AssertZeroed(_arbiter, 3);
            Spawn(3, 2);
            AssertZeroed(_arbiter, 3);
        }

        [Test]
        public void SpawnAndRelease_DoNotAllocate()
        {
            // Arrange
            var actor = new ActorId(4, 1);
            _registry.Occupy(actor);
            _arbiter.OnSpawned(actor, ActorKind.Enemy, default);
            _arbiter.OnReleased(actor);

            // Act / Assert
            Assert.That(() => { _arbiter.OnSpawned(actor, ActorKind.Enemy, default); _arbiter.OnReleased(actor); }, Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void StaleGeneration_NeitherWritesNorReadsNewOccupant()
        {
            // Arrange
            ActorId old = Spawn(5, 1);
            _arbiter.OnReleased(old);
            _registry.Free(5);
            ActorId current = Spawn(5, 2);
            ref ArbiterSlot s = ref _arbiter.Slot(5);
            s.State = CombatState.InAction;
            s.CurrentAction = new ActionId(7);
            s.CurFrame = 20;

            // Act
            _arbiter.Request(old, new ActionRequest(ActionCategory.Dodge, ActionId.None, RequestSource.Ai));
            _arbiter.RequestForced(old, new ForcedRequest(ForcedKind.Death, new ActionId(9), 0));

            // Assert: o ocupante novo não muda, e o ID velho lê valores neutros.
            Assert.IsFalse(_arbiter.Slot(5).Buffer.Valid);
            Assert.AreEqual(ForcedKind.None, _arbiter.Slot(5).ForcedNext.Kind);
            Assert.AreEqual(CombatState.InAction, _arbiter.GetState(current));
            Assert.AreEqual(CombatState.Free, _arbiter.GetState(old));
            Assert.AreEqual(ActionId.None, _arbiter.GetCurrentAction(old));
            Assert.AreEqual(0, _arbiter.GetReferenceFrame(old));
            Assert.IsFalse(_arbiter.IsInvulnerable(old));
            Assert.AreEqual(0, _arbiter.GetSuperArmorLevel(old));
        }

        [Test]
        public void EnvironmentSlotZero_AlsoSpawnsFree()
        {
            // Act
            ActorId environment = Spawn(0, 1);

            // Assert
            AssertZeroed(_arbiter, 0);
            Assert.AreEqual(CombatState.Free, _arbiter.GetState(environment));
        }

        [Test]
        public void ReleasingFreeSlot_DoesNotThrowNorAllocate()
        {
            // Arrange
            var never = new ActorId(6, 1);
            _arbiter.OnReleased(never);

            // Act / Assert
            Assert.DoesNotThrow(() => _arbiter.OnReleased(never));
            Assert.That(() => { _arbiter.OnReleased(never); }, Is.Not.AllocatingGCMemory());
            AssertZeroed(_arbiter, 6);
        }

        [Test]
        public void ForcedRequest_KeepsHighestPriorityOfTheStep()
        {
            // Arrange
            ActorId actor = Spawn(1, 1);

            // Act
            _arbiter.RequestForced(actor, new ForcedRequest(ForcedKind.PostureBreak, new ActionId(2), 0));
            _arbiter.RequestForced(actor, new ForcedRequest(ForcedKind.HitReaction, new ActionId(3), 2));

            // Assert
            Assert.AreEqual(ForcedKind.PostureBreak, _arbiter.Slot(1).ForcedNext.Kind);
        }
    }
}
