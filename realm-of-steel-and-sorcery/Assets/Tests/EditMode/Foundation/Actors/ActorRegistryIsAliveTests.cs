using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>Story atores/008. Só a geração corrente de um slot ocupado é válida.</summary>
    public class ActorRegistryIsAliveTests
    {
        [Test]
        public void Reuse_OnlyCurrentGenerationIsAliveAndExposesKind()
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(8, log);
            log.Spawn(registry);
            registry.ApplyPending();
            ActorId previous = registry.FromSlot(2);
            registry.RequestRelease(previous);
            registry.ApplyPending();
            Assert.IsFalse(registry.IsAlive(previous));

            log.Spawn(registry, ActorKind.Boss);
            registry.ApplyPending();
            ActorId current = registry.FromSlot(2);

            Assert.IsTrue(registry.IsAlive(current));
            Assert.AreEqual(ActorKind.Boss, registry.GetKind(current));
            Assert.IsFalse(registry.IsAlive(previous));
            Assert.AreEqual(ActorKind.None, registry.GetKind(previous));
            Assert.IsFalse(registry.IsAlive(new ActorId(2, current.Generation + 1)));
        }

        [Test]
        public void InvalidOrFreeSlots_ReturnFalseAndNeutralKind()
        {
            var registry = new ActorRegistry(8, new ActorTestLog());
            var invalid = new[]
            {
                registry.FromSlot(5), new ActorId(5, 1), ActorId.None, default(ActorId),
                new ActorId(-3, 1), new ActorId(8, 1), new ActorId(int.MaxValue, 1)
            };

            foreach (ActorId actor in invalid)
            {
                Assert.IsFalse(registry.IsAlive(actor), actor.ToString());
                Assert.AreEqual(ActorKind.None, registry.GetKind(actor), actor.ToString());
            }
        }
    }
}
