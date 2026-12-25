// PROTOTYPE - NOT FOR PRODUCTION
using System; using System.Collections; using System.Linq; using NUnit.Framework; using UnityEngine; using UnityEngine.InputSystem; using UnityEngine.TestTools; using UnityEngine.UIElements;
using Unity.Localization;
namespace Spike.Tests.Adr013 {
/// <summary>ADR-013 verificacao 6: navegacao nativa do UI Toolkit sem EventSystem, PanelInputConfiguration=Never, acoes de projeto.</summary>
public class Adr013InputTests : InputTestFixture {
  InputActionAsset _asset; GameObject _go; UIDocument _doc; Button _b1, _b2; int _submit; Keyboard _kb; Gamepad _pad; InputActionAsset _prev;
  public override void Setup() { base.Setup(); _kb = InputSystem.AddDevice<Keyboard>(); _pad = InputSystem.AddDevice<Gamepad>(); }
  IEnumerator Build(PanelInputConfiguration.PanelInputRedirection mode, bool uiMapOn, bool eventSystem = false) {
    InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
    _prev = InputSystem.actions; _asset = InputSystem.actions; Debug.Log("ADR13T InputSystem.actions=" + (_asset ? _asset.name : "NULL")); Assert.IsNotNull(_asset, "acoes de projeto ausentes");
    foreach (var m in _asset.actionMaps) m.Disable(); if (uiMapOn) _asset.FindActionMap("UI").Enable();
    var pg = new GameObject("PIC"); var pic = pg.AddComponent<PanelInputConfiguration>(); pic.panelInputRedirection = mode; pic.processWorldSpaceInput = false;
    if (eventSystem) { var t = AppDomain.CurrentDomain.GetAssemblies().Select(x => x.GetType("UnityEngine.EventSystems.EventSystem")).FirstOrDefault(x => x != null); if (t == null) Assert.Inconclusive("EventSystem indisponivel (sem com.unity.ugui)"); new GameObject("ES").AddComponent(t); }
    _go = new GameObject("Doc"); _doc = _go.AddComponent<UIDocument>(); _doc.panelSettings = UnityEditor.AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/Spike/Adr013/PS_Hud.asset");
    yield return null; var r = _doc.rootVisualElement; _b1 = new Button { name = "b1", text = "um" }; _b2 = new Button { name = "b2", text = "dois" }; r.Add(_b1); r.Add(_b2);
    _submit = 0; _b1.RegisterCallback<NavigationSubmitEvent>(_ => _submit++); _b2.RegisterCallback<NavigationSubmitEvent>(_ => _submit += 100);
    yield return null; _b1.Focus(); yield return null; yield return null;
  }
  IEnumerator Tap(UnityEngine.InputSystem.InputControl c) { Debug.Log("ADR13T tap " + c.path + " focused=" + Application.isFocused + " uiEnabled=" + (_asset.FindActionMap("UI").enabled)); Press((UnityEngine.InputSystem.Controls.ButtonControl)c); yield return Frames(3); Release((UnityEngine.InputSystem.Controls.ButtonControl)c); yield return Frames(3); }
  IEnumerator Frames(int n = 3) { for (int i = 0; i < n; i++) yield return null; }
  string Focused => (_doc.rootVisualElement.panel.focusController.focusedElement as VisualElement)?.name ?? "null";
  [TearDown] public override void TearDown() { foreach (var g in UnityEngine.Object.FindObjectsByType<GameObject>()) UnityEngine.Object.Destroy(g); base.TearDown(); }
  [UnityTest] public IEnumerator Teclado_Enter_Setas_WASD_SemEventSystem() {
    yield return Build(PanelInputConfiguration.PanelInputRedirection.Never, true);
    Assert.AreEqual("b1", Focused, "foco inicial");
    yield return Tap(_kb.enterKey); Debug.Log("ADR13T Enter: submit=" + _submit); Assert.AreEqual(1, _submit, "Enter confirma");
    yield return Tap(_kb.downArrowKey); Debug.Log("ADR13T Seta baixo: foco=" + Focused); Assert.AreEqual("b2", Focused);
    yield return Tap(_kb.wKey); Debug.Log("ADR13T W: foco=" + Focused); Assert.AreEqual("b1", Focused);
    yield return Tap(_kb.sKey); Debug.Log("ADR13T S: foco=" + Focused); Assert.AreEqual("b2", Focused);
    yield return Tap(_kb.enterKey); Assert.AreEqual(101, _submit);
  }
  [UnityTest] public IEnumerator Gamepad_Dpad_E_BotaoSul() {
    yield return Build(PanelInputConfiguration.PanelInputRedirection.Never, true);
    yield return Tap(_pad.dpad.down); Debug.Log("ADR13T Dpad baixo: foco=" + Focused); Assert.AreEqual("b2", Focused);
    yield return Tap(_pad.buttonSouth); Debug.Log("ADR13T BotaoSul: submit=" + _submit); Assert.AreEqual(100, _submit);
  }
  [UnityTest] public IEnumerator Remapeamento_No_Mapa_UI_Vale() {
    yield return Build(PanelInputConfiguration.PanelInputRedirection.Never, true);
    _asset.FindAction("UI/Submit").ApplyBindingOverride(0, "<Keyboard>/j"); yield return Frames();
    yield return Tap(_kb.enterKey); int comEnter = _submit;
    yield return Tap(_kb.jKey); Debug.Log("ADR13T remap: Enter apos remap submit=" + comEnter + "; J submit=" + _submit);
    Assert.AreEqual(0, comEnter, "Enter antigo nao vale"); Assert.AreEqual(1, _submit, "J remapeado vale");
  }
  [UnityTest] public IEnumerator MapaUI_Desligado_NaoNavega() {
    yield return Build(PanelInputConfiguration.PanelInputRedirection.Never, false);
    PressAndRelease(_kb.enterKey); yield return Tap(_kb.downArrowKey); Debug.Log("ADR13T mapa desligado: submit=" + _submit + " foco=" + Focused);
    Assert.AreEqual(0, _submit); Assert.AreEqual("b1", Focused);
    _asset.FindActionMap("UI").Enable(); yield return Frames(); yield return Tap(_kb.enterKey); Debug.Log("ADR13T mapa religado: submit=" + _submit); Assert.AreEqual(1, _submit);
    _asset.FindActionMap("UI").Disable(); yield return Frames(); yield return Tap(_kb.enterKey); Assert.AreEqual(1, _submit, "desligar de novo para a navegacao");
  }
  [UnityTest] public IEnumerator Never_Com_EventSystem_Ativo_Segue_Navegando() {
    yield return Build(PanelInputConfiguration.PanelInputRedirection.Never, true, true);
    yield return Tap(_kb.enterKey); Debug.Log("ADR13T Never+EventSystem: submit=" + _submit); Assert.AreEqual(1, _submit);
  }
  [UnityTest] public IEnumerator AutoSwitch_Com_EventSystem_Muda_A_Rota_Controle() {
    yield return Build(PanelInputConfiguration.PanelInputRedirection.AutoSwitch, true, true);
    yield return Tap(_kb.enterKey); Debug.Log("ADR13T AutoSwitch+EventSystem: submit=" + _submit); Assert.Pass("informativo: submit=" + _submit);
  }
}}
