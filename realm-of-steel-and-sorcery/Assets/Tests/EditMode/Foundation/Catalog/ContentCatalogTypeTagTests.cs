using System;
using System.Collections;
using NUnit.Framework;
using Realm.Foundation.Catalog;
using Realm.Shared;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    public sealed class ContentCatalogTypeTagTests
    {
        [Test]
        public void Indexes_PreserveManifestOrder_AndDeduplicateLocalAndCanonicalTags()
        {
            using var assets = new CatalogFixtures(expanded: true);
            using var catalog = new ContentCatalog();
            catalog.Build(assets.Manifest, assets.Config);
            DefHandle Id(string id) => catalog.Resolve(id, "teste");

            var tagged = catalog.WithTag(Id("tag.arma.espada"));
            var items = catalog.OfType("item");

            CollectionAssert.AreEqual(new[] { Id(CatalogFixtures.SwordId), Id("item.sabre"), Id("item.florete") }, tagged);
            CollectionAssert.AreEqual(new[] { Id(CatalogFixtures.SwordId), Id(CatalogFixtures.OtherId),
                Id("item.sabre"), Id("item.arco"), Id("item.florete") }, items);
            Assert.Throws<NotSupportedException>(() => ((IList)items).Add(default(DefHandle)));
            Assert.Throws<NotSupportedException>(() => ((IList)tagged).Add(default(DefHandle)));
        }

        [Test]
        public void Ready_ReusesReadOnlyIndexesWithoutAllocating()
        {
            using var assets = new CatalogFixtures(expanded: true);
            using var catalog = new ContentCatalog();
            catalog.Build(assets.Manifest, assets.Config);
            var tag = catalog.Resolve("tag.arma.espada", "teste");

            Assert.That(catalog.OfType("item"), Is.SameAs(catalog.OfType("item")));
            Assert.That(catalog.WithTag(tag), Is.SameAs(catalog.WithTag(tag)));
            Assert.That(catalog.OfType("tipo_sem_defs"), Is.Empty);
            Assert.That(catalog.OfType("tipo_sem_defs"), Is.SameAs(catalog.OfType("tipo_sem_defs")));
            Assert.That(catalog.WithTag(default), Is.Empty);
            string type = "item";
            TestDelegate ofType = () =>
            {
                for (int i = 0; i < 1000; i++) _ = catalog.OfType(type);
            };
            Assert.That(ofType, Is.Not.AllocatingGCMemory());
            TestDelegate withTag = () =>
            {
                for (int i = 0; i < 1000; i++) _ = catalog.WithTag(tag);
            };
            Assert.That(withTag, Is.Not.AllocatingGCMemory());
        }
    }
}
