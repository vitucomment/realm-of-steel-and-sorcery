using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-018: Encerrar durante Carregando espera a carga ou o timeout (critério 8 do GDD 59).</summary>
    public sealed class QuitDuringLoadTests
    {
        private const double Frame = 1.0 / 60.0;
        private static readonly TransitionRequest Quit = new TransitionRequest(TransitionReason.Quit);

        private GameClock _clock;
        private FakeSceneTransitioner _transitioner;
        private FakeQuitter _quitter;
        private DiagnosticLog _log;
        private GameStateMachine _machine;
        private readonly System.Collections.Generic.List<GameStateId> _visited = new System.Collections.Generic.List<GameStateId>();

        private void Compose(GameStateId initial, float timeout = 10f)
        {
            _clock = new GameClock();
            _transitioner = new FakeSceneTransitioner();
            _quitter = new FakeQuitter();
            _log = new DiagnosticLog();
            _visited.Clear();
            _machine = new GameStateMachine(initial, _clock, _log, transitioner: _transitioner, quitter: _quitter,
                loadTimeoutSeconds: timeout);
            _machine.StateChanged += (from, to, reason) => _visited.Add(to);
        }

        // Ordem do GameRoot: fila de transições, depois o relógio de interface avança no laço.
        private void RunFrame()
        {
            _machine.ResolvePending();
            _clock.BeginFrame(Frame);
        }

        [Test]
        public void QuitDuringLoad_WaitsForLoadToFinish()
        {
            Compose(GameStateId.Loading);
            _machine.RequestTransition(Quit);
            for (int i = 0; i < 60; i++)
            {
                RunFrame();
                Assert.AreEqual(GameStateId.Loading, _machine.Current, $"quadro {i}");
            }

            _machine.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
            RunFrame();

            Assert.AreEqual(GameStateId.ShuttingDown, _machine.Current);
            CollectionAssert.AreEqual(new[] { GameStateId.ShuttingDown }, _visited, "Nunca passa por Jogando.");
            Assert.IsFalse(_machine.QuitPending);
        }

        [Test]
        public void QuitDuringEndlessLoad_EntersShuttingDownAtTimeoutNotError()
        {
            Compose(GameStateId.Loading, timeout: 10f);
            _machine.RequestTransition(Quit);
            int frames = 0;
            while (_machine.Current == GameStateId.Loading && frames < 2000)
            {
                RunFrame();
                frames++;
            }

            Assert.AreEqual(GameStateId.ShuttingDown, _machine.Current);
            Assert.That(frames, Is.InRange(600, 602), "Aos 10 s, mais ou menos um quadro.");
            Assert.AreEqual(0, _log.Count(DiagnosticCode.TransitionRejected));
        }

        [Test]
        public void QuitWithPendingLoad_DiscardsPendingLoadWithLog()
        {
            Compose(GameStateId.Loading);
            _machine.RequestTransition(TransitionRequest.Load("B"));
            RunFrame();
            _machine.RequestTransition(Quit);
            _machine.RequestTransition(TransitionRequest.Load("C"));
            RunFrame();
            _machine.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
            RunFrame();

            Assert.AreEqual(GameStateId.ShuttingDown, _machine.Current);
            CollectionAssert.IsEmpty(_transitioner.Loads);
            Assert.AreEqual(2, _log.Count(DiagnosticCode.PendingLoadDiscarded));
        }

        [Test]
        public void TwoQuits_DoNotDuplicateShutdown()
        {
            Compose(GameStateId.Loading);
            _machine.RequestTransition(Quit);
            RunFrame();
            _machine.RequestTransition(Quit);
            _machine.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
            RunFrame();
            _machine.RequestTransition(Quit);
            RunFrame();

            CollectionAssert.AreEqual(new[] { GameStateId.ShuttingDown }, _visited);
            CollectionAssert.IsEmpty(_log.Entries);
        }

        [Test]
        public void QuitDuringInitialization_ClosesProcessDirectly()
        {
            Compose(GameStateId.Initializing);
            _machine.RequestTransition(Quit);
            _machine.RequestTransition(Quit);
            RunFrame();
            _machine.RequestTransition(Quit);
            RunFrame();

            Assert.AreEqual(GameStateId.ShuttingDown, _machine.Current);
            Assert.AreEqual(1, _quitter.Calls);
        }

        [Test]
        public void QuitFromPlaying_DoesNotCallQuitterDirectly()
        {
            Compose(GameStateId.Playing);
            _machine.RequestTransition(Quit);
            RunFrame();

            Assert.AreEqual(GameStateId.ShuttingDown, _machine.Current);
            Assert.AreEqual(0, _quitter.Calls, "Fora da Inicialização o encerramento passa pelos ouvintes (bootstrap-021).");
        }
    }
}
