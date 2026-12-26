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
    /// <summary>
    /// atores-013: a população inicial sai num passo 0 antes do primeiro Tick, com slots na ordem da lista da arena,
    /// qualquer que seja a ordem de término das cargas e a ordem da hierarquia.
    /// </summary>
    public sealed class ArenaSpawnerInitialPopulationTests
    {
        private static readonly DefHandle Player = new DefHandle(10), EnemyA = new DefHandle(20),
            EnemyB = new DefHandle(30), Boss = new DefHandle(40);

        // Estado do teste para os instaladores, que a composição cria pelo construtor vazio.
        private static class Fixture
        {
            internal static ArenaData Arena;
            internal static readonly Dictionary<DefHandle, Load> Loads = new Dictionary<DefHandle, Load>();
            internal static readonly List<string> Events = new List<string>();
            internal static string[] Hierarchy = new string[0];

            internal static void Reset(string[] hierarchy)
            {
                Arena = new ArenaData(8, new[]
                {
                    new SpawnEntry(Player, ActorKind.Player, Vector3.zero),
                    new SpawnEntry(EnemyA, ActorKind.Enemy, new Vector3(4, 0, 0)),
                    new SpawnEntry(EnemyB, ActorKind.Enemy, new Vector3(-4, 0, 0)),
                    new SpawnEntry(Boss, ActorKind.Boss, new Vector3(0, 0, 8))
                }, 4, 4);
                Loads.Clear();
                Events.Clear();
                Hierarchy = hierarchy;
            }

            internal static bool AnyLoadDone()
            {
                foreach (Load load in Loads.Values) if (load.IsDone) return true;
                return false;
            }
        }

        internal sealed class Load : IArchetypeLoad
        {
            public bool IsDone { get; set; }
        }

        private sealed class Source : IArchetypeSource
        {
            public FactionId FactionOf(DefHandle archetype) => archetype == Player ? FactionId.Player : FactionId.Enemy;

            public IArchetypeLoad Load(DefHandle archetype)
            {
                var load = new Load();
                Fixture.Loads[archetype] = load;
                return load;
            }
        }

        // Anota cada nascimento com o tempo de jogo (zero = nenhum Tick rodou) e o estado da máquina.
        private sealed class Recorder : IActorLifecycleParticipant
        {
            private readonly IGameClock _clock;
            private readonly IGameState _state;
            private readonly IFactionQuery _factions;

            internal Recorder(ActorRegistry registry, IGameClock clock, IGameState state)
            {
                _clock = clock;
                _state = state;
                _factions = registry;
                registry.RegisterParticipant(this);
            }

            public void OnSpawned(ActorId actor, ActorKind kind, DefHandle archetype) =>
                Fixture.Events.Add($"spawn {archetype.Value} slot {actor.Slot} faction {_factions.GetFaction(actor)} " +
                    $"t {_clock.GameTime} {_state.Current} loadsDone {Fixture.AnyLoadDone()}");

            public void OnReleased(ActorId actor) { }
        }

        /// <summary>Dados da arena, fonte de arquétipos e o gravador, como serviços da cena.</summary>
        public sealed class FixtureArenaInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry)
            {
                registry.Register(_ => Fixture.Arena);
                registry.Register<IArenaLimits>(r => r.Resolve<ArenaData>());
                registry.Register<IArchetypeSource>(_ => new Source());
            }
        }

        /// <summary>Gravador, depois do registro de atores.</summary>
        public sealed class RecorderInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) =>
                registry.Register(r => new Recorder(r.Resolve<ActorRegistry>(), r.Resolve<IGameClock>(), r.Resolve<IGameState>()));
        }

        // Antes do Bind: instaladores da arena, raízes com a hierarquia embaralhada e o spawner no fim.
        private sealed class ArenaOps : ISceneOps
        {
            private readonly EditorSceneOps _inner = new EditorSceneOps();
            internal ArenaSpawner Spawner;
            public ISceneOperation LoadAdditive(string path) => _inner.LoadAdditive(path);
            public ISceneOperation Unload(string path) => _inner.Unload(path);

            public IReadOnlyList<IReadinessParticipant> Activate(string path, ServiceRegistry services)
            {
                Scene scene = SceneManager.GetSceneByPath(path);
                foreach (GameObject root in scene.GetRootGameObjects())
                    foreach (var context in root.GetComponentsInChildren<SceneContext>(true))
                        context.SetInstallers(new[]
                        {
                            new InstallerEntry(typeof(FixtureArenaInstaller), true),
                            new InstallerEntry(typeof(ArenaActorsInstaller), true),
                            new InstallerEntry(typeof(RecorderInstaller), true)
                        });
                foreach (string name in Fixture.Hierarchy)
                    SceneManager.MoveGameObjectToScene(new GameObject(name), scene);
                var spawnerObject = new GameObject("ArenaSpawner");
                SceneManager.MoveGameObjectToScene(spawnerObject, scene);
                Spawner = spawnerObject.AddComponent<ArenaSpawner>();
                return _inner.Activate(path, services);
            }
        }

        private SimulationMode _mode;
        private BootstrapConfig _config;
        private GameObject _go;
        private GameRoot _root;
        private ArenaOps _ops;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _mode = Physics.simulationMode;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_go != null) Object.Destroy(_go);
            if (_config != null) Object.Destroy(_config);
            Scene arena = SceneManager.GetSceneByPath(TestConfigs.TestArenaPath);
            if (arena.isLoaded) yield return SceneManager.UnloadSceneAsync(arena);
            Physics.simulationMode = _mode;
        }

        // Liga o GameRoot, espera o passo 0 e conclui as cargas na ordem dada, um quadro por carga.
        private IEnumerator LoadArena(DefHandle[] completionOrder, string[] hierarchy)
        {
            Fixture.Reset(hierarchy);
            _config = TestConfigs.Create(TestConfigs.TestArenaPath, new InstallerEntry(typeof(ActorGenerationInstaller), true));
            _ops = new ArenaOps();
            _go = new GameObject("GameRoot");
            _go.SetActive(false);
            _root = _go.AddComponent<GameRoot>();
            _root.SetConfig(_config);
            _root.SetSceneOps(_ops);
            _go.SetActive(true);

            float limit = Time.realtimeSinceStartup + 10f;
            while ((_ops.Spawner == null || !_ops.Spawner.Populated) && Time.realtimeSinceStartup < limit) yield return null;
            Assert.IsTrue(_ops.Spawner != null && _ops.Spawner.Populated, "O passo 0 foi aplicado na carga.");

            foreach (DefHandle archetype in completionOrder)
            {
                yield return null;
                Assert.AreEqual(GameStateId.Loading, _root.State, "Sem Jogando (nem Tick) antes dos prefabs.");
                Assert.IsFalse(_ops.Spawner.IsReady);
                Fixture.Loads[archetype].IsDone = true;
            }

            while (_root.State != GameStateId.Playing && Time.realtimeSinceStartup < limit) yield return null;
            Assert.AreEqual(GameStateId.Playing, _root.State);
        }

        private void AssertSlotsInListOrder()
        {
            CollectionAssert.AreEqual(new[]
            {
                "spawn 10 slot 1 faction Player t 0 Loading loadsDone False",
                "spawn 20 slot 2 faction Enemy t 0 Loading loadsDone False",
                "spawn 30 slot 3 faction Enemy t 0 Loading loadsDone False",
                "spawn 40 slot 4 faction Enemy t 0 Loading loadsDone False"
            }, Fixture.Events, "Passo 0 antes do primeiro Tick (tempo de jogo 0), slots na ordem da lista.");
            for (int i = 0; i < 4; i++) Assert.AreEqual(i + 1, _ops.Spawner.ActorOf(i).Slot);
        }

        [UnityTest]
        public IEnumerator ReverseCompletion_ShuffledHierarchy_SlotsFollowList()
        {
            yield return LoadArena(new[] { Boss, EnemyB, EnemyA, Player }, new[] { "Chefe", "InimigoB", "Jogador", "InimigoA" });

            AssertSlotsInListOrder();
        }

        [UnityTest]
        public IEnumerator OtherCompletionAndHierarchy_SameSlots()
        {
            yield return LoadArena(new[] { EnemyA, Boss, Player, EnemyB }, new[] { "InimigoA", "Chefe", "InimigoB", "Jogador" });

            AssertSlotsInListOrder();
        }
    }
}
