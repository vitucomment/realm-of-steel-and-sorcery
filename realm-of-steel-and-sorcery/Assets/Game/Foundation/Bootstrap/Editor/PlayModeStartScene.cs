using UnityEditor;
using UnityEditor.SceneManagement;

namespace Realm.Foundation.Bootstrap.Editor
{
    /// <summary>
    /// No Editor, Play em qualquer cena começa pela cena Bootstrap (ADR-003) e guarda a cena aberta para o
    /// runtime carregar no lugar de cena_inicial. Ex.: <c>PlayModeStartScene.Prepare("Assets/Arena.unity");</c>
    /// </summary>
    [InitializeOnLoad]
    public static class PlayModeStartScene
    {
        static PlayModeStartScene()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            AssignStartScene();
        }

        private static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change != PlayModeStateChange.ExitingEditMode) return;
            var active = EditorSceneManager.GetActiveScene();
            // O Test Framework entra no Play pela própria cena InitTestScene...: não desviar para a Bootstrap.
            if (active.name.StartsWith("InitTestScene", System.StringComparison.Ordinal))
            {
                EditorSceneManager.playModeStartScene = null;
                SessionState.SetString(PlayModeSceneKeys.OpenScene, string.Empty);
                return;
            }
            Prepare(active.path);
        }

        /// <summary>Aponta o Play para a Bootstrap e guarda a cena ativa (vazio se for a própria Bootstrap ou não salva).</summary>
        public static void Prepare(string activeScenePath)
        {
            AssignStartScene();
            bool content = !string.IsNullOrEmpty(activeScenePath) && activeScenePath != PlayModeSceneKeys.BootstrapScene;
            SessionState.SetString(PlayModeSceneKeys.OpenScene, content ? activeScenePath : string.Empty);
        }

        private static void AssignStartScene() =>
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(PlayModeSceneKeys.BootstrapScene);
    }
}
