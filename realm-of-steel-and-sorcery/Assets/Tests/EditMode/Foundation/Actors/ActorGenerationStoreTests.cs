using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>Story atores/009. Identidades persistentes entre arenas.</summary>
    public class ActorGenerationStoreTests
    {
        private static ActorRegistry Populate(ActorGenerationStore store, int capacity)
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(capacity, log, store);
            log.Spawn(registry, ActorKind.Player);
            for (int slot = 2; slot < capacity; slot++) log.Spawn(registry);
            registry.ApplyPending();
            return registry;
        }

        private static ActorId[] Snapshot(ActorRegistry registry) =>
            new[] { registry.FromSlot(0), registry.FromSlot(1), registry.FromSlot(2) };

        [Test]
        public void ReloadWithGrowth_IncrementsExistingSlotsAndStartsNewSlots()
        {
            var store = new ActorGenerationStore();
            ActorId[] initial = Snapshot(Populate(store, 3));

            ActorRegistry second = Populate(store, 3);
            ActorId[] reloaded = Snapshot(second);
            for (int slot = 0; slot < 3; slot++)
            {
                Assert.AreEqual(slot, initial[slot].Slot);
                Assert.Greater(reloaded[slot].Generation, initial[slot].Generation);
                Assert.IsFalse(second.IsAlive(initial[slot]));
            }

            ActorRegistry expanded = Populate(store, 5);
            for (int slot = 0; slot < 3; slot++)
            {
                Assert.Greater(expanded.FromSlot(slot).Generation, reloaded[slot].Generation);
                Assert.IsFalse(expanded.IsAlive(initial[slot]));
                Assert.IsFalse(expanded.IsAlive(reloaded[slot]));
            }
            for (int slot = 3; slot < 5; slot++)
            {
                Assert.GreaterOrEqual(expanded.FromSlot(slot).Generation, 1);
                Assert.IsTrue(expanded.IsAlive(expanded.FromSlot(slot)));
            }
        }

        [Test]
        public void SmallerArena_DoesNotResetUnusedSlotsOrRewriteOldIdentities()
        {
            var store = new ActorGenerationStore();
            ActorRegistry first = Populate(store, 5);
            ActorId original = first.FromSlot(4);

            Populate(store, 3);
            ActorRegistry last = Populate(store, 5);

            Assert.AreEqual(original, first.FromSlot(4));
            Assert.Greater(last.FromSlot(4).Generation, original.Generation);
            Assert.IsFalse(last.IsAlive(original));
        }

        [Test]
        public void IndependentStores_StartAtSameGenerations()
        {
            var store = new ActorGenerationStore();
            ActorId[] initial = Snapshot(Populate(store, 3));
            Populate(store, 3);

            ActorId[] independent = Snapshot(Populate(new ActorGenerationStore(), 3));

            CollectionAssert.AreEqual(initial, independent);
        }

        [Test]
        public void ExhaustedGeneration_ReportsAndRefusesWithoutWrapping()
        {
            var log = new ActorTestLog();
            var store = new ActorGenerationStore();
            var registry = new ActorRegistry(3, log, store);
            const System.Reflection.BindingFlags flags =
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            var field = typeof(ActorGenerationStore).GetField("_values", flags);
            Assert.IsNotNull(field);
            var generations = (int[])field.GetValue(store);
            generations[2] = int.MaxValue;

            log.Spawn(registry);
            registry.ApplyPending();

            CollectionAssert.AreEqual(new[] { ActorDiagnostics.GenerationExhausted }, log.Codes);
            CollectionAssert.AreEqual(new[] { ActorId.None }, log.Actors);
            Assert.AreEqual(ActorId.None, registry.FromSlot(2));
            Assert.AreEqual(int.MaxValue, generations[2]);
            CollectionAssert.AreEqual(new[] { 0 }, registry.ActiveSlots.ToArray());
        }
    }
}
