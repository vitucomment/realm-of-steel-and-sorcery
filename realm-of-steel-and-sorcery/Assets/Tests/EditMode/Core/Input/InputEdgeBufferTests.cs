using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Core.Input;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>input-003: cada borda sai uma única vez, no primeiro passo cujo fim real cobre o seu carimbo.</summary>
    public class InputEdgeBufferTests
    {
        private const double StepSeconds = 1.0 / 60.0;
        private const int Capacity = 64;

        private sealed class RecordingSink : IDiagnosticSink
        {
            public readonly List<(DiagnosticCode code, int detail)> Reports = new List<(DiagnosticCode, int)>();
            public void Report(DiagnosticCode code, ActorId actor, int detail) => Reports.Add((code, detail));
        }

        private static readonly (int action, double time)[] Script =
        {
            (0, 0.004), (1, 0.0166), (2, 0.0167), (3, 0.020), (0, 0.051), (1, 0.0505), (2, 0.1), (3, 0.1001), (4, 0.2333),
        };

        [Test]
        public void FrameWithoutStep_LosesNothing_EdgeLeavesOnNextStep()
        {
            var buffer = new InputEdgeBuffer(Capacity);
            Span<InputEdge> output = stackalloc InputEdge[8];
            buffer.Record(5, EdgePhase.Started, 0.010);

            int none = buffer.Consume(0.005, output);
            int got = buffer.Consume(StepSeconds, output);

            Assert.AreEqual(0, none);
            Assert.AreEqual(1, got);
            Assert.AreEqual(5, output[0].ActionIndex);
            Assert.AreEqual(0, buffer.Count);
        }

        [Test]
        public void ThreeStepsInOneFrame_EachEdgeLeavesInStepContainingItsStamp()
        {
            var buffer = new InputEdgeBuffer(Capacity);
            buffer.Record(1, EdgePhase.Started, 0.010);
            buffer.Record(2, EdgePhase.Performed, 0.030);
            buffer.Record(3, EdgePhase.Canceled, 0.045);
            Span<InputEdge> output = stackalloc InputEdge[8];

            var perStep = new List<int>();
            for (int k = 1; k <= 3; k++)
            {
                int n = buffer.Consume(k * StepSeconds, output);
                Assert.AreEqual(1, n, "passo " + k);
                perStep.Add(output[0].ActionIndex);
            }

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, perStep);
        }

        [Test]
        public void EdgeAtExactStepEnd_BelongsToThatStep()
        {
            var buffer = new InputEdgeBuffer(Capacity);
            buffer.Record(7, EdgePhase.Started, 2 * StepSeconds);
            Span<InputEdge> output = stackalloc InputEdge[4];

            Assert.AreEqual(0, buffer.Consume(StepSeconds, output));
            Assert.AreEqual(1, buffer.Consume(2 * StepSeconds, output));
        }

        [Test]
        public void OutOfOrderRecords_LeaveInStampOrder()
        {
            var buffer = new InputEdgeBuffer(Capacity);
            buffer.Record(1, EdgePhase.Started, 0.03);
            buffer.Record(2, EdgePhase.Started, 0.01);
            buffer.Record(3, EdgePhase.Started, 0.02);
            buffer.Record(4, EdgePhase.Started, 0.02);
            Span<InputEdge> output = stackalloc InputEdge[8];

            int n = buffer.Consume(1.0, output);

            Assert.AreEqual(4, n);
            CollectionAssert.AreEqual(new[] { 2, 3, 4, 1 }, new[] { output[0].ActionIndex, output[1].ActionIndex, output[2].ActionIndex, output[3].ActionIndex });
        }

        [Test]
        public void SmallOutput_KeepsRestForNextStep_WithoutLoss()
        {
            var buffer = new InputEdgeBuffer(Capacity);
            for (int i = 0; i < 5; i++) buffer.Record(i, EdgePhase.Started, 0.001 * (i + 1));
            Span<InputEdge> output = stackalloc InputEdge[2];

            int first = buffer.Consume(StepSeconds, output);
            int second = buffer.Consume(2 * StepSeconds, output);
            int third = buffer.Consume(3 * StepSeconds, output);

            Assert.AreEqual(5, first + second + third);
            Assert.AreEqual(0, buffer.Count);
        }

        [Test]
        public void Overflow_DropsOldestAndReportsDiagnostic()
        {
            var sink = new RecordingSink();
            var buffer = new InputEdgeBuffer(2, sink);
            buffer.Record(1, EdgePhase.Started, 0.01);
            buffer.Record(2, EdgePhase.Started, 0.02);
            buffer.Record(3, EdgePhase.Started, 0.03);
            Span<InputEdge> output = stackalloc InputEdge[4];

            int n = buffer.Consume(1.0, output);

            Assert.AreEqual(2, n);
            Assert.AreEqual(2, output[0].ActionIndex);
            Assert.AreEqual(3, output[1].ActionIndex);
            Assert.AreEqual(1, buffer.Overflowed);
            CollectionAssert.AreEqual(new[] { (DiagnosticCode.InputEdgeOverflow, 1) }, sink.Reports);
        }

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(144)]
        public void SameScript_SameStepAssignment_AtAnyFrameRate(int fps)
        {
            CollectionAssert.AreEqual(ExpectedAssignment(), RunAtFrameRate(fps));
        }

        /// <summary>Referência: passo k = menor k com k·dt ≥ carimbo.</summary>
        private static List<(int action, int step)> ExpectedAssignment()
        {
            var sorted = new List<(int action, double time)>(Script);
            sorted.Sort((a, b) => a.time.CompareTo(b.time));
            var result = new List<(int, int)>();
            foreach (var e in sorted) result.Add((e.action, (int)Math.Ceiling(e.time / StepSeconds - 1e-9)));
            return result;
        }

        /// <summary>
        /// Laço sintético: em cada quadro os callbacks gravam as bordas com carimbo ≤ fim do quadro e o acumulador roda
        /// os passos cujo fim real já passou, cada um consumindo até o próprio fim.
        /// </summary>
        private static List<(int action, int step)> RunAtFrameRate(int fps)
        {
            var buffer = new InputEdgeBuffer(Capacity);
            var assignment = new List<(int, int)>();
            Span<InputEdge> output = stackalloc InputEdge[16];
            double frame = 1.0 / fps;
            int nextEvent = 0;
            int nextStep = 1;
            var pending = new List<(int action, double time)>(Script);
            pending.Sort((a, b) => a.time.CompareTo(b.time));

            for (int f = 1; f * frame <= 0.3 + frame; f++)
            {
                double now = f * frame;
                while (nextEvent < pending.Count && pending[nextEvent].time <= now)
                {
                    buffer.Record(pending[nextEvent].action, EdgePhase.Performed, pending[nextEvent].time);
                    nextEvent++;
                }

                while (nextStep * StepSeconds <= now + 1e-12)
                {
                    int n = buffer.Consume(nextStep * StepSeconds, output);
                    for (int i = 0; i < n; i++) assignment.Add((output[i].ActionIndex, nextStep));
                    nextStep++;
                }
            }

            return assignment;
        }
    }
}
