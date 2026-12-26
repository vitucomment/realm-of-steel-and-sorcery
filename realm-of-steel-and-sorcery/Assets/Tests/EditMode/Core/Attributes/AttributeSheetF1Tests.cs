using NUnit.Framework;
using Realm.Core.Attributes;
using Realm.Core.Attributes.Writing;
using Realm.Shared;
using Realm.Tests.Support.Attributes;

namespace Realm.Tests.EditMode.Core.Attributes
{
    /// <summary>atributos-003: F1 com o exemplo do GDD (AC 1); tolerância 1e-4 (Mono e IL2CPP não são bit a bit).</summary>
    public sealed class AttributeSheetF1Tests
    {
        private const float Tolerance = 1e-4f;
        private static readonly ActorId Actor = new ActorId(3, 1);
        private static readonly SourceId Sword = new SourceId(SourceKind.Item, 1);
        private static readonly SourceId Ring = new SourceId(SourceKind.Item, 2);
        private static readonly SourceId Set = new SourceId(SourceKind.Set, 1);

        private AttributeService _service;
        private AttributeKeys _keys;
        private AttributeCatalog _catalog;
        private TestAttributeCatalog _content;

        private IAttributeReader Reader => _service;
        private IModifierWriter Writer => _service;

        [SetUp]
        public void SetUp()
        {
            _content = new TestAttributeCatalog();
            _keys = new AttributeKeys();
            _catalog = AttributeCatalog.Build(_content, _keys);
            _service = new AttributeService(_catalog, 8);
            _service.CreateSheet(Actor, Archetype(TestAttributeCatalog.NeutralId));
        }

        private ArchetypeDefinition Archetype(string id)
        {
            Assert.IsTrue(_catalog.Archetypes.TryGet(_content.HandleOf(id), out ArchetypeDefinition archetype), id);
            return archetype;
        }

        [Test]
        public void SwordRingStrengthSet_GivesDamage35Mult132Raw462()
        {
            // Arrange
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Ring, ModifierOp.Flat, 5f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, SourceId.Primaries, ModifierOp.Percent, 0.12f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, Set, ModifierOp.Percent, 0.20f));

            // Act
            float damage = Reader.Get(Actor, _keys.PhysicalDamage);
            float mult = Reader.Get(Actor, _keys.PhysicalDamageMult);

            // Assert
            Assert.AreEqual(35f, damage, Tolerance);
            Assert.AreEqual(1.32f, mult, Tolerance);
            Assert.AreEqual(46.2f, damage * mult, Tolerance);
        }

        [Test]
        public void Sword20WithStrength14_GivesRaw224()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 20f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, SourceId.Primaries, ModifierOp.Percent, 0.12f));

            float raw = Reader.Get(Actor, _keys.PhysicalDamage) * Reader.Get(Actor, _keys.PhysicalDamageMult);

            Assert.AreEqual(22.4f, raw, Tolerance);
        }

        [Test]
        public void NoModifiers_ReadsArchetypeBase()
        {
            _service.CreateSheet(new ActorId(4, 1), Archetype(TestAttributeCatalog.EnemyId));

            Assert.AreEqual(12f, Reader.Get(new ActorId(4, 1), _keys.PhysicalDamage), Tolerance);
            Assert.AreEqual(1f, Reader.Get(new ActorId(4, 1), _keys.PhysicalDamageMult), Tolerance);
        }

        [Test]
        public void ReadAfterAdd_RecalculatesDirtyKey()
        {
            Assert.AreEqual(0f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);

            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));

            Assert.AreEqual(30f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);
        }

        [Test]
        public void BaseFlatPercentMultiplier_FollowF1Order()
        {
            var actor = new ActorId(5, 1);
            _service.CreateSheet(actor, Archetype(TestAttributeCatalog.EnemyId));
            Writer.Add(actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Multiplier, 2f));
            Writer.Add(actor, new Modifier(_keys.PhysicalDamage, Ring, ModifierOp.Percent, 0.5f));
            Writer.Add(actor, new Modifier(_keys.PhysicalDamage, Set, ModifierOp.Flat, 8f));

            // (12 + 8) × (1 + 0,5) × 2 = 60
            Assert.AreEqual(60f, Reader.Get(actor, _keys.PhysicalDamage), Tolerance);
        }

        [Test]
        public void FullModifierList_RejectsAddWithoutEffect()
        {
            for (int i = 0; i < 8; i++) Assert.IsTrue(Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, new SourceId(SourceKind.Effect, i), ModifierOp.Flat, 1f)));

            bool added = Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Ring, ModifierOp.Flat, 100f));

            Assert.IsFalse(added);
            Assert.AreEqual(8f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);
        }

        [Test]
        public void StaleActorId_NeitherReadsNorWritesNewOccupant()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));
            var stale = new ActorId(Actor.Slot, Actor.Generation - 1);

            Assert.IsFalse(Writer.Add(stale, new Modifier(_keys.PhysicalDamage, Ring, ModifierOp.Flat, 5f)));
            Assert.AreEqual(0f, Reader.Get(stale, _keys.PhysicalDamage));
            Assert.AreEqual(30f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);
        }

        [Test]
        public void AddRange_AllOrNothingWhenCapacityShort()
        {
            var many = new Modifier[9];
            for (int i = 0; i < many.Length; i++) many[i] = new Modifier(_keys.PhysicalDamage, new SourceId(SourceKind.Effect, i), ModifierOp.Flat, 1f);

            Assert.IsFalse(Writer.AddRange(Actor, many));
            Assert.AreEqual(0f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);
            Assert.IsTrue(Writer.AddRange(Actor, new System.ReadOnlySpan<Modifier>(many, 0, 8)));
            Assert.AreEqual(8f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);
        }
    }
}
