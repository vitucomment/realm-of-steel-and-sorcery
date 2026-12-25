using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Events;
using Realm.Shared;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Events
{
    /// <summary>
    /// Story estrutura/005: canal sem fusão com <c>Sequence</c>, capacidade por lote e <see cref="OverflowPolicy"/>
    /// (<see cref="SequencedStepEventChannel{T}"/>, ADR-008 §5).
    /// </summary>
    public class StepEventChannelOverflowTests
    {
        private const int SmallCapacity = 2;
        private const int RoomyCapacity = 8;

        private struct SeqEvent
        {
            public int Value;
            public int Sequence;

            public SeqEvent(int value)
            {
                Value = value;
                Sequence = -1;
            }
        }

        private static readonly SeqEvent E1 = new SeqEvent(1);
        private static readonly SeqEvent E2 = new SeqEvent(2);
        private static readonly SeqEvent E3 = new SeqEvent(3);
        private static readonly SeqEvent E4 = new SeqEvent(4);
        private static readonly SeqEvent E5 = new SeqEvent(5);

        private static void WriteSequence(ref SeqEvent evt, int sequence) => evt.Sequence = sequence;

        /// <summary>Guarda cada lote como (valor, sequence). Aloca: só para testes de ordem.</summary>
        private sealed class RecordingSink : IStepEventSink<SeqEvent>
        {
            public readonly List<(int Value, int Sequence)[]> Batches = new List<(int Value, int Sequence)[]>();

            public void OnEvents(ReadOnlySpan<SeqEvent> events)
            {
                var batch = new (int Value, int Sequence)[events.Length];
                for (int i = 0; i < events.Length; i++) batch[i] = (events[i].Value, events[i].Sequence);
                Batches.Add(batch);
            }
        }

        /// <summary>Assinante sem alocação.</summary>
        private sealed class CountingSink : IStepEventSink<SeqEvent>
        {
            public int Received;
            public int LastSequence = -1;

            public void OnEvents(ReadOnlySpan<SeqEvent> events)
            {
                Received += events.Length;
                if (events.Length > 0) LastSequence = events[events.Length - 1].Sequence;
            }
        }

        /// <summary><see cref="IDiagnosticSink"/> falso, sem alocação.</summary>
        private sealed class FakeDiagnostics : IDiagnosticSink
        {
            public int Count;
            public DiagnosticCode LastCode;
            public int LastDetail;

            public void Report(DiagnosticCode code, ActorId actor, int detail)
            {
                Count++;
                LastCode = code;
                LastDetail = detail;
            }
        }

        private static SequencedStepEventChannel<SeqEvent> Create(int capacity, OverflowPolicy policy, IDiagnosticSink diagnostics)
        {
            return new SequencedStepEventChannel<SeqEvent>(capacity, WriteSequence, policy, diagnostics);
        }

        [Test]
        public void Publish_ThreeEventsThenTwo_DeliversInInsertionOrderWithSequence012Then34()
        {
            // Arrange
            var channel = Create(RoomyCapacity, OverflowPolicy.Throw, new FakeDiagnostics());
            var sink = new RecordingSink();
            channel.Subscribe(sink);

            // Act
            channel.Publish(in E1);
            channel.Publish(in E2);
            channel.Publish(in E3);
            channel.Flush();
            channel.Publish(in E4);
            channel.Publish(in E5);
            channel.Flush();

            // Assert
            Assert.That(sink.Batches.Count, NUnit.Framework.Is.EqualTo(2));
            Assert.That(sink.Batches[0], NUnit.Framework.Is.EqualTo(new[] { (1, 0), (2, 1), (3, 2) }));
            Assert.That(sink.Batches[1], NUnit.Framework.Is.EqualTo(new[] { (4, 3), (5, 4) }));
        }

        [Test]
        public void NextSequence_NewChannel_IsZero()
        {
            var channel = Create(RoomyCapacity, OverflowPolicy.DropNewest, new FakeDiagnostics());

            Assert.That(channel.NextSequence, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void Publish_ThrowPolicyThirdEventOnCapacityTwo_ThrowsAndBatchKeepsFirstTwo()
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var channel = Create(SmallCapacity, OverflowPolicy.Throw, diagnostics);
            var sink = new RecordingSink();
            channel.Subscribe(sink);
            channel.Publish(in E1);
            channel.Publish(in E2);

            // Act / Assert
            Assert.Throws<InvalidOperationException>(() => channel.Publish(in E3));
            channel.Flush();

            Assert.That(sink.Batches.Count, NUnit.Framework.Is.EqualTo(1));
            Assert.That(sink.Batches[0], NUnit.Framework.Is.EqualTo(new[] { (1, 0), (2, 1) }));
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void Publish_DropNewestThirdEventOnCapacityTwo_DropsItReportsOneDiagnosticAndDeliversFirstTwo()
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var channel = Create(SmallCapacity, OverflowPolicy.DropNewest, diagnostics);
            var sink = new RecordingSink();
            channel.Subscribe(sink);
            channel.Publish(in E1);
            channel.Publish(in E2);

            // Act
            bool accepted = channel.Publish(in E3);
            channel.Flush();

            // Assert
            Assert.That(accepted, NUnit.Framework.Is.False);
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(1));
            Assert.That(diagnostics.LastCode, NUnit.Framework.Is.EqualTo(DiagnosticCode.EventChannelOverflow));
            Assert.That(diagnostics.LastDetail, NUnit.Framework.Is.EqualTo(SmallCapacity));
            Assert.That(sink.Batches.Count, NUnit.Framework.Is.EqualTo(1));
            Assert.That(sink.Batches[0], NUnit.Framework.Is.EqualTo(new[] { (1, 0), (2, 1) }));
        }

        [TestCase(OverflowPolicy.Throw)]
        [TestCase(OverflowPolicy.DropNewest)]
        public void Publish_AfterFlushOfFullBatch_CapacityFitsAgain(OverflowPolicy policy)
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var channel = Create(SmallCapacity, policy, diagnostics);
            var sink = new RecordingSink();
            channel.Subscribe(sink);
            channel.Publish(in E1);
            channel.Publish(in E2);
            channel.Flush();

            // Act
            bool third = channel.Publish(in E3);
            bool fourth = channel.Publish(in E4);
            channel.Flush();

            // Assert
            Assert.That(third && fourth, NUnit.Framework.Is.True);
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(0));
            Assert.That(sink.Batches[1], NUnit.Framework.Is.EqualTo(new[] { (3, 2), (4, 3) }));
        }

        [TestCase(OverflowPolicy.Throw)]
        [TestCase(OverflowPolicy.DropNewest)]
        public void Publish_RejectedOrDroppedEvent_DoesNotConsumeSequence(OverflowPolicy policy)
        {
            // Arrange
            var channel = Create(SmallCapacity, policy, new FakeDiagnostics());
            var sink = new RecordingSink();
            channel.Subscribe(sink);
            channel.Publish(in E1);
            channel.Publish(in E2);

            // Act
            try
            {
                channel.Publish(in E3);
            }
            catch (InvalidOperationException)
            {
                // OverflowPolicy.Throw: a recusa é o que se testa aqui.
            }

            int nextAfterOverflow = channel.NextSequence;
            channel.Flush();
            channel.Publish(in E4);
            channel.Flush();

            // Assert
            Assert.That(nextAfterOverflow, NUnit.Framework.Is.EqualTo(2));
            Assert.That(sink.Batches[1], NUnit.Framework.Is.EqualTo(new[] { (4, 2) }));
        }

        [Test]
        public void Publish_EventPublishedInsideOnEvents_GetsNextSequenceInFollowingBatch()
        {
            // Arrange
            var channel = Create(RoomyCapacity, OverflowPolicy.Throw, new FakeDiagnostics());
            var sink = new RecordingSink();
            channel.Subscribe(sink);
            channel.Subscribe(new RepublishOnce(channel, E5));
            channel.Publish(in E1);
            channel.Publish(in E2);

            // Act
            channel.Flush();
            channel.Flush();

            // Assert
            Assert.That(sink.Batches[0], NUnit.Framework.Is.EqualTo(new[] { (1, 0), (2, 1) }));
            Assert.That(sink.Batches[1], NUnit.Framework.Is.EqualTo(new[] { (5, 2) }));
        }

        private sealed class RepublishOnce : IStepEventSink<SeqEvent>
        {
            private readonly StepEventChannel<SeqEvent> _channel;
            private readonly SeqEvent _evt;
            private bool _done;

            public RepublishOnce(StepEventChannel<SeqEvent> channel, SeqEvent evt)
            {
                _channel = channel;
                _evt = evt;
            }

            public void OnEvents(ReadOnlySpan<SeqEvent> events)
            {
                if (_done) return;
                _done = true;
                _channel.Publish(in _evt);
            }
        }

        [Test]
        public void Publish_BaseChannelWithPolicy_AppliesPolicyWithoutSequence()
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var dropping = new StepEventChannel<SeqEvent>(1, OverflowPolicy.DropNewest, diagnostics);
            var throwing = new StepEventChannel<SeqEvent>(1, OverflowPolicy.Throw, diagnostics);
            dropping.Publish(in E1);
            throwing.Publish(in E1);

            // Act / Assert
            Assert.That(dropping.Publish(in E2), NUnit.Framework.Is.False);
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(1));
            Assert.Throws<InvalidOperationException>(() => throwing.Publish(in E2));
            Assert.That(dropping.Overflow, NUnit.Framework.Is.EqualTo(OverflowPolicy.DropNewest));
            Assert.That(throwing.Overflow, NUnit.Framework.Is.EqualTo(OverflowPolicy.Throw));
        }

        [Test]
        public void Constructor_InvalidArguments_Throw()
        {
            var diagnostics = new FakeDiagnostics();

            Assert.Throws<ArgumentNullException>(() =>
                new SequencedStepEventChannel<SeqEvent>(SmallCapacity, null, OverflowPolicy.Throw, diagnostics));
            Assert.Throws<ArgumentNullException>(() =>
                new SequencedStepEventChannel<SeqEvent>(SmallCapacity, WriteSequence, OverflowPolicy.Throw, null));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new SequencedStepEventChannel<SeqEvent>(0, WriteSequence, OverflowPolicy.Throw, diagnostics));
            Assert.Throws<ArgumentOutOfRangeException>(() =>
                new SequencedStepEventChannel<SeqEvent>(SmallCapacity, WriteSequence, (OverflowPolicy)99, diagnostics));
        }

        [Test]
        public void PublishAndFlush_WarmedUpDropNewestWithOverflow_DoesNotAllocate()
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var channel = Create(SmallCapacity, OverflowPolicy.DropNewest, diagnostics);
            var sink = new CountingSink();
            channel.Subscribe(sink);
            for (int warm = 0; warm < 3; warm++)
            {
                PublishThreeAndFlush(channel);
            }

            // Act / Assert
            Assert.That(() => PublishThreeAndFlush(channel), Is.Not.AllocatingGCMemory());
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(4));
            Assert.That(sink.Received, NUnit.Framework.Is.EqualTo(8));
            Assert.That(sink.LastSequence, NUnit.Framework.Is.EqualTo(7));
        }

        private static void PublishThreeAndFlush(SequencedStepEventChannel<SeqEvent> channel)
        {
            channel.Publish(in E1);
            channel.Publish(in E2);
            channel.Publish(in E3);
            channel.Flush();
        }
    }
}
