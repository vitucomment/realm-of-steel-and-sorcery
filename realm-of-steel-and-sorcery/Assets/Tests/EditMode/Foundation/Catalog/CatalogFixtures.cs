using System;
using Realm.Foundation.Catalog;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    [DefinitionType("item", "teste")]
    internal sealed class ItemDefTeste : Definition { }

    internal sealed class CatalogFixtures : IDisposable
    {
        internal const string SwordId = "item.espada_longa_ferro";
        internal const string OtherId = "item.adaga";
        internal readonly ItemDefTeste Sword = CreateItem(SwordId);
        private readonly ItemDefTeste _other = CreateItem(OtherId);
        internal readonly CatalogManifest Manifest = ScriptableObject.CreateInstance<CatalogManifest>();
        internal readonly CatalogConfig Config = ScriptableObject.CreateInstance<CatalogConfig>();

        internal CatalogFixtures()
        {
            using var serialized = new SerializedObject(Manifest);
            var definitions = serialized.FindProperty("definitions");
            definitions.arraySize = 2;
            definitions.GetArrayElementAtIndex(0).objectReferenceValue = Sword;
            definitions.GetArrayElementAtIndex(1).objectReferenceValue = _other;
            var types = serialized.FindProperty("types");
            types.arraySize = 1;
            var item = types.GetArrayElementAtIndex(0);
            item.FindPropertyRelative("prefix").stringValue = "item";
            item.FindPropertyRelative("assemblyQualifiedName").stringValue = typeof(ItemDefTeste).AssemblyQualifiedName;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static ItemDefTeste CreateItem(string id)
        {
            var item = ScriptableObject.CreateInstance<ItemDefTeste>();
            using var serialized = new SerializedObject(item);
            serialized.FindProperty("id").stringValue = id;
            serialized.FindProperty("tipo").stringValue = "item";
            serialized.FindProperty("chave_nome").stringValue = id + ".nome";
            serialized.FindProperty("versao_dados").intValue = 1;
            var tags = serialized.FindProperty("tags");
            tags.arraySize = 1;
            tags.GetArrayElementAtIndex(0).FindPropertyRelative("id").stringValue = "tag.arma.espada";
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return item;
        }

        public void Dispose()
        {
            Object.DestroyImmediate(Manifest);
            Object.DestroyImmediate(Config);
            Object.DestroyImmediate(Sword);
            Object.DestroyImmediate(_other);
        }
    }
}
