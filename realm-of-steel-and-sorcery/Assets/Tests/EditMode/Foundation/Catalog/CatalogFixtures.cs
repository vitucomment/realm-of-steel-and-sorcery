using System;
using Realm.Foundation.Catalog;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Realm.Tests.EditMode.Foundation.Catalog
{
    [DefinitionType("item", "teste")]
    internal sealed class ItemDefTeste : Definition { }

    [DefinitionType("tag", "teste")]
    internal sealed class TagDefTeste : Definition { }

    [DefinitionType("ator", "teste")]
    internal sealed class ActorDefTeste : Definition { }

    internal sealed class CatalogFixtures : IDisposable
    {
        internal const string SwordId = "item.espada_longa_ferro";
        internal const string OtherId = "item.adaga";
        internal readonly ItemDefTeste Sword = Create<ItemDefTeste>(SwordId, "tag.arma.espada");
        private readonly Definition[] _definitions;
        internal readonly CatalogManifest Manifest = ScriptableObject.CreateInstance<CatalogManifest>();
        internal readonly CatalogConfig Config = ScriptableObject.CreateInstance<CatalogConfig>();

        internal CatalogFixtures(bool expanded = false)
        {
            var other = Create<ItemDefTeste>(OtherId);
            _definitions = expanded
                ? new Definition[]
                {
                    Sword, other, Create<ActorDefTeste>("ator.chefe"),
                    Create<ItemDefTeste>("item.sabre", "arma.espada"),
                    Create<ItemDefTeste>("item.arco"),
                    Create<ItemDefTeste>("item.florete", "arma.espada", "tag.arma.espada"),
                    Create<TagDefTeste>("tag.arma.espada")
                }
                : new Definition[] { Sword, other };
            using var serialized = new SerializedObject(Manifest);
            var definitions = serialized.FindProperty("definitions");
            definitions.arraySize = _definitions.Length;
            for (int i = 0; i < _definitions.Length; i++)
                definitions.GetArrayElementAtIndex(i).objectReferenceValue = _definitions[i];
            var types = serialized.FindProperty("types");
            types.arraySize = expanded ? 3 : 1;
            Register(types, 0, "item", typeof(ItemDefTeste));
            if (expanded)
            {
                Register(types, 1, "ator", typeof(ActorDefTeste));
                Register(types, 2, "tag", typeof(TagDefTeste));
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Register(SerializedProperty types, int index, string prefix, Type type)
        {
            var entry = types.GetArrayElementAtIndex(index);
            entry.FindPropertyRelative("prefix").stringValue = prefix;
            entry.FindPropertyRelative("assemblyQualifiedName").stringValue = type.AssemblyQualifiedName;
        }

        internal void SetAliases(params (string Source, string Target)[] links)
        {
            using var serialized = new SerializedObject(Manifest);
            var aliases = serialized.FindProperty("aliases");
            aliases.arraySize = links.Length;
            for (int i = 0; i < links.Length; i++)
            {
                var entry = aliases.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("source").stringValue = links[i].Source;
                entry.FindPropertyRelative("target").stringValue = links[i].Target;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T Create<T>(string id, params string[] tagIds) where T : Definition
        {
            var item = ScriptableObject.CreateInstance<T>();
            using var serialized = new SerializedObject(item);
            serialized.FindProperty("id").stringValue = id;
            serialized.FindProperty("tipo").stringValue = id.Substring(0, id.IndexOf('.'));
            serialized.FindProperty("chave_nome").stringValue = id + ".nome";
            serialized.FindProperty("versao_dados").intValue = 1;
            var tags = serialized.FindProperty("tags");
            tags.arraySize = tagIds.Length;
            for (int i = 0; i < tagIds.Length; i++)
                tags.GetArrayElementAtIndex(i).FindPropertyRelative("id").stringValue = tagIds[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return item;
        }

        public void Dispose()
        {
            Object.DestroyImmediate(Manifest);
            Object.DestroyImmediate(Config);
            foreach (var definition in _definitions) Object.DestroyImmediate(definition);
        }
    }
}
