using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Realm.Foundation.Bootstrap;
using Realm.Tests.Support.Bootstrap;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Realm.Tests.PlayMode.Bootstrap
{
    /// <summary>bootstrap-010: o GameRoot inicializa os serviços na ordem do BootstrapConfig e vai para Carregando.</summary>
    public sealed class ServiceInitOrderTests
    {
        private SimulationMode _mode;
        private GameObject _root;
        private BootstrapConfig _config;

        [SetUp]
        public void SetUp() => _mode = Physics.simulationMode;

        [TearDown]
        public void TearDown()
        {
            if (_root != null) Object.Destroy(_root);
            if (_config != null) Object.Destroy(_config);
            Physics.simulationMode = _mode;
        }

        [UnityTest]
        public IEnumerator GameRoot_InstallsInConfigOrderAndEntersLoading()
        {
            _config = TestConfigs.Create(installers: new[]
            {
                new InstallerEntry(typeof(FakeCatalogInstaller), true),
                new InstallerEntry(typeof(FakeInputInstaller), true),
                new InstallerEntry(typeof(FakeAudioInstaller), true)
            });
            _root = new GameObject("GameRoot");
            _root.SetActive(false);
            var root = _root.AddComponent<GameRoot>();
            root.SetConfig(_config);
            root.SetSceneOps(new InstantSceneOps());
            LogAssert.Expect(LogType.Log, "[Bootstrap] Install FakeCatalogInstaller");
            LogAssert.Expect(LogType.Log, "[Bootstrap] Install FakeInputInstaller");
            LogAssert.Expect(LogType.Log, "[Bootstrap] Install FakeAudioInstaller");
            // debug-001: o núcleo DevTools sempre instala em desenvolvimento, depois do selo.
            LogAssert.Expect(LogType.Log, "[Bootstrap] DevInstall DevToolsInstaller");

            _root.SetActive(true);
            Assert.AreEqual(GameStateId.Initializing, root.State);
            yield return null;
            yield return null;

            Assert.AreEqual(GameStateId.Loading, root.State);
            Assert.IsNotNull(root.Services.Resolve<FakeService<FakeAudioInstaller>>());
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator BootstrapScene_IsFirstInBuildAndWiresRealConfig()
        {
            Assert.AreEqual("Bootstrap", System.IO.Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(0)));

            LogAssert.Expect(LogType.Log, "[Bootstrap] Install ActorGenerationInstaller");
            // debug-001: o núcleo DevTools sempre instala em desenvolvimento, depois do selo.
            LogAssert.Expect(LogType.Log, "[Bootstrap] DevInstall DevToolsInstaller");
            yield return SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
            var root = Object.FindFirstObjectByType<GameRoot>();
            _root = root != null ? root.gameObject : null;
            yield return null;
            yield return null;

            Assert.IsNotNull(root);
            Assert.IsTrue(root.enabled, "GameRoot sem BootstrapConfig se desliga.");
            Assert.AreEqual(GameStateId.Loading, root.State);
            LogAssert.NoUnexpectedReceived();
        }
    }
}
