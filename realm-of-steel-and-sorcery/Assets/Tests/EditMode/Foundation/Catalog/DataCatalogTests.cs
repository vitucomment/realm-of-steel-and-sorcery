using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Catalog;
using Realm.Shared;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;
using Object = UnityEngine.Object;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    /// <summary>DTO de teste (struct), como o de um módulo sem engine.</summary>
    [Serializable]
    public struct DtoTeste
    {
        public int valor;
        public List<int> lista;
    }

    /// <summary>DTO de teste (classe): o leitor recebe uma cópia, nunca o objeto do asset.</summary>
    [Serializable]
    public sealed class DtoClasseTeste
    {
        public int valor;
    }

    [DefinitionType("teste", "teste")]
    internal sealed class DtoDefTeste : DataDefinition<DtoTeste> { }

    [DefinitionType("testec", "teste")]
    internal sealed class DtoClasseDefTeste : DataDefinition<DtoClasseTeste> { }

    /// <summary>catalogo-006: IDataCatalog&lt;TDto&gt; lê cópias imutáveis do padrão Authoring, O(1) e sem alocação.</summary>
    public sealed class DataCatalogTests
    {
        private CatalogManifest _manifest;
        private CatalogConfig _config;
        private DtoDefTeste _dtoA;
        private DtoClasseDefTeste _dtoC;
        private ItemDefTeste _item;
        private ContentCatalog _catalog;

        [SetUp]
        public void SetUp()
        {
            _dtoA = Create<DtoDefTeste>("teste.dto_a", data =>
            {
                data.FindPropertyRelative("valor").intValue = 7;
                var list = data.FindPropertyRelative("lista");
                list.arraySize = 1;
                list.GetArrayElementAtIndex(0).intValue = 3;
            });
            _dtoC = Create<DtoClasseDefTeste>("testec.dto_c", data => data.FindPropertyRelative("valor").intValue = 5);
            _item = Create<ItemDefTeste>("item.adaga", null);
            _manifest = ScriptableObject.CreateInstance<CatalogManifest>();
            _config = ScriptableObject.CreateInstance<CatalogConfig>();
            using (var serialized = new SerializedObject(_manifest))
            {
                var definitions = serialized.FindProperty("definitions");
                Definition[] all = { _dtoA, _dtoC, _item };
                definitions.arraySize = all.Length;
                for (int i = 0; i < all.Length; i++) definitions.GetArrayElementAtIndex(i).objectReferenceValue = all[i];
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            _catalog = new ContentCatalog();
            _catalog.Build(_manifest, _config);
        }

        [TearDown]
        public void TearDown()
        {
            _catalog.Dispose();
            Object.DestroyImmediate(_manifest);
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_dtoA);
            Object.DestroyImmediate(_dtoC);
            Object.DestroyImmediate(_item);
        }

        private static T Create<T>(string id, Action<SerializedProperty> fill) where T : Definition
        {
            var definition = ScriptableObject.CreateInstance<T>();
            using var serialized = new SerializedObject(definition);
            serialized.FindProperty("id").stringValue = id;
            serialized.FindProperty("tipo").stringValue = id.Substring(0, id.IndexOf('.'));
            fill?.Invoke(serialized.FindProperty("dados"));
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }

        private DefHandle Handle(string id) => _catalog.Resolve(id, "teste");

        [Test]
        public void TryGet_ReturnsDtoValues()
        {
            // Arrange
            IDataCatalog<DtoTeste> data = _catalog.Data<DtoTeste>();

            // Act
            bool found = data.TryGet(Handle("teste.dto_a"), out DtoTeste dto);

            // Assert
            Assert.IsTrue(found);
            Assert.AreEqual(7, dto.valor);
            CollectionAssert.AreEqual(new[] { 3 }, dto.lista);
        }

        [Test]
        public void AssetChangedAfterBuild_ReaderKeepsCopy()
        {
            // Arrange: muda o asset original depois da montagem, inclusive a lista interna.
            using (var serialized = new SerializedObject(_dtoA))
            {
                serialized.FindProperty("dados").FindPropertyRelative("valor").intValue = 99;
                serialized.FindProperty("dados").FindPropertyRelative("lista").GetArrayElementAtIndex(0).intValue = 42;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            // Act
            _catalog.Data<DtoTeste>().TryGet(Handle("teste.dto_a"), out DtoTeste dto);

            // Assert
            Assert.AreEqual(7, dto.valor);
            Assert.AreEqual(3, dto.lista[0]);
        }

        [Test]
        public void ClassDto_ReaderGetsCopyNotAssetObject()
        {
            _catalog.Data<DtoClasseTeste>().TryGet(Handle("testec.dto_c"), out DtoClasseTeste dto);

            Assert.AreEqual(5, dto.valor);
            Assert.IsFalse(ReferenceEquals(dto, _dtoC.Data));
        }

        [Test]
        public void InvalidOrOtherTypeHandle_ReturnsFalse()
        {
            IDataCatalog<DtoTeste> data = _catalog.Data<DtoTeste>();

            Assert.IsFalse(data.TryGet(default, out _), "Handle padrão.");
            Assert.IsFalse(data.TryGet(Handle("item.adaga"), out _), "Definição sem DTO.");
            Assert.IsFalse(data.TryGet(Handle("testec.dto_c"), out _), "Definição de outro DTO.");
            Assert.IsFalse(data.TryGet(new DefHandle(999), out DtoTeste missing), "Fora da faixa.");
            Assert.AreEqual(0, missing.valor);
        }

        [Test]
        public void UnusedDto_EmptyReader()
        {
            Assert.IsFalse(_catalog.Data<Vector3>().TryGet(Handle("teste.dto_a"), out _));
        }

        [Test]
        public void TryGet_DoesNotAllocate()
        {
            IDataCatalog<DtoTeste> data = _catalog.Data<DtoTeste>();
            DefHandle handle = Handle("teste.dto_a");
            data.TryGet(handle, out _);

            Assert.That(() => { data.TryGet(handle, out _); }, Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void DataBeforeBuild_Throws()
        {
            using var empty = new ContentCatalog();

            Assert.Throws<InvalidOperationException>(() => empty.Data<DtoTeste>());
        }
    }
}
