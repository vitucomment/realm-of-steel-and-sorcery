using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Bootstrap;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-021: ouvintes de encerramento com timeout_encerramento (GDD 59, critério 23, F4).</summary>
    public sealed class ShutdownTimeoutTests
    {
        private const double Frame = 1.0 / 60.0;
        private const float Timeout = 5f;

        private sealed class ListenerProbe : IShutdownListener
        {
            private readonly GameClock _clock;
            private readonly double _duration;
            private double _begun = -1;

            internal ListenerProbe(string name, GameClock clock, double duration)
            {
                Name = name;
                _clock = clock;
                _duration = duration;
            }

            internal int BeginCalls;
            public string Name { get; }
            public bool IsDone => _begun >= 0 && _clock.UiTime - _begun >= _duration - 1e-9;

            public void Begin()
            {
                BeginCalls++;
                _begun = _clock.UiTime;
            }
        }

        private GameClock _clock;
        private GameStateMachine _machine;
        private FakeQuitter _quitter;
        private ShutdownListenerSet _listeners;
        private ShutdownSequence _shutdown;
        private List<string> _log;

        [SetUp]
        public void SetUp()
        {
            _clock = new GameClock();
            _quitter = new FakeQuitter();
            _machine = new GameStateMachine(GameStateId.Playing, _clock, new DiagnosticLog(), quitter: _quitter);
            _listeners = new ShutdownListenerSet();
            _log = new List<string>();
            _shutdown = new ShutdownSequence(_clock, _machine, _quitter, _listeners, Timeout) { Log = _log.Add };
        }

        // Ordem do GameRoot: fila de transições, transicionador, encerramento; depois o relógio avança.
        private void RunFrame()
        {
            _machine.ResolvePending();
            _shutdown.Tick();
            _clock.BeginFrame(Frame);
        }

        // Pede Encerrar e roda até o Quit (ou o limite). Devolve o UiTime do quadro do Quit, a partir do quadro
        // em que a máquina entrou em Encerrando.
        private double QuitAndMeasure(double limit = 12)
        {
            _machine.RequestTransition(new TransitionRequest(TransitionReason.Quit));
            RunFrame();
            double start = _clock.UiTime - Frame;
            while (_quitter.Calls == 0 && _clock.UiTime - start < limit) RunFrame();
            return _clock.UiTime - Frame - start;
        }

        [Test]
        public void SlowListener_ProcessClosesAtTimeout()
        {
            // Arrange
            var save = new ListenerProbe("Save", _clock, 10);
            _listeners.Add(save);
            _machine.RequestTransition(new TransitionRequest(TransitionReason.Quit));
            RunFrame();
            double start = _clock.UiTime - Frame;

            // Act
            while (_clock.UiTime - start < 4.98) RunFrame();
            int callsAt498 = _quitter.Calls;
            while (_quitter.Calls == 0 && _clock.UiTime - start < 12) RunFrame();
            double closedAt = _clock.UiTime - Frame - start;
            for (int i = 0; i < 60; i++) RunFrame();

            // Assert
            Assert.AreEqual(1, save.BeginCalls, "Begin uma vez.");
            Assert.AreEqual(0, callsAt498, "Aos 4,98 s ainda não fechou.");
            Assert.That(closedAt, Is.EqualTo(5.0).Within(Frame + 1e-6), "Fecha aos 5 s, mais ou menos um quadro.");
            Assert.AreEqual(1, _quitter.Calls, "Quit exatamente uma vez.");
            Assert.AreEqual(1, _log.Count);
            StringAssert.Contains("Save", _log[0]);
        }

        [Test]
        public void ListenerDoneInOneSecond_ClosesAtOneSecond()
        {
            _listeners.Add(new ListenerProbe("Save", _clock, 1));

            double closedAt = QuitAndMeasure();

            Assert.That(closedAt, Is.EqualTo(1.0).Within(Frame + 1e-6));
            Assert.AreEqual(0, _log.Count, "Sem pendentes, sem log de fechamento forçado.");
        }

        [Test]
        public void NoListeners_ClosesOnTheNextFrame()
        {
            // O caso do MVP: o pedido entra num quadro e o fechamento sai no seguinte, quando a fila o resolve.
            _machine.RequestTransition(new TransitionRequest(TransitionReason.Quit));
            Assert.AreEqual(0, _quitter.Calls);

            RunFrame();

            Assert.AreEqual(GameStateId.ShuttingDown, _machine.Current);
            Assert.AreEqual(1, _quitter.Calls);
        }

        [Test]
        public void QuitDuringInitialization_MachineClosesAndSequenceStaysOut()
        {
            // Arrange: fechar na Inicialização vai direto, sem ouvintes (GDD 59, Edge Cases).
            _machine = new GameStateMachine(GameStateId.Initializing, _clock, new DiagnosticLog(), quitter: _quitter);
            var save = new ListenerProbe("Save", _clock, 10);
            _listeners.Add(save);
            _shutdown = new ShutdownSequence(_clock, _machine, _quitter, _listeners, Timeout);

            // Act
            _machine.RequestTransition(new TransitionRequest(TransitionReason.Quit));
            for (int i = 0; i < 10; i++) RunFrame();

            // Assert
            Assert.AreEqual(1, _quitter.Calls, "Só a máquina fecha.");
            Assert.AreEqual(0, save.BeginCalls);
        }

        [Test]
        public void WindowClose_RequestsQuitAndHoldsUntilSequenceReleases()
        {
            // Arrange: adaptador sem inscrição no evento estático; o teste chama o tratador direto.
            var adapter = new ApplicationQuitAdapter(subscribe: false);
            adapter.Attach(_machine);
            _shutdown = new ShutdownSequence(_clock, _machine, adapter, _listeners, Timeout);
            _listeners.Add(new ListenerProbe("Save", _clock, 1));

            // Act / Assert: a plataforma pede para fechar; o adaptador segura e gera Encerrar.
            Assert.IsFalse(adapter.HandleWantsToQuit(), "Segura o fechamento da plataforma.");
            RunFrame();
            Assert.AreEqual(GameStateId.ShuttingDown, _machine.Current);
            Assert.IsFalse(adapter.HandleWantsToQuit(), "Ainda segura enquanto o ouvinte trabalha.");

            for (int i = 0; i < 120 && adapter.QuitCalls == 0; i++) RunFrame();

            Assert.AreEqual(1, adapter.QuitCalls, "A sequência libera ao terminar o ouvinte.");
            Assert.IsTrue(adapter.HandleWantsToQuit(), "Depois de liberado, a plataforma fecha.");
        }
    }
}
