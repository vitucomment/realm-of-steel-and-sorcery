using NUnit.Framework;
using Realm.Core.Damage;
using Realm.Shared;
using Realm.Tests.EditMode.Core.Damage.Fakes;

namespace Realm.Tests.EditMode.Core.Damage
{
    /// <summary>dano-003: estágio 1 invencível encerra o acerto sem chamar 2 a 6 (GDD 15, AC 4).</summary>
    public sealed class InvulnerableStageTests
    {
        private static readonly ActorId Attacker = new ActorId(1, 1);
        private static readonly ActorId Target = new ActorId(2, 1);
        private static readonly ActorId Other = new ActorId(3, 1);

        private FakeStages _stages;
        private FakeArbiter _arbiter;
        private HitBatchResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            _stages = new FakeStages();
            _arbiter = new FakeArbiter();
            _resolver = new HitBatchResolver(8, _arbiter, _stages, _stages, _stages, _stages);
        }

        private static HitPacket Packet(ActorId target, uint hitId) =>
            new HitPacket(Attacker, target, new ActionId(1), 0, hitId, new DefHandle(1), 1f, 10f, 1,
                HitPacketFlags.None, default, default, default, HitPart.Normal, 5, 0f);

        [Test]
        public void InvulnerableTarget_SkipsStages2To6AndFlagsResult()
        {
            // Arrange
            _arbiter.Invulnerable.Add(Target);
            HitPacket hit = Packet(Target, 1);

            // Act
            _resolver.Submit(in hit);
            _resolver.ResolveBatch();

            // Assert
            CollectionAssert.IsEmpty(_stages.Calls);
            Assert.AreEqual(1, _resolver.LastCount);
            HitResult result = _resolver.LastResults[0];
            Assert.IsTrue(result.Has(HitResultFlags.Invulnerable));
            Assert.AreEqual(0, result.FinalDamage);
        }

        [Test]
        public void StageOne_QueriedOncePerHit()
        {
            HitPacket a = Packet(Target, 1), b = Packet(Other, 2);

            _resolver.Submit(in a);
            _resolver.Submit(in b);
            _resolver.ResolveBatch();

            CollectionAssert.AreEquivalent(new[] { Target, Other }, _arbiter.InvulnerableQueries);
        }

        [Test]
        public void VulnerableTarget_RunsStagesInOrder()
        {
            HitPacket hit = Packet(Target, 1);

            _resolver.Submit(in hit);
            _resolver.ResolveBatch();

            CollectionAssert.AreEqual(new[] { "defesa", "postura", "efeitos", "impacto" }, _stages.Calls);
            Assert.IsFalse(_resolver.LastResults[0].Has(HitResultFlags.Invulnerable));
        }

        [Test]
        public void InvulnerableHit_DoesNotStopOthersInBatch()
        {
            _arbiter.Invulnerable.Add(Target);
            HitPacket a = Packet(Target, 1), b = Packet(Other, 2);

            _resolver.Submit(in a);
            _resolver.Submit(in b);
            _resolver.ResolveBatch();

            Assert.AreEqual(2, _resolver.LastCount);
            CollectionAssert.AreEqual(new[] { "defesa", "postura", "efeitos", "impacto" }, _stages.Calls);
        }
    }
}
