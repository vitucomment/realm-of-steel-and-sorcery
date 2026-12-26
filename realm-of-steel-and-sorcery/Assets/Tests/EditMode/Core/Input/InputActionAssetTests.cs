using System.Linq;
using NUnit.Framework;
using Realm.Core.Input;
using UnityEditor;
using UnityEngine.InputSystem;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>input-001: asset de ações do projeto com 4 mapas, 2 esquemas e os padrões da regra 7 do GDD 1.</summary>
    public sealed class InputActionAssetTests
    {
        private const string AssetPath = "Assets/Game/Core/Input/RealmInputActions.inputactions";
        private const string KeyboardMouse = "Teclado+Mouse";
        private const string Gamepad = "Controle";

        private static readonly string[] Maps = { "gameplay", "ui", "sistema", "debug" };

        private static readonly (string map, string[] actions)[] ActionsByMap =
        {
            ("gameplay", new[] { "Mover", "Andar", "Correr", "Fraco", "Forte", "Esquiva", "Defesa", "Contramagica",
                "Slot1", "Slot2", "Slot3", "Slot4", "Interagir", "Trava", "Orbita" }),
            ("ui", new[] { "Navigate", "Submit", "Cancel", "Point", "Click", "ScrollWheel" }),
            ("sistema", new[] { "Pausa", "Inventario" }),
            ("debug", new[] { "Console", "F1", "F2", "F3", "F4", "F5" }),
        };

        // Regra 7: um binding padrão por ação e esquema (null = sem binding naquele esquema).
        private static readonly (string action, string keyboardMouse, string gamepad)[] GameplayDefaults =
        {
            ("Mover", "<Keyboard>/w", "<Gamepad>/leftStick"),
            ("Andar", "<Keyboard>/leftCtrl", null),
            ("Correr", "<Keyboard>/leftShift", "<Gamepad>/leftStickPress"),
            ("Fraco", "<Mouse>/leftButton", "<Gamepad>/buttonWest"),
            ("Forte", "<Mouse>/rightButton", "<Gamepad>/buttonNorth"),
            ("Esquiva", "<Keyboard>/space", "<Gamepad>/buttonEast"),
            ("Defesa", "<Keyboard>/q", "<Gamepad>/rightShoulder"),
            ("Contramagica", "<Keyboard>/r", "<Gamepad>/rightTrigger"),
            ("Slot1", "<Keyboard>/1", "<Gamepad>/buttonWest"),
            ("Slot2", "<Keyboard>/2", "<Gamepad>/buttonNorth"),
            ("Slot3", "<Keyboard>/3", "<Gamepad>/buttonEast"),
            ("Slot4", "<Keyboard>/4", "<Gamepad>/buttonSouth"),
            ("Interagir", "<Keyboard>/e", "<Gamepad>/buttonSouth"),
            ("Trava", "<Mouse>/middleButton", "<Gamepad>/rightStickPress"),
            ("Orbita", "<Mouse>/delta", "<Gamepad>/rightStick"),
        };

        private static InputActionAsset LoadAsset() => AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetPath);

        [Test]
        public void ProjectWideActions_AreTheRealmAsset()
        {
            // Act
            InputActionAsset asset = LoadAsset();

            // Assert
            Assert.IsNotNull(asset, AssetPath);
            Assert.AreSame(asset, InputSystem.actions);
        }

        [Test]
        public void Asset_HasExactlyTheFourMapsAndTheirActions()
        {
            // Arrange
            InputActionAsset asset = LoadAsset();

            // Act
            var mapNames = asset.actionMaps.Select(m => m.name).ToArray();

            // Assert
            CollectionAssert.AreEqual(Maps, mapNames);
            foreach (var (map, actions) in ActionsByMap)
            {
                var actual = asset.FindActionMap(map, true).actions.Select(a => a.name).ToArray();
                CollectionAssert.AreEquivalent(actions, actual, $"mapa {map}: faltando {string.Join(",", actions.Except(actual))}; sobrando {string.Join(",", actual.Except(actions))}");
            }
        }

        [Test]
        public void PauseAndInventory_LiveOnlyInSystemMap()
        {
            // Arrange
            InputActionMap gameplay = LoadAsset().FindActionMap("gameplay", true);

            // Act / Assert
            Assert.IsNull(gameplay.FindAction("Pausa"));
            Assert.IsNull(gameplay.FindAction("Inventario"));
        }

        [Test]
        public void Asset_HasKeyboardMouseAndGamepadSchemes()
        {
            // Act
            var schemes = LoadAsset().controlSchemes.Select(s => s.name).ToArray();

            // Assert
            CollectionAssert.AreEqual(new[] { KeyboardMouse, Gamepad }, schemes);
        }

        [Test]
        public void GameplayActions_HaveRuleSevenDefaultsPerScheme()
        {
            // Arrange
            InputActionMap gameplay = LoadAsset().FindActionMap("gameplay", true);

            foreach (var (action, km, gp) in GameplayDefaults)
            {
                // Act
                InputAction a = gameplay.FindAction(action, true);

                // Assert
                AssertBinding(a, KeyboardMouse, km);
                AssertBinding(a, Gamepad, gp);
            }
        }

        [Test]
        public void MovementBindings_HaveNoDeadzoneProcessor()
        {
            // Arrange
            InputAction move = LoadAsset().FindActionMap("gameplay", true).FindAction("Mover", true);

            // Act
            var processors = move.bindings.Select(b => b.processors ?? string.Empty).Concat(new[] { move.processors ?? string.Empty });

            // Assert
            Assert.IsTrue(processors.All(p => !p.Contains("Deadzone")));
        }

        [Test]
        public void GeneratedWrapper_ExposesTheFourMaps()
        {
            // Arrange: o Dispose gerado usa Destroy, recusado no modo de edição; libera com DestroyImmediate.
            var wrapper = new RealmInputActions();
            try
            {
                // Act / Assert
                Assert.IsNotNull(wrapper.gameplay.Fraco);
                Assert.IsNotNull(wrapper.ui.Submit);
                Assert.IsNotNull(wrapper.sistema.Pausa);
                Assert.IsNotNull(wrapper.debug.Console);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(wrapper.asset);
            }
        }

        private static void AssertBinding(InputAction action, string group, string expectedPath)
        {
            var paths = action.bindings.Where(b => !b.isComposite && b.groups != null && b.groups.Split(';').Contains(group))
                .Select(b => b.path).ToArray();
            if (expectedPath == null)
                CollectionAssert.IsEmpty(paths, $"{action.name} não deveria ter binding em {group}");
            else
                CollectionAssert.Contains(paths, expectedPath, $"{action.name} sem {expectedPath} em {group}");
        }
    }
}
