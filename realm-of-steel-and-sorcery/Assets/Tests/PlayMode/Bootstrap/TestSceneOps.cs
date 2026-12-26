using System.Collections.Generic;
using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.PlayMode.Bootstrap
{
    /// <summary>Operações de cena que terminam na hora, sem cena real; para testes que só precisam do fluxo.</summary>
    internal sealed class InstantSceneOps : ISceneOps
    {
        private sealed class Done : ISceneOperation { public bool IsDone => true; }
        internal readonly List<string> Loaded = new List<string>();
        public ISceneOperation LoadAdditive(string path) { Loaded.Add(path); return new Done(); }
        public ISceneOperation Unload(string path) => new Done();
        public IReadOnlyList<IReadinessParticipant> Activate(string path, ServiceRegistry services) => System.Array.Empty<IReadinessParticipant>();
    }

    /// <summary>Carrega cenas de teste fora do build pelo Editor (LoadSceneAsyncInPlayMode).</summary>
    internal sealed class EditorSceneOps : UnitySceneOps
    {
        protected override AsyncOperation StartLoad(string path)
        {
#if UNITY_EDITOR
            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(path,
                new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Additive));
#else
            return base.StartLoad(path);
#endif
        }
    }

    internal static class TestConfigs
    {
        internal const string TestArenaPath = "Assets/Tests/PlayMode/Bootstrap/Scenes/TestArena.unity";

        /// <summary>Config de teste com uma cena "Arena" e os instaladores dados.</summary>
        internal static BootstrapConfig Create(string arenaPath = "Fake/Arena.unity", params InstallerEntry[] installers)
        {
            var config = ScriptableObject.CreateInstance<BootstrapConfig>();
            config.SetScenes(new[] { new SceneEntry("Arena", arenaPath) }, "Arena");
            config.SetInstallers(installers);
            return config;
        }
    }
}
