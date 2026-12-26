using NUnit.Framework;
using Realm.Core.Attributes;
using Realm.Core.Attributes.Writing;
using Realm.Shared;
using Realm.Tests.Support.Attributes;

namespace Realm.Tests.EditMode.Core.Attributes
{
    /// <summary>atributos-004: multiplicador raro 1,5 em mult_dano_fisico leva o bruto a 69,3 e, removido, volta a 46,2 (AC 2).</summary>
    public sealed class AttributeRareMultiplierTests
    {
        private const float Tolerance = 1e-4f;
        private static readonly ActorId Actor = new ActorId(1, 1);
        private static readonly SourceId Sword = new SourceId(SourceKind.Item, 1);
        private static readonly SourceId Ring = new SourceId(SourceKind.Item, 2);
        private static readonly SourceId Set = new SourceId(SourceKind.Set, 1);
        private static readonly SourceId Rage = new SourceId(SourceKind.Effect, 7);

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
            _service = new AttributeService(catalog, 4);
            catalog.Archetypes.TryGet(content.HandleOf(TestAttributeCatalog.NeutralId), out ArchetypeDefinition neutral);
            _service.CreateSheet(Actor, neutral);
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Sword, ModifierOp.Flat, 30f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamage, Ring, ModifierOp.Flat, 5f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, SourceId.Primaries, ModifierOp.Percent, 0.12f));
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, Set, ModifierOp.Percent, 0.20f));
        }

        private float Raw() => Reader.Get(Actor, _keys.PhysicalDamage) * Reader.Get(Actor, _keys.PhysicalDamageMult);

        [Test]
        public void RareMultiplier15_RaisesRawTo693()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, Rage, ModifierOp.Multiplier, 1.5f));

            Assert.AreEqual(69.3f, Raw(), Tolerance);
        }

        [Test]
        public void RemovingMultiplierBySource_ReturnsRawTo462()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, Rage, ModifierOp.Multiplier, 1.5f));
            Assert.AreEqual(69.3f, Raw(), Tolerance);

            Writer.RemoveSource(Actor, Rage);

            Assert.AreEqual(46.2f, Raw(), Tolerance);
        }

        [Test]
        public void RemovingSource_KeepsOtherSourcesAndFreesCapacity()
        {
            Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, Rage, ModifierOp.Multiplier, 1.5f));

            Writer.RemoveSource(Actor, Rage);
            Writer.RemoveSource(Actor, Rage);

            Assert.AreEqual(35f, Reader.Get(Actor, _keys.PhysicalDamage), Tolerance);
            Assert.AreEqual(1.32f, Reader.Get(Actor, _keys.PhysicalDamageMult), Tolerance);
            Assert.IsTrue(Writer.Add(Actor, new Modifier(_keys.PhysicalDamageMult, Rage, ModifierOp.Multiplier, 2f)));
        }
    }
}
