// PROTOTYPE - NOT FOR PRODUCTION
using System; using System.Collections; using System.IO; using System.Linq; using System.Text;
using Unity.Collections; using Unity.Profiling; using Unity.Localization;
using UnityEngine.InputSystem; using UnityEngine; using UnityEngine.Rendering; using UnityEngine.Rendering.Universal; using UnityEngine.UIElements;
namespace Spike.Adr013 {
/// <summary>ADR-013: sonda de player para os itens 1, 2, 7+15, 8 e 9. -spikeOut path.txt</summary>
public sealed class Adr013Probe : MonoBehaviour {
  public Camera cam; public Transform target, behind; public Renderer glyph; public UIDocument hud, toggle;
  static readonly StringBuilder Sb = new StringBuilder();
  static string OutPath => Environment.GetCommandLineArgs().SkipWhile(x => x != "-spikeOut").Skip(1).FirstOrDefault() ?? (Application.persistentDataPath + "/adr013.txt");
  static void L(string s) { Sb.AppendLine(s); File.WriteAllText(OutPath, Sb.ToString()); }
  static string Dir => Path.GetDirectoryName(OutPath);
  static string Tag => Path.GetFileNameWithoutExtension(OutPath);
  Texture2D Cap(string name) { var t = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(Path.Combine(Dir, Tag + "_" + name + ".png"), t.EncodeToPNG()); return t; }
  static string Px(Texture2D t, int x, int y) { var c = (Color32)t.GetPixel(x, y); return $"({c.r},{c.g},{c.b})"; }
  void Start() { StartCoroutine(Run()); }
  IEnumerator Run() {
    L($"unity={Application.unityVersion} dev={Debug.isDebugBuild} screen={Screen.width}x{Screen.height} colorSpace={QualitySettings.activeColorSpace} pipeline={GraphicsSettings.currentRenderPipeline?.name} renderScale={(GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset)?.renderScale} dpi={Screen.dpi}");
    yield return null; yield return null;
    // ITEM 2
    var ps = hud.panelSettings; var root = hud.rootVisualElement;
    L($"ITEM2 hud.panelSettings={(ps ? ps.name : "NULL")} toggle.panelSettings={(toggle.panelSettings ? toggle.panelSettings.name : "NULL")} scaleMode={ps?.scaleMode} theme={(ps?.themeStyleSheet ? ps.themeStyleSheet.name : "NULL")} root={(root != null)} panel={(root?.panel != null)} sourceAsset={(hud.visualTreeAsset ? hud.visualTreeAsset.name : "NULL")} bar={(root?.Q("bar") != null)}");
    while (Time.realtimeSinceStartup < 4.5f) yield return null;
    yield return null; yield return null;
    var bar = root.Q("bar"); var marker = root.Q("marker"); var marker2 = root.Q("marker2"); var boxEl = toggle.rootVisualElement.Q("box");
    marker2.style.display = DisplayStyle.None;
    // geometria do glifo (origem embaixo-esquerda)
    var b = glyph.bounds; var p0 = cam.WorldToScreenPoint(b.min); var p1 = cam.WorldToScreenPoint(b.max);
    float gx0 = Mathf.Min(p0.x, p1.x), gx1 = Mathf.Max(p0.x, p1.x), gy0 = Mathf.Min(p0.y, p1.y), gy1 = Mathf.Max(p0.y, p1.y);
    float gcx = (gx0 + gx1) / 2, gcy = (gy0 + gy1) / 2, gw = gx1 - gx0, gh = gy1 - gy0;
    float H = Screen.height, k = root.layout.height > 0 ? root.layout.height / H : 1f;
    L($"panel layout={root.layout.width}x{root.layout.height} razaoPainel/pixel={k:F4} glifo(tela)=[{gx0:F0},{gy0:F0},{gx1:F0},{gy1:F0}]");
    bar.style.left = (gx0 - 80) * k; bar.style.width = (gcx - gx0 + 80) * k; bar.style.top = (H - gcy - gh / 6) * k; bar.style.height = gh / 3 * k;
    // ITEM 8: projecao
    var pp = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, target.position, cam);
    var sp = cam.WorldToScreenPoint(target.position);
    marker.style.translate = new Translate(pp.x - 8, pp.y - 8);
    var ppB = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, behind.position, cam); var spB = cam.WorldToScreenPoint(behind.position);
    L($"ITEM8 alvo panel=({pp.x:F1},{pp.y:F1}) esperado=({sp.x * k:F1},{(H - sp.y) * k:F1}) | atras panel=({ppB.x:F1},{ppB.y:F1}) screen=({spB.x:F1},{spB.y:F1},z={spB.z:F2}) oculta={(spB.z < 0)}");
    marker2.style.translate = new Translate(ppB.x - 8, ppB.y - 8);
    yield return new WaitForSeconds(0.5f);
    yield return new WaitForEndOfFrame();
    var t1 = Cap("hud");
    int ax = (int)(gcx - gw / 4), bx = (int)(gcx + gw / 4), cx = (int)(gx0 - 40), cy = (int)gcy, ey = (int)(gcy + gh / 3);
    L($"ITEM1 render hud.png t={Time.realtimeSinceStartup:F1}s A(barra+glifo)={Px(t1, ax, cy)} B(so glifo)={Px(t1, bx, cy)} C(so barra)={Px(t1, cx, cy)} E(glifo acima da barra)={Px(t1, ax, ey)} fundo={Px(t1, 5, 5)} barraAutorada=(40,80,220) marcadorAutorado=(255,0,255) caixaAutorada=(255,140,0)");
    // centroides
    Vector2 CentroidMag(Texture2D t, out int n) { double sx = 0, sy = 0; n = 0; var px = t.GetPixels32(); int w = t.width; for (int i = 0; i < px.Length; i++) { var c = px[i]; if (c.r > 200 && c.b > 200 && c.g < 60) { sx += i % w; sy += i / w; n++; } } return n > 0 ? new Vector2((float)(sx / n), (float)(sy / n)) : new Vector2(-1, -1); }
    Vector2 CentroidTarget(Texture2D t, Vector2 near, out int n) { double sx = 0, sy = 0; n = 0; int r = 70; for (int y = (int)near.y - r; y <= near.y + r; y++) for (int x = (int)near.x - r; x <= near.x + r; x++) { if (x < 0 || y < 0 || x >= t.width || y >= t.height) continue; var c = (Color32)t.GetPixel(x, y); bool mag = c.r > 200 && c.b > 200 && c.g < 60; if (!mag && c.r > 80 && Mathf.Abs(c.r - c.g) < 25 && Mathf.Abs(c.g - c.b) < 25) { sx += x; sy += y; n++; } } return n > 0 ? new Vector2((float)(sx / n), (float)(sy / n)) : new Vector2(-1, -1); }
    var cm = CentroidMag(t1, out int nm); var ct = CentroidTarget(t1, new Vector2(sp.x, sp.y), out int nt);
    L($"ITEM8 centroide marcador=({cm.x:F1},{cm.y:F1}) n={nm} centroide alvo(cinza)=({ct.x:F1},{ct.y:F1}) n={nt} erro=({cm.x - ct.x:F1},{cm.y - ct.y:F1}) px; projecao Camera.WorldToScreenPoint=({sp.x:F1},{sp.y:F1})");
    int CountYellow(Texture2D t) { int n = 0; foreach (var c in t.GetPixels32()) if (c.r > 200 && c.g > 200 && c.b < 60) n++; return n; }
    L($"ITEM8 atras: pixels amarelos com marcador oculto={CountYellow(t1)}");
    Destroy(t1);
    marker2.style.display = DisplayStyle.Flex; yield return null; yield return new WaitForEndOfFrame();
    var t2 = Cap("atras_visivel"); L($"ITEM8 atras: pixels amarelos SEM o teste de profundidade={CountYellow(t2)} (marcador forcado em ({ppB.x:F0},{ppB.y:F0}))"); Destroy(t2);
    marker2.style.display = DisplayStyle.None;
    // ITEM 9 mesmo quadro
    var rootT = toggle.rootVisualElement;
    int bxs = (int)(Screen.width - 60), bys = (int)(Screen.height - 60); // dentro da caixa no canto superior direito
    string res = "";
    for (int rep = 0; rep < 3; rep++) {
      boxEl.style.display = DisplayStyle.None; yield return null; yield return new WaitForEndOfFrame(); var ta = ScreenCapture.CaptureScreenshotAsTexture(); string a = Px(ta, bxs, bys); Destroy(ta);
      yield return null; boxEl.style.display = DisplayStyle.Flex; yield return new WaitForEndOfFrame(); var tb = ScreenCapture.CaptureScreenshotAsTexture(); string bb = Px(tb, bxs, bys); Destroy(tb);
      yield return null; rootT.style.display = DisplayStyle.None; yield return new WaitForEndOfFrame(); var tc = ScreenCapture.CaptureScreenshotAsTexture(); string c2 = Px(tc, bxs, bys); Destroy(tc);
      yield return null; rootT.style.display = DisplayStyle.Flex; yield return new WaitForEndOfFrame(); var td = ScreenCapture.CaptureScreenshotAsTexture(); string d = Px(td, bxs, bys); Destroy(td);
      res += $" [rep{rep}: elemento none={a} flex(mesmo quadro)={bb} | documento none={c2} flex(mesmo quadro)={d}]";
    }
    L("ITEM9 mesmo quadro (pixel dentro da caixa laranja 255,140,0 apos set no mesmo quadro):" + res);
    // ITEM 9 alocacao
    using (var rec = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame")) {
      L($"ITEM9 recorder valid={rec.Valid}");
      long maxBase = 0, sumBase = 0, maxTog = 0, sumTog = 0, maxTogDoc = 0, sumTogDoc = 0; const int N = 120;
      for (int i = 0; i < 40; i++) yield return null;
      for (int i = 0; i < N; i++) { yield return null; long v = rec.LastValue; maxBase = Math.Max(maxBase, v); sumBase += v; }
      bool on = true; for (int i = 0; i < 40; i++) { on = !on; boxEl.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; yield return null; }
      for (int i = 0; i < N; i++) { on = !on; boxEl.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; yield return null; long v = rec.LastValue; maxTog = Math.Max(maxTog, v); sumTog += v; }
      boxEl.style.display = DisplayStyle.Flex;
      for (int i = 0; i < 40; i++) { on = !on; rootT.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; yield return null; }
      for (int i = 0; i < N; i++) { on = !on; rootT.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; yield return null; long v = rec.LastValue; maxTogDoc = Math.Max(maxTogDoc, v); sumTogDoc += v; }
      rootT.style.display = DisplayStyle.Flex;
      L($"ITEM9 GC Allocated In Frame em {N} quadros (apos 40 de aquecimento): sem alternar max={maxBase} soma={sumBase} B | alternando elemento max={maxTog} soma={sumTog} B | alternando documento max={maxTogDoc} soma={sumTogDoc} B");
    }
    yield return Item6();
    // ITEM 7+15 no player
    yield return Loc();
    L("DONE"); Application.Quit(0);
  }
  IEnumerator Item6() {
    var acts = UnityEngine.InputSystem.InputSystem.actions; L($"ITEM6 InputSystem.actions={(acts ? acts.name : "NULL")} ui.enabled={acts?.FindActionMap("UI")?.enabled} focused={Application.isFocused} eventSystem={FindObjectsByType<MonoBehaviour>().Any(m => m.GetType().Name == "EventSystem")}");
    if (acts == null) yield break;
    UnityEngine.InputSystem.InputSystem.settings.backgroundBehavior = UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;
    var kb = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>("Adr13Kb");
    var r = toggle.rootVisualElement; var b1 = new Button { name = "b1" }; var b2 = new Button { name = "b2" }; r.Add(b1); r.Add(b2); int sub = 0, mv = 0; b1.RegisterCallback<NavigationSubmitEvent>(_ => sub++); r.RegisterCallback<NavigationMoveEvent>(_ => mv++, TrickleDown.TrickleDown);
    for (int i = 0; i < 5; i++) yield return null; b1.Focus(); yield return null;
    IEnumerator Tap(UnityEngine.InputSystem.Key k) { UnityEngine.InputSystem.InputSystem.QueueStateEvent(kb, new UnityEngine.InputSystem.LowLevel.KeyboardState(k)); for (int i = 0; i < 4; i++) yield return null; UnityEngine.InputSystem.InputSystem.QueueStateEvent(kb, new UnityEngine.InputSystem.LowLevel.KeyboardState()); for (int i = 0; i < 4; i++) yield return null; }
    string F() => (r.panel.focusController.focusedElement as VisualElement)?.name ?? "null";
    L($"ITEM6 foco inicial={F()}");
    yield return Tap(UnityEngine.InputSystem.Key.Enter); L($"ITEM6 Enter: submit={sub}");
    yield return Tap(UnityEngine.InputSystem.Key.DownArrow); L($"ITEM6 seta baixo: foco={F()} moves={mv}");
    yield return Tap(UnityEngine.InputSystem.Key.W); L($"ITEM6 W: foco={F()} moves={mv}");
    yield return Tap(UnityEngine.InputSystem.Key.S); L($"ITEM6 S: foco={F()} moves={mv}");
    acts.FindActionMap("UI").Disable(); yield return null; int s0 = sub, m0 = mv; b1.Focus(); yield return null; yield return Tap(UnityEngine.InputSystem.Key.Enter); yield return Tap(UnityEngine.InputSystem.Key.DownArrow); L($"ITEM6 mapa UI desligado: submit +{sub - s0} moves +{mv - m0} foco={F()}");
    acts.FindActionMap("UI").Enable(); yield return null; s0 = sub; yield return Tap(UnityEngine.InputSystem.Key.Enter); L($"ITEM6 mapa UI religado: submit +{sub - s0}");
    acts.FindAction("UI/Submit").ApplyBindingOverride(0, "<Keyboard>/j"); yield return null; s0 = sub; yield return Tap(UnityEngine.InputSystem.Key.Enter); int e = sub - s0; yield return Tap(UnityEngine.InputSystem.Key.J); L($"ITEM6 remap Submit->J: Enter +{e}, J +{sub - s0 - e}");
  }
  IEnumerator Loc() {
    var s = LocalizationSettings.Instance; if (s == null) { L("ITEM7 Instance null"); yield break; } L($"ITEM7 HasSettings={LocalizationSettings.HasSettings} instance={(s != null)} preloadBehavior={LocalizationSettings.PreloadBehavior} provider={s.SelectedProvider?.GetType().Name} locales={s.AvailableLocales.Count}");
    if (s == null) yield break;
    string Get(string tab, string key, Locale loc, bool fb = true) { try { var r = LocalizationSettings.ResourceDatabase.GetLocalizedString(tab, key, loc, null, fb, null); return r == null ? "null" : "'" + r + "'"; } catch (Exception e) { return "EXC " + e.GetType().Name + ":" + e.Message; } }
    var pt = s.GetLocale(new LocaleIdentifier("pt-BR")); var en = s.GetLocale(new LocaleIdentifier("en"));
    L($"ITEM7 antes de InitializeAsync: init={s.IsInitialized} Conteudo/k_comum(pt)={Get("Conteudo", "k_comum", pt)}");
    var aw = LocalizationSettings.InitializeAsync(); float t0 = Time.realtimeSinceStartup; while (!s.IsInitialized && Time.realtimeSinceStartup - t0 < 10) yield return null;
    L($"ITEM7 InitializeAsync: init={s.IsInitialized} em {Time.realtimeSinceStartup - t0:F2}s selected={LocalizationSettings.SelectedLocale?.Code}");
    for (int i = 0; i < 30; i++) yield return null;
    LocalizationSettings.SelectedLocale = en; for (int i = 0; i < 30; i++) yield return null;
    L($"ITEM7 selected={LocalizationSettings.SelectedLocale?.Code} fallback={LocalizationSettings.SelectedLocale?.FallbackCode}");
    foreach (var tab in new[] { "Conteudo", "UI", "Sistema", "Controle" })
      L($"ITEM7/15 {tab}: en k_comum={Get(tab, "k_comum", en)} | en k_so_ptbr (fallback)={Get(tab, "k_so_ptbr", en)} | en k_so_ptbr sem fallback={Get(tab, "k_so_ptbr", en, false)} | pt k_comum={Get(tab, "k_comum", pt)} | chave inexistente={Get(tab, "nao_existe", en)}");
  }
}}
