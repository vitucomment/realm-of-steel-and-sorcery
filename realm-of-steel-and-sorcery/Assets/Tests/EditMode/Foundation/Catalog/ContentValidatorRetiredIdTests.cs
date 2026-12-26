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
    /// <summary>catalogo-010: definição nova com ID aposentado é erro "ID aposentado reutilizado" (GDD 6, AC 3).</summary>
    public sealed class ContentValidatorRetiredIdTests
    {
        private const string RetiredId = "item.espada_velha";
        private const string ReusePath = "Assets/Content/Definitions/item/espada_nova.asset";

        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object o in _created) Object.DestroyImmediate(o);
            _created.Clear();
        }

        private ItemDefTeste Item(string id)
        {
            var definition = ScriptableObject.CreateInstance<ItemDefTeste>();
            using (var serialized = new SerializedObject(definition))
            {
                serialized.FindProperty("id").stringValue = id;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            _created.Add(definition);
            return definition;
        }

        private static ValidationEntry[] RetiredErrors(IEnumerable<ValidationItem> items, params string[] retired)
        {
            var options = new ValidationOptions { RegisteredPrefixes = new HashSet<string> { "item" }, Retired = retired };
            return ContentValidator.Validate(items.ToList(), new object[0], options).Entries
                .Where(e => e.Code == ValidationCodes.RetiredIdReused).ToArray();
        }

        [Test]
        public void NewDefinitionWithRetiredId_GivesRetiredReuseErrorWithIdAndPath()
        {
            // Arrange
            var items = new[] { new ValidationItem(Item(RetiredId), ReusePath) };

            // Act
            ValidationEntry[] errors = RetiredErrors(items, RetiredId);

            // Assert
            Assert.AreEqual(1, errors.Length);
            Assert.AreEqual(ValidationSeverity.Error, errors[0].Severity);
            StringAssert.Contains("ID aposentado reutilizado", errors[0].Message);
            StringAssert.Contains(RetiredId, errors[0].Message);
            CollectionAssert.AreEqual(new[] { ReusePath }, errors[0].Paths);
        }

        [Test]
        public void IdNotInRetiredList_Passes()
        {
            var items = new[] { new ValidationItem(Item("item.espada_nova"), ReusePath) };

            CollectionAssert.IsEmpty(RetiredErrors(items, RetiredId));
        }

        [Test]
        public void RetiredMatch_IsExactAndCaseSensitive()
        {
            var items = new[] { new ValidationItem(Item("item.espada_velha_2"), ReusePath) };

            CollectionAssert.IsEmpty(RetiredErrors(items, RetiredId, "item.espada"));
        }

        [Test]
        public void ParseRetiredIds_SkipsCommentsBlanksAndRepeats()
        {
            const string text = "# cabeçalho\r\nitem.a\n\n  item.b  # motivo\nitem.a\n#item.c\n";

            List<string> ids = ValidationOptions.ParseRetiredIds(text);

            CollectionAssert.AreEqual(new[] { "item.a", "item.b" }, ids);
        }

        [Test]
        public void ProjectRetiredFile_ExistsAndParses()
        {
            var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(ValidationOptions.RetiredIdsPath);

            Assert.IsNotNull(asset, ValidationOptions.RetiredIdsPath);
            Assert.IsNotNull(ValidationOptions.ParseRetiredIds(asset.text));
        }

        [Test]
        public void ManifestWrite_IncludesRetiredIds()
        {
            // Arrange
            var manifest = ScriptableObject.CreateInstance<CatalogManifest>();
            _created.Add(manifest);
            var options = new ValidationOptions();

            // Act
            ManifestGenerator.Write(manifest, new List<ValidationItem>(), new[] { RetiredId, "item.b" });
            ValidationOptions.ReadManifest(manifest, options);

            // Assert
            CollectionAssert.AreEqual(new[] { RetiredId, "item.b" }, options.Retired);
        }
    }
}
