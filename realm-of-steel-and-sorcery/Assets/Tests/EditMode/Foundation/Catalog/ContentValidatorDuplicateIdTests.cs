using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Realm.Foundation.Catalog;
using Realm.Foundation.Catalog.Editor;
using UnityEditor;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    /// <summary>Validador de dono que a descoberta do Editor deve achar.</summary>
    internal sealed class DiscoverableTagValidator : IDefinitionValidator<TagDefTeste>
    {
        public void Validate(TagDefTeste def, IValidationContext ctx) { }
    }

    /// <summary>catalogo-008: ID duplicado é erro com os caminhos (GDD 6, AC 1), e validadores de dono entram no relatório.</summary>
    public sealed class ContentValidatorDuplicateIdTests
    {
        private const string PathA = "Assets/Content/Definitions/item/a.asset";
        private const string PathB = "Assets/Content/Definitions/item/b.asset";
        private const string PathC = "Assets/Content/Definitions/item/c.asset";

        private sealed class WarnValidator : IDefinitionValidator<ItemDefTeste>
        {
            internal int Calls;

            public void Validate(ItemDefTeste def, IValidationContext ctx)
            {
                Calls++;
                ctx.Warning("teste_aviso", "Aviso de teste para " + def.Id);
            }
        }

        private readonly List<Definition> _created = new List<Definition>();

        [TearDown]
        public void TearDown()
        {
            foreach (Definition definition in _created) Object.DestroyImmediate(definition);
            _created.Clear();
        }

        private ValidationItem Item(string id, string path)
        {
            var definition = ScriptableObject.CreateInstance<ItemDefTeste>();
            using (var serialized = new SerializedObject(definition))
            {
                serialized.FindProperty("id").stringValue = id;
                serialized.FindProperty("tipo").stringValue = "item";
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            _created.Add(definition);
            return new ValidationItem(definition, path);
        }

        private static ValidationReport Run(params ValidationItem[] items) =>
            ContentValidator.Validate(items, new object[0]);

        [Test]
        public void TwoSameIds_OneErrorWithBothPaths()
        {
            // Arrange / Act
            ValidationReport report = Run(Item("item.espada_longa_ferro", PathA), Item("item.espada_longa_ferro", PathB));

            // Assert
            Assert.AreEqual(1, report.Entries.Count);
            ValidationEntry entry = report.Entries[0];
            Assert.AreEqual(ValidationSeverity.Error, entry.Severity);
            Assert.AreEqual(ValidationCodes.DuplicateId, entry.Code);
            StringAssert.Contains("ID duplicado", entry.Message);
            StringAssert.Contains("item.espada_longa_ferro", entry.Message);
            StringAssert.Contains(PathA, entry.Message);
            StringAssert.Contains(PathB, entry.Message);
            CollectionAssert.AreEqual(new[] { PathA, PathB }, entry.Paths);
            Assert.IsTrue(report.HasErrors);
        }

        [Test]
        public void ThreeRepeats_SingleErrorWithThreePaths()
        {
            ValidationReport report = Run(Item("item.x", PathC), Item("item.x", PathA), Item("item.x", PathB));

            Assert.AreEqual(1, report.Entries.Count);
            CollectionAssert.AreEqual(new[] { PathA, PathB, PathC }, report.Entries[0].Paths);
        }

        [Test]
        public void DistinctIds_EmptyReport()
        {
            ValidationReport report = Run(Item("item.a", PathA), Item("item.b", PathB));

            Assert.AreEqual(0, report.Entries.Count);
            Assert.IsFalse(report.HasErrors);
        }

        [Test]
        public void InputOrder_SameResult()
        {
            string forward = Run(Item("item.x", PathA), Item("item.x", PathB)).ToString();
            string backward = Run(Item("item.x", PathB), Item("item.x", PathA)).ToString();

            Assert.AreEqual(forward, backward, "Sem 'o último vence': a ordem não muda o relatório.");
        }

        [Test]
        public void OwnerValidator_WarningInSameReport()
        {
            var validator = new WarnValidator();

            ValidationReport report = ContentValidator.Validate(
                new[] { Item("item.espada_longa_ferro", PathA), Item("item.espada_longa_ferro", PathB) },
                new object[] { validator });

            Assert.AreEqual(2, validator.Calls);
            Assert.AreEqual(1, report.Entries.Count(e => e.Severity == ValidationSeverity.Error));
            ValidationEntry warning = report.Entries.First(e => e.Severity == ValidationSeverity.Warning);
            Assert.AreEqual("teste_aviso", warning.Code);
            Assert.AreEqual("item.espada_longa_ferro", warning.Id);
        }

        [Test]
        public void Discovery_FindsOwnerValidators()
        {
            List<object> found = ContentValidator.DiscoverValidators();

            Assert.IsTrue(found.Any(v => v is DiscoverableTagValidator), "Validador de dono com construtor vazio é achado.");
        }
    }
}
