using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Realm.Core.Attributes;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using Realm.Tests.Support.Attributes;

namespace Realm.Tests.EditMode.Core.Attributes
{
    /// <summary>atributos-002: montagem do catálogo, chaves densas e estruturas de runtime (GDD 58, regras 1 e 2).</summary>
    public sealed class AttributeCatalogTests
    {
        private static (AttributeCatalog catalog, AttributeKeys keys, TestAttributeCatalog content) Build()
        {
            var content = new TestAttributeCatalog();
            var keys = new AttributeKeys();
            return (AttributeCatalog.Build(content, keys), keys, content);
        }

        private static AttributeDefinition Def(AttributeCatalog catalog, string name)
        {
            Assert.IsTrue(catalog.TryGetKey(name, out AttributeKey key), name);
            return catalog[key];
        }

        [Test]
        public void Build_AssignsDenseKeysZeroToNMinusOne()
        {
            // Act
            var (catalog, _, content) = Build();
            var indices = content.Attributes.Select(e => { catalog.Attributes.TryGet(e.Handle, out var d); return d.Key.Index; }).ToArray();

            // Assert
            Assert.AreEqual(content.Attributes.Count, catalog.Count);
            CollectionAssert.AreEquivalent(Enumerable.Range(0, catalog.Count), indices);
        }

        [Test]
        public void Build_ResolvesCodeKeysByNameAndDistinctResources()
        {
            // Act
            var (catalog, keys, _) = Build();

            // Assert
            Assert.IsTrue(keys.IsResolved);
            Assert.AreEqual("vida_max", catalog[keys.LifeMax].Name);
            Assert.AreEqual("postura_max", catalog[keys.PostureMax].Name);
            Assert.AreEqual("mana_max", catalog[keys.ManaMax].Name);
            Assert.AreEqual("mult_vel_acao", catalog[keys.ActionSpeedMult].Name);
            Assert.AreEqual("nivel_super_armor_base", catalog[keys.SuperArmorBase].Name);
            var resources = new[] { keys.Life.Index, keys.Mana.Index, keys.Posture.Index };
            Assert.AreEqual(3, resources.Distinct().Count());
        }

        [Test]
        public void Build_KeepsKindDefaultLimitsAndDisplayedPerKey()
        {
            // Act
            var (catalog, _, _) = Build();
            AttributeDefinition fire = Def(catalog, "resist_fogo");
            AttributeDefinition actionSpeed = Def(catalog, "mult_vel_acao");
            AttributeDefinition life = Def(catalog, "vida_max");

            // Assert
            Assert.AreEqual(AttributeValueKind.Fraction, fire.Kind);
            Assert.AreEqual(0.75f, fire.LimitFor(ActorKind.Player).Max);
            Assert.AreEqual(1.0f, fire.LimitFor(ActorKind.Enemy).Max);
            Assert.AreEqual(1.0f, fire.LimitFor(ActorKind.Boss).Max);
            Assert.AreEqual(-1.0f, fire.LimitFor(ActorKind.Player).Min);
            Assert.AreEqual((0.8f, 1.25f), (actionSpeed.PlayerLimit.Min, actionSpeed.PlayerLimit.Max));
            Assert.AreEqual(1f, actionSpeed.Default);
            Assert.AreEqual(AttributeValueKind.Integer, life.Kind);
            Assert.AreEqual(1f, life.PlayerLimit.Min);
            Assert.AreEqual(float.PositiveInfinity, life.PlayerLimit.Max);
            Assert.IsTrue(life.Displayed);
            Assert.IsFalse(actionSpeed.Displayed);
        }

        [Test]
        public void WarriorClass_HasPrimariesAndClassBases()
        {
            // Act
            var (catalog, keys, content) = Build();
            Assert.IsTrue(catalog.Archetypes.TryGet(content.HandleOf(TestAttributeCatalog.WarriorId), out ArchetypeDefinition warrior));
            PlayerClassDefinition cls = warrior.PlayerClass;

            // Assert
            Assert.AreEqual(ActorKind.Player, warrior.ActorKind);
            Assert.AreEqual(48, warrior.ModifierCapacity);
            Assert.AreEqual((14, 12, 10, 6), (cls.Primaries.Strength, cls.Primaries.Vitality, cls.Primaries.Dexterity, cls.Primaries.Intellect));
            Assert.AreEqual((80f, 60f, 0f), (cls.LifeBase, cls.PostureBase, cls.ManaBase));
            Assert.AreEqual(10f, cls.Formula.VitalityToLife);
            Assert.AreEqual(8f, warrior.BaseOf(keys.PhysicalDamage));
            Assert.AreEqual(1f, warrior.BaseOf(keys.PhysicalDamageMult), "chave ausente das bases usa o padrão");
        }

        [Test]
        public void EnemyArchetype_HasNoPlayerClassAndOwnBases()
        {
            // Act
            var (catalog, keys, content) = Build();
            Assert.IsTrue(catalog.Archetypes.TryGet(content.HandleOf(TestAttributeCatalog.EnemyId), out ArchetypeDefinition enemy));

            // Assert
            Assert.IsNull(enemy.PlayerClass);
            Assert.AreEqual(16, enemy.ModifierCapacity);
            Assert.AreEqual(60f, enemy.BaseOf(keys.LifeMax));
            Assert.AreEqual(40f, enemy.BaseOf(keys.PostureMax));
        }

        [Test]
        public void MutatingDtosAfterBuild_DoesNotChangeRuntime()
        {
            // Arrange
            var (catalog, keys, content) = Build();

            // Act
            content.DataOf("resist_fogo").playerLimit.max = 0.1f;
            content.DataOf("vida_max").displayed = false;
            content.ArchetypeOf(TestAttributeCatalog.WarriorId).playerClass.strength = 99;
            content.ArchetypeOf(TestAttributeCatalog.EnemyId).bases[0].value = 1;

            // Assert
            Assert.AreEqual(0.75f, Def(catalog, "resist_fogo").PlayerLimit.Max);
            Assert.IsTrue(Def(catalog, "vida_max").Displayed);
            catalog.Archetypes.TryGet(content.HandleOf(TestAttributeCatalog.WarriorId), out var warrior);
            catalog.Archetypes.TryGet(content.HandleOf(TestAttributeCatalog.EnemyId), out var enemy);
            Assert.AreEqual(14, warrior.PlayerClass.Primaries.Strength);
            Assert.AreEqual(60f, enemy.BaseOf(keys.LifeMax));
        }

        [Test]
        public void BuildTwice_GivesSameIndices()
        {
            // Act
            var (first, _, _) = Build();
            var (second, _, _) = Build();

            // Assert
            foreach (string name in AttributeKeys.RequiredNames)
            {
                first.TryGetKey(name, out var a);
                second.TryGetKey(name, out var b);
                Assert.AreEqual(a, b, name);
            }
        }

        [Test]
        public void MissingCodeKey_FailsNamingTheKey()
        {
            // Arrange
            var content = new TestAttributeCatalog("postura_max");

            // Act
            var error = Assert.Throws<InvalidOperationException>(() => AttributeCatalog.Build(content, new AttributeKeys()));

            // Assert
            StringAssert.Contains("postura_max", error.Message);
        }

        [Test]
        public void ResolvingKeysTwice_IsRefused()
        {
            // Arrange
            var keys = new AttributeKeys();
            AttributeCatalog.Build(new TestAttributeCatalog(), keys);

            // Act / Assert
            Assert.Throws<InvalidOperationException>(() => AttributeCatalog.Build(new TestAttributeCatalog(), keys));
        }

        [Test]
        public void RuntimeTypes_HaveNoPublicSettersAndNoStaticCatalog()
        {
            // Arrange
            Type[] runtime = { typeof(AttributeDefinition), typeof(ArchetypeDefinition), typeof(PlayerClassDefinition), typeof(AttributeCatalog) };
            const BindingFlags anyStatic = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

            foreach (Type t in runtime)
            {
                // Act
                var setters = t.GetProperties().Where(p => p.SetMethod != null && p.SetMethod.IsPublic).ToArray();
                var statics = t.GetFields(anyStatic).Where(f => !f.IsLiteral).ToArray();

                // Assert
                CollectionAssert.IsEmpty(setters, t.Name);
                CollectionAssert.IsEmpty(statics, t.Name);
            }
        }
    }
}
