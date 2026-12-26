using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using Realm.Foundation.Bootstrap;
using UnityEngine;
using UnityEngine.TestTools;

namespace Realm.Tests.PlayMode.Bootstrap
{
    /// <summary>
    /// bootstrap-012: Play Mode sem recarga de domínio começa limpo (critério 4 do GDD 59). O reinício é
    /// simulado descartando o GameRoot e compondo outro no mesmo domínio; o Bootstrap não tem gancho
    /// SubsystemRegistration porque não tem estado estático, o que a varredura de campos garante.
    /// </summary>
    public sealed class PlayModeResetTests
    {
        private SimulationMode _mode;
        private BootstrapConfig _config;
        private readonly List<GameObject> _roots = new List<GameObject>();

        [SetUp]
        public void SetUp()
        {
            _mode = Physics.simulationMode;
            _config = ScriptableObject.CreateInstance<BootstrapConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var root in _roots) if (root != null) UnityEngine.Object.Destroy(root);
            _roots.Clear();
            UnityEngine.Object.Destroy(_config);
            Physics.simulationMode = _mode;
        }

        private GameRoot Spawn()
        {
            var go = new GameObject("GameRoot");
            go.SetActive(false);
            var root = go.AddComponent<GameRoot>();
            root.SetConfig(_config);
            go.SetActive(true);
            _roots.Add(go);
            return root;
        }

        [UnityTest]
        public IEnumerator SecondSession_StartsWithoutPausesOrSlowdowns()
        {
            GameRoot first = Spawn();
            yield return null;
            var firstState = first.Services.Resolve<GameStateMachine>();
            firstState.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
            yield return null;
            Assert.AreEqual(GameStateId.Playing, first.State);
            var firstClock = first.Services.Resolve<GameClock>();
            firstClock.RequestPause(PauseReason.Menu);
            firstClock.RequestSlowdown(0.1f, 10f);
            yield return null;
            Assert.AreEqual(1, firstClock.PauseCount);
            var firstServices = first.Services;

            UnityEngine.Object.Destroy(first.gameObject);
            yield return null;
            Assert.Throws<ObjectDisposedException>(() => ((ServiceRegistry)firstServices).Resolve<GameClock>(),
                "O registro da sessão anterior foi descartado no OnDestroy.");

            GameRoot second = Spawn();
            yield return null;
            second.Services.Resolve<GameStateMachine>().RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
            yield return null;
            var clock = second.Services.Resolve<GameClock>();

            Assert.AreNotSame(firstClock, clock);
            Assert.AreEqual(0, clock.PauseCount);
            Assert.AreEqual(1f, clock.GameScale);
            Assert.AreEqual(1f, Time.timeScale);

            second.SendMessage("OnApplicationFocus", false);
            yield return null;
            Assert.AreEqual(1, clock.PauseCount, "A perda de foco gera um pedido só, sem inscrição dobrada.");
        }

        [Test]
        public void BootstrapAssembly_HasNoMutableStaticState()
        {
            var found = new List<string>();
            foreach (Type type in typeof(GameRoot).Assembly.GetTypes())
            {
                if (type.IsDefined(typeof(CompilerGeneratedAttribute), false)) continue;
                foreach (FieldInfo field in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (field.IsLiteral || field.IsInitOnly) continue;
                    found.Add(type.FullName + "." + field.Name);
                }
            }
            Assert.IsEmpty(found, "Estático mutável no Bootstrap precisa de reset em SubsystemRegistration:\n" + string.Join("\n", found));
        }
    }
}
