using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Realm.Foundation.Catalog;
using UnityEngine;
using UnityEngine.TestTools;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    /// <summary>catalogo-007: alteração de definição em jogo é recusada (restaurada) com erro no log (AC 12).</summary>
    public sealed class DefinitionIntegrityTests
    {
        private CatalogFixtures _fixtures;
        private ContentCatalog _catalog;

        [SetUp]
        public void SetUp()
        {
            _fixtures = new CatalogFixtures();
            _catalog = new ContentCatalog();
            _catalog.Build(_fixtures.Manifest, _fixtures.Config);
        }

        [TearDown]
        public void TearDown()
        {
            _catalog.Dispose();
            _fixtures.Dispose();
        }

        private ItemDefTeste Runtime(string id) => _catalog.Get<ItemDefTeste>(_catalog.Resolve(id, "teste"));

        private static void SetPrivate(Definition definition, string name, object value) =>
            typeof(Definition).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(definition, value);

        [Test]
        public void ChangedField_RestoredWithErrorNamingIdAndField()
        {
            // Arrange
            ItemDefTeste sword = Runtime(CatalogFixtures.SwordId);
            SetPrivate(sword, "versao_dados", 2);
            LogAssert.Expect(LogType.Error, new Regex(@"item\.espada_longa_ferro.*versao_dados"));

            // Act
            int restored = _catalog.VerifyIntegrity();

            // Assert
            Assert.AreEqual(1, restored);
            Assert.AreEqual(1, sword.DataVersion, "O valor alterado não sobrevive à verificação.");
        }

        [Test]
        public void NoChange_NothingLogged()
        {
            Assert.AreEqual(0, _catalog.VerifyIntegrity());
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void ChangedCollection_Restored()
        {
            ItemDefTeste sword = Runtime(CatalogFixtures.SwordId);
            var field = typeof(Definition).GetField("tags", BindingFlags.Instance | BindingFlags.NonPublic);
            var tags = (DefinitionRef[])field.GetValue(sword);
            field.SetValue(sword, new DefinitionRef[0]);
            LogAssert.Expect(LogType.Error, new Regex(@"item\.espada_longa_ferro.*tags"));

            _catalog.VerifyIntegrity();

            Assert.AreEqual(tags.Length, ((DefinitionRef[])field.GetValue(sword)).Length, "O campo serializado volta.");
            Assert.AreEqual(tags.Length, sword.Tags.Count);
            Assert.AreEqual("tag.arma.espada", sword.Tags[0].Id);
        }

        [Test]
        public void TwoChangedDefinitions_TwoErrors()
        {
            SetPrivate(Runtime(CatalogFixtures.SwordId), "versao_dados", 5);
            SetPrivate(Runtime(CatalogFixtures.OtherId), "chave_nome", "outra");
            LogAssert.Expect(LogType.Error, new Regex(@"item\.espada_longa_ferro.*versao_dados"));
            LogAssert.Expect(LogType.Error, new Regex(@"item\.adaga.*chave_nome"));

            Assert.AreEqual(2, _catalog.VerifyIntegrity());
        }

        [Test]
        public void Definition_HasNoPublicSetter()
        {
            var setters = typeof(Definition).GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.SetMethod != null && p.SetMethod.IsPublic && p.DeclaringType == typeof(Definition))
                .Select(p => p.Name).ToArray();

            CollectionAssert.IsEmpty(setters);
        }
    }
}
