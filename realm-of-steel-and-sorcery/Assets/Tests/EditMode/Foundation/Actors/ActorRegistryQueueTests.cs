using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>Story atores/004. Fronteira, ordem e esvaziamento da fila.</summary>
    public class ActorRegistryQueueTests
    {
        private sealed class FollowUp : ISpawnResultSink
        {
            internal ActorRegistry Registry;
            internal ActorTestLog Log;

            public void OnSpawnResolved(SpawnTicket ticket, ActorId actor)
            {
                CollectionAssert.AreEqual(new[] { 0, 2 }, Registry.ActiveSlots.ToArray());
                Registry.RequestRelease(actor);
                Log.Spawn(Registry);
                Assert.Throws<System.InvalidOperationException>(() => Registry.ApplyPending());
            }
        }

        [Test]
        public void SinkRequests_WaitUntilNextApplication()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(3, log);
            var sink = new FollowUp { Registry = registry, Log = log };
            registry.RequestSpawn(new SpawnRequest(ActorKind.Enemy, new DefHandle(1), FactionId.Enemy, sink));

            registry.ApplyPending();
            Assert.IsEmpty(log.Actors);
            Assert.AreEqual(new ActorId(2, 1), registry.FromSlot(2));

            registry.ApplyPending();
            CollectionAssert.AreEqual(new[] { new ActorId(2, 2) }, log.Actors);
        }

        [Test]
        public void RefusalReserve_ExhaustionReportsAndResolvesImmediately()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(2, log);
            for (int i = 0; i < 4; i++) log.Spawn(registry);
            SpawnTicket overflow = log.Spawn(registry);
            CollectionAssert.AreEqual(new[] { overflow }, log.Tickets);
            CollectionAssert.AreEqual(new[] { ActorId.None }, log.Actors);
            Assert.AreEqual(3, log.Codes.Count);
            Assert.AreEqual(ActorDiagnostics.SpawnQueueFull, log.Codes[2]);

            registry.ApplyPending();

            Assert.AreEqual(5, log.Tickets.Count);
            Assert.AreEqual(overflow.Value + 1, log.Spawn(registry).Value);
        }

        private sealed class BrokenSink : ISpawnResultSink
        {
            public void OnSpawnResolved(SpawnTicket ticket, ActorId actor) =>
                throw new System.InvalidOperationException("falha no consumidor");
        }

        [Test]
        public void ThrowingSink_DoesNotDiscardLaterTickets()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(4, log);
            registry.RequestSpawn(new SpawnRequest(ActorKind.Enemy, new DefHandle(1), FactionId.Enemy, new BrokenSink()));
            SpawnTicket second = log.Spawn(registry);

            Assert.Throws<System.InvalidOperationException>(() => registry.ApplyPending());
            registry.ApplyPending();

            CollectionAssert.AreEqual(new[] { second }, log.Tickets);
            CollectionAssert.AreEqual(new[] { new ActorId(3, 1) }, log.Actors);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ApplyPending_ReleasesFirstThenSpawnsInTicketOrderExactlyOnce(bool spawnFirst)
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(5, log);
            log.Spawn(registry, ActorKind.Player);
            log.Spawn(registry);
            log.Spawn(registry);
            registry.ApplyPending();
            ActorId player = registry.FromSlot(1);
            ActorId a = registry.FromSlot(2);
            ActorId b = registry.FromSlot(3);
            int[] before = registry.ActiveSlots.ToArray();

            if (!spawnFirst) registry.RequestRelease(a);
            SpawnTicket first = log.Spawn(registry);
            SpawnTicket second = log.Spawn(registry);
            if (spawnFirst) registry.RequestRelease(a);
            Assert.IsTrue(registry.IsAlive(a));
            Assert.AreEqual(a, registry.FromSlot(2));
            Assert.AreEqual(b, registry.FromSlot(3));
            Assert.AreEqual(player, registry.FromSlot(1));
            Assert.AreEqual(ActorId.None, registry.FromSlot(4));
            CollectionAssert.AreEqual(before, registry.ActiveSlots.ToArray());

            registry.ApplyPending();
            Assert.IsFalse(registry.IsAlive(a));
            Assert.AreEqual(first.Value + 1, second.Value);
            Assert.AreEqual(first, log.Tickets[3]);
            Assert.AreEqual(second, log.Tickets[4]);
            Assert.AreEqual(new ActorId(2, a.Generation + 1), log.Actors[3]);
            Assert.AreEqual(4, log.Actors[4].Slot);

            registry.ApplyPending();
            Assert.AreEqual(5, log.Tickets.Count);
            Assert.AreEqual(log.Actors[3], registry.FromSlot(2));
            Assert.AreEqual(log.Actors[4], registry.FromSlot(4));
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, registry.ActiveSlots.ToArray());
            Assert.IsEmpty(log.Codes);
        }

        [Test]
        public void Release_DeadAndStaleIdsReportWithoutTouchingReplacement()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(3, log);
            log.Spawn(registry);
            registry.ApplyPending();
            ActorId old = registry.FromSlot(2);
            registry.RequestRelease(old);
            registry.ApplyPending();

            registry.RequestRelease(old);
            registry.ApplyPending();
            Assert.AreEqual(1, log.Codes.Count);
            Assert.AreEqual(ActorId.None, registry.FromSlot(2));

            log.Spawn(registry);
            registry.ApplyPending();
            ActorId replacement = registry.FromSlot(2);
            registry.RequestRelease(old);
            registry.ApplyPending();
            Assert.AreEqual(2, log.Codes.Count);
            Assert.IsTrue(registry.IsAlive(replacement));
            Assert.AreNotEqual(old, replacement);
        }

        [Test]
        public void Release_EnvironmentReportsAndKeepsOriginalId()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(3, log);
            ActorId environment = registry.FromSlot(0);

            registry.RequestRelease(environment);
            registry.ApplyPending();

            Assert.AreEqual(1, log.Codes.Count);
            Assert.AreEqual(environment, registry.FromSlot(0));
        }

        [Test]
        public void FullQueue_ReportsImmediatelyAndResolvesExtraTicketOnApply()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(3, log);
            log.Spawn(registry, ActorKind.Player);
            log.Spawn(registry);
            SpawnTicket last = log.Spawn(registry);
            Assert.IsEmpty(log.Codes);

            SpawnTicket extra = log.Spawn(registry);
            Assert.AreEqual(last.Value + 1, extra.Value);
            CollectionAssert.AreEqual(new[] { ActorDiagnostics.SpawnQueueFull }, log.Codes);
            Assert.IsEmpty(log.Tickets);

            registry.ApplyPending();
            Assert.AreEqual(4, log.Tickets.Count);
            Assert.Contains(extra, log.Tickets);
            Assert.AreEqual(ActorId.None, log.Actors[log.Tickets.IndexOf(extra)]);
            registry.ApplyPending();
            Assert.AreEqual(4, log.Tickets.Count);
        }
    }
}
