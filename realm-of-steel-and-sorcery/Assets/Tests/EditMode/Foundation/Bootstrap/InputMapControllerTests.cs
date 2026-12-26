using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-023: mapas de ação por estado, pausa e tela, a partir da tabela de dados (ADR-003 §5).</summary>
    public sealed class InputMapControllerTests
    {
        private sealed class SwitchSpy : IInputMapSwitch
        {
            public readonly List<InputMaps> Applied = new List<InputMaps>();
            public void Apply(InputMaps maps) => Applied.Add(maps);
        }

        private SwitchSpy _switch;
        private GameStateMachine _machine;
        private bool _paused;

        [SetUp]
        public void SetUp()
        {
            _switch = new SwitchSpy();
            _paused = false;
            _machine = new GameStateMachine(GameStateId.Playing, new GameClock(), new DiagnosticLog());
        }

        private InputMapController Controller(bool development = false) =>
            new InputMapController(_switch, BootstrapConfig.DefaultInputMapRules(), development, _machine, () => _paused);

        [Test]
        public void PlayingUnpaused_GameplayAndSystem()
        {
            using InputMapController controller = Controller();

            Assert.AreEqual(InputMaps.Gameplay | InputMaps.System, controller.Current);
        }

        [Test]
        public void PlayingPausedWithScreen_SystemAndUi()
        {
            using InputMapController controller = Controller();

            _paused = true;
            controller.SetScreenOnTop(true);

            Assert.AreEqual(InputMaps.System | InputMaps.Ui, controller.Current);
        }

        [Test]
        public void PausedWithoutScreen_UiStaysOff()
        {
            using InputMapController controller = Controller();

            _paused = true;
            controller.Sync();

            Assert.AreEqual(InputMaps.System, controller.Current);
        }

        [Test]
        public void Loading_NoMaps()
        {
            using InputMapController controller = Controller();

            Assert.AreEqual(InputMaps.None, controller.Resolve(GameStateId.Loading, false, true));
        }

        [Test]
        public void StateChangedToDefeat_OnlyUiWithScreen()
        {
            using InputMapController controller = Controller();
            controller.SetScreenOnTop(true);

            new GameOutcomeSink(_machine).ReportDefeat();
            _machine.ResolvePending();

            Assert.AreEqual(GameStateId.Defeat, _machine.Current);
            Assert.AreEqual(InputMaps.Ui, controller.Current);
        }

        [Test]
        public void Development_AddsDebugBesideActiveMap()
        {
            using InputMapController controller = Controller(development: true);

            Assert.AreEqual(InputMaps.Gameplay | InputMaps.System | InputMaps.Debug, controller.Current);
            Assert.AreEqual(InputMaps.None, controller.Resolve(GameStateId.Loading, false, false), "debug só junto de mapa ativo");
        }

        [Test]
        public void Release_NeverDebug()
        {
            using InputMapController controller = Controller(development: false);

            Assert.AreEqual(InputMaps.None, controller.Current & InputMaps.Debug);
        }

        [Test]
        public void UnchangedSituation_DoesNotReapply()
        {
            using InputMapController controller = Controller();

            controller.Sync();
            controller.SetScreenOnTop(false);

            Assert.AreEqual(1, _switch.Applied.Count);
        }

        [Test]
        public void ProjectConfig_CarriesTheDefaultTable()
        {
            var config = UnityEditor.AssetDatabase.LoadAssetAtPath<BootstrapConfig>("Assets/Content/Config/BootstrapConfig.asset");

            Assert.IsNotNull(config);
            CollectionAssert.AreEqual(BootstrapConfig.DefaultInputMapRules(), config.InputMapRules);
        }

        [Test]
        public void Dispose_StopsListening()
        {
            InputMapController controller = Controller();
            controller.Dispose();

            new GameOutcomeSink(_machine).ReportDefeat();
            _machine.ResolvePending();

            Assert.AreEqual(1, _switch.Applied.Count);
        }
    }
}
