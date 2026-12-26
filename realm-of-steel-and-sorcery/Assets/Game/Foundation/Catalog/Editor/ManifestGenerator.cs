using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Realm.Foundation.Catalog.Editor
{
    /// <summary>
    /// Gera o CatalogManifest a partir da pasta de conteúdo (ADR-004 §3): valida antes e, sem erro, grava as definições
    /// e a tabela prefixo → tipo descoberta por <see cref="DefinitionTypeAttribute"/>. Ordem estável por caminho.
    /// </summary>
    public static class ManifestGenerator
    {
        /// <summary>Caminho do manifesto gerado.</summary>
        public const string ManifestPath = "Assets/Content/Catalog/CatalogManifest.asset";

        /// <summary>Valida e grava o manifesto. Devolve o relatório; com erro, nada é gravado.</summary>
        [MenuItem("Realm/Catálogo/Gerar manifesto")]
        public static ValidationReport Generate()
        {
            List<ValidationItem> items = ContentValidator.FindDefinitions().OrderBy(i => i.Path, System.StringComparer.Ordinal).ToList();
            ValidationReport report = ContentValidator.Validate(items);
            if (report.HasErrors)
            {
                Debug.LogError("[Catálogo] Manifesto não gerado; corrija os erros:\n" + report);
                return report;
            }

            var manifest = AssetDatabase.LoadAssetAtPath<CatalogManifest>(ManifestPath);
            if (manifest == null)
            {
                if (!AssetDatabase.IsValidFolder("Assets/Content/Catalog")) AssetDatabase.CreateFolder("Assets/Content", "Catalog");
                manifest = ScriptableObject.CreateInstance<CatalogManifest>();
                AssetDatabase.CreateAsset(manifest, ManifestPath);
            }
            Write(manifest, items, ValidationOptions.ReadRetiredFile());
            AssetDatabase.SaveAssets();
            Debug.Log($"[Catálogo] Manifesto gerado com {items.Count} definições.");
            return report;
        }

        /// <summary>Grava definições, tipos e (se dados) os IDs aposentados num manifesto existente.</summary>
        public static void Write(CatalogManifest manifest, IReadOnlyList<ValidationItem> items, IReadOnlyList<string> retired = null)
        {
            using var serialized = new SerializedObject(manifest);
            SerializedProperty definitions = serialized.FindProperty("definitions");
            definitions.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++) definitions.GetArrayElementAtIndex(i).objectReferenceValue = items[i].Definition;

            var types = TypeCache.GetTypesWithAttribute<DefinitionTypeAttribute>()
                .Select(t => (t, attr: (DefinitionTypeAttribute)System.Attribute.GetCustomAttribute(t, typeof(DefinitionTypeAttribute))))
                .OrderBy(p => p.attr.Prefix, System.StringComparer.Ordinal).ToList();
            SerializedProperty table = serialized.FindProperty("types");
            table.arraySize = types.Count;
            for (int i = 0; i < types.Count; i++)
            {
                SerializedProperty entry = table.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("prefix").stringValue = types[i].attr.Prefix;
                entry.FindPropertyRelative("assemblyQualifiedName").stringValue = types[i].t.AssemblyQualifiedName;
            }
            if (retired != null)
            {
                SerializedProperty retiredList = serialized.FindProperty("retired");
                retiredList.arraySize = retired.Count;
                for (int i = 0; i < retired.Count; i++) retiredList.GetArrayElementAtIndex(i).stringValue = retired[i];
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
