// PROTOTYPE - NOT FOR PRODUCTION
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Rendering;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Debug = UnityEngine.Debug;

namespace Spike.Presentation.EditorTools
{
    /// <summary>ADR-016: cena de verificação (Adr016), cena de APV (Adr016Apv), bake e build. -executeMethod Spike.Presentation.EditorTools.Adr016Setup.Run -spikeBuildOut path</summary>
    public static class Adr016Setup
    {
        const string D = "Assets/Spike/Presentation/Adr016Gen/";
        const int GlyphLayer = 30;
        static string Arg(string n) => Environment.GetCommandLineArgs().SkipWhile(x => x != n).Skip(1).FirstOrDefault();
        static Color FromHsv(float h, float s, float v) => Color.HSVToRGB(h / 360f, s / 100f, v / 100f);

        public static void Run()
        {
            int code = 0;
            try
            {
                // Projeto: Linear, sem Static Batching, BRG Keep All, mesh buffer Raw (exigido pelo Surface Cache GI)
                PlayerSettings.colorSpace = ColorSpace.Linear;
                PlayerSettings.SetStaticBatchingForPlatform(BuildTarget.StandaloneWindows64, false);
                var gso = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]); gso.FindProperty("m_BrgStripping").intValue = (int)BatchRendererGroupStrippingMode.KeepAll; gso.ApplyModifiedPropertiesWithoutUndo();
                try { EditorGraphicsSettings.defaultMeshBufferTarget = DefaultMeshBufferTarget.Raw; } catch (Exception e) { Debug.LogWarning("ADR16 meshBufferTarget: " + e.Message); }
                Debug.Log($"ADR16 colorSpace={PlayerSettings.colorSpace} staticBatching={PlayerSettings.GetStaticBatchingForPlatform(BuildTarget.StandaloneWindows64)} brg={EditorGraphicsSettings.batchRendererGroupShaderStrippingMode} meshBuffer={EditorGraphicsSettings.defaultMeshBufferTarget}");

                if (AssetDatabase.IsValidFolder(D.TrimEnd('/'))) AssetDatabase.DeleteAsset(D.TrimEnd('/'));
                Directory.CreateDirectory(D); AssetDatabase.Refresh();

                // Materiais
                var lit = Shader.Find("Universal Render Pipeline/Lit"); var unlit = Shader.Find("Universal Render Pipeline/Unlit");
                Material M(string n, Shader s, Color c) { var m = new Material(s); m.SetColor("_BaseColor", c); AssetDatabase.CreateAsset(m, D + n + ".mat"); return m; }
                var amber = FromHsv(38, 75, 82);
                var red = FromHsv(0, 90, 95); var white = FromHsv(205, 10, 96); var yellow = FromHsv(52, 85, 96);
                var mGray = M("LitGray", lit, new Color(0.5f, 0.5f, 0.5f)); var mWhite = M("LitWhite", lit, new Color(0.8f, 0.8f, 0.8f));
                var mAmberLit = M("LitAmberBody", lit, new Color(0.45f, 0.32f, 0.15f));
                var mOverrideAmber = M("OverrideAmberUnlit", unlit, amber); var mOverrideMagenta = M("OverrideMagentaUnlit", unlit, new Color(1, 0, 1));
                var mGlyph = new[] { M("GlyphRed", unlit, red), M("GlyphWhite", unlit, white), M("GlyphYellow", unlit, yellow), M("GlyphAmber", unlit, amber) };
                var mCtlAmber = M("CtlAmberUnlit", unlit, amber); var mCtlRed = M("CtlRedUnlit", unlit, red);

                // Renderers
                UniversalRendererData MakeRenderer(string n, bool scgi)
                {
                    var rd = ScriptableObject.CreateInstance<UniversalRendererData>();
                    rd.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
                    rd.renderingMode = RenderingMode.ForwardPlus;
                    rd.opaqueLayerMask = ~(1 << GlyphLayer); rd.transparentLayerMask = ~(1 << GlyphLayer);
                    AssetDatabase.CreateAsset(rd, D + n + ".asset");
                    var feats = new List<ScriptableRendererFeature>();
                    var sfx = scgi ? "_C" : "";
                    var rim = ScriptableObject.CreateInstance<LayerRedrawFeature>(); rim.name = "Rim" + sfx; rim.passEvent = RenderPassEvent.AfterRenderingOpaques; rim.renderingLayerMask = Adr016Probe.Engaged; rim.overrideMaterial = mOverrideMagenta; feats.Add(rim);
                    var prot = ScriptableObject.CreateInstance<LayerRedrawFeature>(); prot.name = "Protected" + sfx; prot.passEvent = RenderPassEvent.AfterRenderingPostProcessing; prot.renderingLayerMask = Adr016Probe.Protected; prot.layerMask = ~(1 << GlyphLayer); prot.overrideMaterial = mOverrideAmber; feats.Add(prot);
                    var gly = ScriptableObject.CreateInstance<LayerRedrawFeature>(); gly.name = "Glyph" + sfx; gly.passEvent = RenderPassEvent.AfterRenderingPostProcessing; gly.renderingLayerMask = 0xFFFFFFFF; gly.layerMask = 1 << GlyphLayer; gly.useDepth = false; gly.zTest = CompareFunction.Always; feats.Add(gly);
                    if (scgi) { var sc = ScriptableObject.CreateInstance<SurfaceCacheGIRendererFeature>(); sc.name = "SCGI"; feats.Add(sc); }
                    foreach (var f in feats) { AssetDatabase.AddObjectToAsset(f, rd); rd.rendererFeatures.Add(f); }
                    EditorUtility.SetDirty(rd); AssetDatabase.SaveAssets();
                    var so = new SerializedObject(rd); so.Update(); var map = so.FindProperty("m_RendererFeatureMap"); map.arraySize = feats.Count;
                    for (int i = 0; i < feats.Count; i++) { AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feats[i], out string _, out long fid); map.GetArrayElementAtIndex(i).longValue = fid; }
                    so.ApplyModifiedPropertiesWithoutUndo(); rd.SetDirty(); EditorUtility.SetDirty(rd); AssetDatabase.SaveAssets();
                    Debug.Log($"ADR16 renderer {n} features={rd.rendererFeatures.Count}: {string.Join(",", rd.rendererFeatures.Select(x => x ? x.name : "null"))}");
                    return rd;
                }
                var ra = MakeRenderer("RendererA", false); var rc = MakeRenderer("RendererSCGI", true);

                UniversalRenderPipelineAsset MakeUrp(string n, UniversalRendererData rd, bool grd, bool apv)
                {
                    var u = UniversalRenderPipelineAsset.Create(rd); u.supportsHDR = true;
                    u.gpuResidentDrawerMode = grd ? GPUResidentDrawerMode.InstancedDrawing : GPUResidentDrawerMode.Disabled;
                    AssetDatabase.CreateAsset(u, D + n + ".asset");
                    var so = new SerializedObject(u); so.FindProperty("m_LightProbeSystem").intValue = apv ? 1 : 0; so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(u); return u;
                }
                var urps = new[] { MakeUrp("URP_0_Alto", ra, true, true), MakeUrp("URP_1_SemGRD", ra, false, true), MakeUrp("URP_2_SemAPV", ra, true, false), MakeUrp("URP_3_SCGI", rc, true, true) };
                GraphicsSettings.defaultRenderPipeline = urps[0];
                Debug.Log("ADR16 qualityNames=" + string.Join(",", QualitySettings.names));
                for (int q = 0; q < QualitySettings.names.Length; q++) { QualitySettings.SetQualityLevel(q, false); QualitySettings.renderPipeline = urps[Mathf.Min(q, 3)]; }
                QualitySettings.SetQualityLevel(0, false);

                // Volume: Neutral, saturação -100, Surface Cache GI ligado (como o template)
                var profile = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(profile, D + "Post.asset");
                var tm = profile.Add<Tonemapping>(true); tm.mode.Override(TonemappingMode.Neutral); AssetDatabase.AddObjectToAsset(tm, profile);
                var ca = profile.Add<ColorAdjustments>(true); ca.saturation.Override(-100f); AssetDatabase.AddObjectToAsset(ca, profile);
                var scv = profile.Add<SurfaceCacheGIVolumeOverride>(true); scv.enabled.Override(true); AssetDatabase.AddObjectToAsset(scv, profile);
                EditorUtility.SetDirty(profile); AssetDatabase.SaveAssets();

                BuildSceneA(mGray, mWhite, mAmberLit, mGlyph, new[] { red, white, yellow, amber }, mCtlAmber, mCtlRed, amber, profile);
                BuildSceneB(mGray, mWhite);

                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Adr016.unity", true), new EditorBuildSettingsScene("Assets/Scenes/Adr016Apv.unity", true) };
                AssetDatabase.SaveAssets();

                var outPath = Arg("-spikeBuildOut");
                if (!string.IsNullOrEmpty(outPath))
                {
                    var nt = UnityEditor.Build.NamedBuildTarget.Standalone;
                    PlayerSettings.SetScriptingBackend(nt, ScriptingImplementation.Mono2x);
                    PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720; PlayerSettings.resizableWindow = false;
                    var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Adr016.unity", "Assets/Scenes/Adr016Apv.unity" }, locationPathName = outPath, target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development });
                    Debug.Log($"ADR16 playerBuild result={r.summary.result} errors={r.summary.totalErrors} size={r.summary.totalSize}");
                    if (r.summary.result != BuildResult.Succeeded) code = 3;
                }
            }
            catch (Exception e) { Debug.LogException(e); code = 1; }
            Debug.Log("ADR16_DONE code=" + code);
            EditorApplication.Exit(code);
        }

        static GameObject Prim(PrimitiveType t, string n, Vector3 pos, Vector3 scale, Material m, uint rl = 1, int layer = 0)
        {
            var g = GameObject.CreatePrimitive(t); g.name = n; g.transform.position = pos; g.transform.localScale = scale;
            UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
            var r = g.GetComponent<Renderer>(); r.sharedMaterial = m; r.renderingLayerMask = rl; g.layer = layer; return g;
        }

        static SkinnedMeshRenderer Character(string n, Vector3 bottomCenter, float height, Material m, uint rl)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Spike/Art/Combo.fbx");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(model); go.name = n;
            go.transform.rotation = Quaternion.Euler(0, 180, 0);
            var smr = go.GetComponentInChildren<SkinnedMeshRenderer>();
            foreach (var a in go.GetComponentsInChildren<Animator>()) a.enabled = false;
            var b = smr.bounds; float s = height / Mathf.Max(0.01f, b.size.y); go.transform.localScale *= s;
            b = smr.bounds; go.transform.position += bottomCenter - new Vector3(b.center.x, b.min.y, b.center.z);
            var mats = new Material[smr.sharedMaterials.Length]; for (int i = 0; i < mats.Length; i++) mats[i] = m; smr.sharedMaterials = mats;
            smr.renderingLayerMask = rl; smr.updateWhenOffscreen = true;
            Debug.Log($"ADR16 character {n} smr={smr.name} submeshes={mats.Length} bounds={smr.bounds}");
            return smr;
        }

        static void BuildSceneA(Material gray, Material white, Material amberLit, Material[] glyphMats, Color[] glyphCols, Material ctlAmber, Material ctlRed, Color amber, VolumeProfile profile)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" }; var cam = camGo.AddComponent<Camera>(); camGo.transform.position = new Vector3(0, 1.5f, -10);
            cam.fieldOfView = 60; cam.aspect = 16f / 9f; cam.allowHDR = true; cam.allowMSAA = false; cam.farClipPlane = 200;
            var acd = camGo.AddComponent<UniversalAdditionalCameraData>(); acd.renderPostProcessing = true; acd.antialiasing = AntialiasingMode.None;
            Vector3 P(float vx, float vy, float d) => cam.ViewportToWorldPoint(new Vector3(vx, vy, d));
            var lightGo = new GameObject("Sun"); var light = lightGo.AddComponent<Light>(); light.type = LightType.Directional; light.lightmapBakeType = LightmapBakeType.Mixed; light.shadows = LightShadows.Soft; lightGo.transform.rotation = Quaternion.Euler(40, 20, 0);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.2f, 0.2f, 0.2f);
            var vol = new GameObject("Post").AddComponent<Volume>(); vol.isGlobal = true; vol.sharedProfile = profile;

            Prim(PrimitiveType.Cube, "Wall", P(0.5f, 0.5f, 16), new Vector3(60, 40, 1), gray);
            var cubes = new List<Renderer>();
            for (int y = 0; y < 20; y++) for (int x = 0; x < 25; x++)
                    cubes.Add(Prim(PrimitiveType.Cube, $"Prop{y}_{x}", P(0.03f + x * 0.0375f, 0.03f + y * 0.015f, 12), Vector3.one * 0.18f, white).GetComponent<Renderer>());
            float d = 8; float vh = d * 2f * Mathf.Tan(30f * Mathf.Deg2Rad);
            var names = new[] { "vermelho-perigo", "branco-frio", "amarelo-quente", "ambar-dourado" };
            var glyphs = new List<Renderer>();
            for (int i = 0; i < 4; i++) glyphs.Add(Prim(PrimitiveType.Quad, "Glyph_" + names[i], P(0.1f + i * 0.15f, 0.85f, d), Vector3.one * 0.08f * vh, glyphMats[i], 1, GlyphLayer).GetComponent<Renderer>());
            var gr = Prim(PrimitiveType.Quad, "GlyphRotated", P(0.75f, 0.85f, d), Vector3.one * 0.12f * vh, glyphMats[0], 1, GlyphLayer); gr.transform.rotation = Quaternion.Euler(0, 0, 30);
            var cr = Prim(PrimitiveType.Quad, "ControlRotatedOpaque", P(0.9f, 0.85f, d), Vector3.one * 0.12f * vh, ctlRed); cr.transform.rotation = Quaternion.Euler(0, 0, 30);
            var ctlA = Prim(PrimitiveType.Quad, "ControlAmberOpaque", P(0.1f, 0.6f, d), Vector3.one * 0.1f * vh, ctlAmber);
            var pa = Prim(PrimitiveType.Cube, "ProtA", P(0.25f, 0.6f, d), Vector3.one * 0.12f * vh, amberLit, 1 | Adr016Probe.Protected);
            var pb = Prim(PrimitiveType.Cube, "ProtB_Shrine", P(0.4f, 0.6f, d), Vector3.one * 0.12f * vh, amberLit, 1 | Adr016Probe.Protected | Adr016Probe.ReturnShrine);
            var pc = Prim(PrimitiveType.Cube, "ProtC_Hidden", P(0.55f, 0.6f, 10), Vector3.one * 0.12f * vh, amberLit, 1 | Adr016Probe.Protected);
            var oc = Prim(PrimitiveType.Cube, "Occluder", P(0.55f, 0.6f, 6.5f), new Vector3(0.22f * vh, 0.22f * vh, 0.1f), gray);
            foreach (var g in new[] { pa, pb, pc, oc }) GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.ContributeGI);
            var smrA = Character("CharA_Engaged", P(0.72f, 0.38f, d), 0.38f * vh, white, 1 | Adr016Probe.Engaged);
            var smrB = Character("CharB", P(0.88f, 0.38f, d), 0.38f * vh, white, 1);

            var probe = new GameObject("Adr016Probe").AddComponent<Adr016Probe>();
            probe.cubes = cubes.ToArray(); probe.glyphs = glyphs.ToArray(); probe.glyphColors = glyphCols; probe.glyphNames = names;
            probe.glyphRot = gr.GetComponent<Renderer>(); probe.ctlRot = cr.GetComponent<Renderer>(); probe.ctlAmber = ctlA.GetComponent<Renderer>();
            probe.protA = pa.GetComponent<Renderer>(); probe.protB = pb.GetComponent<Renderer>(); probe.protC = pc.GetComponent<Renderer>(); probe.occluder = oc.GetComponent<Renderer>();
            probe.smrA = smrA; probe.smrB = smrB; probe.amber = amber;
            EditorUtility.SetDirty(probe);
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Adr016.unity");
        }

        static void BuildSceneB(Material gray, Material white)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" }; var cam = camGo.AddComponent<Camera>(); camGo.transform.SetPositionAndRotation(new Vector3(0, 1.6f, -4.2f), Quaternion.Euler(8, 0, 0));
            cam.fieldOfView = 70; cam.allowHDR = true; cam.allowMSAA = false;
            var acd = camGo.AddComponent<UniversalAdditionalCameraData>(); acd.renderPostProcessing = false;
            RenderSettings.skybox = null; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black; RenderSettings.reflectionIntensity = 0;
            var stat = new List<GameObject>
            {
                Prim(PrimitiveType.Cube, "Floor", new Vector3(0, -0.1f, 0), new Vector3(10, 0.2f, 10), gray),
                Prim(PrimitiveType.Cube, "Ceiling", new Vector3(0, 4.1f, 0), new Vector3(10, 0.2f, 10), gray),
                Prim(PrimitiveType.Cube, "WallLeft_thin", new Vector3(-5.1f, 2, 0), new Vector3(0.2f, 4, 10), gray),
                Prim(PrimitiveType.Cube, "WallRight_thick", new Vector3(5.5f, 2, 0), new Vector3(1.0f, 4, 10), gray),
                Prim(PrimitiveType.Cube, "WallBack", new Vector3(0, 2, 5.25f), new Vector3(10, 4, 0.5f), gray),
                Prim(PrimitiveType.Cube, "WallFrontL", new Vector3(-3.25f, 2, -5.1f), new Vector3(3.5f, 4, 0.2f), gray),
                Prim(PrimitiveType.Cube, "WallFrontR", new Vector3(3.25f, 2, -5.1f), new Vector3(3.5f, 4, 0.2f), gray),
            };
            foreach (var g in stat) { GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.ContributeGI); g.GetComponent<MeshRenderer>().receiveGI = ReceiveGI.LightProbes; }
            var sun = new GameObject("Sun_Mixed").AddComponent<Light>(); sun.type = LightType.Directional; sun.lightmapBakeType = LightmapBakeType.Mixed; sun.shadows = LightShadows.Soft; sun.intensity = 2; sun.transform.rotation = Quaternion.Euler(30, 0, 0);
            var pt = new GameObject("Point_Baked").AddComponent<Light>(); pt.type = LightType.Point; pt.lightmapBakeType = LightmapBakeType.Baked; pt.range = 10; pt.intensity = 6; pt.color = new Color(1f, 0.6f, 0.3f); pt.transform.position = new Vector3(3.5f, 3f, 3.5f);
            var cap = Prim(PrimitiveType.Capsule, "Capsule_Dynamic", new Vector3(-1.5f, 1f, 1.5f), Vector3.one, white);
            var smr = Character("Char_Dynamic", new Vector3(1.5f, 0, 1.5f), 1.8f, white, 1);
            var pvGo = new GameObject("APV"); var pv = pvGo.AddComponent<ProbeVolume>(); pv.mode = ProbeVolume.Mode.Global;
            var probe = new GameObject("Adr016Probe").AddComponent<Adr016Probe>(); probe.apvScene = true; probe.capsule = cap.GetComponent<Renderer>(); probe.smrA = smr;
            EditorUtility.SetDirty(probe);
            const string path = "Assets/Scenes/Adr016Apv.unity";
            EditorSceneManager.SaveScene(scene, path);

            var ls = new LightingSettings { bakedGI = true, realtimeGI = false, mixedBakeMode = MixedLightingMode.IndirectOnly, lightmapper = LightingSettings.Lightmapper.ProgressiveGPU, indirectSampleCount = 64, directSampleCount = 16 };
            AssetDatabase.CreateAsset(ls, D + "LightingApv.lighting"); Lightmapping.lightingSettings = ls;
            var set = ScriptableObject.CreateInstance<ProbeVolumeBakingSet>(); AssetDatabase.CreateAsset(set, D + "ApvBakingSet.asset");
            bool added = set.TryAddScene(AssetDatabase.AssetPathToGUID(path)); EditorUtility.SetDirty(set); AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, path);
            var sw = Stopwatch.StartNew();
            bool ok = Lightmapping.Bake();
            sw.Stop();
            EditorSceneManager.SaveScene(scene, path); AssetDatabase.SaveAssets();
            var files = Directory.GetFiles("Assets", "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".meta") && (f.Contains("Adr016Apv") || f.Contains("ApvBakingSet")) && !f.EndsWith(".unity") && !f.EndsWith(".cs")).ToArray();
            long bytes = files.Sum(f => new FileInfo(f).Length);
            Debug.Log($"ADR16 APV bake ok={ok} sceneAdded={added} seconds={sw.Elapsed.TotalSeconds:F1} lightmapper={ls.lightmapper} files={files.Length} bytes={bytes} list={string.Join(";", files.Select(f => f + ":" + new FileInfo(f).Length))} lightmaps={LightmapSettings.lightmaps.Length}");
        }
    }
}
