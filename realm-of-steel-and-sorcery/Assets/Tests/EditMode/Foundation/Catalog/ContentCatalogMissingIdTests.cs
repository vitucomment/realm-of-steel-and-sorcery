using System.Text.RegularExpressions;
using NUnit.Framework;
using Realm.Foundation.Catalog;
using Realm.Shared;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    public sealed class ContentCatalogMissingIdTests
    {
        [TestCase("item.nao_existe", "Inventario.Teste")]
        [TestCase(null, "Inventario.Teste")]
        [TestCase("", "Inventario.Teste")]
        [TestCase("item.nao_existe", null)]
        public void Missing_ReturnsInvalidAndLogsIdAndRequester(string id, string requester)
        {
            using var assets = new CatalogFixtures();
            using var catalog = new ContentCatalog();
            catalog.Build(assets.Manifest, assets.Config);
            var error = new Regex("ID ausente.*" + Regex.Escape(id ?? "") + ".*" + Regex.Escape(requester ?? ""));
            DefHandle handle = default;

            LogAssert.Expect(LogType.Error, error);
            Assert.DoesNotThrow(() => handle = catalog.Resolve(id, requester));
            Assert.That(handle.IsValid, Is.False);
            LogAssert.Expect(LogType.Error, error);
            Assert.That(catalog.TryGet(id, out ItemDefTeste item, requester), Is.False);
            Assert.That(item, Is.Null);
            Assert.That(catalog.Get<ItemDefTeste>(default), Is.Null);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void ExistingId_ResolvesWithoutAllocationOrLog()
        {
            using var assets = new CatalogFixtures();
            using var catalog = new ContentCatalog();
            catalog.Build(assets.Manifest, assets.Config);
            Assert.That(catalog.Resolve(CatalogFixtures.SwordId, "teste").IsValid, Is.True);

            string id = CatalogFixtures.SwordId;
            string requester = "teste";
            TestDelegate resolve = () =>
            {
                for (int i = 0; i < 1000; i++) _ = catalog.Resolve(id, requester);
            };
            Assert.That(resolve, Is.Not.AllocatingGCMemory());
            LogAssert.NoUnexpectedReceived();
        }
    }
}
