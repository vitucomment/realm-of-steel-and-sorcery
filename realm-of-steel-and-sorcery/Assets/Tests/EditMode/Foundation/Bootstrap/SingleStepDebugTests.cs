using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-008: passo manual de debug pelo canal RequestSingleStep (critério 24 do GDD 59).</summary>
    public sealed class SingleStepDebugTests
    {
        private const double Dt = SimulationLoop.StepSeconds;

        private sealed class Codes : IDiagnosticSink
        {
            internal readonly List<DiagnosticCode> Reported = new List<DiagnosticCode>();
            public void Report(DiagnosticCode code, ActorId actor, int detail) => Reported.Add(code);
        }

        private sealed class Counter : ISimulationStep
        {
            internal int Ticks;
            internal float LastDt;
            public SimStage Stage => SimStage.Movement;
            public void Step(in SimTick tick)
            {
                Ticks++;
                LastDt = tick.Dt;
            }
        }

        private GameClock _clock;
        private GameStateMachine _machine;
        private SimulationLoop _loop;
        private Counter _counter;
        private Codes _codes;

        private void Compose(GameStateId initial)
        {
            _codes = new Codes();
            _clock = new GameClock();
            _machine = new GameStateMachine(initial, _clock, _codes);
            _counter = new Counter();
            _loop = new SimulationLoop(_clock, 4, new ISimulationStep[] { _counter }, diagnostics: _codes);
        }

        // Ordem do GameRoot.Update: fila de transições e pausas, depois o laço.
        private void Frame(double delta = Dt)
        {
            _machine.ResolvePending();
            _loop.Advance(delta);
        }

        private IDisposable Pause(PauseReason reason)
        {
            IDisposable request = _clock.RequestPause(reason);
            _machine.ResolvePending();
            return request;
        }

        [Test]
        public void DebugOnlyPause_RunsExactlyOneStepOutsideAccumulator()
        {
            Compose(GameStateId.Playing);
            Frame(1.5 * Dt);
            Assert.AreEqual(1, _counter.Ticks);
            double accumulator = _loop.Accumulator;
            using IDisposable debug = Pause(PauseReason.Debug);

            Assert.IsTrue(_loop.RequestSingleStep());
            Frame();

            Assert.AreEqual(2, _counter.Ticks);
            Assert.AreEqual((float)Dt, _counter.LastDt);
            Assert.AreEqual(accumulator, _loop.Accumulator);
            Assert.AreEqual(0f, _clock.GameScale);
            Assert.AreEqual(1f, _loop.Alpha);

            Frame();
            Assert.AreEqual(2, _counter.Ticks, "O pedido vale para um único passo.");
            Assert.AreEqual(1f, _loop.Alpha, "Sem passo normal, a pose continua a do passo manual.");
            CollectionAssert.IsEmpty(_codes.Reported);
        }

        [Test]
        public void ThreeRequestsInOneFrame_RunOneStep()
        {
            Compose(GameStateId.Playing);
            using IDisposable debug = Pause(PauseReason.Debug);

            for (int i = 0; i < 3; i++) Assert.IsTrue(_loop.RequestSingleStep());
            Frame();
            Frame();

            Assert.AreEqual(1, _counter.Ticks);
        }

        [TestCase(PauseReason.Focus)]
        [TestCase(PauseReason.Menu)]
        public void DebugWithAnotherPause_IsRejectedAndNotReplayedLater(PauseReason other)
        {
            Compose(GameStateId.Playing);
            using IDisposable debug = Pause(PauseReason.Debug);
            IDisposable second = Pause(other);

            Assert.IsFalse(_loop.RequestSingleStep());
            Frame();
            second.Dispose();
            Frame();
            Frame();

            Assert.AreEqual(0, _counter.Ticks);
            CollectionAssert.AreEqual(new[] { DiagnosticCode.SingleStepRejected }, _codes.Reported);
        }

        [Test]
        public void FocusLostAfterAcceptance_DiscardsTheStepInTheSameFrame()
        {
            Compose(GameStateId.Playing);
            using IDisposable debug = Pause(PauseReason.Debug);

            Assert.IsTrue(_loop.RequestSingleStep());
            using IDisposable focus = _clock.RequestPause(PauseReason.Focus);
            Frame();
            focus.Dispose();
            Frame();

            Assert.AreEqual(0, _counter.Ticks);
            CollectionAssert.AreEqual(new[] { DiagnosticCode.SingleStepRejected }, _codes.Reported);
        }

        [Test]
        public void PlayingWithoutPause_IsRejected()
        {
            Compose(GameStateId.Playing);

            Assert.IsFalse(_loop.RequestSingleStep());
            Frame(0.5 * Dt);

            Assert.AreEqual(0, _counter.Ticks);
            CollectionAssert.AreEqual(new[] { DiagnosticCode.SingleStepRejected }, _codes.Reported);
        }

        [TestCase(GameStateId.Loading)]
        [TestCase(GameStateId.Defeat)]
        public void OutsidePlaying_IsRejected(GameStateId state)
        {
            Compose(state);
            _clock.RequestPause(PauseReason.Debug);
            _machine.ResolvePending();
            _codes.Reported.Clear();

            Assert.IsFalse(_loop.RequestSingleStep());
            Frame();

            Assert.AreEqual(0, _counter.Ticks);
            CollectionAssert.AreEqual(new[] { DiagnosticCode.SingleStepRejected }, _codes.Reported);
        }

        [Test]
        public void ResumingAfterManualStep_RestoresAccumulatorAlpha()
        {
            Compose(GameStateId.Playing);
            IDisposable debug = Pause(PauseReason.Debug);
            Assert.IsTrue(_loop.RequestSingleStep());
            Frame();

            debug.Dispose();
            Frame(1.5 * Dt);

            Assert.AreEqual(2, _counter.Ticks);
            Assert.AreEqual(0.5f, _loop.Alpha, 1e-5f);
        }
    }
}
