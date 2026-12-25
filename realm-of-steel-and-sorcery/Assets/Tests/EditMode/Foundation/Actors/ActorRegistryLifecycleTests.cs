using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>Story atores/007. Ordem da composição e barreira entre aplicações.</summary>
    public class ActorRegistryLifecycleTests
    {
        private sealed class Trace : ISpawnResultSink
        {
            internal readonly (string Name, ActorId Actor, ActorKind Kind, DefHandle Archetype, bool Alive)[] Events =
                new (string, ActorId, ActorKind, DefHandle, bool)[32];
            internal int Count;
            internal readonly ActorRegistry Registry;
            internal readonly ActorTestLog Log = new ActorTestLog();

            internal Trace(int capacity = 5)
            {
                Registry = new ActorRegistry(capacity, Log);
                foreach (string name in new[] { "A", "B", "C" })
                    Registry.RegisterParticipant(new Participant(this, name));
            }

            internal void Record(string name, ActorId actor, ActorKind kind = ActorKind.None, DefHandle handle = default)
            {
                Events[Count++] = (name, actor, kind, handle, Registry.IsAlive(actor));
            }

            /// <inheritdoc/>
            public void OnSpawnResolved(SpawnTicket ticket, ActorId actor) => Record("sink", actor);

            internal void CheckRelease(int offset, ActorId actor)
            {
                Assert.AreEqual(("C", actor, ActorKind.None, default(DefHandle), true), Events[offset]);
                Assert.AreEqual(("B", actor, ActorKind.None, default(DefHandle), true), Events[offset + 1]);
                Assert.AreEqual(("A", actor, ActorKind.None, default(DefHandle), true), Events[offset + 2]);
            }
        }

        private sealed class Participant : IActorLifecycleParticipant
        {
            private readonly Trace _trace;
            private readonly string _name;
            internal bool RequestOnSpawn;
            internal bool RequestOnRelease;

            internal Participant(Trace trace, string name)
            {
                _trace = trace;
                _name = name;
            }

            /// <inheritdoc/>
            public void OnSpawned(ActorId actor, ActorKind kind, DefHandle archetype)
            {
                _trace.Record(_name, actor, kind, archetype);
                if (!RequestOnSpawn) return;
                RequestOnSpawn = false;
                _trace.Registry.RequestRelease(actor);
                _trace.Log.Spawn(_trace.Registry);
            }

            /// <inheritdoc/>
            public void OnReleased(ActorId actor)
            {
                _trace.Record(_name, actor);
                foreach (int slot in _trace.Registry.ActiveSlots)
                    Assert.IsTrue(_trace.Registry.IsAlive(_trace.Registry.FromSlot(slot)),
                        "Um slot já liberado ainda aparece durante a liberação seguinte.");
                if (RequestOnRelease) _trace.Log.Spawn(_trace.Registry);
            }
        }

        private sealed class BrokenParticipant : IActorLifecycleParticipant
        {
            public void OnSpawned(ActorId actor, ActorKind kind, DefHandle archetype) =>
                throw new System.InvalidOperationException("nascimento");

            public void OnReleased(ActorId actor) =>
                throw new System.InvalidOperationException("liberação");
        }

        [Test]
        public void ParticipantFailure_PropagatesAfterOtherNotificationsAndSlotCleanup()
        {
            var trace = new Trace();
            var registry = trace.Registry;
            registry.RegisterParticipant(new BrokenParticipant());
            trace.Log.Spawn(registry);

            Assert.Throws<System.InvalidOperationException>(() => registry.ApplyPending());
            ActorId spawned = trace.Log.Actors[0];
            Assert.IsTrue(registry.IsAlive(spawned));
            registry.RequestRelease(spawned);
            Assert.Throws<System.InvalidOperationException>(() => registry.ApplyPending());

            trace.CheckRelease(3, spawned);
            Assert.AreEqual(ActorId.None, registry.FromSlot(2));
            CollectionAssert.AreEqual(new[] { 0 }, registry.ActiveSlots.ToArray());
        }

        [Test]
        public void Lifecycle_SpawnsInOrderBeforeSinkAndReleasesInReverseWhileAlive()
        {
            var trace = new Trace();
            var registry = trace.Registry;
            var handle = new DefHandle(37);
            registry.RequestSpawn(new SpawnRequest(ActorKind.Enemy, handle, FactionId.Enemy, trace));

            registry.ApplyPending();
            ActorId actor = registry.FromSlot(2);
            Assert.AreEqual(4, trace.Count);
            Assert.AreEqual(("A", actor, ActorKind.Enemy, handle, true), trace.Events[0]);
            Assert.AreEqual(("B", actor, ActorKind.Enemy, handle, true), trace.Events[1]);
            Assert.AreEqual(("C", actor, ActorKind.Enemy, handle, true), trace.Events[2]);
            Assert.AreEqual(("sink", actor, ActorKind.None, default(DefHandle), true), trace.Events[3]);

            registry.RequestRelease(actor);
            registry.ApplyPending();

            Assert.AreEqual(7, trace.Count);
            trace.CheckRelease(4, actor);
            Assert.IsFalse(registry.IsAlive(actor));
        }

        [TestCase(4, 2)]
        [TestCase(2, 4)]
        public void Releases_RespectRequestOrderBeforeFirstSpawn(int firstSlot, int secondSlot)
        {
            var trace = new Trace();
            var registry = trace.Registry;
            for (int i = 0; i < 3; i++) trace.Log.Spawn(registry);
            registry.ApplyPending();
            ActorId first = registry.FromSlot(firstSlot);
            ActorId second = registry.FromSlot(secondSlot);
            trace.Count = 0;

            trace.Log.Spawn(registry);
            registry.RequestRelease(first);
            registry.RequestRelease(second);
            registry.ApplyPending();

            Assert.AreEqual(9, trace.Count);
            trace.CheckRelease(0, first);
            trace.CheckRelease(3, second);
            Assert.AreEqual(("A", registry.FromSlot(2), ActorKind.Enemy, new DefHandle(1), true), trace.Events[6]);
        }

        [Test]
        public void RequestsFromParticipants_WaitForNextApplication()
        {
            var trace = new Trace();
            var registry = trace.Registry;
            registry.RegisterParticipant(new Participant(trace, "D") { RequestOnSpawn = true, RequestOnRelease = true });
            trace.Log.Spawn(registry);

            registry.ApplyPending();
            Assert.AreEqual(1, trace.Log.Actors.Count);
            Assert.IsTrue(registry.IsAlive(trace.Log.Actors[0]));

            registry.ApplyPending();
            Assert.AreEqual(2, trace.Log.Actors.Count);
            Assert.IsFalse(registry.IsAlive(trace.Log.Actors[0]));
            Assert.IsTrue(registry.IsAlive(trace.Log.Actors[1]));

            registry.ApplyPending();
            Assert.AreEqual(3, trace.Log.Actors.Count);
            Assert.IsTrue(registry.IsAlive(trace.Log.Actors[2]));
        }

        [Test]
        public void EmptyApplication_ClosesRegistrationAndRejectsLateParticipant()
        {
            var trace = new Trace();
            trace.Registry.ApplyPending();

            trace.Registry.RegisterParticipant(new Participant(trace, "late"));
            trace.Log.Spawn(trace.Registry);
            trace.Registry.ApplyPending();

            CollectionAssert.AreEqual(new[] { ActorDiagnostics.ParticipantRegistrationClosed }, trace.Log.Codes);
            Assert.AreEqual(3, trace.Count);
        }

        [Test]
        public void NoFreeSlot_DoesNotNotifyParticipants()
        {
            var trace = new Trace(2);
            trace.Log.Spawn(trace.Registry);

            trace.Registry.ApplyPending();

            Assert.AreEqual(0, trace.Count);
            CollectionAssert.AreEqual(new[] { ActorId.None }, trace.Log.Actors);
        }
    }
}
