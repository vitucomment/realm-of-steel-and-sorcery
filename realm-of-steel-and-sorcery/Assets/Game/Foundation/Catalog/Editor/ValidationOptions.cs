using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;

namespace Realm.Foundation.Catalog.Editor
{
    /// <summary>
    /// Parâmetros das regras do catálogo no Editor. Campos nulos são preenchidos por <see cref="ForProject"/>:
    /// prefixos pelos <see cref="DefinitionTypeAttribute"/> do projeto, tamanho pelo <see cref="CatalogConfig"/>.
    /// </summary>
    public sealed class ValidationOptions
    {
        /// <summary>Tamanho máximo de um ID (<c>tamanho_max_id</c>).</summary>
        public int MaxIdLength { get; set; } = 64;

        /// <summary>Prefixos de tipo registrados (primeiro nível do ID).</summary>
        public IReadOnlyCollection<string> RegisteredPrefixes { get; set; }

        /// <summary>Apelidos: ID antigo → ID novo.</summary>
        public IReadOnlyDictionary<string, string> Aliases { get; set; } = new Dictionary<string, string>(StringComparer.Ordinal);

        /// <summary>IDs aposentados.</summary>
        public IReadOnlyCollection<string> Retired { get; set; } = Array.Empty<string>();

        /// <summary>Opções do projeto: prefixos descobertos e tamanho do primeiro <c>CatalogConfig</c> encontrado.</summary>
        public static ValidationOptions ForProject()
        {
            var options = new ValidationOptions { RegisteredPrefixes = DiscoverPrefixes() };
            string guid = AssetDatabase.FindAssets("t:" + nameof(CatalogConfig)).FirstOrDefault();
            if (guid != null)
            {
                var config = AssetDatabase.LoadAssetAtPath<CatalogConfig>(AssetDatabase.GUIDToAssetPath(guid));
                if (config != null) options.MaxIdLength = config.MaxIdLength;
            }
            string manifestGuid = AssetDatabase.FindAssets("t:" + nameof(CatalogManifest)).FirstOrDefault();
            if (manifestGuid != null)
            {
                var manifest = AssetDatabase.LoadAssetAtPath<CatalogManifest>(AssetDatabase.GUIDToAssetPath(manifestGuid));
                if (manifest != null) ReadManifest(manifest, options);
            }
            return options;
        }

        /// <summary>Copia apelidos e aposentados do manifesto (campos internos, lidos pelo SerializedObject).</summary>
        public static void ReadManifest(CatalogManifest manifest, ValidationOptions options)
        {
            using var serialized = new SerializedObject(manifest);
            var aliases = new Dictionary<string, string>(StringComparer.Ordinal);
            SerializedProperty list = serialized.FindProperty("aliases");
            for (int i = 0; i < list.arraySize; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                string source = entry.FindPropertyRelative("source").stringValue;
                string target = entry.FindPropertyRelative("target").stringValue;
                if (!string.IsNullOrEmpty(source) && !string.IsNullOrEmpty(target)) aliases[source] = target;
            }
            var retired = new List<string>();
            SerializedProperty retiredList = serialized.FindProperty("retired");
            for (int i = 0; i < retiredList.arraySize; i++) retired.Add(retiredList.GetArrayElementAtIndex(i).stringValue);
            options.Aliases = aliases;
            options.Retired = retired;
        }

        /// <summary>Prefixos declarados pelos tipos de definição do projeto.</summary>
        public static HashSet<string> DiscoverPrefixes()
        {
            var prefixes = new HashSet<string>(StringComparer.Ordinal);
            foreach (Type type in TypeCache.GetTypesWithAttribute<DefinitionTypeAttribute>())
            {
                foreach (DefinitionTypeAttribute attribute in type.GetCustomAttributes(typeof(DefinitionTypeAttribute), false))
                    prefixes.Add(attribute.Prefix);
            }
            return prefixes;
        }
    }
}
