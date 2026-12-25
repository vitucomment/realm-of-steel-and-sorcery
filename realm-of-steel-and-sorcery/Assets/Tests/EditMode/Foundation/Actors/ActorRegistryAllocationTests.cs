using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>atores-011. A medição inclui a fila cheia e os caminhos de recusa e diagnóstico.</summary>
    public sealed class ActorRegistryAllocationTests
    {
        private const int Capacity = 4;
        private const int Cycles = 1000;

        private sealed class Probe : IActorLifecycleParticipant, ISpawnResultSink, IDiagnosticSink
        {
            public int Spawned, Released, Accepted, Refused, Full, Stale, LiveVisits;

            public void OnSpawned(ActorId actor, ActorKind kind, DefHandle archetype) => Spawned++;
            public void OnReleased(ActorId actor) => Released++;

            public void OnSpawnResolved(SpawnTicket ticket, ActorId actor)
            {
                if (actor == ActorId.None)
                    Refused++;
                else
                    Accepted++;
            }

            public void Report(DiagnosticCode code, ActorId actor, int detail)
            {
                if (code == ActorDiagnostics.SpawnRefusedMaxActors)
                    Full++;
                if (code == ActorDiagnostics.ReleaseInvalid)
                    Stale++;
            }
        }

        private static void Cycle(ActorRegistry registry, Probe probe, in SpawnRequest request, ActorId stale)
        {
            for (int i = 0; i < Capacity; i++)
                registry.RequestSpawn(in request);
            registry.RequestRelease(registry.FromSlot(2));
            registry.RequestRelease(stale);
            registry.ApplyPending();

            foreach (int slot in registry.ActiveSlots)
                if (registry.IsAlive(registry.FromSlot(slot)))
                    probe.LiveVisits++;
        }

        [Test]
        public void ThousandFullQueueCycles_WithReleasesAndDiagnostics_AllocateNothing()
        {
            var probe = new Probe();
            var registry = new ActorRegistry(Capacity, probe);
            registry.RegisterParticipant(probe);
            var enemy = new SpawnRequest(ActorKind.Enemy, new DefHandle(1), FactionId.Enemy, probe);
            registry.RequestSpawn(in enemy);
            registry.RequestSpawn(in enemy);
            registry.ApplyPending();
            ActorId stale = registry.FromSlot(2);
            registry.RequestRelease(stale);
            registry.RequestSpawn(in enemy);
            registry.ApplyPending();
            Cycle(registry, probe, in enemy, stale);
            probe.Spawned = probe.Released = probe.Accepted = probe.Refused = 0;
            probe.Full = probe.Stale = probe.LiveVisits = 0;

            TestDelegate run = () =>
            {
                for (int i = 0; i < Cycles; i++)
                    Cycle(registry, probe, in enemy, stale);
            };

            Assert.That(run, Is.Not.AllocatingGCMemory());
            Assert.AreEqual(Cycles, probe.Spawned);
            Assert.AreEqual(Cycles, probe.Released);
            Assert.AreEqual(Cycles, probe.Accepted);
            Assert.AreEqual(3 * Cycles, probe.Refused);
            Assert.AreEqual(3 * Cycles, probe.Full);
            Assert.AreEqual(Cycles, probe.Stale);
            Assert.AreEqual(3 * Cycles, probe.LiveVisits);
        }
    }
}
