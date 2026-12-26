using NUnit.Framework;
using Realm.Core.Attributes;
using Realm.Core.Attributes.Writing;
using Realm.Shared;
using Realm.Tests.Support.Attributes;

namespace Realm.Tests.EditMode.Core.Attributes
{
    /// <summary>atributos-007: limite por tipo de ator e marca AtLimit (AC 4).</summary>
    public sealed class AttributeLimitTests
    {
        private const float Tolerance = 1e-4f;
        private static readonly ActorId Player = new ActorId(0, 1);
        private static readonly SourceId Haste = new SourceId(SourceKind.Effect, 1);
        private static readonly SourceId Boots = new SourceId(SourceKind.Item, 2);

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
            _service = new AttributeService(_catalog, 4);
            _service.CreateSheet(Player, Archetype(TestAttributeCatalog.WarriorId));
        }

        private ArchetypeDefinition Archetype(string id)
        {
            _catalog.Archetypes.TryGet(_content.HandleOf(id), out ArchetypeDefinition archetype);
            return archetype;
        }

        [Test]
        public void ActionSpeedPercentsSum06_ReadsCap125WithAtLimit()
        {
            Writer.Add(Player, new Modifier(_keys.ActionSpeedMult, Haste, ModifierOp.Percent, 0.4f));
            Writer.Add(Player, new Modifier(_keys.ActionSpeedMult, Boots, ModifierOp.Percent, 0.2f));

            Assert.AreEqual(1.25f, Reader.Get(Player, _keys.ActionSpeedMult), Tolerance);
            Assert.AreEqual(AttributeFlags.AtLimit, Reader.GetFlags(Player, _keys.ActionSpeedMult) & AttributeFlags.AtLimit);
        }

        [Test]
        public void ActionSpeedPercentsSum01_Reads11WithoutAtLimit()
        {
            Writer.Add(Player, new Modifier(_keys.ActionSpeedMult, Haste, ModifierOp.Percent, 0.1f));

            Assert.AreEqual(1.1f, Reader.Get(Player, _keys.ActionSpeedMult), Tolerance);
            Assert.AreEqual(AttributeFlags.None, Reader.GetFlags(Player, _keys.ActionSpeedMult) & AttributeFlags.AtLimit);
        }

        [Test]
        public void BelowMinimum_ClampsToMinWithAtLimit()
        {
            Writer.Add(Player, new Modifier(_keys.ActionSpeedMult, Haste, ModifierOp.Percent, -0.5f));

            Assert.AreEqual(0.8f, Reader.Get(Player, _keys.ActionSpeedMult), Tolerance);
            Assert.AreEqual(AttributeFlags.AtLimit, Reader.GetFlags(Player, _keys.ActionSpeedMult) & AttributeFlags.AtLimit);
        }

        [Test]
        public void LifeMaxAtOrBelowZero_ClampsToOne()
        {
            Writer.Add(Player, new Modifier(_keys.LifeMax, Haste, ModifierOp.Flat, -500f));

            Assert.AreEqual(1f, Reader.Get(Player, _keys.LifeMax), Tolerance);
            Assert.AreEqual(AttributeFlags.AtLimit, Reader.GetFlags(Player, _keys.LifeMax) & AttributeFlags.AtLimit);
        }

        [Test]
        public void ResistCap_DependsOnActorKind()
        {
            var enemy = new ActorId(1, 1);
            _service.CreateSheet(enemy, Archetype(TestAttributeCatalog.EnemyId));
            Assert.IsTrue(_catalog.TryGetKey("resist_fogo", out AttributeKey fire));

            Writer.Add(Player, new Modifier(fire, Boots, ModifierOp.Flat, 0.9f));
            Writer.Add(enemy, new Modifier(fire, Boots, ModifierOp.Flat, 0.9f));

            Assert.AreEqual(TestAttributeCatalog.PlayerResistCap, Reader.Get(Player, fire), Tolerance);
            Assert.AreEqual(0.9f, Reader.Get(enemy, fire), Tolerance);
        }
    }
}
