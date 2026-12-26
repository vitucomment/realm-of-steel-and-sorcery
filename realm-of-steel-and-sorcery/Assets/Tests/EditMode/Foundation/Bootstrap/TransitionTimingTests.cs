using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-016: F2 do GDD 59 (critério 18). Padrões: fade 0,35 + 0,5, limiar 0,5, tela mínima 1,0.</summary>
    public sealed class TransitionTimingTests
    {
        private const double Frame = 1.0 / 60.0;
        private const double FadeOut = 0.35, FadeIn = 0.5, Threshold = 0.5, MinScreen = 1.0;

        // ---- Fórmula pura ----

        [TestCase(0.0, 0.85)]
        [TestCase(0.3, 1.15)]
        [TestCase(0.5, 1.35)]
        public void ShortLoad_NoScreenAndFadesOnly(double load, double expected)
        {
            // Arrange / Act
            bool screen = TransitionTiming.ShowsScreen(load, Threshold);
            double total = TransitionTiming.Total(FadeOut, TransitionTiming.Wait(load, 0, Threshold, MinScreen), FadeIn);

            // Assert
            Assert.IsFalse(screen);
            Assert.AreEqual(expected, total, 1e-9);
        }

        [TestCase(0.6, 0.5, 2.35)]
        [TestCase(0.6, 0.55, 2.40)]
        [TestCase(0.51, 0.5, 2.35)]
        public void LoadPastThreshold_ScreenHeldMinimum(double load, double visibleAt, double expected)
        {
            double total = TransitionTiming.Total(FadeOut, TransitionTiming.Wait(load, visibleAt, Threshold, MinScreen), FadeIn);

            Assert.IsTrue(TransitionTiming.ShowsScreen(load, Threshold));
            Assert.AreEqual(expected, total, 1e-9);
        }

        [Test]
        public void LongLoad_LoadDominatesScreen()
        {
            Assert.AreEqual(2.0, TransitionTiming.Wait(2.0, 0.5, Threshold, MinScreen), 1e-9);
        }

        // ---- Transicionador, relógio falso a 60 fps ----

        private BootstrapConfig _config;
        private GameClock _clock;
        private GameStateMachine _machine;
        private SceneOpsProbe _ops;
        private SceneTransitioner _transitioner;
        private List<string> _log;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BootstrapConfig>();
            _config.SetScenes(new[] { new SceneEntry("Arena", "A.unity") }, "Arena");
            _clock = new GameClock();
            _machine = new GameStateMachine(GameStateId.Initializing, _clock, new DiagnosticLog());
            _ops = new SceneOpsProbe();
            _log = new List<string>();
            _transitioner = new SceneTransitioner(_config, _clock, _machine, _ops, new ServiceRegistry()) { Log = _log.Add };
            _machine.AttachTransitioner(_transitioner);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        private void Step()
        {
            _machine.ResolvePending();
            _transitioner.Tick();
            _clock.BeginFrame(Frame);
        }

        private struct Run
        {
            public double Total;
            public double ScreenSeconds;
        }

        // Pede a cena, termina a carga aos `load` s e, se a tela foi pedida, a dá como visível aos `visibleAt` s
        // (ou no primeiro quadro depois do pedido, que só vem quando t_carga passa do limiar).
        // Mede de BeginLoad até o pedido de LoadComplete (fim do fade de entrada; a fila o resolve no quadro seguinte)
        // e quanto tempo a tela ficou pedida.
        private Run Transition(double load, double visibleAt = -1)
        {
            _machine.RequestTransition(new TransitionRequest(TransitionReason.ServicesReady, "Arena"));
            _machine.ResolvePending();
            double begin = _clock.UiTime;
            double loadStart = -1, screenOn = -1, screenOff = -1;
            double end = -1;
            while (end < 0 && _clock.UiTime - begin < 5)
            {
                if (loadStart < 0 && _ops.Last != null) loadStart = _clock.UiTime - Frame;
                if (loadStart >= 0 && _clock.UiTime - loadStart >= load - 1e-9) _ops.Last.IsDone = true;
                if (_transitioner.ScreenRequested && screenOn < 0 && visibleAt >= 0 && _clock.UiTime - loadStart >= visibleAt - 1e-9)
                {
                    _transitioner.ReportScreenVisible();
                    screenOn = _clock.UiTime;
                }
                bool before = _transitioner.ScreenRequested;
                Step();
                if (before && !_transitioner.ScreenRequested) screenOff = _clock.UiTime - Frame;
                if (!_transitioner.IsBusy) end = _clock.UiTime - Frame;
            }
            Step();
            Assert.AreEqual(GameStateId.Playing, _machine.Current, "O LoadComplete leva a Jogando.");
            return new Run
            {
                Total = end - begin,
                ScreenSeconds = screenOn < 0 ? 0 : screenOff - screenOn
            };
        }

        [TestCase(0.0, 0.85)]
        [TestCase(0.3, 1.15)]
        [TestCase(0.5, 1.35)]
        public void Transitioner_ShortLoad_NoScreen(double load, double expected)
        {
            Run run = Transition(load);

            Assert.AreEqual(0, run.ScreenSeconds, "Sem tela até o limiar, inclusive.");
            Assert.That(run.Total, Is.EqualTo(expected).Within(Frame + 1e-6));
            Assert.That(_transitioner.LastWaitSeconds, Is.EqualTo(load).Within(Frame + 1e-6));
        }

        [TestCase(0.6, 0.5, 2.35)]
        [TestCase(0.6, 0.55, 2.40)]
        [TestCase(0.51, 0.5, 2.35)]
        public void Transitioner_LoadPastThreshold_ScreenOneSecond(double load, double visibleAt, double expected)
        {
            Run run = Transition(load, visibleAt);

            Assert.That(run.ScreenSeconds, Is.EqualTo(MinScreen).Within(Frame + 1e-6), "Tela visível 1,0 s.");
            Assert.That(run.Total, Is.EqualTo(expected).Within(Frame + 1e-6));
        }

        [Test]
        public void Transitioner_LongLoad_WaitIsTheLoad()
        {
            Run run = Transition(2.0, 0.5);

            Assert.That(_transitioner.LastWaitSeconds, Is.EqualTo(2.0).Within(Frame + 1e-6));
            Assert.That(run.Total, Is.EqualTo(FadeOut + 2.0 + FadeIn).Within(Frame + 1e-6));
        }

        [Test]
        public void Transitioner_LogsWaitEachTransition()
        {
            Transition(0.3);

            Assert.AreEqual(1, _log.Count);
            StringAssert.Contains("t_espera", _log[0]);
        }
    }
}
