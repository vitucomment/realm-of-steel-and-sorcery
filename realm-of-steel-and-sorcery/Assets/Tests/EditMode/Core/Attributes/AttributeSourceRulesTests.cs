using NUnit.Framework;
using Realm.Core.Attributes;
using Realm.Core.Attributes.Writing;
using Realm.Shared;
using Realm.Tests.Support.Attributes;

namespace Realm.Tests.EditMode.Core.Attributes
{
    /// <summary>atributos-005 (AC 7) e atributos-006 (AC 8): remoção por fonte e mesma tupla conta uma vez.</summary>
    public sealed class AttributeSourceRulesTests
    {
        private const float Tolerance = 1e-4f;
        private static readonly ActorId Actor = new ActorId(0, 1);
        private static readonly SourceId Sword = new SourceId(SourceKind.Item, 1);
        private static readonly SourceId Buff = new SourceId(SourceKind.Effect, 9);

        private AttributeService _service;
        private AttributeKeys _keys;

        private IAttributeReader Reader => _service;
        private IModifierWriter Writer => _service;

        [SetUp]
        public void SetUp()
        {
            var content = new TestAttributeCatalog();
            _keys = new AttributeKeys();
            AttributeCatalog catalog = AttributeCatalog.Build(content, _keys);
            _service = new AttributeService(catalog, 2);
            catalog.Archetypes.TryGet(content.HandleOf(TestAttributeCatalog.EnemyId), out ArchetypeDefinition enemy);
            _service.CreateSheet(Actor, enemy);
        }

        private float[] Read3() => new[]
        {
            Reader.Get(Actor, _keys.PhysicalDamage), Reader.Get(Actor, _keys.PhysicalDamageMult), Reader.Get(Actor, _keys.PhysicalDefense),
        };

        [Test]
        public void RemoveSource_With4ModifiersIn3Keys_RestoresPreviousValues()
        {
            // Arrange
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDefense, Sword, ModifierOp.Percent, 0.1f));
            float[] before = Read3();

            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Buff, ModifierOp.Flat, 5f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Buff, ModifierOp.Multiplier, 1.5f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, Buff, ModifierOp.Percent, 0.2f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDefense, Buff, ModifierOp.Flat, 3f));
            Assert.AreNotEqual(before[0], Read3()[0]);

            // Act
            Writer.RemoveSource(Actor, Buff);

            // Assert
            float[] after = Read3();
            for (int i = 0; i < 3; i++) Assert.AreEqual(before[i], after[i], Tolerance, "chave " + i);
            Assert.IsTrue(AddFillsExactly(16 - 2), "a fonte removida não deixa entrada ocupando a lista");
        }

        [Test]
        public void TenThousandEquipCycles_NoDrift()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));
            float before = Reader.Get(Actor, _keys.PhysicalDamage);

            for (int i = 0; i < 10000; i++)
            {
                Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Buff, ModifierOp.Flat, 0.1f));
                Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Buff, ModifierOp.Percent, 0.07f));
                Reader.Get(Actor, _keys.PhysicalDamage);
                Writer.RemoveSource(Actor, Buff);
            }

            Assert.AreEqual(before, Reader.Get(Actor, _keys.PhysicalDamage));
        }

        [Test]
        public void SameTupleTwice_SameValue_CountsOnce()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));

            Assert.AreEqual(12f + 30f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);
            Assert.IsTrue(AddFillsExactly(16 - 1), "a segunda chamada não consumiu capacidade");
        }

        [Test]
        public void SameTupleTwice_DifferentValue_ReadsSecond()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 20f));

            Assert.AreEqual(12f + 20f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);
        }

        [Test]
        public void DifferentSourcesSameKeyAndOp_Accumulate()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Buff, ModifierOp.Flat, 5f));

            Assert.AreEqual(47f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);
        }

        [Test]
        public void ReplaceOnFullList_ReturnsTrue()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));
            Assert.IsTrue(AddFillsExactly(16 - 1));

            Assert.IsTrue(Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 1f)));
            Assert.IsFalse(Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, new SourceId(SourceKind.Item, 999), ModifierOp.Flat, 1f)));
        }

        [Test]
        public void AddRange_CountsOnlyNewTuplesAgainstCapacity()
        {
            for (int i = 0; i < 15; i++)
                Assert.IsTrue(Writer.Add(Actor, new Modifier(_keys.PhysicalDefense, new SourceId(SourceKind.Effect, i), ModifierOp.Flat, 0f)));
            var batch = new[]
            {
                new Modifier(_keys.PhysicalDefense, new SourceId(SourceKind.Effect, 0), ModifierOp.Flat, 2f),
                new Modifier(_keys.PhysicalDefense, new SourceId(SourceKind.Item, 500), ModifierOp.Flat, 1f),
            };

            Assert.IsTrue(Writer.AddRange(Actor, batch), "uma tupla substitui, só uma é nova e cabe na vaga");
            Assert.IsFalse(Writer.AddRange(Actor, new[] { new Modifier(_keys.PhysicalDefense, new SourceId(SourceKind.Item, 501), ModifierOp.Flat, 1f) }));
        }

        /// <summary>Preenche com <paramref name="n"/> fontes novas e confere que a seguinte é recusada.</summary>
        private bool AddFillsExactly(int n)
        {
            for (int i = 0; i < n; i++)
                if (!Writer.Add(Actor, new Modifier(_keys.PhysicalDefense, new SourceId(SourceKind.Effect, i), ModifierOp.Flat, 0f))) return false;
            return !Writer.Add(Actor, new Modifier(_keys.PhysicalDefense, new SourceId(SourceKind.Environment, 1), ModifierOp.Flat, 0f));
        }
    }
}
