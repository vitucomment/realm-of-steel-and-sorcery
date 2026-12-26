using NUnit.Framework;
using Realm.Core.Input;
using Realm.Foundation.Abstractions;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>bootstrap-023 (lado do Input): a chave liga exatamente os mapas pedidos no asset.</summary>
    public sealed class InputMapSwitchTests
    {
        private InputActionAsset _asset;

        [SetUp]
        public void SetUp()
        {
            _asset = ScriptableObject.CreateInstance<InputActionAsset>();
            foreach (string name in new[] { InputMapSwitch.GameplayMap, InputMapSwitch.UiMap, InputMapSwitch.SystemMap, InputMapSwitch.DebugMap })
                _asset.AddActionMap(name).AddAction("a", InputActionType.Button, "<Keyboard>/space");
        }

        [TearDown]
        public void TearDown()
        {
            _asset.Disable();
            Object.DestroyImmediate(_asset);
        }

        private bool Enabled(string map) => _asset.FindActionMap(map).enabled;

        [Test]
        public void Apply_EnablesExactlyRequestedMaps()
        {
            var sw = new InputMapSwitch(_asset);

            sw.Apply(InputMaps.Gameplay | InputMaps.System);

            Assert.IsTrue(Enabled(InputMapSwitch.GameplayMap));
            Assert.IsTrue(Enabled(InputMapSwitch.SystemMap));
            Assert.IsFalse(Enabled(InputMapSwitch.UiMap));
            Assert.IsFalse(Enabled(InputMapSwitch.DebugMap));
        }

        [Test]
        public void Apply_SwitchesFromGameplayToUi()
        {
            var sw = new InputMapSwitch(_asset);
            sw.Apply(InputMaps.Gameplay | InputMaps.System);

            sw.Apply(InputMaps.System | InputMaps.Ui);

            Assert.IsFalse(Enabled(InputMapSwitch.GameplayMap));
            Assert.IsTrue(Enabled(InputMapSwitch.UiMap));
            Assert.IsTrue(Enabled(InputMapSwitch.SystemMap));
        }

        [Test]
        public void ApplyNone_DisablesAll()
        {
            var sw = new InputMapSwitch(_asset);
            sw.Apply(InputMaps.Gameplay | InputMaps.Debug);

            sw.Apply(InputMaps.None);

            foreach (InputActionMap map in _asset.actionMaps) Assert.IsFalse(map.enabled, map.name);
        }

        [Test]
        public void ProjectAsset_HasTheFourMaps()
        {
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/Game/Core/Input/RealmInputActions.inputactions");

            foreach (string name in new[] { InputMapSwitch.GameplayMap, InputMapSwitch.UiMap, InputMapSwitch.SystemMap, InputMapSwitch.DebugMap })
                Assert.IsNotNull(asset.FindActionMap(name), name);
        }
    }
}
