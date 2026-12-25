using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>atores-018. A facção pertence ao ator identificado por slot e geração.</summary>
    public sealed class ActorRegistryFactionTests
    {
        private static SpawnRequest Request(ActorKind kind, FactionId faction, ActorTestLog log) =>
            new SpawnRequest(kind, new DefHandle(1), faction, log);

        [Test]
        public void PendingAndReusedSlots_ExposeOnlyCurrentOccupantFaction()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(4, log);
            IFactionQuery query = registry;
            Assert.AreEqual(FactionId.Neutral, query.GetFaction(registry.FromSlot(0)));
            registry.RequestSpawn(Request(ActorKind.Player, FactionId.Player, log));
            registry.RequestSpawn(Request(ActorKind.Enemy, FactionId.Enemy, log));
            Assert.AreEqual(FactionId.Neutral, query.GetFaction(new ActorId(2, 1)));

            registry.ApplyPending();
            ActorId player = log.Actors[0];
            ActorId enemy = log.Actors[1];
            Assert.AreEqual(FactionId.Player, query.GetFaction(player));
            Assert.AreEqual(FactionId.Enemy, query.GetFaction(enemy));

            // A morte pertence ao combate. Enquanto não houver liberação, o registro mantém a facção.
            registry.ApplyPending();
            Assert.AreEqual(FactionId.Enemy, query.GetFaction(enemy));
            registry.RequestRelease(enemy);
            Assert.AreEqual(FactionId.Enemy, query.GetFaction(enemy));
            registry.ApplyPending();
            Assert.AreEqual(FactionId.Neutral, query.GetFaction(enemy));

            registry.RequestSpawn(Request(ActorKind.Enemy, FactionId.Player, log));
            registry.ApplyPending();

            ActorId replacement = log.Actors[2];
            Assert.AreEqual(new ActorId(enemy.Slot, enemy.Generation + 1), replacement);
            Assert.AreEqual(FactionId.Neutral, query.GetFaction(enemy));
            Assert.AreEqual(FactionId.Player, query.GetFaction(replacement));
            Assert.IsEmpty(log.Codes);
        }

        [Test]
        public void InvalidIdsAndFreeSlot_ReturnNeutralSilently()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(4, log);
            IFactionQuery query = registry;
            log.Spawn(registry);
            registry.ApplyPending();
            var invalid = new[]
            {
                ActorId.None, default(ActorId), new ActorId(-2, 1), new ActorId(3, 1),
                new ActorId(4, 1), new ActorId(int.MaxValue, 1),
                new ActorId(2, log.Actors[0].Generation + 1)
            };

            foreach (ActorId id in invalid)
                Assert.AreEqual(FactionId.Neutral, query.GetFaction(id));
            Assert.IsEmpty(log.Codes);
        }

        [Test]
        public void RefusedEnemy_LeavesEveryOccupiedFactionUnchanged()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(3, log);
            IFactionQuery query = registry;
            registry.RequestSpawn(Request(ActorKind.Player, FactionId.Player, log));
            registry.RequestSpawn(Request(ActorKind.Enemy, FactionId.Enemy, log));
            registry.ApplyPending();

            registry.RequestSpawn(Request(ActorKind.Enemy, FactionId.Player, log));
            registry.ApplyPending();

            Assert.AreEqual(ActorId.None, log.Actors[2]);
            Assert.AreEqual(FactionId.Neutral, query.GetFaction(log.Actors[2]));
            Assert.AreEqual(FactionId.Neutral, query.GetFaction(registry.FromSlot(0)));
            Assert.AreEqual(FactionId.Player, query.GetFaction(log.Actors[0]));
            Assert.AreEqual(FactionId.Enemy, query.GetFaction(log.Actors[1]));
            CollectionAssert.AreEqual(new[] { ActorDiagnostics.SpawnRefusedMaxActors }, log.Codes);
        }

        [Test]
        public void LiveAndInvalidQueries_AllocateNothing()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(3, log);
            IFactionQuery query = registry;
            log.Spawn(registry);
            registry.ApplyPending();
            ActorId live = log.Actors[0];
            _ = query.GetFaction(live);
            _ = query.GetFaction(ActorId.None);

            Assert.That(() =>
            {
                _ = query.GetFaction(live);
                _ = query.GetFaction(ActorId.None);
            }, Is.Not.AllocatingGCMemory());
            Assert.IsEmpty(log.Codes);
        }
    }
}
