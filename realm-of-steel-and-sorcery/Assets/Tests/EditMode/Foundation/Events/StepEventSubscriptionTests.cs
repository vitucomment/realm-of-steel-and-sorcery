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
    /// Story estrutura/006: <see cref="StepEventChannel{T}.Seal"/>, inscrição recusada fora da composição e descarte
    /// do <see cref="SubscriptionToken"/> (ADR-008 §5).
    /// </summary>
    public class StepEventSubscriptionTests
    {
        private const int Capacity = 4;

        private struct SubEvent
        {
            public int Value;

            public SubEvent(int value) => Value = value;
        }

        private static readonly SubEvent E1 = new SubEvent(1);
        private static readonly SubEvent E2 = new SubEvent(2);

        /// <summary>Anota o nome em <c>log</c> a cada lote e roda <see cref="OnReceive"/> depois. Aloca no log.</summary>
        private sealed class NamedSink : IStepEventSink<SubEvent>
        {
            private readonly string _name;
            private readonly List<string> _log;
            public Action OnReceive;
            public int Batches;

            public NamedSink(string name, List<string> log)
            {
                _name = name;
                _log = log;
            }

            public void OnEvents(ReadOnlySpan<SubEvent> events)
            {
                Batches++;
                _log.Add(_name);
                OnReceive?.Invoke();
            }
        }

        /// <summary>Descarta um token guardado no primeiro lote. Sem alocação.</summary>
        private sealed class DisposingSink : IStepEventSink<SubEvent>
        {
            public SubscriptionToken Target;
            public int Received;

            public void OnEvents(ReadOnlySpan<SubEvent> events)
            {
                Received += events.Length;
                Target.Dispose();
            }
        }

        /// <summary>Assinante sem alocação.</summary>
        private sealed class CountingSink : IStepEventSink<SubEvent>
        {
            public int Received;

            public void OnEvents(ReadOnlySpan<SubEvent> events) => Received += events.Length;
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

        private static StepEventChannel<SubEvent> Create(FakeDiagnostics diagnostics)
        {
            return new StepEventChannel<SubEvent>(Capacity, OverflowPolicy.Throw, diagnostics);
        }

        private static void PublishAndFlush(StepEventChannel<SubEvent> channel)
        {
            channel.Publish(in E1);
            channel.Flush();
        }

        // ---- AC-1: Seal ------------------------------------------------------------------------

        [Test]
        public void Subscribe_AfterSeal_ReturnsDefaultTokenOneDiagnosticAndNoException()
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var channel = Create(diagnostics);
            var accepted = new CountingSink();
            var refused = new CountingSink();
            channel.Subscribe(accepted);
            channel.Seal();
            SubscriptionToken token = new SubscriptionToken(null, 7, 7);

            // Act
            Assert.DoesNotThrow(() => token = channel.Subscribe(refused));
            PublishAndFlush(channel);

            // Assert
            Assert.That(token, NUnit.Framework.Is.EqualTo(default(SubscriptionToken)));
            Assert.That(token.IsValid, NUnit.Framework.Is.False);
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(1));
            Assert.That(diagnostics.LastCode, NUnit.Framework.Is.EqualTo(DiagnosticCode.SubscribeAfterSeal));
            Assert.That(diagnostics.LastDetail, NUnit.Framework.Is.EqualTo(1), "detail = assinantes inscritos");
            Assert.That(refused.Received, NUnit.Framework.Is.EqualTo(0));
            Assert.That(accepted.Received, NUnit.Framework.Is.EqualTo(1));
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(1));
        }

        [Test]
        public void Subscribe_BeforeSeal_ReturnsValidTokenOwnedByChannel()
        {
            // Arrange
            var channel = Create(new FakeDiagnostics());

            // Act
            SubscriptionToken token = channel.Subscribe(new CountingSink());

            // Assert
            Assert.That(token.IsValid, NUnit.Framework.Is.True);
            Assert.That(token.Owner, NUnit.Framework.Is.SameAs(channel));
            Assert.That(token.Generation, NUnit.Framework.Is.Not.EqualTo(0));
            Assert.That(channel.IsSealed, NUnit.Framework.Is.False);
        }

        [Test]
        public void Seal_CalledTwice_StaysSealedAndRefusesWithOneDiagnosticPerSubscribe()
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var channel = Create(diagnostics);

            // Act
            channel.Seal();
            channel.Seal();
            channel.Subscribe(new CountingSink());

            // Assert
            Assert.That(channel.IsSealed, NUnit.Framework.Is.True);
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(1));
        }

        [Test]
        public void Subscribe_AfterSealOnMergingChannel_ReportsDiagnostic()
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var channel = new MergingStepEventChannel<SubEvent>(
                1, 1, (in SubEvent e) => new EventKey(0, 0), (in SubEvent a, in SubEvent b) => b, diagnostics);
            channel.Seal();

            // Act
            SubscriptionToken token = channel.Subscribe(new CountingSink());

            // Assert
            Assert.That(token.IsValid, NUnit.Framework.Is.False);
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(1));
            Assert.That(diagnostics.LastCode, NUnit.Framework.Is.EqualTo(DiagnosticCode.SubscribeAfterSeal));
        }

        // ---- AC-1: descarte --------------------------------------------------------------------

        [Test]
        public void Dispose_TokenOfBBeforeFlush_OnlyAAndCReceive()
        {
            // Arrange
            var log = new List<string>();
            var channel = Create(new FakeDiagnostics());
            channel.Subscribe(new NamedSink("A", log));
            SubscriptionToken tokenB = channel.Subscribe(new NamedSink("B", log));
            channel.Subscribe(new NamedSink("C", log));

            // Act
            tokenB.Dispose();
            PublishAndFlush(channel);

            // Assert
            Assert.That(log, NUnit.Framework.Is.EqualTo(new[] { "A", "C" }));
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(2));
        }

        [Test]
        public void Dispose_TokenOfCInsideOnEventsOfA_BReceivesAndCDoesNotInThatBatch()
        {
            // Arrange
            var log = new List<string>();
            var channel = Create(new FakeDiagnostics());
            var a = new NamedSink("A", log);
            channel.Subscribe(a);
            channel.Subscribe(new NamedSink("B", log));
            SubscriptionToken tokenC = channel.Subscribe(new NamedSink("C", log));
            a.OnReceive = () => tokenC.Dispose();

            // Act
            PublishAndFlush(channel);
            a.OnReceive = null;
            PublishAndFlush(channel);

            // Assert
            Assert.That(log, NUnit.Framework.Is.EqualTo(new[] { "A", "B", "A", "B" }));
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(2));
        }

        [Test]
        public void Dispose_TokenOfAlreadyDeliveredSinkInsideOnEvents_CurrentBatchUnchanged()
        {
            // Arrange
            var log = new List<string>();
            var channel = Create(new FakeDiagnostics());
            SubscriptionToken tokenA = channel.Subscribe(new NamedSink("A", log));
            var b = new NamedSink("B", log);
            channel.Subscribe(b);
            channel.Subscribe(new NamedSink("C", log));
            b.OnReceive = () => tokenA.Dispose();

            // Act
            PublishAndFlush(channel);
            int afterFirst = log.Count;
            b.OnReceive = null;
            PublishAndFlush(channel);

            // Assert
            Assert.That(afterFirst, NUnit.Framework.Is.EqualTo(3));
            Assert.That(log, NUnit.Framework.Is.EqualTo(new[] { "A", "B", "C", "B", "C" }));
        }

        [Test]
        public void Dispose_Twice_RemovesOnceAndReportsNoDiagnostic()
        {
            // Arrange
            var log = new List<string>();
            var diagnostics = new FakeDiagnostics();
            var channel = Create(diagnostics);
            channel.Subscribe(new NamedSink("A", log));
            SubscriptionToken tokenB = channel.Subscribe(new NamedSink("B", log));
            SubscriptionToken copyOfB = tokenB;

            // Act
            tokenB.Dispose();
            tokenB.Dispose();
            copyOfB.Dispose();
            PublishAndFlush(channel);

            // Assert
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(1));
            Assert.That(log, NUnit.Framework.Is.EqualTo(new[] { "A" }));
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void Dispose_DefaultToken_DoesNothingAndReportsNoDiagnostic()
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var channel = Create(diagnostics);
            var sink = new CountingSink();
            channel.Subscribe(sink);
            SubscriptionToken none = default;

            // Act
            Assert.DoesNotThrow(() => none.Dispose());
            PublishAndFlush(channel);

            // Assert
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(1));
            Assert.That(sink.Received, NUnit.Framework.Is.EqualTo(1));
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void Dispose_RefusedTokenAfterSeal_DoesNothingAndReportsNoExtraDiagnostic()
        {
            // Arrange
            var diagnostics = new FakeDiagnostics();
            var channel = Create(diagnostics);
            var sink = new CountingSink();
            channel.Subscribe(sink);
            channel.Seal();
            SubscriptionToken refused = channel.Subscribe(new CountingSink());

            // Act
            refused.Dispose();
            PublishAndFlush(channel);

            // Assert
            Assert.That(sink.Received, NUnit.Framework.Is.EqualTo(1));
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(1), "só o da recusa");
        }

        [Test]
        public void Dispose_StaleTokenOfAAfterBReusesSameSlot_BStaysSubscribedAndReceives()
        {
            // Arrange
            var log = new List<string>();
            var channel = Create(new FakeDiagnostics());
            SubscriptionToken tokenA = channel.Subscribe(new NamedSink("A", log));
            tokenA.Dispose();
            SubscriptionToken tokenB = channel.Subscribe(new NamedSink("B", log));

            // Act
            tokenA.Dispose();
            PublishAndFlush(channel);

            // Assert
            Assert.That(tokenB.Slot, NUnit.Framework.Is.EqualTo(tokenA.Slot), "pré-condição: mesmo índice");
            Assert.That(tokenB.Generation, NUnit.Framework.Is.Not.EqualTo(tokenA.Generation));
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(1));
            Assert.That(log, NUnit.Framework.Is.EqualTo(new[] { "B" }));
        }

        [Test]
        public void Dispose_OneOfTwoSubscriptionsOfSameInstance_InstanceReceivesOnce()
        {
            // Arrange
            var log = new List<string>();
            var channel = Create(new FakeDiagnostics());
            var a = new NamedSink("A", log);
            SubscriptionToken first = channel.Subscribe(a);
            channel.Subscribe(a);

            // Act
            first.Dispose();
            PublishAndFlush(channel);

            // Assert
            Assert.That(a.Batches, NUnit.Framework.Is.EqualTo(1));
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(1));
        }

        [Test]
        public void Subscribe_AfterDisposeOfMiddleSubscriber_NewOneIsDeliveredLast()
        {
            // Arrange
            var log = new List<string>();
            var channel = Create(new FakeDiagnostics());
            channel.Subscribe(new NamedSink("A", log));
            SubscriptionToken tokenB = channel.Subscribe(new NamedSink("B", log));
            channel.Subscribe(new NamedSink("C", log));
            tokenB.Dispose();

            // Act
            SubscriptionToken tokenD = channel.Subscribe(new NamedSink("D", log));
            PublishAndFlush(channel);

            // Assert
            Assert.That(tokenD.Slot, NUnit.Framework.Is.EqualTo(tokenB.Slot), "pré-condição: índice reaproveitado");
            Assert.That(log, NUnit.Framework.Is.EqualTo(new[] { "A", "C", "D" }));
        }

        [Test]
        public void Dispose_AfterSeal_StillRemovesSubscriber()
        {
            // Arrange
            var channel = Create(new FakeDiagnostics());
            var sink = new CountingSink();
            SubscriptionToken token = channel.Subscribe(sink);
            channel.Seal();

            // Act
            token.Dispose();
            PublishAndFlush(channel);

            // Assert
            Assert.That(channel.SubscriberCount, NUnit.Framework.Is.EqualTo(0));
            Assert.That(sink.Received, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void Release_TokenFromAnotherChannel_IsIgnored()
        {
            // Arrange
            var first = Create(new FakeDiagnostics());
            var second = Create(new FakeDiagnostics());
            SubscriptionToken tokenOfFirst = first.Subscribe(new CountingSink());
            second.Subscribe(new CountingSink());

            // Act
            ((ISubscriptionOwner)second).Release(in tokenOfFirst);

            // Assert
            Assert.That(second.SubscriberCount, NUnit.Framework.Is.EqualTo(1));
            Assert.That(first.SubscriberCount, NUnit.Framework.Is.EqualTo(1));
        }

        [Test]
        public void Flush_SubscriberThrowsAfterDisposingAnother_DisposedOneStaysRemoved()
        {
            // Arrange
            var log = new List<string>();
            var channel = Create(new FakeDiagnostics());
            var a = new NamedSink("A", log);
            channel.Subscribe(a);
            SubscriptionToken tokenB = channel.Subscribe(new NamedSink("B", log));
            a.OnReceive = () =>
            {
                tokenB.Dispose();
                throw new InvalidOperationException("falha do assinante");
            };
            channel.Publish(in E1);
            Assert.Throws<InvalidOperationException>(() => channel.Flush());
            a.OnReceive = null;

            // Act
            SubscriptionToken tokenC = channel.Subscribe(new NamedSink("C", log));
            PublishAndFlush(channel);

            // Assert
            Assert.That(tokenC.IsValid, NUnit.Framework.Is.True);
            Assert.That(log, NUnit.Framework.Is.EqualTo(new[] { "A", "A", "C" }));
        }

        // ---- sem alocação ----------------------------------------------------------------------

        /// <summary>Canal com 4 assinantes: o primeiro descarta o terceiro no primeiro lote.</summary>
        private static StepEventChannel<SubEvent> CreateWithDisposer(out CountingSink middle, out CountingSink victim)
        {
            var channel = Create(new FakeDiagnostics());
            var disposer = new DisposingSink();
            middle = new CountingSink();
            victim = new CountingSink();
            channel.Subscribe(disposer);
            channel.Subscribe(middle);
            disposer.Target = channel.Subscribe(victim);
            channel.Subscribe(new CountingSink());
            return channel;
        }

        private static void TwoBatches(StepEventChannel<SubEvent> channel)
        {
            channel.Publish(in E1);
            channel.Publish(in E2);
            channel.Flush();
            channel.Publish(in E1);
            channel.Flush();
        }

        [Test]
        public void PublishAndFlush_WithDisposeInsideOnEventsAndSkippedSubscriber_DoesNotAllocate()
        {
            // Arrange: aquece o mesmo caminho (descarte no flush, compactação) num canal gêmeo.
            TwoBatches(CreateWithDisposer(out _, out _));
            var channel = CreateWithDisposer(out CountingSink middle, out CountingSink victim);

            // Act / Assert
            Assert.That(() => TwoBatches(channel), Is.Not.AllocatingGCMemory());
            Assert.That(victim.Received, NUnit.Framework.Is.EqualTo(0));
            Assert.That(middle.Received, NUnit.Framework.Is.GreaterThan(0));
        }

        [Test]
        public void Subscribe_AfterSealAndDispose_DoNotAllocate()
        {
            // Arrange
            var channel = Create(new FakeDiagnostics());
            var sink = new CountingSink();
            channel.Subscribe(sink).Dispose();   // aquece o descarte
            SubscriptionToken token = channel.Subscribe(sink);
            channel.Seal();
            channel.Subscribe(sink);   // aquece o caminho da recusa

            // Act / Assert
            Assert.That(() =>
            {
                channel.Subscribe(sink);
                token.Dispose();
                token.Dispose();
            }, Is.Not.AllocatingGCMemory());
        }
    }
}
