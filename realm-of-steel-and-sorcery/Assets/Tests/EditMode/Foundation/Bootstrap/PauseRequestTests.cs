using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Shared;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>Pedidos por origem e retorno do foco sem depender da janela do Editor.</summary>
    public sealed class PauseRequestTests
    {
        private sealed class NoErrors : IDiagnosticSink
        {
            public void Report(DiagnosticCode code, ActorId actor, int detail) => Assert.Fail(code.ToString());
        }

        private BootstrapConfig _config;
        private GameClock _clock;
        private GameStateMachine _machine;
        private FocusPauseAdapter _focus;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BootstrapConfig>();
            _clock = new GameClock(_config);
            _machine = new GameStateMachine(GameStateId.Playing, _clock, new NoErrors());
            _focus = new FocusPauseAdapter(_clock, _machine, _config);
        }

        [TearDown]
        public void TearDown()
        {
            _focus.Dispose();
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void FocusReturns_MenuStillPausesUntilDisposed()
        {
            var menu = _clock.RequestPause(PauseReason.Menu);
            _focus.OnApplicationFocus(false);
            _focus.OnApplicationFocus(false);
            Assert.AreEqual(0, _clock.PauseCount);
            _machine.ResolvePending();
            Assert.AreEqual(2, _clock.PauseCount);

            _focus.OnApplicationFocus(true);

            Assert.AreEqual(1, _clock.PauseCount);
            Assert.AreEqual(0f, _clock.GameScale);
            menu.Dispose();
            menu.Dispose();
            Assert.AreEqual(0, _clock.PauseCount);
            Assert.AreEqual(1f, _clock.GameScale);
        }

        [Test]
        public void RepeatedFocusCycles_LeaveNoResidualRequestsBeforeMenuOpens()
        {
            for (int i = 0; i < 2; i++)
            {
                _focus.OnApplicationFocus(false);
                _machine.ResolvePending();
                Assert.AreEqual(1, _clock.PauseCount);
                _focus.OnApplicationFocus(true);
                Assert.IsFalse(_clock.IsPaused);
            }

            using var menu = _clock.RequestPause(PauseReason.Menu);
            _machine.ResolvePending();

            Assert.AreEqual(1, _clock.PauseCount);
        }

        [Test]
        public void DisposeBeforeResolution_CancelsOnlyOwnRequest()
        {
            using var debug = _clock.RequestPause(PauseReason.Debug);
            _focus.OnApplicationFocus(false);

            _focus.Dispose();
            _focus.OnApplicationFocus(false);
            _machine.ResolvePending();

            Assert.IsTrue(_clock.OnlyDebugPause);
            var menu = _clock.RequestPause(PauseReason.Menu);
            _machine.ResolvePending();
            Assert.IsFalse(_clock.OnlyDebugPause);
            menu.Dispose();
            menu.Dispose();
            Assert.IsTrue(_clock.OnlyDebugPause);
        }

        [Test]
        public void DisabledFocusPolicy_DoesNotPause()
        {
            using var data = new UnityEditor.SerializedObject(_config);
            data.FindProperty("_pauseOnFocusLoss").boolValue = false;
            data.ApplyModifiedPropertiesWithoutUndo();
            using var adapter = new FocusPauseAdapter(_clock, _machine, _config);

            adapter.OnApplicationFocus(false);
            _machine.ResolvePending();

            Assert.IsFalse(_clock.IsPaused);
        }

        [Test]
        public void LeavingPlay_ClearsActivePausesAndStopsClockEvenWithoutPause()
        {
            using var menu = _clock.RequestPause(PauseReason.Menu);
            _machine.ResolvePending();
            Assert.IsTrue(_clock.IsPaused);

            _machine.RequestTransition(new TransitionRequest(TransitionReason.LoadScene));
            _machine.ResolvePending();
            _focus.OnApplicationFocus(false);
            _machine.ResolvePending();

            Assert.AreEqual(0, _clock.PauseCount);
            Assert.AreEqual(0f, _clock.GameScale);
        }
    }
}
