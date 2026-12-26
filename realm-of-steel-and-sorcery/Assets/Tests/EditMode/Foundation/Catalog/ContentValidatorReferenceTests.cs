using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Realm.Foundation.Catalog;
using Realm.Foundation.Catalog.Editor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    /// <summary>Ator de teste com referências em campo, lista e struct aninhada (o esquema real do chefe é do épico 21).</summary>
    internal sealed class BossRefTeste : Definition
    {
        [Serializable]
        internal struct Loot
        {
            [SerializeField] internal DefinitionRef item;
        }

        [Serializable]
        internal sealed class Phase
        {
            [SerializeField] internal Loot reward;
        }

        [SerializeField] internal DefinitionRef drop;
        [SerializeField] internal List<DefinitionRef> extras = new List<DefinitionRef>();
        [SerializeField] internal Phase[] phases = Array.Empty<Phase>();
    }

    /// <summary>Definição com campo proibido do tipo Definition.</summary>
    internal sealed class DirectRefTeste : Definition
    {
        [SerializeField] internal ItemDefTeste arma;
    }

    /// <summary>catalogo-011: referência inexistente é erro com o caminho e o ID (GDD 6, AC 4).</summary>
    public sealed class ContentValidatorReferenceTests
    {
        private const string BossPath = "Assets/Content/Definitions/ator/chefe_arena.asset";
        private const string LiveItem = "item.espada_longa_ferro";

        private readonly List<Definition> _created = new List<Definition>();

        [TearDown]
        public void TearDown()
        {
            foreach (Definition definition in _created) Object.DestroyImmediate(definition);
            _created.Clear();
        }

        private T Create<T>(string id) where T : Definition
        {
            var definition = ScriptableObject.CreateInstance<T>();
            using (var serialized = new SerializedObject(definition))
            {
                serialized.FindProperty("id").stringValue = id;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            _created.Add(definition);
            return definition;
        }

        private ValidationEntry[] RefErrors(Definition subject, ValidationOptions options = null)
        {
            var items = new[]
            {
                new ValidationItem(subject, BossPath),
                new ValidationItem(Create<ItemDefTeste>(LiveItem), "Assets/Content/Definitions/item/espada.asset"),
            };
            options ??= new ValidationOptions();
            options.RegisteredPrefixes ??= new HashSet<string> { "item", "ator", "tag" };
            return ContentValidator.Validate(items, new object[0], options).Entries
                .Where(e => e.Code == ValidationCodes.MissingReference || e.Code == ValidationCodes.RetiredReference
                            || e.Code == ValidationCodes.DefinitionField).ToArray();
        }

        private BossRefTeste Boss(string drop)
        {
            BossRefTeste boss = Create<BossRefTeste>("ator.chefe_arena");
            boss.drop = new DefinitionRef(drop);
            return boss;
        }

        [Test]
        public void MissingDrop_GivesReferenceErrorWithPathAndId()
        {
            // Act
            ValidationEntry[] errors = RefErrors(Boss("item.inexistente"));

            // Assert
            Assert.AreEqual(1, errors.Length);
            Assert.AreEqual(ValidationCodes.MissingReference, errors[0].Code);
            Assert.AreEqual(ValidationSeverity.Error, errors[0].Severity);
            CollectionAssert.AreEqual(new[] { BossPath }, errors[0].Paths);
            StringAssert.Contains("item.inexistente", errors[0].Message);
            StringAssert.Contains("drop", errors[0].Message);
        }

        [Test]
        public void LiveDrop_Passes()
        {
            CollectionAssert.IsEmpty(RefErrors(Boss(LiveItem)));
        }

        [Test]
        public void AliasOfLiveId_Passes()
        {
            // Arrange
            var options = new ValidationOptions { Aliases = new Dictionary<string, string> { ["item.espada_velha"] = LiveItem } };

            // Act / Assert
            CollectionAssert.IsEmpty(RefErrors(Boss("item.espada_velha"), options));
        }

        [Test]
        public void RetiredId_GivesError()
        {
            // Arrange
            var options = new ValidationOptions { Retired = new[] { "item.machado_antigo" } };

            // Act
            ValidationEntry[] errors = RefErrors(Boss("item.machado_antigo"), options);

            // Assert
            Assert.AreEqual(1, errors.Length);
            Assert.AreEqual(ValidationCodes.RetiredReference, errors[0].Code);
        }

        [Test]
        public void MissingRefsInListAndNestedStruct_GiveOneErrorEach()
        {
            // Arrange
            BossRefTeste boss = Boss(LiveItem);
            boss.extras = new List<DefinitionRef> { new DefinitionRef(LiveItem), new DefinitionRef("item.faltante_a") };
            boss.phases = new[] { new BossRefTeste.Phase { reward = new BossRefTeste.Loot { item = new DefinitionRef("item.faltante_b") } } };

            // Act
            ValidationEntry[] errors = RefErrors(boss);

            // Assert
            Assert.AreEqual(2, errors.Length);
            Assert.IsTrue(errors.Any(e => e.Message.Contains("extras[1]") && e.Message.Contains("item.faltante_a")));
            Assert.IsTrue(errors.Any(e => e.Message.Contains("phases[0].reward.item") && e.Message.Contains("item.faltante_b")));
        }

        [Test]
        public void DefinitionTypedField_GivesErrorWithFieldName()
        {
            // Act
            ValidationEntry[] errors = RefErrors(Create<DirectRefTeste>("ator.guarda"));

            // Assert
            Assert.AreEqual(1, errors.Length);
            Assert.AreEqual(ValidationCodes.DefinitionField, errors[0].Code);
            StringAssert.Contains("arma", errors[0].Message);
            CollectionAssert.AreEqual(new[] { BossPath }, errors[0].Paths);
        }

        [Test]
        public void TagLocalKey_ExpandsToTagPrefix()
        {
            // Arrange
            BossRefTeste boss = Boss(LiveItem);
            using (var serialized = new SerializedObject(boss))
            {
                SerializedProperty tags = serialized.FindProperty("tags");
                tags.arraySize = 2;
                tags.GetArrayElementAtIndex(0).FindPropertyRelative("id").stringValue = "arma.espada";
                tags.GetArrayElementAtIndex(1).FindPropertyRelative("id").stringValue = "arma.lanca";
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            var items = new[]
            {
                new ValidationItem(boss, BossPath),
                new ValidationItem(Create<ItemDefTeste>(LiveItem), "Assets/Content/Definitions/item/espada.asset"),
                new ValidationItem(Create<TagDefTeste>("tag.arma.espada"), "Assets/Content/Definitions/tag/espada.asset"),
            };
            var options = new ValidationOptions { RegisteredPrefixes = new HashSet<string> { "item", "ator", "tag" } };

            // Act
            var errors = ContentValidator.Validate(items, new object[0], options).Entries
                .Where(e => e.Code == ValidationCodes.MissingReference).ToArray();

            // Assert: a chave local que existe passa; a que falta acusa o ID expandido.
            Assert.AreEqual(1, errors.Length);
            StringAssert.Contains("tag.arma.lanca", errors[0].Message);
        }

        [Test]
        public void EmptyRef_IsIgnored()
        {
            CollectionAssert.IsEmpty(RefErrors(Boss("")));
        }
    }
}
