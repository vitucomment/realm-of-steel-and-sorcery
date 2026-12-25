using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Realm.Tooling.Editor
{
    /// <summary>
    /// Janela do menu <c>Realm &gt; Novo módulo...</c>: coleta camada, módulo, opção sem engine e referências,
    /// e só chama <see cref="ModuleTemplate.Create(string, string, bool, string, IReadOnlyList{string})"/>.
    /// Toda a regra fica no método estático testável.
    /// </summary>
    internal sealed class ModuleTemplateWindow : EditorWindow
    {
        private int _layerIndex = 1; // Core
        private string _module = string.Empty;
        private bool _noEngineReferences;
        private string _references = string.Join(", ", ModuleTemplate.DefaultReferences);

        /// <summary>Abre a janela. Chamado pelo menu.</summary>
        [MenuItem("Realm/Novo módulo...")]
        private static void Open()
        {
            var window = GetWindow<ModuleTemplateWindow>(true, "Novo módulo", true);
            window.minSize = new Vector2(420f, 150f);
        }

        private void OnGUI()
        {
            var layers = new string[ModuleTemplate.Layers.Count];
            ModuleTemplate.Layers.CopyTo(layers, 0);

            _layerIndex = EditorGUILayout.Popup("Camada", _layerIndex, layers);
            _module = EditorGUILayout.TextField("Módulo", _module);
            _noEngineReferences = EditorGUILayout.Toggle("Sem engine", _noEngineReferences);
            _references = EditorGUILayout.TextField("Referências (vírgula)", _references);
            EditorGUILayout.HelpBox(
                "Depois de criar, acrescente a linha do asmdef em tools/ci/assembly-matrix.json.", MessageType.Info);

            if (!GUILayout.Button("Criar")) return;

            // Diálogo, Refresh e Close fora do OnGUI: evita quebrar o layout do IMGUI no meio do evento.
            string layer = layers[_layerIndex];
            string module = (_module ?? string.Empty).Trim();
            bool noEngine = _noEngineReferences;
            string[] references = ParseReferences(_references);
            EditorApplication.delayCall += () => CreateModule(layer, module, noEngine, references);
        }

        private void CreateModule(string layer, string module, bool noEngine, string[] references)
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            ModuleTemplateResult result = ModuleTemplate.Create(layer, module, noEngine, projectRoot, references);
            if (!result.Succeeded)
            {
                EditorUtility.DisplayDialog("Novo módulo", result.Error, "OK");
                return;
            }

            AssetDatabase.Refresh();
            string assetPath = Path.GetRelativePath(projectRoot, result.AsmdefPath).Replace('\\', '/');
            EditorGUIUtility.PingObject(AssetDatabase.LoadMainAssetAtPath(assetPath));
            UnityEngine.Debug.Log($"Módulo criado: {assetPath}. Falta a linha em tools/ci/assembly-matrix.json.");
            if (this != null) Close();
        }

        private static string[] ParseReferences(string text)
        {
            var list = new List<string>();
            foreach (string part in (text ?? string.Empty).Split(','))
            {
                string trimmed = part.Trim();
                if (trimmed.Length > 0) list.Add(trimmed);
            }
            return list.ToArray();
        }
    }
}
