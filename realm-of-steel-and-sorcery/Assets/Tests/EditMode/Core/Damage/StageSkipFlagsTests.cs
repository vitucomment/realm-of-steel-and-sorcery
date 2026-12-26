using NUnit.Framework;
using Realm.Core.Damage;
using Realm.Shared;
using Realm.Tests.EditMode.Core.Damage.Fakes;

namespace Realm.Tests.EditMode.Core.Damage
{
    /// <summary>dano-004: imbloqueável pula o estágio 2; sem_defesa pula 1 e 2 (GDD 15, AC 6).</summary>
    public sealed class StageSkipFlagsTests
    {
        private static readonly ActorId Attacker = new ActorId(1, 1);
        private static readonly ActorId Target = new ActorId(2, 1);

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

        private HitResult Resolve(HitPacketFlags flags)
        {
            var hit = new HitPacket(Attacker, Target, new ActionId(1), 0, 1, new DefHandle(1), 1f, 10f, 1,
                flags, default, default, default, HitPart.Normal, 5, 0f);
            _resolver.Submit(in hit);
            _resolver.ResolveBatch();
            return _resolver.LastResults[0];
        }

        [Test]
        public void Unblockable_SkipsDefenseStageButQueriesStage1()
        {
            HitResult result = Resolve(HitPacketFlags.Unblockable);

            CollectionAssert.AreEqual(new[] { Target }, _arbiter.InvulnerableQueries);
            CollectionAssert.AreEqual(new[] { "postura", "efeitos", "impacto" }, _stages.Calls);
            Assert.AreEqual(DefenseKind.None, result.Defense.Kind);
        }

        [Test]
        public void NoDefense_SkipsStages1And2()
        {
            HitResult result = Resolve(HitPacketFlags.NoDefense);

            CollectionAssert.IsEmpty(_arbiter.InvulnerableQueries);
            CollectionAssert.AreEqual(new[] { "postura", "efeitos", "impacto" }, _stages.Calls);
            Assert.AreEqual(DefenseKind.None, result.Defense.Kind);
        }

        [Test]
        public void Unblockable_StillHonorsInvulnerability()
        {
            _arbiter.Invulnerable.Add(Target);

            HitResult result = Resolve(HitPacketFlags.Unblockable);

            Assert.IsTrue(result.Has(HitResultFlags.Invulnerable));
            CollectionAssert.IsEmpty(_stages.Calls);
        }

        [Test]
        public void NoDefense_IgnoresInvulnerability()
        {
            _arbiter.Invulnerable.Add(Target);

            HitResult result = Resolve(HitPacketFlags.NoDefense);

            Assert.IsFalse(result.Has(HitResultFlags.Invulnerable));
            CollectionAssert.AreEqual(new[] { "postura", "efeitos", "impacto" }, _stages.Calls);
        }
    }
}
