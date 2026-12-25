using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>Resolução dos pedidos aceitos e recusados (atores 005 e 006, ADR-009 §1).</summary>
    public class ActorRegistrySpawnResultTests
    {
        private static SpawnRequest Request(ActorKind kind, ISpawnResultSink sink) =>
            new SpawnRequest(kind, new DefHandle(1), FactionId.Enemy, sink);

        private sealed class RecordingSink : ISpawnResultSink
        {
            private readonly ActorRegistry _registry;
            private readonly List<SpawnTicket> _order;
            public readonly List<ActorId> Actors = new List<ActorId>();
            public readonly List<bool> Alive = new List<bool>();

            public RecordingSink(ActorRegistry registry, List<SpawnTicket> order)
            {
                _registry = registry;
                _order = order;
            }

            public void OnSpawnResolved(SpawnTicket ticket, ActorId actor)
            {
                _order.Add(ticket);
                Actors.Add(actor);
                Alive.Add(_registry.IsAlive(actor));
            }
        }

        [Test]
        public void InterleavedSinks_ReceiveLiveActorsOnceInRequestOrderDuringApply()
        {
            var diagnostics = new ActorTestLog();
            var registry = new ActorRegistry(4, diagnostics);
            var order = new List<SpawnTicket>();
            var first = new RecordingSink(registry, order);
            var second = new RecordingSink(registry, order);
            var a = registry.RequestSpawn(Request(ActorKind.Enemy, first));
            var b = registry.RequestSpawn(Request(ActorKind.Player, second));
            var c = registry.RequestSpawn(Request(ActorKind.Boss, first));
            Assert.IsEmpty(order);

            registry.ApplyPending();

            CollectionAssert.AreEqual(new[] { a, b, c }, order);
            CollectionAssert.AreEqual(new[] { registry.FromSlot(2), registry.FromSlot(3) }, first.Actors);
            CollectionAssert.AreEqual(new[] { registry.FromSlot(1) }, second.Actors);
            CollectionAssert.AreEqual(new[] { true, true }, first.Alive);
            CollectionAssert.AreEqual(new[] { true }, second.Alive);
            registry.ApplyPending();
            Assert.AreEqual(3, order.Count);
            Assert.IsEmpty(diagnostics.Codes);
        }

        [Test]
        public void MissingSink_ReportsOnceWithoutOccupyingSlotOrInterruptingBatch()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(3, log);
            registry.RequestSpawn(Request(ActorKind.Enemy, null));
            var next = registry.RequestSpawn(Request(ActorKind.Boss, log));

            Assert.DoesNotThrow(registry.ApplyPending);

            CollectionAssert.AreEqual(new[] { ActorDiagnostics.SpawnMissingSink }, log.Codes);
            CollectionAssert.AreEqual(new[] { next }, log.Tickets);
            CollectionAssert.AreEqual(new[] { registry.FromSlot(2) }, log.Actors);
            Assert.AreEqual(ActorKind.Boss, registry.GetKind(log.Actors[0]));
        }

        [Test]
        public void FullRegistry_RefusesBothTicketsWithoutMutationAndReusesReleasedSlotNextBatch()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(4, log);
            registry.RequestSpawn(Request(ActorKind.Player, log));
            registry.RequestSpawn(Request(ActorKind.Enemy, log));
            registry.RequestSpawn(Request(ActorKind.Enemy, log));
            registry.ApplyPending();
            int[] slots = registry.ActiveSlots.ToArray();
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3 }, slots);
            var before = System.Array.ConvertAll(slots, registry.FromSlot);
            log.Actors.Clear();
            log.Tickets.Clear();

            var first = registry.RequestSpawn(Request(ActorKind.Enemy, log));
            var second = registry.RequestSpawn(Request(ActorKind.Enemy, log));
            registry.ApplyPending();

            CollectionAssert.AreEqual(new[] { first, second }, log.Tickets);
            CollectionAssert.AreEqual(new[] { ActorId.None, ActorId.None }, log.Actors);
            CollectionAssert.AreEqual(new[] { ActorDiagnostics.SpawnRefusedMaxActors,
                ActorDiagnostics.SpawnRefusedMaxActors }, log.Codes);
            CollectionAssert.AreEqual(slots, registry.ActiveSlots.ToArray());
            CollectionAssert.AreEqual(before, System.Array.ConvertAll(slots, registry.FromSlot));

            registry.RequestRelease(before[3]);
            var next = registry.RequestSpawn(Request(ActorKind.Enemy, log));
            registry.ApplyPending();

            Assert.AreEqual(second.Value + 1, next.Value);
            CollectionAssert.AreEqual(new[] { first, second, next }, log.Tickets);
            Assert.AreEqual(new ActorId(3, before[3].Generation + 1), log.Actors[2]);
            Assert.IsTrue(registry.IsAlive(log.Actors[2]));
            Assert.AreEqual(2, log.Codes.Count);
        }

        [Test]
        public void PlayerAlreadyAlive_RefusesDuplicateDespiteFreeSlotsAndPreservesPlayer()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(4, log);
            var original = registry.RequestSpawn(Request(ActorKind.Player, log));
            registry.ApplyPending();
            ActorId player = registry.FromSlot(1);

            var duplicate = registry.RequestSpawn(Request(ActorKind.Player, log));
            registry.ApplyPending();

            CollectionAssert.AreEqual(new[] { original, duplicate }, log.Tickets);
            CollectionAssert.AreEqual(new[] { player, ActorId.None }, log.Actors);
            CollectionAssert.AreEqual(new[] { ActorDiagnostics.SpawnRefusedPlayerSlotTaken }, log.Codes);
            CollectionAssert.AreEqual(new[] { 0, 1 }, registry.ActiveSlots.ToArray());
            Assert.AreEqual(player, registry.FromSlot(1));
        }

        [TestCase(ActorKind.Enemy)]
        [TestCase(ActorKind.Boss)]
        public void OnlyReservedSlots_RefusesNonPlayerThenAcceptsPlayerInSameBatch(ActorKind kind)
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(2, log);
            var refused = registry.RequestSpawn(Request(kind, log));
            var accepted = registry.RequestSpawn(Request(ActorKind.Player, log));

            registry.ApplyPending();

            Assert.AreEqual(refused.Value + 1, accepted.Value);
            CollectionAssert.AreEqual(new[] { refused, accepted }, log.Tickets);
            CollectionAssert.AreEqual(new[] { ActorId.None, registry.FromSlot(1) }, log.Actors);
            Assert.IsTrue(registry.IsAlive(log.Actors[1]));
            CollectionAssert.AreEqual(new[] { ActorDiagnostics.SpawnRefusedMaxActors }, log.Codes);
        }

        [Test]
        public void EnvironmentRequest_ReportsInvalidKindAndKeepsOriginalEnvironment()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(3, log);
            ActorId environment = registry.FromSlot(0);

            var ticket = registry.RequestSpawn(Request(ActorKind.Environment, log));
            registry.ApplyPending();

            CollectionAssert.AreEqual(new[] { ticket }, log.Tickets);
            CollectionAssert.AreEqual(new[] { ActorId.None }, log.Actors);
            CollectionAssert.AreEqual(new[] { ActorDiagnostics.SpawnInvalidKind }, log.Codes);
            Assert.AreEqual(environment, registry.FromSlot(0));
            CollectionAssert.AreEqual(new[] { 0 }, registry.ActiveSlots.ToArray());
        }
    }
}
