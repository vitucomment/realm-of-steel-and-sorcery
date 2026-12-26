using NUnit.Framework;
using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-019: participante que nunca responde leva a Erro aos timeout_carregamento (critério 9, F4).</summary>
    public sealed class ReadinessTimeoutTests
    {
        private const double Frame = 1.0 / 60.0;

        private BootstrapConfig _config;
        private GameClock _clock;
        private GameStateMachine _machine;
        private SceneOpsProbe _ops;
        private SceneTransitioner _transitioner;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BootstrapConfig>();
            _config.SetScenes(new[] { new SceneEntry("Arena", "A.unity") }, "Arena");
            _config.SetLoadTimeout(10f);
            _clock = new GameClock();
            _machine = new GameStateMachine(GameStateId.Initializing, _clock, new DiagnosticLog(), loadTimeoutSeconds: 10f);
            _ops = new SceneOpsProbe { CompleteImmediately = true };
            _transitioner = new SceneTransitioner(_config, _clock, _machine, _ops, new ServiceRegistry());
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

        // Avança até a carga começar (fim do fade de saída) e devolve o UiTime desse instante.
        private double StartLoad()
        {
            _machine.RequestTransition(new TransitionRequest(TransitionReason.ServicesReady, "Arena"));
            while (_ops.Calls.Count == 0) Step();
            return _clock.UiTime - Frame;
        }

        [Test]
        public void StuckParticipant_ErrorAtTimeoutNamingIt()
        {
            _ops.Participants.Add(new ReadinessProbe("ArenaSpawner"));
            double start = StartLoad();

            while (_clock.UiTime - start < 9.98) Step();
            Assert.AreEqual(GameStateId.Loading, _machine.Current, "Aos 9,98 s ainda Carregando.");
            while (_machine.Current == GameStateId.Loading && _clock.UiTime - start < 11) Step();

            Assert.AreEqual(GameStateId.Error, _machine.Current);
            Assert.That(_clock.UiTime - start, Is.InRange(10.0, 10.0 + 3 * Frame), "Aos 10 s, mais ou menos um quadro.");
            Assert.AreEqual("Carregamento não concluído: ArenaSpawner", _machine.ErrorMessage);
        }

        [Test]
        public void ParticipantAnsweringAt9_9_ReachesPlaying()
        {
            var spawner = new ReadinessProbe("ArenaSpawner");
            _ops.Participants.Add(spawner);
            double start = StartLoad();

            while (_clock.UiTime - start < 9.9) Step();
            spawner.IsReady = true;
            for (int i = 0; i < 180; i++) Step();

            Assert.AreEqual(GameStateId.Playing, _machine.Current);
            Assert.IsNull(_machine.ErrorMessage);
        }

        [Test]
        public void TwoStuckParticipants_AreBothNamed()
        {
            _ops.Participants.Add(new ReadinessProbe("ArenaSpawner"));
            _ops.Participants.Add(new ReadinessProbe("Save"));
            StartLoad();

            for (int i = 0; i < 700; i++) Step();

            Assert.AreEqual("Carregamento não concluído: ArenaSpawner, Save", _machine.ErrorMessage);
        }

        [Test]
        public void Timeout_CountsInRealTimeEvenWithGameScaleZero()
        {
            _ops.Participants.Add(new ReadinessProbe("ArenaSpawner"));
            StartLoad();
            Assert.AreEqual(0f, _clock.GameScale, "Fora de Jogando a escala é 0.");

            for (int i = 0; i < 700; i++) Step();

            Assert.AreEqual(GameStateId.Error, _machine.Current);
        }
    }
}
