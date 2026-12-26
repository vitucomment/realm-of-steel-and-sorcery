using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Foundation.Bootstrap;
using Realm.Foundation.Bootstrap.Arena;
using Realm.Shared;
using Realm.Tests.PlayMode.Bootstrap;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Realm.Tests.PlayMode.Foundation.Bootstrap
{
    /// <summary>atores-012: com a arena carregada, o registro aplica a fila na etapa 0 ou no LateUpdate sem passo.</summary>
    public sealed class ActorRegistryPreStepTests
    {
        private sealed class Limits : IArenaLimits
        {
            public int MaxActors => 8;
            public int MaxActiveHitWindows => 4;
            public int MaxTargets => 4;
        }

        /// <summary>Limites da arena de teste.</summary>
        public sealed class TestArenaLimitsInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) => registry.Register<IArenaLimits>(_ => new Limits());
        }

        // A TestArena nasce sem instaladores; a arena deste teste recebe os de atores antes do Bind.
        private sealed class ArenaOps : ISceneOps
        {
            private readonly EditorSceneOps _inner = new EditorSceneOps();
            public ISceneOperation LoadAdditive(string path) => _inner.LoadAdditive(path);
            public ISceneOperation Unload(string path) => _inner.Unload(path);
            public IReadOnlyList<IReadinessParticipant> Activate(string path, ServiceRegistry services)
            {
                foreach (GameObject root in SceneManager.GetSceneByPath(path).GetRootGameObjects())
                    foreach (var context in root.GetComponentsInChildren<SceneContext>(true))
                        context.SetInstallers(new[]
                        {
                            new InstallerEntry(typeof(TestArenaLimitsInstaller), true),
                            new InstallerEntry(typeof(ArenaActorsInstaller), true)
                        });
                return _inner.Activate(path, services);
            }
        }

        private sealed class Sink : ISpawnResultSink
        {
            internal ActorId Actor;
            internal int Frame = -1;
            public void OnSpawnResolved(SpawnTicket ticket, ActorId actor)
            {
                Actor = actor;
                Frame = Time.frameCount;
            }
        }

        private SimulationMode _mode;
        private BootstrapConfig _config;
        private GameObject _go;
        private GameRoot _root;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _mode = Physics.simulationMode;
            _config = TestConfigs.Create(TestConfigs.TestArenaPath, new InstallerEntry(typeof(ActorGenerationInstaller), true));
            _go = new GameObject("GameRoot");
            _go.SetActive(false);
            _root = _go.AddComponent<GameRoot>();
            _root.SetConfig(_config);
            _root.SetSceneOps(new ArenaOps());
            _go.SetActive(true);
            yield return WaitForPlaying();
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(_go);
            Object.Destroy(_config);
            Scene arena = SceneManager.GetSceneByPath(TestConfigs.TestArenaPath);
            if (arena.isLoaded) yield return SceneManager.UnloadSceneAsync(arena);
            Physics.simulationMode = _mode;
        }

        private IEnumerator WaitForPlaying()
        {
            yield return null;
            float limit = Time.realtimeSinceStartup + 10f;
            while (_root.State != GameStateId.Playing && Time.realtimeSinceStartup < limit) yield return null;
            Assert.AreEqual(GameStateId.Playing, _root.State);
        }

        private static ActorRegistry ArenaRegistry() =>
            Object.FindFirstObjectByType<SceneContext>().Services.Resolve<ActorRegistry>();

        private static SpawnRequest Enemy(Sink sink) => new SpawnRequest(ActorKind.Enemy, new DefHandle(1), FactionId.Enemy, sink);

        [UnityTest]
        public IEnumerator Running_SpawnIsAppliedByNextFrame()
        {
            var sink = new Sink();

            ArenaRegistry().RequestSpawn(Enemy(sink));
            yield return null;

            Assert.AreNotEqual(ActorId.None, sink.Actor);
        }

        [UnityTest]
        public IEnumerator Paused_SpawnIsAppliedInLateUpdateOfSameFrame()
        {
            var clock = _root.Services.Resolve<GameClock>();
            var loop = _root.Services.Resolve<SimulationLoop>();
            using (clock.RequestPause(PauseReason.Menu))
            {
                yield return null;
                yield return null;
                Assert.AreEqual(0, loop.StepsLastFrame);
                var sink = new Sink();
                int frame = Time.frameCount;

                // A corrotina retoma depois do Update e antes do LateUpdate; pausado não há Tick, então
                // o único ponto do quadro em que o pedido pode ser aplicado é o LateUpdate.
                ArenaRegistry().RequestSpawn(Enemy(sink));
                Assert.AreEqual(-1, sink.Frame);
                yield return null;

                Assert.AreEqual(frame, sink.Frame, "Aplicado no LateUpdate do mesmo quadro, sem passo.");
                Assert.AreEqual(0, loop.StepsLastFrame);
            }
        }

        [UnityTest]
        public IEnumerator ArenaReload_KeepsGenerationStoreAndCreatesNewRegistry()
        {
            var store = _root.Services.Resolve<ActorGenerationStore>();
            ActorRegistry first = ArenaRegistry();
            var firstSink = new Sink();
            first.RequestSpawn(Enemy(firstSink));
            yield return null;

            _root.Services.Resolve<GameStateMachine>().RequestTransition(TransitionRequest.Load("Arena"));
            yield return null;
            yield return WaitForPlaying();
            ActorRegistry second = ArenaRegistry();
            var secondSink = new Sink();
            second.RequestSpawn(Enemy(secondSink));
            yield return null;

            Assert.AreNotSame(first, second);
            Assert.AreSame(store, _root.Services.Resolve<ActorGenerationStore>());
            Assert.AreEqual(firstSink.Actor.Slot, secondSink.Actor.Slot);
            Assert.Greater(secondSink.Actor.Generation, firstSink.Actor.Generation, "Geração monotônica entre cargas: o store é o mesmo.");
            Assert.AreSame(second, _root.Services.Resolve<ActorQueueSlot>().Bound);
        }
    }
}
