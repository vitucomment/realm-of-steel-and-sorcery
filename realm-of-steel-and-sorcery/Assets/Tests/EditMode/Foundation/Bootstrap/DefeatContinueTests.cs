using System;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-022: F3 da Derrota (GDD 59, critério 19), t_derrota_min 1,5 e t_derrota_auto 2,5, 60 fps.</summary>
    public sealed class DefeatContinueTests
    {
        private const double Frame = 1.0 / 60.0;
        private const float Min = 1.5f, Auto = 2.5f;

        private GameClock _clock;
        private GameStateMachine _machine;
        private FakeSceneTransitioner _transitioner;
        private DefeatController _defeat;

        [SetUp]
        public void SetUp()
        {
            _clock = new GameClock();
            _transitioner = new FakeSceneTransitioner();
            _machine = new GameStateMachine(GameStateId.Playing, _clock, new DiagnosticLog(), transitioner: _transitioner);
            _defeat = new DefeatController(_clock, _machine, () => "Arena", Min, Auto);
        }

        // Ordem do GameRoot: fila de transições, controladores; depois o relógio avança.
        private void RunFrame()
        {
            _machine.ResolvePending();
            _defeat.Tick();
            _clock.BeginFrame(Frame);
        }

        // Entra em Derrota e devolve o UiTime da entrada (t = 0).
        private double EnterDefeat()
        {
            _machine.RequestTransition(new TransitionRequest(TransitionReason.PlayerDeath));
            _machine.ResolvePending();
            Assert.AreEqual(GameStateId.Defeat, _machine.Current);
            double entered = _clock.UiTime;
            _defeat.Tick();
            _clock.BeginFrame(Frame);
            return entered;
        }

        private void RunUntil(double entered, double seconds)
        {
            while (_clock.UiTime - entered < seconds - 1e-9) RunFrame();
        }

        [Test]
        public void ContinueAtOneSecond_IgnoredAndNotBuffered()
        {
            // Arrange
            double entered = EnterDefeat();
            RunUntil(entered, 1.0);

            // Act
            bool accepted = _defeat.Continue();
            RunUntil(entered, 1.55);

            // Assert
            Assert.IsFalse(accepted);
            Assert.AreEqual(0, _transitioner.Loads.Count, "O aperto cedo não fica guardado: nada em 1,5 s.");
            Assert.AreEqual(GameStateId.Defeat, _machine.Current);
        }

        [Test]
        public void ContinueAt1_6_RequestsReloadSameFrame()
        {
            double entered = EnterDefeat();
            RunUntil(entered, 1.6);

            bool accepted = _defeat.Continue();
            _machine.ResolvePending();

            Assert.IsTrue(accepted);
            Assert.AreEqual(GameStateId.Loading, _machine.Current);
            CollectionAssert.AreEqual(new[] { "Arena" }, _transitioner.Loads);
        }

        [Test]
        public void ContinueExactlyAtMin_Accepted()
        {
            double entered = EnterDefeat();
            RunUntil(entered, 1.5);

            Assert.IsTrue(_defeat.Continue(), "1,5 s exatos já é aceito.");
        }

        [Test]
        public void NoPress_ReloadAtAutoExactlyOnce()
        {
            // Arrange
            double entered = EnterDefeat();
            double requestedAt = -1;

            // Act: o pedido sai num quadro e a fila o resolve no seguinte (a carga aparece no transicionador).
            while (_clock.UiTime - entered < 4)
            {
                _machine.ResolvePending();
                if (requestedAt < 0 && _transitioner.Loads.Count > 0) requestedAt = _clock.UiTime - Frame - entered;
                _defeat.Tick();
                _clock.BeginFrame(Frame);
            }

            // Assert
            Assert.That(requestedAt, Is.EqualTo(Auto).Within(Frame + 1e-6), "O automático sai em 2,5 s.");
            CollectionAssert.AreEqual(new[] { "Arena" }, _transitioner.Loads, "Exatamente uma carga.");
        }

        [Test]
        public void PressAt1_6_ThenAuto_NoSecondLoad()
        {
            double entered = EnterDefeat();
            RunUntil(entered, 1.6);
            _defeat.Continue();

            // A carga fica pendente; o automático não deve gerar outro pedido no caminho.
            for (int i = 0; i < 120; i++)
            {
                _defeat.Tick();
                _clock.BeginFrame(Frame);
            }
            _machine.ResolvePending();

            Assert.AreEqual(1, _transitioner.Loads.Count);
        }

        [Test]
        public void EnteringDefeatWithPause_ClearsPauses()
        {
            // Arrange: morte com o menu de pausa aberto (pedido aceito em Jogando).
            _clock.RequestPause(PauseReason.Menu);
            _machine.ResolvePending();
            Assert.AreEqual(1, _clock.PauseCount);

            // Act
            EnterDefeat();

            // Assert
            Assert.AreEqual(0, _clock.PauseCount);
        }

        [Test]
        public void EnteringDefeat_WorldRunsAt1xForHalfSecondThenFreezes()
        {
            double entered = EnterDefeat();

            RunUntil(entered, 0.45);
            float during = _clock.GameScale;
            RunUntil(entered, 0.5);
            float after = _clock.GameScale;

            Assert.AreEqual(1f, during, "Até t_congelar_derrota o mundo corre a 1×.");
            Assert.AreEqual(0f, after, "Aos 0,5 s reais a escala vai a zero.");
        }

        [Test]
        public void LeavingDefeatEarly_DoesNotKeepWorldRunning()
        {
            // Recarga antes do congelamento (t_derrota_min < 0,5 só em teste): Carregando volta a escala zero.
            _defeat = new DefeatController(_clock, _machine, () => "Arena", 0.1f, Auto);
            double entered = EnterDefeat();
            RunUntil(entered, 0.2);
            _defeat.Continue();
            _machine.ResolvePending();

            Assert.AreEqual(GameStateId.Loading, _machine.Current);
            Assert.AreEqual(0f, _clock.GameScale);
        }

        [Test]
        public void ConfigWithMinAboveAuto_RejectedAtComposition()
        {
            // Arrange
            var config = ScriptableObject.CreateInstance<BootstrapConfig>();
            try
            {
                config.SetScenes(new[] { new SceneEntry("Arena", "A.unity") }, "Arena");
                config.SetDefeatTimes(3f, 2f);
                var runner = new CompositionRunner(config, _ => { }, new FakeSceneTransitioner());

                // Act
                bool ok = runner.Run();
                runner.Machine.ResolvePending();

                // Assert
                Assert.IsFalse(ok);
                Assert.AreEqual(GameStateId.Error, runner.Machine.Current);
                StringAssert.Contains("t_derrota_min", runner.Machine.ErrorMessage);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void Controller_RejectsAutoBelowMin()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new DefeatController(_clock, _machine, () => "Arena", 2f, 1f));
        }
    }
}
