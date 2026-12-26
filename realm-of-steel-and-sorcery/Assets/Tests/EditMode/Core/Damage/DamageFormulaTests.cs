using NUnit.Framework;
using Realm.Core.Attributes;
using Realm.Core.Attributes.Writing;
using Realm.Core.Damage;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using Realm.Tests.EditMode.Core.Damage.Fakes;
using Realm.Tests.Support.Attributes;

namespace Realm.Tests.EditMode.Core.Damage
{
    /// <summary>
    /// Story dano-008: com dano_atk 20, mult_dano_fisico 1,12, golpe forte 1,8, defesa 4 e resistência 0, o dano final
    /// é 36 (GDD 15, F1, AC 1; ADR-001 estágio 3; ADR-008).
    /// </summary>
    public sealed class DamageFormulaTests
    {
        private const float Tol = 1e-3f;
        private static readonly ActorId Attacker = new ActorId(1, 1);
        private static readonly ActorId Target = new ActorId(4, 1);

        private AttributeKeys _keys;
        private FakeAttributes _attributes;
        private FakeResourceWriter _writer;
        private FakeArbiter _arbiter;
        private FakeStages _stages;
        private HitBatchResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            _keys = new AttributeKeys();
            AttributeCatalog.Build(new TestAttributeCatalog(), _keys);
            _attributes = new FakeAttributes()
                .Set(Attacker, _keys.PhysicalDamage, 20f)
                .Set(Attacker, _keys.PhysicalDamageMult, 1.12f)
                .Set(Attacker, _keys.MagicDamage, 20f)
                .Set(Attacker, _keys.MagicDamageMult, 1.12f)
                .Set(Target, _keys.PhysicalDefense, 4f)
                .SetResistance(Target, FakeDamageTypes.PhysicalElement, 0f);
            _writer = new FakeResourceWriter();
            _arbiter = new FakeArbiter();
            _stages = new FakeStages();
            var damage = new DamageStage(_attributes, _writer, _keys, new FakeDamageTypes(), _arbiter,
                DamageTuningFactory.GddDefaults());
            _resolver = new HitBatchResolver(8, _arbiter, _stages, damage, _stages, _stages, _stages);
        }

        private static HitPacket Strike(DefHandle type, float hitMultiplier = 1.8f, ActorId? attacker = null, float baseDamage = 0f) =>
            new HitPacket(attacker ?? Attacker, Target, new ActionId(3), 0, 1u, type, hitMultiplier, 0f, 0,
                HitPacketFlags.None, default, default, default, HitPart.Normal, 10, baseDamage);

        private HitResult ResolveOne(in HitPacket packet)
        {
            _resolver.Submit(in packet);
            _resolver.ResolveBatch();
            return _resolver.LastResults[0];
        }

        private static DamageInputs Inputs(float afterBlockTarget) => new DamageInputs
        {
            AttackDamage = afterBlockTarget, HitMultiplier = 1f, AttackTypeMultiplier = 1f, SituationMultiplier = 1f,
            IsPhysical = false, ResistanceMultiplier = 1f, BlockFactor = 1f,
        };

        [Test]
        public void GddBaseCase_FinalDamage36AndWriterGetsAlterMinus36Damage()
        {
            HitResult result = ResolveOne(Strike(FakeDamageTypes.Physical));

            Assert.That(result.FinalDamage, Is.EqualTo(36));
            Assert.That(result.Terms.Raw, Is.EqualTo(40.32f).Within(Tol));
            Assert.That(result.Terms.AfterDefense, Is.EqualTo(36.32f).Within(Tol));
            Assert.That(result.Terms.AfterResistance, Is.EqualTo(36.32f).Within(Tol));
            Assert.That(result.Terms.AfterBlock, Is.EqualTo(36.32f).Within(Tol));
            Assert.That(_writer.Alters.Count, Is.EqualTo(1));
            Assert.That(_writer.Alters[0].Actor, Is.EqualTo(Target));
            Assert.That(_writer.Alters[0].Resource, Is.EqualTo(_keys.Life));
            Assert.That(_writer.Alters[0].Delta, Is.EqualTo(-36f));
            Assert.That(_writer.Alters[0].Reason, Is.EqualTo(ResourceWriteReason.Damage));
        }

        [TestCase(36.5f, 37)]
        [TestCase(2.5f, 3)]
        public void Rounding_MidpointAwayFromZero(float afterBlock, int expected)
        {
            DamageInputs inputs = Inputs(afterBlock);

            Assert.That(DamageFormula.Compute(in inputs, 0.2f, out _), Is.EqualTo(expected));
        }

        [Test]
        public void Block02_SameStrikeGives7()
        {
            _stages.DefenseResult = new DefenseOutcome(DefenseKind.Block, 0.2f);

            HitResult result = ResolveOne(Strike(FakeDamageTypes.Physical));

            Assert.That(result.FinalDamage, Is.EqualTo(7));
        }

        [Test]
        public void NonPhysicalType_IgnoresDefense()
        {
            HitResult result = ResolveOne(Strike(FakeDamageTypes.Fire));

            Assert.That(result.Terms.AfterDefense, Is.EqualTo(result.Terms.Raw));
            Assert.That(result.FinalDamage, Is.EqualTo(40));
        }

        [Test]
        public void NegativeResistance_IncreasesDamageTo54()
        {
            _attributes.SetResistance(Target, FakeDamageTypes.PhysicalElement, -0.5f);

            HitResult result = ResolveOne(Strike(FakeDamageTypes.Physical));

            Assert.That(result.FinalDamage, Is.EqualTo(54));
        }

        [Test]
        public void AttributesReadAtResolution_ChangingBetweenBatchesChangesResult()
        {
            ResolveOne(Strike(FakeDamageTypes.Physical));
            _attributes.Set(Attacker, _keys.PhysicalDamage, 30f);

            HitResult second = ResolveOne(Strike(FakeDamageTypes.Physical));

            Assert.That(second.FinalDamage, Is.EqualTo((int)System.Math.Round(30f * 1.8f * 1.12f - 4f, System.MidpointRounding.AwayFromZero)));
        }

        [Test]
        public void TargetPostureBroken_AppliesBreakMultiplier()
        {
            _arbiter.States[Target] = CombatState.PostureBroken;

            HitResult result = ResolveOne(Strike(FakeDamageTypes.Physical));

            Assert.That(result.Terms.SituationMultiplier, Is.EqualTo(1.5f));
            Assert.That(result.FinalDamage, Is.EqualTo(56));
        }

        [Test]
        public void ImmuneTarget_ZeroDamageAndNoWrite()
        {
            _attributes.SetResistance(Target, FakeDamageTypes.PhysicalElement, 1f);

            HitResult result = ResolveOne(Strike(FakeDamageTypes.Physical));

            Assert.That(result.FinalDamage, Is.EqualTo(0));
            Assert.That(_writer.Alters, Is.Empty);
        }

        [Test]
        public void TinyPositiveDamage_AtLeast1()
        {
            DamageInputs inputs = Inputs(0.2f);

            Assert.That(DamageFormula.Compute(in inputs, 0.2f, out _), Is.EqualTo(1));
        }

        [Test]
        public void EnvironmentAttacker_UsesPacketBaseDamage()
        {
            HitResult result = ResolveOne(Strike(FakeDamageTypes.Fire, 1f, new ActorId(0, 1), 25f));

            Assert.That(result.FinalDamage, Is.EqualTo(25));
        }

        [Test]
        public void UnknownDamageType_NoDamage()
        {
            HitResult result = ResolveOne(Strike(new DefHandle(999)));

            Assert.That(result.FinalDamage, Is.EqualTo(0));
            Assert.That(_writer.Alters, Is.Empty);
        }
    }
}
