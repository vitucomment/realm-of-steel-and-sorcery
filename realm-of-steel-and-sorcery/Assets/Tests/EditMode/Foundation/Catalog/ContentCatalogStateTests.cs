using System;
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
    public sealed class ContentCatalogStateTests
    {
        [Test]
        public void BeforeBoot_QueriesReturnMissingAndLog_ThenResolveWorks()
        {
            using var assets = new CatalogFixtures();
            using var catalog = new ContentCatalog();
            var error = new Regex("consulta antes do boot.*" + Regex.Escape(CatalogFixtures.SwordId) + ".*teste");
            Assert.That(catalog.State, Is.EqualTo(CatalogState.NotInitialized));

            LogAssert.Expect(LogType.Error, error);
            Assert.That(catalog.Resolve(CatalogFixtures.SwordId, "teste").IsValid, Is.False);
            LogAssert.Expect(LogType.Error, error);
            Assert.That(catalog.TryGet(CatalogFixtures.SwordId, out ItemDefTeste item, "teste"), Is.False);
            Assert.That(item, Is.Null);
            LogAssert.Expect(LogType.Error, new Regex("consulta antes do boot.*item"));
            Assert.That(catalog.OfType("item"), Is.Empty);
            LogAssert.Expect(LogType.Error, new Regex("consulta antes do boot"));
            Assert.That(catalog.WithTag(default), Is.Empty);

            catalog.Build(assets.Manifest, assets.Config);
            Assert.That(catalog.Resolve(CatalogFixtures.SwordId, "teste").IsValid, Is.True);
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void NewInstance_HasIndependentStateAndNoPublishedHandles()
        {
            using var assets = new CatalogFixtures();
            using var first = new ContentCatalog();
            first.Build(assets.Manifest, assets.Config);

            using var second = new ContentCatalog();

            Assert.That(first.State, Is.EqualTo(CatalogState.Ready));
            Assert.That(second.State, Is.EqualTo(CatalogState.NotInitialized));
            Assert.That(second.Get<ItemDefTeste>(new DefHandle(1)), Is.Null);
            CollectionAssert.AreEquivalent(new[] { "NotInitialized", "Ready", "Failed" }, Enum.GetNames(typeof(CatalogState)));
        }
    }
}
