// PROTOTYPE - NOT FOR PRODUCTION
using System; using System.IO; using System.Linq; using UnityEditor; using UnityEditor.Build.Reporting; using UnityEditor.SceneManagement;
using UnityEngine; using UnityEngine.Rendering; using UnityEngine.Rendering.Universal; using UnityEngine.UIElements;
namespace Spike.Adr013.EditorTools {
public static class Adr013Setup {
  const string D = "Assets/Spike/Adr013/";
  static string Arg(string n) => Environment.GetCommandLineArgs().SkipWhile(x => x != n).Skip(1).FirstOrDefault();
  public static void Run() {
    int code = 0;
    try {
      Adr013Loc.Build();
      { var asset = Adr013Actions.Make(); File.WriteAllText(D + "ProjectActions.inputactions", asset.ToJson()); AssetDatabase.Refresh(); var loaded = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(D + "ProjectActions.inputactions"); UnityEngine.InputSystem.InputSystem.actions = loaded; AssetDatabase.SaveAssets(); Debug.Log("ADR13 InputSystem.actions=" + (UnityEngine.InputSystem.InputSystem.actions ? UnityEngine.InputSystem.InputSystem.actions.name : "NULL") + " maps=" + string.Join(",", loaded.actionMaps.Select(m => m.name))); }
      File.WriteAllText(D + "Hud.uxml", "<ui:UXML xmlns:ui=\"UnityEngine.UIElements\"><ui:VisualElement name=\"root\" picking-mode=\"Ignore\" style=\"position:absolute;left:0;right:0;top:0;bottom:0;\"><ui:VisualElement name=\"bar\" style=\"position:absolute;background-color:rgb(40,80,220);\"/><ui:VisualElement name=\"marker\" style=\"position:absolute;left:0;top:0;width:16px;height:16px;background-color:rgb(255,0,255);\"/><ui:VisualElement name=\"marker2\" style=\"position:absolute;left:0;top:0;width:16px;height:16px;background-color:rgb(255,255,0);\"/></ui:VisualElement></ui:UXML>");
      File.WriteAllText(D + "Toggle.uxml", "<ui:UXML xmlns:ui=\"UnityEngine.UIElements\"><ui:VisualElement name=\"root2\" picking-mode=\"Ignore\" style=\"position:absolute;left:0;right:0;top:0;bottom:0;\"><ui:VisualElement name=\"box\" style=\"position:absolute;right:20px;top:20px;width:80px;height:80px;background-color:rgb(255,140,0);\"/></ui:VisualElement></ui:UXML>");
      AssetDatabase.Refresh();
      // item 2: PanelSettings por SerializedObject
      var ps = ScriptableObject.CreateInstance<PanelSettings>(); AssetDatabase.CreateAsset(ps, D + "PS_Hud.asset");
      var so = new SerializedObject(ps); so.FindProperty("themeUss").objectReferenceValue = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>("Assets/UI Toolkit/UnityThemes/UnityDefaultRuntimeTheme.tss");
      so.FindProperty("m_ScaleMode").intValue = (int)PanelScaleMode.ConstantPixelSize; so.FindProperty("m_Scale").floatValue = 1f; so.FindProperty("m_SortingOrder").floatValue = 0f; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(ps); AssetDatabase.SaveAssets();
      Debug.Log("ADR13 PS theme=" + ps.themeStyleSheet + " scaleMode=" + ps.scaleMode);

      var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); Debug.Log("ADR13 ps apos NewScene: " + (ps == null ? "DESTRUIDO" : "vivo")); ps = AssetDatabase.LoadAssetAtPath<PanelSettings>(D + "PS_Hud.asset");
      var camGo = new GameObject("Main Camera") { tag = "MainCamera" }; var cam = camGo.AddComponent<Camera>(); camGo.transform.position = new Vector3(0, 1.5f, -10);
      cam.fieldOfView = 60; cam.allowHDR = true; cam.allowMSAA = false; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; cam.farClipPlane = 200;
      var acd = camGo.AddComponent<UniversalAdditionalCameraData>(); acd.renderPostProcessing = true; acd.antialiasing = AntialiasingMode.None;
      var vol = new GameObject("Post").AddComponent<Volume>(); vol.isGlobal = true; vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Spike/Presentation/Adr016Gen/Post.asset");
      var unlit = Shader.Find("Universal Render Pipeline/Unlit"); var mT = new Material(unlit); mT.SetColor("_BaseColor", new Color(0.8f, 0.8f, 0.8f)); AssetDatabase.CreateAsset(mT, D + "Target.mat");
      GameObject Q(PrimitiveType t, string n, Vector3 pos, Vector3 sc, Material m, int layer) { var g = GameObject.CreatePrimitive(t); g.name = n; g.transform.position = pos; g.transform.localScale = sc; UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>()); g.GetComponent<Renderer>().sharedMaterial = m; g.layer = layer; return g; }
      Vector3 P(float vx, float vy, float d) => cam.ViewportToWorldPoint(new Vector3(vx, vy, d));
      var glyph = Q(PrimitiveType.Quad, "Glyph", P(0.5f, 0.55f, 10), new Vector3(3.2f, 3.2f, 1), AssetDatabase.LoadAssetAtPath<Material>("Assets/Spike/Presentation/Adr016Gen/GlyphRed.mat"), 30);
      var tgt = Q(PrimitiveType.Cube, "Alvo", new Vector3(5.5f, 1.5f, 0), Vector3.one * 1.6f, mT, 0);
      var beh = new GameObject("Atras").transform; beh.position = new Vector3(0.7f, 1.5f, -20);
      var pic = new GameObject("PanelInput").AddComponent<PanelInputConfiguration>(); pic.panelInputRedirection = PanelInputConfiguration.PanelInputRedirection.Never; pic.processWorldSpaceInput = false;
      UIDocument Doc(string n, string uxml) { var g = new GameObject(n); var d = g.AddComponent<UIDocument>(); var so2 = new SerializedObject(d); so2.FindProperty("m_PanelSettings").objectReferenceValue = ps; so2.FindProperty("sourceAsset").objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(D + uxml); so2.ApplyModifiedPropertiesWithoutUndo(); Debug.Log("ADR13 SO-assign " + n + " panelSettings=" + (d.panelSettings ? d.panelSettings.name : "NULL") + " ps=" + (ps ? ps.name : "psNULL") + " psPath=" + AssetDatabase.GetAssetPath(ps)); if (d.panelSettings == null) { d.panelSettings = ps; Debug.Log("ADR13 API-assign " + n + " => " + (d.panelSettings ? d.panelSettings.name : "NULL")); } EditorUtility.SetDirty(d); return d; }
      var hud = Doc("UI_Hud", "Hud.uxml"); var tog = Doc("UI_Toggle", "Toggle.uxml");
      var pr = new GameObject("Probe").AddComponent<Adr013Probe>(); pr.cam = cam; pr.target = tgt.transform; pr.behind = beh; pr.glyph = glyph.GetComponent<Renderer>(); pr.hud = hud; pr.toggle = tog;
      Directory.CreateDirectory("Assets/Scenes"); EditorSceneManager.SaveScene(scene, "Assets/Scenes/Adr013.unity"); AssetDatabase.SaveAssets();
      Debug.Log("ADR13 scene saved; panelSettings after save: " + hud.panelSettings);
      EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Adr013.unity", true) };
      var outPath = Arg("-spikeBuildOut");
      if (!string.IsNullOrEmpty(outPath)) {
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x);
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 720; PlayerSettings.resizableWindow = false;
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Adr013.unity" }, locationPathName = outPath, target = BuildTarget.StandaloneWindows64, options = BuildOptions.Development });
        Debug.Log($"ADR13 playerBuild result={r.summary.result} errors={r.summary.totalErrors} size={r.summary.totalSize}");
        if (r.summary.result != BuildResult.Succeeded) code = 3;
      }
    } catch (Exception e) { Debug.LogException(e); code = 1; }
    Debug.Log("ADR13_DONE code=" + code); EditorApplication.Exit(code);
  }
}}
