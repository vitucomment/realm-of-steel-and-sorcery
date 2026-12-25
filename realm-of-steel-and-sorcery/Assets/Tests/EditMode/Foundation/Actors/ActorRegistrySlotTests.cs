using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>
    /// Story atores/001: slot 0 é o ambiente desde a construção; o nascimento de <c>Player</c> sempre recebe o
    /// slot 1 e <c>Enemy</c>/<c>Boss</c> nunca recebem o 0 nem o 1 (ADR-009 §1, Implementation Guideline 3).
    /// </summary>
    public class ActorRegistrySlotTests
    {
        private const int MaxActors = 8;

        private static SpawnRequest Request(ActorKind kind) =>
            new SpawnRequest(kind, new DefHandle(1), FactionId.Enemy, sink: null);

        [TestCase(-1)]
        [TestCase(0)]
        [TestCase(1)]
        public void BelowReservedCapacity_Throws(int capacity)
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => new ActorRegistry(capacity));
        }

        [Test]
        public void OnlyReservedSlots_EnemyAndBossCannotSpawn()
        {
            var registry = new ActorRegistry(2);
            registry.RequestSpawn(Request(ActorKind.Enemy));
            registry.RequestSpawn(Request(ActorKind.Boss));

            registry.ApplyPending();

            CollectionAssert.AreEqual(new[] { 0 }, registry.ActiveSlots.ToArray());
            Assert.AreEqual(ActorId.None, registry.FromSlot(1));
        }

        [Test]
        public void GetKind_EmptySlotOrNone_Throws()
        {
            var registry = new ActorRegistry(MaxActors);

            Assert.Throws<System.ArgumentException>(() => registry.GetKind(new ActorId(2, 1)));
            Assert.Throws<System.ArgumentException>(() => registry.GetKind(ActorId.None));
        }

        [Test]
        public void EnvironmentRequest_PreservesOriginalAndConsumesNoSlot()
        {
            var registry = new ActorRegistry(MaxActors);
            ActorId original = registry.FromSlot(0);
            registry.RequestSpawn(Request(ActorKind.Environment));

            registry.ApplyPending();

            Assert.AreEqual(original, registry.FromSlot(0));
            Assert.AreEqual(ActorKind.Environment, registry.GetKind(original));
            CollectionAssert.AreEqual(new[] { 0 }, registry.ActiveSlots.ToArray());
        }

        [Test]
        public void TwoPlayersInOneBatch_OnlyOneGenerationIsAssigned()
        {
            var registry = new ActorRegistry(MaxActors);
            registry.RequestSpawn(Request(ActorKind.Player));
            registry.RequestSpawn(Request(ActorKind.Player));

            registry.ApplyPending();

            Assert.AreEqual(new ActorId(1, 1), registry.FromSlot(1));
            Assert.AreEqual(ActorKind.Player, registry.GetKind(registry.FromSlot(1)));
            CollectionAssert.AreEqual(new[] { 0, 1 }, registry.ActiveSlots.ToArray());
        }

        [Test]
        public void NewRegistry_Slot0IsAliveEnvironmentWithGenerationAtLeastOne()
        {
            // Arrange
            var registry = new ActorRegistry(MaxActors);

            // Act
            ActorId environment = registry.FromSlot(0);
            bool alive = registry.IsAlive(environment);
            ActorKind kind = registry.GetKind(environment);
            int[] active = registry.ActiveSlots.ToArray();

            // Assert
            Assert.IsTrue(alive);
            Assert.AreEqual(ActorKind.Environment, kind);
            Assert.AreEqual(0, environment.Slot);
            Assert.GreaterOrEqual(environment.Generation, 1);
            CollectionAssert.AreEqual(new[] { 0 }, active);
        }

        [Test]
        public void DefaultActorId_IsNotTheEnvironment()
        {
            // Arrange
            var registry = new ActorRegistry(MaxActors);

            // Act
            bool alive = registry.IsAlive(default(ActorId));

            // Assert
            Assert.IsFalse(alive);
            Assert.AreNotEqual(default(ActorId), registry.FromSlot(0));
        }

        [Test]
        public void EnemyBossPlayerAppliedTogether_PlayerGetsSlot1AndEnemyBossGet2And3()
        {
            // Arrange
            var registry = new ActorRegistry(MaxActors);
            registry.RequestSpawn(Request(ActorKind.Enemy));
            registry.RequestSpawn(Request(ActorKind.Boss));
            registry.RequestSpawn(Request(ActorKind.Player));

            // Act
            registry.ApplyPending();

            // Assert
            Assert.AreEqual(ActorKind.Player, registry.GetKind(registry.FromSlot(1)));
            Assert.AreEqual(ActorKind.Enemy, registry.GetKind(registry.FromSlot(2)));
            Assert.AreEqual(ActorKind.Boss, registry.GetKind(registry.FromSlot(3)));
            Assert.AreEqual(ActorKind.Environment, registry.GetKind(registry.FromSlot(0)));
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, registry.ActiveSlots.ToArray());
        }

        [Test]
        public void SecondPlayerWithSlot1Occupied_DoesNotOccupySlotNorChangePlayer()
        {
            // Arrange
            var registry = new ActorRegistry(MaxActors);
            registry.RequestSpawn(Request(ActorKind.Player));
            registry.ApplyPending();
            ActorId playerBefore = registry.FromSlot(1);
            int[] activeBefore = registry.ActiveSlots.ToArray();
            registry.RequestSpawn(Request(ActorKind.Player));

            // Act
            registry.ApplyPending();

            // Assert
            Assert.AreEqual(playerBefore, registry.FromSlot(1));
            Assert.AreEqual(ActorKind.Player, registry.GetKind(registry.FromSlot(1)));
            CollectionAssert.AreEqual(activeBefore, registry.ActiveSlots.ToArray());
        }

        [Test]
        public void OnlyEnemiesRequested_Slot1StaysFree()
        {
            // Arrange
            var registry = new ActorRegistry(MaxActors);
            registry.RequestSpawn(Request(ActorKind.Enemy));
            registry.RequestSpawn(Request(ActorKind.Enemy));

            // Act
            registry.ApplyPending();

            // Assert
            Assert.AreEqual(ActorId.None, registry.FromSlot(1));
            CollectionAssert.AreEqual(new[] { 0, 2, 3 }, registry.ActiveSlots.ToArray());
        }

        [Test]
        public void EnemiesAndBossesFillingRegistry_NeverGetSlot0Or1()
        {
            // Arrange
            var registry = new ActorRegistry(MaxActors);
            for (int i = 0; i < MaxActors; i++)
                registry.RequestSpawn(Request(i % 2 == 0 ? ActorKind.Enemy : ActorKind.Boss));

            // Act
            registry.ApplyPending();

            // Assert
            Assert.AreEqual(ActorKind.Environment, registry.GetKind(registry.FromSlot(0)));
            Assert.AreEqual(ActorId.None, registry.FromSlot(1));
            for (int slot = ActorRegistry.FirstNonPlayerSlot; slot < MaxActors; slot++)
                Assert.AreNotEqual(ActorKind.Player, registry.GetKind(registry.FromSlot(slot)));
        }
    }
}
