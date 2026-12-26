using System.Collections;
using NUnit.Framework;
using Realm.Foundation.Bootstrap;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Realm.Tests.PlayMode.Bootstrap
{
    /// <summary>bootstrap-014: a primeira cena vem de cena_inicial e entra aditiva (critério 5 do GDD 59).</summary>
    public sealed class InitialSceneLoadTests
    {
        private SimulationMode _mode;
        private BootstrapConfig _config;
        private GameObject _root;

        [SetUp]
        public void SetUp() => _mode = Physics.simulationMode;

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_root != null) Object.Destroy(_root);
            if (_config != null) Object.Destroy(_config);
            Scene arena = SceneManager.GetSceneByPath(TestConfigs.TestArenaPath);
            if (arena.isLoaded) yield return SceneManager.UnloadSceneAsync(arena);
            Physics.simulationMode = _mode;
        }

        [UnityTest]
        public IEnumerator InitialScene_IsLoadedAdditivelyAndGameReachesPlaying()
        {
            _config = TestConfigs.Create(TestConfigs.TestArenaPath);
            _root = new GameObject("GameRoot");
            _root.SetActive(false);
            var root = _root.AddComponent<GameRoot>();
            root.SetConfig(_config);
            root.SetSceneOps(new EditorSceneOps());
            Scene host = _root.scene;
            var visited = new System.Collections.Generic.List<GameStateId>();

            _root.SetActive(true);
            root.Services.Resolve<GameStateMachine>().StateChanged += (from, to, reason) => visited.Add(to);
            float limit = Time.realtimeSinceStartup + 10f;
            while (root.State != GameStateId.Playing && Time.realtimeSinceStartup < limit) yield return null;

            Assert.AreEqual(GameStateId.Playing, root.State);
            CollectionAssert.AreEqual(new[] { GameStateId.Loading, GameStateId.Playing }, visited);
            Scene arena = SceneManager.GetSceneByPath(TestConfigs.TestArenaPath);
            Assert.IsTrue(arena.isLoaded, "TestArena carregada.");
            Assert.AreEqual(arena, SceneManager.GetActiveScene(), "TestArena é a cena ativa.");
            Assert.IsTrue(host.isLoaded, "A cena do GameRoot continua carregada.");
            Assert.AreEqual(TestConfigs.TestArenaPath, root.Transitioner.CurrentScenePath);
            Assert.IsNotNull(Object.FindFirstObjectByType<SceneContext>().Services, "O SceneContext foi ligado ao contexto global.");
        }
    }
}
