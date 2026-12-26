using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Bootstrap;
using Realm.Foundation.Bootstrap.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-013: Play pelo Editor começa no Bootstrap e carrega a cena aberta no lugar de cena_inicial.</summary>
    public sealed class PlayModeStartSceneTests
    {
        private SceneAsset _previousStart;
        private string _previousOpen;
        private BootstrapConfig _config;

        [SetUp]
        public void SetUp()
        {
            _previousStart = EditorSceneManager.playModeStartScene;
            _previousOpen = SessionState.GetString(PlayModeSceneKeys.OpenScene, string.Empty);
            _config = ScriptableObject.CreateInstance<BootstrapConfig>();
            _config.SetScenes(new[] { new SceneEntry("Arena", "Assets/Arena.unity"), new SceneEntry("Zona", "Assets/Zona.unity") }, "Arena");
        }

        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.playModeStartScene = _previousStart;
            SessionState.SetString(PlayModeSceneKeys.OpenScene, _previousOpen);
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void ContentSceneOpen_StartsAtBootstrapAndReplacesInitialScene()
        {
            PlayModeStartScene.Prepare("Assets/Zona.unity");

            Assert.AreEqual(PlayModeSceneKeys.BootstrapScene, AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));
            string stored = SessionState.GetString(PlayModeSceneKeys.OpenScene, null);
            Assert.AreEqual("Assets/Zona.unity", stored);
            Assert.AreEqual("Zona", InitialSceneSelector.Select(_config, stored, null));
        }

        [Test]
        public void BootstrapOpen_KeepsInitialScene()
        {
            PlayModeStartScene.Prepare(PlayModeSceneKeys.BootstrapScene);

            string stored = SessionState.GetString(PlayModeSceneKeys.OpenScene, null);
            Assert.AreEqual(string.Empty, stored);
            Assert.AreEqual("Arena", InitialSceneSelector.Select(_config, stored, null));
        }

        [Test]
        public void UnsavedOrUnlistedScene_UsesInitialSceneWithWarningOnlyWhenUnlisted()
        {
            var warnings = new List<string>();

            PlayModeStartScene.Prepare(string.Empty);
            Assert.AreEqual("Arena", InitialSceneSelector.Select(_config, SessionState.GetString(PlayModeSceneKeys.OpenScene, null), warnings.Add));
            Assert.AreEqual(0, warnings.Count);

            Assert.AreEqual("Arena", InitialSceneSelector.Select(_config, "Assets/Fora.unity", warnings.Add));
            Assert.AreEqual(1, warnings.Count);
        }
    }
}
