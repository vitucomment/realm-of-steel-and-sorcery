using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-014: sequência de carga com prontidão, em UiTime, sobre operações de cena falsas.</summary>
    public sealed class SceneTransitionerTests
    {
        private sealed class Gate : IReadinessParticipant
        {
            public string ParticipantName => "Gate";
            public bool IsReady { get; set; }
        }

        private sealed class Ops : ISceneOps
        {
            internal sealed class Op : ISceneOperation { public bool IsDone { get; set; } }
            internal readonly List<string> Calls = new List<string>();
            internal Op Last;
            internal readonly List<IReadinessParticipant> Participants = new List<IReadinessParticipant>();
            public ISceneOperation LoadAdditive(string path) { Calls.Add("load " + path); return Last = new Op(); }
            public ISceneOperation Unload(string path) { Calls.Add("unload " + path); return Last = new Op(); }
            public IReadOnlyList<IReadinessParticipant> Activate(string path, ServiceRegistry services) { Calls.Add("activate " + path); return Participants; }
        }

        private BootstrapConfig _config;
        private GameClock _clock;
        private GameStateMachine _machine;
        private Ops _ops;
        private SceneTransitioner _transitioner;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BootstrapConfig>();
            _config.SetScenes(new[] { new SceneEntry("Arena", "A.unity"), new SceneEntry("Zona", "Z.unity") }, "Arena");
            _clock = new GameClock();
            _machine = new GameStateMachine(GameStateId.Initializing, _clock, new DiagnosticLog());
            _ops = new Ops();
            _transitioner = new SceneTransitioner(_config, _clock, _machine, _ops, new ServiceRegistry());
            _machine.AttachTransitioner(_transitioner);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        private void Frame(double seconds = 0.05)
        {
            _machine.ResolvePending();
            _transitioner.Tick();
            _clock.BeginFrame(seconds);
        }

        private void RunUntilIdle(int frames = 100)
        {
            for (int i = 0; i < frames && (_transitioner.IsBusy || _machine.Current == GameStateId.Loading); i++) Frame();
        }

        [Test]
        public void FirstLoad_WaitsFadeOutThenLoadsAndCompletesAfterFadeIn()
        {
            _machine.RequestTransition(new TransitionRequest(TransitionReason.ServicesReady, "Arena"));
            Frame();
            Assert.AreEqual(GameStateId.Loading, _machine.Current);
            CollectionAssert.IsEmpty(_ops.Calls, "Nada é carregado durante o fade de saída.");

            for (int i = 0; i < 8; i++) Frame();
            CollectionAssert.AreEqual(new[] { "load A.unity" }, _ops.Calls);
            _ops.Last.IsDone = true;
            RunUntilIdle();

            CollectionAssert.AreEqual(new[] { "load A.unity", "activate A.unity" }, _ops.Calls);
            Assert.AreEqual(GameStateId.Playing, _machine.Current);
        }

        [Test]
        public void Playing_IsReachedOnlyAfterEveryParticipantIsReady()
        {
            var slow = new Gate();
            _ops.Participants.Add(new Gate { IsReady = true });
            _ops.Participants.Add(slow);
            _machine.RequestTransition(new TransitionRequest(TransitionReason.ServicesReady, "Arena"));
            for (int i = 0; i < 10; i++) Frame();
            _ops.Last.IsDone = true;

            for (int i = 0; i < 60; i++) Frame();
            Assert.AreEqual(GameStateId.Loading, _machine.Current);

            slow.IsReady = true;
            RunUntilIdle();
            Assert.AreEqual(GameStateId.Playing, _machine.Current);
        }

        [Test]
        public void SecondLoad_UnloadsPreviousContentSceneFirst()
        {
            _machine.RequestTransition(new TransitionRequest(TransitionReason.ServicesReady, "Arena"));
            for (int i = 0; i < 10; i++) Frame();
            _ops.Last.IsDone = true;
            RunUntilIdle();

            _machine.RequestTransition(TransitionRequest.Load("Zona"));
            for (int i = 0; i < 10; i++) Frame();
            _ops.Last.IsDone = true;
            Frame();
            _ops.Last.IsDone = true;
            RunUntilIdle();

            CollectionAssert.AreEqual(new[] { "load A.unity", "activate A.unity", "unload A.unity", "load Z.unity", "activate Z.unity" }, _ops.Calls);
            Assert.AreEqual("Z.unity", _transitioner.CurrentScenePath);
            Assert.AreEqual(GameStateId.Playing, _machine.Current);
        }

        [Test]
        public void ChangingInitialSceneInConfig_ChangesLoadedScene()
        {
            _config.SetScenes(_config.Scenes is SceneEntry[] scenes ? scenes : null, "Zona");

            string first = InitialSceneSelector.Select(_config, null, null);
            _machine.RequestTransition(new TransitionRequest(TransitionReason.ServicesReady, first));
            for (int i = 0; i < 10; i++) Frame();

            CollectionAssert.AreEqual(new[] { "load Z.unity" }, _ops.Calls);
        }
    }
}
