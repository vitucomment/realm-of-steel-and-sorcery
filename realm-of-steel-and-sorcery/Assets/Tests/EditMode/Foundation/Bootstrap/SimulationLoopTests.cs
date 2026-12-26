using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Shared;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    public sealed class SimulationLoopTests
    {
        private const double Dt = SimulationLoop.StepSeconds;

        private sealed class Trace : IDiagnosticSink
        {
            internal readonly int[] Order = new int[10];
            internal int Count;
            internal int Reports;
            internal int Clipped;
            internal DiagnosticCode Code;
            public void Report(DiagnosticCode code, ActorId actor, int detail)
            {
                Reports++;
                Code = code;
                Clipped = detail;
            }
        }

        private sealed class Probe : ISimulationStep
        {
            private readonly Trace _trace;
            private readonly int _id;
            public SimStage Stage { get; }
            internal SimTick Last;
            internal Probe(SimStage stage, Trace trace = null, int id = 0)
            {
                Stage = stage;
                _trace = trace;
                _id = id;
            }

            public void Step(in SimTick tick)
            {
                Last = tick;
                if (_trace != null) _trace.Order[_trace.Count++] = _id;
            }
        }

        [Test]
        public void OneTick_UsesAdrOrder_AndFreezesCompositionOrderWithinStage()
        {
            var trace = new Trace();
            var steps = new ISimulationStep[] {
                new Probe(SimStage.HitScan, trace, 4), new Probe(SimStage.Input, trace, 11),
                new Probe(SimStage.EventFlush, trace, 62), new Probe(SimStage.Movement, trace, 3),
                new Probe(SimStage.ForcedActions, trace, 6), new Probe(SimStage.PhysicsSync, trace, 32),
                new Probe(SimStage.Input, trace, 12), new Probe(SimStage.Arbitration, trace, 2),
                new Probe(SimStage.Damage, trace, 5), new Probe(SimStage.PreStep, trace, 0)
            };
            var loop = new SimulationLoop(new GameClock(), 4, steps);
            Array.Clear(steps, 0, steps.Length);

            loop.Advance(Dt);

            CollectionAssert.AreEqual(new[] { 0, 11, 12, 2, 3, 32, 4, 5, 6, 62 }, trace.Order);
        }

        [TestCase(30, 1, 2)]
        [TestCase(60, 600, 600)]
        [TestCase(144, 144, 60)]
        public void RealFrames_ProduceFixedTicksWithoutDrift(int hz, int frames, int expected)
        {
            var input = new Probe(SimStage.Input);
            var clock = new GameClock();
            var loop = new SimulationLoop(clock, 4, new[] { input });

            for (int i = 0; i < frames; i++) loop.Advance(1.0 / hz);

            Assert.That(input.Last.Index, Is.EqualTo(expected));
            Assert.That(input.Last.Dt, Is.EqualTo(1f / 60f));
            Assert.That(input.Last.RealEndTime, Is.EqualTo(frames / (double)hz).Within(1e-11));
            Assert.That(clock.GameTime, Is.EqualTo(expected * Dt).Within(1e-11));
            Assert.That(loop.Alpha, Is.EqualTo(0).Within(1e-6));
        }

        [Test]
        public void TwoHalfFrames_AdvanceOnce()
        {
            var loop = new SimulationLoop(new GameClock(), 4);
            loop.Advance(Dt / 2);
            Assert.That(loop.StepsLastFrame, Is.Zero);
            Assert.That(loop.Alpha, Is.EqualTo(0.5f));

            loop.Advance(Dt / 2);
            Assert.That(loop.StepsLastFrame, Is.EqualTo(1));
            Assert.That(loop.Alpha, Is.Zero);
        }

        [Test]
        public void Slowdown_MapsInputBoundaryUsingPreviousRemainder()
        {
            var clock = new GameClock();
            var input = new Probe(SimStage.Input);
            var loop = new SimulationLoop(clock, 4, new[] { input });
            loop.Advance(Dt / 2);
            using var slow = clock.RequestSlowdown(0.5f, 1f);

            loop.Advance(1.0 / 30);

            Assert.That(loop.StepsLastFrame, Is.EqualTo(1));
            Assert.That(input.Last.RealEndTime, Is.EqualTo(1.5 * Dt).Within(1e-12));
            Assert.That(loop.Alpha, Is.EqualTo(0.5f));
        }

        [TestCase(0.5, 26)]
        [TestCase(1.0, 56)]
        [TestCase(4 * Dt, 0)]
        public void Cap_DiscardsOnlyExcessWholeStepsAndReportsOnce(double delta, int clipped)
        {
            var trace = new Trace();
            var loop = new SimulationLoop(new GameClock(), 4, diagnostics: trace);
            loop.Advance(Dt / 2);

            loop.Advance(delta);

            Assert.That(loop.StepsLastFrame, Is.EqualTo(4));
            Assert.That(loop.StepsClippedLastFrame, Is.EqualTo(clipped));
            Assert.That(trace.Reports, Is.EqualTo(clipped == 0 ? 0 : 1));
            Assert.That(trace.Clipped, Is.EqualTo(clipped));
            if (clipped > 0) Assert.That(trace.Code, Is.EqualTo(DiagnosticCode.StepsClipped));
            Assert.That(loop.Accumulator, Is.EqualTo(Dt / 2).Within(1e-12));
            loop.Advance(0);
            Assert.That(loop.StepsLastFrame, Is.Zero);
            Assert.That(loop.StepsClippedLastFrame, Is.Zero);
        }

        [Test]
        public void ExactLimit_WithoutRemainder_ProducesNoWarning()
        {
            var trace = new Trace();
            var loop = new SimulationLoop(new GameClock(), 4, diagnostics: trace);
            loop.Advance(4 * Dt);
            Assert.That(loop.StepsLastFrame, Is.EqualTo(4));
            Assert.That(trace.Reports, Is.Zero);
        }

        [Test]
        public void BrokenFlush_LogsAndContinuesWithNextChannel()
        {
            int calls = 0;
            var loop = new SimulationLoop(new GameClock(), 4, flushChannels: new Action[]
            {
                () => throw new InvalidOperationException("canal de teste"),
                () => calls++
            });
            LogAssert.Expect(LogType.Exception, new Regex("InvalidOperationException: canal de teste"));
            loop.Advance(Dt);
            Assert.That(calls, Is.EqualTo(1));
        }

        [Test]
        public void WarmLoop_AllocatesNothing()
        {
            var step = new Probe(SimStage.Movement);
            var loop = new SimulationLoop(new GameClock(), 4, new[] { step });
            loop.Advance(Dt);

            Assert.That(() => loop.Advance(Dt), Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void PhysicsAdapter_ConfiguresAndSyncsWithoutSimulating()
        {
            var mode = Physics.simulationMode;
            bool sync = Physics.autoSyncTransforms;
            try
            {
                var adapter = new PhysicsSyncStep();
                var loop = new SimulationLoop(new GameClock(), 4, new[] { adapter });
                loop.Advance(Dt);
                Assert.That(adapter.Stage, Is.EqualTo(SimStage.PhysicsSync));
                Assert.That(Physics.simulationMode, Is.EqualTo(SimulationMode.Script));
                Assert.That(Physics.autoSyncTransforms, Is.False);
            }
            finally
            {
                Physics.simulationMode = mode;
                Physics.autoSyncTransforms = sync;
            }
        }
    }
}
