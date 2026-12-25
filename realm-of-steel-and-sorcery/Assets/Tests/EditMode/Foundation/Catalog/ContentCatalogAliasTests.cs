using System.Text.RegularExpressions;
using NUnit.Framework;
using Realm.Foundation.Catalog;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    public sealed class ContentCatalogAliasTests
    {
        [Test]
        public void DirectAlias_ResolvesCanonicalItemWithoutAddingDefinitions()
        {
            using var assets = new CatalogFixtures();
            assets.SetAliases(("item.espada_ferro", CatalogFixtures.SwordId));
            using var catalog = new ContentCatalog();
            catalog.Build(assets.Manifest, assets.Config);

            var alias = catalog.Resolve("item.espada_ferro", "teste");

            Assert.That(alias, Is.EqualTo(catalog.Resolve(CatalogFixtures.SwordId, "teste")));
            Assert.That(catalog.Get<ItemDefTeste>(alias).Id, Is.EqualTo(CatalogFixtures.SwordId));
            Assert.That(catalog.OfType("item").Count, Is.EqualTo(2));
            LogAssert.NoUnexpectedReceived();
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Chain_AcceptsTwoAndEightHops_RejectsNineRegardlessOfOrder(bool reverse)
        {
            using var assets = new CatalogFixtures();
            var links = new (string, string)[9];
            for (int i = 1; i <= 9; i++)
                links[i - 1] = ("item.a" + i, i == 1 ? CatalogFixtures.SwordId : "item.a" + (i - 1));
            if (reverse) System.Array.Reverse(links);
            assets.SetAliases(links);
            using var catalog = new ContentCatalog();
            catalog.Build(assets.Manifest, assets.Config);
            var sword = catalog.Resolve(CatalogFixtures.SwordId, "teste");

            Assert.That(catalog.Resolve("item.a2", "teste"), Is.EqualTo(sword));
            Assert.That(catalog.Resolve("item.a8", "teste"), Is.EqualTo(sword));
            LogAssert.Expect(LogType.Error, new Regex("ID ausente.*item[.]a9.*teste"));
            Assert.That(catalog.Resolve("item.a9", "teste").IsValid, Is.False);
        }

        [Test]
        public void Cycle_IsMissingWithoutBlockingBoot()
        {
            using var assets = new CatalogFixtures();
            assets.SetAliases(("item.x", "item.y"), ("item.y", "item.x"));
            using var catalog = new ContentCatalog();
            catalog.Build(assets.Manifest, assets.Config);

            LogAssert.Expect(LogType.Error, new Regex("ID ausente.*item[.]x.*teste"));
            Assert.That(catalog.Resolve("item.x", "teste").IsValid, Is.False);
            Assert.That(catalog.State, Is.EqualTo(CatalogState.Ready));
        }
    }
}
