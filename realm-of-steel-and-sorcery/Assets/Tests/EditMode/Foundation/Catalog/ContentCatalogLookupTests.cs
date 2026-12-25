using System;
using System.Collections;
using System.Collections.ObjectModel;
using NUnit.Framework;
using Realm.Foundation.Catalog;
using Realm.Shared;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    public sealed class ContentCatalogLookupTests
    {
        private CatalogFixtures _assets;
        private ContentCatalog _catalog;
        private DefHandle _handle;

        [SetUp]
        public void SetUp()
        {
            _assets = new CatalogFixtures();
            _catalog = new ContentCatalog();
            _catalog.Build(_assets.Manifest, _assets.Config);
            _handle = _catalog.Resolve(CatalogFixtures.SwordId, "teste");
        }

        [TearDown]
        public void TearDown()
        {
            _catalog.Dispose();
            _assets.Dispose();
        }

        [Test]
        public void Ready_ResolveAndTryGet_ReturnSameEditorCopyWithCommonFields()
        {
            var item = _catalog.Get<ItemDefTeste>(_handle);
            bool found = _catalog.TryGet(CatalogFixtures.SwordId, out ItemDefTeste byId, "teste");

            Assert.That(_catalog.State, Is.EqualTo(CatalogState.Ready));
            Assert.That(_handle.IsValid, Is.True);
            Assert.That(item, Is.Not.SameAs(_assets.Sword));
            Assert.That(item.Id, Is.EqualTo("item.espada_longa_ferro"));
            Assert.That(item.Type, Is.EqualTo("item"));
            Assert.That(item.NameKey, Is.EqualTo("item.espada_longa_ferro.nome"));
            Assert.That(item.DataVersion, Is.EqualTo(1));
            Assert.That(item.Tags.Count, Is.EqualTo(1));
            Assert.That(item.Tags[0].Id, Is.EqualTo("tag.arma.espada"));
            Assert.That(found, Is.True);
            Assert.That(byId, Is.SameAs(item));
        }

        [Test]
        public void Tags_RejectMutationThroughList()
        {
            var tags = _catalog.Get<ItemDefTeste>(_handle).Tags;

            Assert.That(tags, Is.TypeOf<ReadOnlyCollection<DefinitionRef>>());
            Assert.Throws<NotSupportedException>(() => ((IList)tags).Add(new DefinitionRef("tag.outra")));
        }

        [Test]
        public void SameManifest_AssignsStableDistinctPositiveHandles()
        {
            using var second = new ContentCatalog();
            second.Build(_assets.Manifest, _assets.Config);
            var other = _catalog.Resolve(CatalogFixtures.OtherId, "teste");

            Assert.That(other.IsValid, Is.True);
            Assert.That(other, Is.Not.EqualTo(_handle));
            Assert.That(second.Resolve(CatalogFixtures.SwordId, "teste"), Is.EqualTo(_handle));
            Assert.That(second.Resolve(CatalogFixtures.OtherId, "teste"), Is.EqualTo(other));
            Assert.That(_catalog.Get<ItemDefTeste>(default), Is.Null);
        }

        [Test]
        public void Get_WarmedUp_AllocatesZeroBytes()
        {
            _ = _catalog.Get<ItemDefTeste>(_handle);

            Assert.That(() => { _ = _catalog.Get<ItemDefTeste>(_handle); }, Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void Dispose_DestroysOnlyEditorCopies()
        {
            var copy = _catalog.Get<ItemDefTeste>(_handle);

            _catalog.Dispose();

            Assert.That(copy == null, Is.True);
            Assert.That(_assets.Sword != null, Is.True);
        }
    }
}
