// PROTOTYPE - NOT FOR PRODUCTION
using UnityEngine; using UnityEngine.InputSystem;
namespace Spike.Adr013 { public static class Adr013Actions {
  public static InputActionAsset Make() {
    var a = ScriptableObject.CreateInstance<InputActionAsset>(); var ui = a.AddActionMap("UI");
    var nav = ui.AddAction("Navigate", InputActionType.PassThrough); nav.expectedControlType = "Vector2";
    nav.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
    nav.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
    nav.AddBinding("<Gamepad>/dpad");
    var sub = ui.AddAction("Submit", InputActionType.Button); sub.AddBinding("<Keyboard>/enter"); sub.AddBinding("<Gamepad>/buttonSouth");
    var can = ui.AddAction("Cancel", InputActionType.Button); can.AddBinding("<Keyboard>/escape"); can.AddBinding("<Gamepad>/buttonEast");
    var pt = ui.AddAction("Point", InputActionType.PassThrough); pt.expectedControlType = "Vector2"; pt.AddBinding("<Mouse>/position");
    var cl = ui.AddAction("Click", InputActionType.PassThrough); cl.AddBinding("<Mouse>/leftButton");
    var sc = ui.AddAction("ScrollWheel", InputActionType.PassThrough); sc.expectedControlType = "Vector2"; sc.AddBinding("<Mouse>/scroll");
    var gp = a.AddActionMap("Gameplay"); gp.AddAction("Move", InputActionType.Value).AddBinding("<Gamepad>/leftStick");
    return a;
  }
}}
