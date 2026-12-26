using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Realm.Foundation.Catalog;
using Realm.Foundation.Catalog.Editor;
using UnityEditor;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    /// <summary>catalogo-009: formato de ID e tipo registrado (GDD 6, AC 2; regras 2 e 7).</summary>
    public sealed class ContentValidatorIdFormatTests
    {
        private const string PathPrefix = "Assets/Content/Definitions/item/";

        private readonly List<Definition> _created = new List<Definition>();
        private CatalogConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<CatalogConfig>();

        [TearDown]
        public void TearDown()
        {
            foreach (Definition definition in _created) Object.DestroyImmediate(definition);
            _created.Clear();
            Object.DestroyImmediate(_config);
        }

        private ValidationOptions Options() => new ValidationOptions
        {
            MaxIdLength = _config.MaxIdLength,
            RegisteredPrefixes = new HashSet<string> { "item", "tag", "ator" },
        };

        private ValidationItem Item(string id)
        {
            var definition = ScriptableObject.CreateInstance<ItemDefTeste>();
            using (var serialized = new SerializedObject(definition))
            {
                serialized.FindProperty("id").stringValue = id;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            _created.Add(definition);
            return new ValidationItem(definition, PathPrefix + "x.asset");
        }

        private ValidationEntry[] FormatErrors(string id) =>
            ContentValidator.Validate(new[] { Item(id) }, new object[0], Options()).Entries
                .Where(e => e.Code == ValidationCodes.IdFormat || e.Code == ValidationCodes.UnregisteredType).ToArray();

        private string IdOfLength(int length) => "item." + new string('a', length - "item.".Length);

        [TestCase("Item.Espada")]
        [TestCase("item.espada longa")]
        [TestCase("item.espáda")]
        [TestCase("item")]
        [TestCase(".item.x")]
        [TestCase("item.x.")]
        [TestCase("item..x")]
        [TestCase("item.__x")]
        [TestCase("item_.x")]
        public void MalformedId_GivesOneFormatErrorWithIdAndPath(string id)
        {
            // Act
            ValidationEntry[] errors = FormatErrors(id);

            // Assert
            Assert.AreEqual(1, errors.Length, id);
            Assert.AreEqual(ValidationCodes.IdFormat, errors[0].Code);
            Assert.AreEqual(ValidationSeverity.Error, errors[0].Severity);
            Assert.AreEqual(id, errors[0].Id);
            CollectionAssert.AreEqual(new[] { PathPrefix + "x.asset" }, errors[0].Paths);
        }

        [Test]
        public void IdOneOverMaxLength_GivesFormatError()
        {
            // Arrange
            string id = IdOfLength(_config.MaxIdLength + 1);

            // Act
            ValidationEntry[] errors = FormatErrors(id);

            // Assert
            Assert.AreEqual(1, errors.Length);
            Assert.AreEqual(ValidationCodes.IdFormat, errors[0].Code);
        }

        [Test]
        public void IdAtMaxLength_Passes()
        {
            // 64 é o próprio valor de borda do GDD.
            Assert.AreEqual(64, _config.MaxIdLength);
            CollectionAssert.IsEmpty(FormatErrors(IdOfLength(_config.MaxIdLength)));
        }

        [TestCase("item.espada_longa_ferro")]
        [TestCase("item.espada_2")]
        [TestCase("tag.arma.espada")]
        public void WellFormedId_Passes(string id)
        {
            CollectionAssert.IsEmpty(FormatErrors(id));
        }

        [Test]
        public void UnregisteredPrefix_GivesUnregisteredTypeError()
        {
            // Act
            ValidationEntry[] errors = FormatErrors("xyz.espada");

            // Assert
            Assert.AreEqual(1, errors.Length);
            Assert.AreEqual(ValidationCodes.UnregisteredType, errors[0].Code);
            StringAssert.Contains("xyz", errors[0].Message);
        }

        [Test]
        public void DefaultOptions_DiscoverTestDefinitionPrefixes()
        {
            // Act
            HashSet<string> prefixes = ValidationOptions.DiscoverPrefixes();

            // Assert
            Assert.IsTrue(prefixes.IsSupersetOf(new[] { "item", "tag", "ator" }));
        }
    }
}
