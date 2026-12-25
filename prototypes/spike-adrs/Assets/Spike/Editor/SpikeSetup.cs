using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Spike.EditorTools
{
    /// <summary>Configuração e builds do spike (rodar via -executeMethod).</summary>
    public static class SpikeSetup
    {
        /// <summary>Cria cenas, configura física por script de Editor e grava os assets.</summary>
        public static void Run()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var probe = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Probe").AddComponent<Spike.PlayerProbe>();
            EditorSceneManager.SaveScene(probe, "Assets/Scenes/Probe.unity");
            var arena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("ArenaMarker");
            EditorSceneManager.SaveScene(arena, "Assets/Scenes/Arena.unity");
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Probe.unity", true), new EditorBuildSettingsScene("Assets/Scenes/Arena.unity", true) };
            // ADR-010 §1: zera a matriz e religa só 6<->8 e 7<->8, por script de Editor
            for (int a = 0; a < 32; a++) for (int b = a; b < 32; b++) Physics.IgnoreLayerCollision(a, b, true);
            Physics.IgnoreLayerCollision(6, 8, false); Physics.IgnoreLayerCollision(7, 8, false);
            Physics.simulationMode = SimulationMode.Script; Physics.autoSyncTransforms = false; Physics.queriesHitTriggers = false; Physics.queriesHitBackfaces = false;
            var dm = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/DynamicsManager.asset")[0];
            EditorUtility.SetDirty(dm);
            AssetDatabase.SaveAssets();
            Debug.Log("SPIKE_SETUP_DONE");
        }

        static string Arg(string n) => Environment.GetCommandLineArgs().SkipWhile(x => x != n).Skip(1).FirstOrDefault();

        /// <summary>Build de player: -spikeBuildOut caminho, -spikeDev true|false, -spikeBackend Mono|IL2CPP.</summary>
        public static void Build()
        {
            bool dev = Arg("-spikeDev") == "true"; bool il2cpp = Arg("-spikeBackend") == "IL2CPP";
            var nt = NamedBuildTarget.Standalone;
            PlayerSettings.SetScriptingBackend(nt, il2cpp ? ScriptingImplementation.IL2CPP : ScriptingImplementation.Mono2x);
            PlayerSettings.SetManagedStrippingLevel(nt, ManagedStrippingLevel.Medium);
            var opts = new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Probe.unity" }, locationPathName = Arg("-spikeBuildOut"), target = BuildTarget.StandaloneWindows64, options = dev ? BuildOptions.Development : BuildOptions.None };
            var r = BuildPipeline.BuildPlayer(opts);
            Debug.Log($"SPIKE_BUILD result={r.summary.result} errors={r.summary.totalErrors} dev={dev} il2cpp={il2cpp}");
            EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        /// <summary>ADR-004 item 3: build com pré-processador que lança BuildFailedException.</summary>
        public static void BuildExpectFail()
        {
            File.WriteAllText("Temp/spike-fail-build.flag", "1");
            BuildReport r = null; Exception ex = null;
            try { r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Probe.unity" }, locationPathName = Arg("-spikeBuildOut"), target = BuildTarget.StandaloneWindows64, options = BuildOptions.None }); }
            catch (Exception e) { ex = e; }
            finally { File.Delete("Temp/spike-fail-build.flag"); }
            bool exeExists = File.Exists(Arg("-spikeBuildOut"));
            Debug.Log($"SPIKE_BUILDFAIL result={(r == null ? "null" : r.summary.result.ToString())} exception={(ex == null ? "none" : ex.GetType().Name + ":" + ex.Message)} exeExists={exeExists}");
            EditorApplication.Exit(0);
        }
    }

    /// <summary>Validador que falha o build quando a flag existe (ADR-004 item 3).</summary>
    public sealed class SpikeFailingPreprocessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;
        public void OnPreprocessBuild(BuildReport report)
        {
            if (File.Exists("Temp/spike-fail-build.flag")) throw new BuildFailedException("SPIKE validação de catálogo falhou de propósito");
        }
    }
}
