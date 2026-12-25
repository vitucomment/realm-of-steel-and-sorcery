// PROTOTYPE - NOT FOR PRODUCTION
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using UnityEngine.VFX;

namespace Spike.Presentation.EditorTools
{
    /// <summary>Bloco 5: URP + Renderer Feature, VFX, Addressables, cena PresentationProbe e build. -executeMethod Spike.Presentation.EditorTools.PresentationSetup.Run</summary>
    public static class PresentationSetup
    {
        const string D = "Assets/Spike/Presentation/Generated/";
        static string Arg(string n) => Environment.GetCommandLineArgs().SkipWhile(x => x != n).Skip(1).FirstOrDefault();

        public static void Run()
        {
            int code = 0;
            try
            {
                if (AssetDatabase.IsValidFolder(D.TrimEnd('/'))) AssetDatabase.DeleteAsset(D.TrimEnd('/')); // só os gerados por este script
                Directory.CreateDirectory(D); AssetDatabase.Refresh();
                // URP: asset + renderer com a GlyphFeature
                var rd = ScriptableObject.CreateInstance<UniversalRendererData>();
                rd.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset"); Debug.Log($"PRES postProcessData={(rd.postProcessData != null)}"); AssetDatabase.CreateAsset(rd, D + "Renderer.asset");
                var feat = ScriptableObject.CreateInstance<GlyphFeature>(); feat.name = "Glyph"; AssetDatabase.AddObjectToAsset(feat, rd);
                rd.rendererFeatures.Add(feat);
                AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feat, out string _, out long fid);
                var rso = new SerializedObject(rd); var map = rso.FindProperty("m_RendererFeatureMap"); map.arraySize = 1; map.GetArrayElementAtIndex(0).longValue = fid; rso.ApplyModifiedPropertiesWithoutUndo();
                rd.SetDirty(); EditorUtility.SetDirty(rd);
                // FBX do bloco 3 sem materiais legados (ficariam rosa no URP): usa o material padrão do pipeline
                foreach (var f in new[] { "Combo", "Step", "TwoHand" }) { var mi = (ModelImporter)AssetImporter.GetAtPath("Assets/Spike/Art/" + f + ".fbx"); if (mi.materialImportMode != ModelImporterMaterialImportMode.None) { mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.SaveAndReimport(); } }
                var urp = UniversalRenderPipelineAsset.Create(rd); AssetDatabase.CreateAsset(urp, D + "URP.asset");
                GraphicsSettings.defaultRenderPipeline = urp;
                for (int q = 0; q < QualitySettings.names.Length; q++) { QualitySettings.SetQualityLevel(q, false); QualitySettings.renderPipeline = urp; }
                // VFX: cópia do template Simple_Loop
                var tpl = AssetDatabase.FindAssets("Simple_Loop t:VisualEffectAsset").Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p => p.Contains("Templates"));
                if (!File.Exists(D + "Loop.vfx")) AssetDatabase.CopyAsset(tpl, D + "Loop.vfx");
                var vfx = AssetDatabase.LoadAssetAtPath<VisualEffectAsset>(D + "Loop.vfx");
                Debug.Log($"PRES vfxTemplate={tpl} loaded={vfx != null}");
                // UI Toolkit PanelSettings
                var ps = ScriptableObject.CreateInstance<PanelSettings>(); ps.scaleMode = PanelScaleMode.ConstantPixelSize;
                var theme = AssetDatabase.FindAssets("t:ThemeStyleSheet").Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(); if (theme != null) ps.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(theme); Debug.Log($"PRES theme={theme}"); AssetDatabase.CreateAsset(ps, D + "Panel.asset");
                // Volume de pós: saturação -100
                var profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, D + "Post.asset");
                var ca = profile.Add<ColorAdjustments>(true); ca.saturation.Override(-100f); AssetDatabase.AddObjectToAsset(ca, profile); EditorUtility.SetDirty(profile);
                // Addressables: manifesto com AssetReferenceT<AnimationClip> para o clipe Combo
                var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
                var man = ScriptableObject.CreateInstance<ClipManifest>(); AssetDatabase.CreateAsset(man, D + "Manifest.asset");
                var fbxGuid = AssetDatabase.AssetPathToGUID("Assets/Spike/Art/Combo.fbx");
                man.clip = new AssetReferenceT<AnimationClip>(fbxGuid); man.clip.SetEditorSubObject(AssetDatabase.LoadAllAssetsAtPath("Assets/Spike/Art/Combo.fbx").OfType<AnimationClip>().First(c => c.name == "Combo"));
                EditorUtility.SetDirty(man);
                settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(D + "Manifest.asset"), settings.DefaultGroup).address = "manifest";
                settings.CreateOrMoveEntry(fbxGuid, settings.DefaultGroup).address = "combo-fbx";
                AssetDatabase.SaveAssets();
                // cena
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                var cam = Camera.main; cam.transform.SetPositionAndRotation(new Vector3(0, 1, -10), Quaternion.identity);
                cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position = new Vector3(0, 1, 5); wall.transform.localScale = new Vector3(40, 30, 1);
                var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); mat.SetColor("_BaseColor", Color.green); AssetDatabase.CreateAsset(mat, D + "Green.mat"); wall.GetComponent<Renderer>().sharedMaterial = mat;
                var vol = new GameObject("Post").AddComponent<Volume>(); vol.isGlobal = true; vol.sharedProfile = profile;
                var probeGo = new GameObject("PresentationProbe"); probeGo.AddComponent<UIDocument>().panelSettings = ps; var probe = probeGo.AddComponent<PresentationProbe>();
                var so = new SerializedObject(probe); so.FindProperty("_panel").objectReferenceValue = ps; so.FindProperty("_vfx").objectReferenceValue = vfx; so.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.SaveScene(scene, "Assets/Scenes/PresentationProbe.unity");
                // ADR-004 (1): build de conteúdo
                AddressableAssetSettings.BuildPlayerContent(out var result);
                Debug.Log($"PRES addressablesBuild error='{result.Error}' duration={result.Duration:F2}s output={result.OutputPath}");
                if (!string.IsNullOrEmpty(result.Error)) code = 2;
                // build do player (janela, dev, Mono)
                var outPath = Arg("-spikeBuildOut");
                if (!string.IsNullOrEmpty(outPath))
                {
                    var nt = UnityEditor.Build.NamedBuildTarget.Standalone;
                    PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.Mono2x);
                    PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720;
                    var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/PresentationProbe.unity" }, locationPathName = outPath, target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development });
                    Debug.Log($"PRES playerBuild result={r.summary.result} errors={r.summary.totalErrors}");
                    if (r.summary.result != BuildResult.Succeeded) code = 3;
                }
            }
            catch (Exception e) { Debug.LogException(e); code = 1; }
            Debug.Log("PRES_DONE code=" + code);
            EditorApplication.Exit(code);
        }
    }
}
