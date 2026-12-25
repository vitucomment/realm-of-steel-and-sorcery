using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Events;
using Realm.Shared;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Events
{
    /// <summary>
    /// Story estrutura/003: <see cref="StepEventChannel{T}"/> com buffer duplo e flush sem alocação (ADR-008 §5).
    /// </summary>
    public class StepEventChannelTests
    {
        private const int Capacity = 8;

        private struct TestEvent
        {
            public int Value;

            public TestEvent(int value)
            {
                Value = value;
            }
        }

        private static readonly TestEvent E1 = new TestEvent(1);
        private static readonly TestEvent E2 = new TestEvent(2);
        private static readonly TestEvent E3 = new TestEvent(3);
        private static readonly TestEvent E4 = new TestEvent(4);

        /// <summary>Grava (assinante, lote) num registro compartilhado. Aloca: só para testes de ordem.</summary>
        private sealed class RecordingSink : IStepEventSink<TestEvent>
        {
            private readonly string _name;
            private readonly List<(string Sink, int[] Values)> _log;

            public RecordingSink(string name, List<(string Sink, int[] Values)> log)
            {
                _name = name;
                _log = log;
            }

            public Action OnReceive { get; set; }

            public void OnEvents(ReadOnlySpan<TestEvent> events)
            {
                var values = new int[events.Length];
                for (int i = 0; i < events.Length; i++) values[i] = events[i].Value;
                _log.Add((_name, values));
                OnReceive?.Invoke();
            }
        }

        /// <summary>Assinante sem alocação: só conta chamadas e soma valores.</summary>
        private sealed class Diagnostics : IDiagnosticSink
        {
            public void Report(DiagnosticCode code, ActorId actor, int detail) { }
        }

        private sealed class CountingSink : IStepEventSink<TestEvent>
        {
            public int Calls;
            public int Received;
            public int Sum;

            public void OnEvents(ReadOnlySpan<TestEvent> events)
            {
                Calls++;
                Received += events.Length;
                for (int i = 0; i < events.Length; i++) Sum += events[i].Value;
            }
        }

        /// <summary>Republica um evento no mesmo canal na primeira entrega, sem alocar.</summary>
        private sealed class RepublishingSink : IStepEventSink<TestEvent>
        {
            private readonly StepEventChannel<TestEvent> _channel;
            private readonly TestEvent _evt;
            public bool Published;

            public RepublishingSink(StepEventChannel<TestEvent> channel, TestEvent evt)
            {
                _channel = channel;
                _evt = evt;
            }

            public void OnEvents(ReadOnlySpan<TestEvent> events)
            {
                if (Published) return;
                Published = true;
                _channel.Publish(in _evt);
            }
        }

        private static void PublishThree(StepEventChannel<TestEvent> channel)
        {
            channel.Publish(in E1);
            channel.Publish(in E2);
            channel.Publish(in E3);
        }

        [Test]
        public void Seal_WithoutDiagnostics_RejectsIncompleteComposition()
        {
#pragma warning disable CS0618
            var channel = new StepEventChannel<TestEvent>(Capacity);
#pragma warning restore CS0618

            Assert.Throws<InvalidOperationException>(() => channel.Seal());
            Assert.IsFalse(channel.IsSealed);
        }

        [Test]
        public void Flush_ThreeSubscribersThreeEvents_EachReceivesBatchInSubscriptionOrder()
        {
            // Arrange
            var log = new List<(string Sink, int[] Values)>();
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            channel.Subscribe(new RecordingSink("A", log));
            channel.Subscribe(new RecordingSink("B", log));
            channel.Subscribe(new RecordingSink("C", log));
            PublishThree(channel);

            // Act
            channel.Flush();

            // Assert
            Assert.That(log.Count, NUnit.Framework.Is.EqualTo(3));
            Assert.That(log[0].Sink, NUnit.Framework.Is.EqualTo("A"));
            Assert.That(log[1].Sink, NUnit.Framework.Is.EqualTo("B"));
            Assert.That(log[2].Sink, NUnit.Framework.Is.EqualTo("C"));
            foreach (var entry in log)
            {
                Assert.That(entry.Values, NUnit.Framework.Is.EqualTo(new[] { 1, 2, 3 }), entry.Sink);
            }
        }

        [Test]
        public void Flush_SubscriberPublishesInsideOnEvents_CurrentBatchUnchangedAndEventLeavesNextFlush()
        {
            // Arrange
            var log = new List<(string Sink, int[] Values)>();
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            var b = new RecordingSink("B", log);
            bool published = false;
            b.OnReceive = () =>
            {
                if (published) return;
                published = true;
                channel.Publish(in E4);
            };
            channel.Subscribe(new RecordingSink("A", log));
            channel.Subscribe(b);
            channel.Subscribe(new RecordingSink("C", log));
            PublishThree(channel);

            // Act
            channel.Flush();
            int pendingAfterFirst = channel.PendingCount;
            var firstFlush = log.ToArray();
            log.Clear();
            channel.Flush();

            // Assert
            Assert.That(firstFlush.Length, NUnit.Framework.Is.EqualTo(3));
            Assert.That(firstFlush[2].Sink, NUnit.Framework.Is.EqualTo("C"));
            Assert.That(firstFlush[2].Values, NUnit.Framework.Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(pendingAfterFirst, NUnit.Framework.Is.EqualTo(1));
            Assert.That(log.Count, NUnit.Framework.Is.EqualTo(3));
            foreach (var entry in log)
            {
                Assert.That(entry.Values, NUnit.Framework.Is.EqualTo(new[] { 4 }), entry.Sink);
            }
        }

        [Test]
        public void Flush_WarmedUpChannelAndSubscribers_DoesNotAllocate()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            var a = new CountingSink();
            var b = new CountingSink();
            var c = new CountingSink();
            channel.Subscribe(a);
            channel.Subscribe(b);
            channel.Subscribe(c);
            for (int i = 0; i < 3; i++)
            {
                PublishThree(channel);
                channel.Flush();
            }

            PublishThree(channel);
            int callsBefore = a.Calls;

            // Act / Assert
            Assert.That(() => channel.Flush(), Is.Not.AllocatingGCMemory());
            Assert.That(a.Calls, NUnit.Framework.Is.EqualTo(callsBefore + 1), "o flush medido entregou o lote");
        }

        [Test]
        public void PublishAndFlush_WarmedUpWithRepublishingSubscriber_DoesNotAllocate()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            var counter = new CountingSink();
            var republisher = new RepublishingSink(channel, E4);
            channel.Subscribe(counter);
            channel.Subscribe(republisher);
            PublishThree(channel);
            channel.Flush();
            channel.Flush();
            republisher.Published = false;

            // Act / Assert
            Assert.That(() =>
            {
                PublishThree(channel);
                channel.Flush();
                channel.Flush();
            }, Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void Flush_NoEvents_CallsNoSubscriber()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            var sink = new CountingSink();
            channel.Subscribe(sink);

            // Act
            channel.Flush();

            // Assert
            Assert.That(sink.Calls, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void Flush_NoSubscribers_DiscardsBatch()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            PublishThree(channel);

            // Act
            channel.Flush();
            var lateSink = new CountingSink();
            channel.Subscribe(lateSink);
            channel.Flush();

            // Assert
            Assert.That(channel.PendingCount, NUnit.Framework.Is.EqualTo(0));
            Assert.That(lateSink.Calls, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void Flush_TwiceInARow_SecondDeliversNothing()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            var sink = new CountingSink();
            channel.Subscribe(sink);
            PublishThree(channel);

            // Act
            channel.Flush();
            channel.Flush();

            // Assert
            Assert.That(sink.Calls, NUnit.Framework.Is.EqualTo(1));
            Assert.That(sink.Received, NUnit.Framework.Is.EqualTo(3));
            Assert.That(sink.Sum, NUnit.Framework.Is.EqualTo(6));
        }

        [Test]
        public void Flush_ManyCyclesAlternatingBuffers_DeliversEachBatchOnceInOrder()
        {
            // Arrange
            var log = new List<(string Sink, int[] Values)>();
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            channel.Subscribe(new RecordingSink("A", log));

            // Act
            for (int cycle = 0; cycle < 5; cycle++)
            {
                channel.Publish(new TestEvent(cycle * 10));
                channel.Publish(new TestEvent(cycle * 10 + 1));
                channel.Flush();
            }

            // Assert
            Assert.That(log.Count, NUnit.Framework.Is.EqualTo(5));
            for (int cycle = 0; cycle < 5; cycle++)
            {
                Assert.That(log[cycle].Values, NUnit.Framework.Is.EqualTo(new[] { cycle * 10, cycle * 10 + 1 }));
            }
        }

        [Test]
        public void Publish_BatchFull_ReturnsFalseAndKeepsOldestEvents()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(2, OverflowPolicy.DropNewest, new Diagnostics());
            var sink = new CountingSink();
            channel.Subscribe(sink);

            // Act
            bool first = channel.Publish(in E1);
            bool second = channel.Publish(in E2);
            bool third = channel.Publish(in E3);
            channel.Flush();

            // Assert
            Assert.That(first && second, NUnit.Framework.Is.True);
            Assert.That(third, NUnit.Framework.Is.False);
            Assert.That(sink.Sum, NUnit.Framework.Is.EqualTo(3));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_NonPositiveCapacity_ThrowsArgumentOutOfRange(int capacity)
        {
            // Arrange / Act / Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new StepEventChannel<TestEvent>(capacity, OverflowPolicy.DropNewest, new Diagnostics()));
        }

        [Test]
        public void Constructor_NonPositiveMaxSubscribers_ThrowsArgumentOutOfRange()
        {
            // Arrange / Act / Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics(), 0));
        }

        [Test]
        public void Subscribe_NullSink_ThrowsArgumentNull()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());

            // Act / Assert
            Assert.Throws<ArgumentNullException>(() => channel.Subscribe(null));
        }

        [Test]
        public void Subscribe_TableFull_ThrowsInvalidOperation()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics(), maxSubscribers: 1);
            channel.Subscribe(new CountingSink());

            // Act / Assert
            Assert.Throws<InvalidOperationException>(() => channel.Subscribe(new CountingSink()));
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(1));
        }

        [Test]
        public void Flush_SubscriberThrows_PropagatesNextSubscriberMissesBatchAndChannelStaysUsable()
        {
            // Arrange
            var log = new List<(string Sink, int[] Values)>();
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            var thrower = new RecordingSink("A", log);
            bool fail = true;
            thrower.OnReceive = () =>
            {
                if (fail) throw new InvalidOperationException("assinante com defeito");
            };
            channel.Subscribe(thrower);
            channel.Subscribe(new RecordingSink("B", log));
            channel.Publish(in E1);

            // Act
            Assert.Throws<InvalidOperationException>(() => channel.Flush());
            fail = false;
            channel.Publish(in E2);
            channel.Flush();

            // Assert: B perdeu o lote [1] (já trocado, não reentregue); o canal segue entregando.
            Assert.That(log.Select(e => e.Sink + ":" + string.Join(",", e.Values)),
                NUnit.Framework.Is.EqualTo(new[] { "A:1", "A:2", "B:2" }));
        }

        [Test]
        public void Subscribe_CalledInsideOnEvents_ThrowsInvalidOperation()
        {
            // Arrange
            var log = new List<(string Sink, int[] Values)>();
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            var sink = new RecordingSink("A", log);
            Exception caught = null;
            sink.OnReceive = () =>
            {
                try { channel.Subscribe(new CountingSink()); }
                catch (Exception e) { caught = e; }
            };
            channel.Subscribe(sink);
            channel.Publish(in E1);

            // Act
            channel.Flush();

            // Assert
            Assert.That(caught, NUnit.Framework.Is.TypeOf<InvalidOperationException>());
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(1));
        }

        [Test]
        public void Subscribe_SameInstanceTwice_ReceivesBatchTwice()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            var sink = new CountingSink();
            channel.Subscribe(sink);
            channel.Subscribe(sink);
            channel.Publish(in E1);

            // Act
            channel.Flush();

            // Assert
            Assert.That(sink.Calls, NUnit.Framework.Is.EqualTo(2));
        }

        [Test]
        public void Flush_CalledInsideOnEvents_ThrowsInvalidOperationAndChannelStaysUsable()
        {
            // Arrange
            var log = new List<(string Sink, int[] Values)>();
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());
            var reentrant = new RecordingSink("A", log);
            bool reenter = true;
            reentrant.OnReceive = () =>
            {
                if (reenter) channel.Flush();
            };
            channel.Subscribe(reentrant);
            channel.Publish(in E1);

            // Act
            Assert.Throws<InvalidOperationException>(() => channel.Flush());
            reenter = false;
            channel.Publish(in E2);
            channel.Flush();

            // Assert
            Assert.That(log[log.Count - 1].Values, NUnit.Framework.Is.EqualTo(new[] { 2 }));
        }

        [Test]
        public void Assembly_EventsModule_ReferencesNoUnityAssembly()
        {
            // Arrange
            Assembly events = typeof(StepEventChannel<>).Assembly;

            // Act
            AssemblyName[] references = events.GetReferencedAssemblies();

            // Assert
            Assert.That(events.GetName().Name, NUnit.Framework.Is.EqualTo("Realm.Foundation.Events"));
            foreach (AssemblyName reference in references)
            {
                Assert.That(reference.Name.StartsWith("Unity", StringComparison.Ordinal), NUnit.Framework.Is.False, reference.Name);
            }
        }

        [Test]
        public void Channel_ImplementsStepEventSource()
        {
            // Arrange
            var channel = new StepEventChannel<TestEvent>(Capacity, OverflowPolicy.DropNewest, new Diagnostics());

            // Act
            IStepEventSource<TestEvent> source = channel;

            // Assert
            Assert.That(source, NUnit.Framework.Is.Not.Null);
            Assert.That(channel.Capacity, NUnit.Framework.Is.EqualTo(Capacity));
            Assert.That(channel.MaxSubscribers, NUnit.Framework.Is.EqualTo(StepEventChannel<TestEvent>.DefaultMaxSubscribers));
        }
    }
}
