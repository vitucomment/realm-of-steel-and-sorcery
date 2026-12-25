using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>Story atores/003. O conjunto de vivos muda somente na aplicação.</summary>
    public class ActorRegistryActiveSlotsTests
    {
        [Test]
        public void ReleaseAndRefillMiddleSlot_KeepLiveSlotsSorted()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(5, log);
            CollectionAssert.AreEqual(new[] { 0 }, registry.ActiveSlots.ToArray());
            log.Spawn(registry);
            log.Spawn(registry, ActorKind.Player);
            log.Spawn(registry);
            log.Spawn(registry, ActorKind.Boss);
            registry.ApplyPending();
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, registry.ActiveSlots.ToArray());

            registry.RequestRelease(registry.FromSlot(2));
            registry.ApplyPending();
            CollectionAssert.AreEqual(new[] { 0, 1, 3, 4 }, registry.ActiveSlots.ToArray());

            log.Spawn(registry);
            registry.ApplyPending();
            Assert.AreEqual(2, log.Actors[4].Slot);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, registry.ActiveSlots.ToArray());
        }

        [Test]
        public void PendingRequests_LeavePreviousSpanAndFreshReadUnchanged()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(5, log);
            log.Spawn(registry);
            registry.ApplyPending();
            var span = registry.ActiveSlots;
            int[] snapshot = span.ToArray();

            registry.RequestRelease(registry.FromSlot(2));
            log.Spawn(registry, ActorKind.Player);
            log.Spawn(registry);

            CollectionAssert.AreEqual(snapshot, span.ToArray());
            CollectionAssert.AreEqual(snapshot, registry.ActiveSlots.ToArray());
        }
    }
}
