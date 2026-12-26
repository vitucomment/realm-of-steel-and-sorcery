using NUnit.Framework;
using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-020: cena fora da lista vai a Erro "Cena desconhecida" sem carregar nada (critério 10 do GDD 59).</summary>
    public sealed class UnknownSceneTests
    {
        private BootstrapConfig _config;
        private GameClock _clock;
        private GameStateMachine _machine;
        private SceneOpsProbe _ops;
        private SceneTransitioner _transitioner;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BootstrapConfig>();
            _config.SetScenes(new[] { new SceneEntry("arena", "A.unity") }, "arena");
            _clock = new GameClock();
            _machine = new GameStateMachine(GameStateId.Playing, _clock, new DiagnosticLog());
            _ops = new SceneOpsProbe { CompleteImmediately = true };
            _transitioner = new SceneTransitioner(_config, _clock, _machine, _ops, new ServiceRegistry());
            _machine.AttachTransitioner(_transitioner);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        private void Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                _machine.ResolvePending();
                _transitioner.Tick();
                _clock.BeginFrame(1.0 / 60.0);
            }
        }

        [TestCase("arena_x")]
        [TestCase("")]
        [TestCase(null)]
        [TestCase("Arena")]
        public void UnknownScene_GoesToErrorWithoutTouchingLoader(string scene)
        {
            _machine.RequestTransition(TransitionRequest.Load(scene));
            Frames(1);

            Assert.AreEqual(GameStateId.Error, _machine.Current, "Caixa diferente também é recusada: a lista compara exato.");
            Assert.AreEqual("Cena desconhecida: " + (scene ?? string.Empty), _machine.ErrorMessage);
            Frames(60);
            CollectionAssert.IsEmpty(_ops.Calls, "Nem carga, nem descarga, nem fade.");
            Assert.IsFalse(_transitioner.IsBusy);
        }

        [Test]
        public void UnknownSceneInPendingSlot_GoesToErrorWhenCurrentLoadEnds()
        {
            _machine.RequestTransition(TransitionRequest.Load("arena"));
            Frames(1);
            _machine.RequestTransition(TransitionRequest.Load("arena_x"));
            Frames(120);

            Assert.AreEqual(GameStateId.Error, _machine.Current);
            Assert.AreEqual("Cena desconhecida: arena_x", _machine.ErrorMessage);
        }

        [Test]
        public void KnownScene_Loads()
        {
            _machine.RequestTransition(TransitionRequest.Load("arena"));
            Frames(120);

            Assert.AreEqual(GameStateId.Playing, _machine.Current);
            CollectionAssert.AreEqual(new[] { "load A.unity", "activate A.unity" }, _ops.Calls);
        }
    }
}
