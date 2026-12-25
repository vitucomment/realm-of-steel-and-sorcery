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
    /// Story estrutura/004: <see cref="MergingStepEventChannel{T}"/> funde por chave e entrega por (Slot, índice)
    /// (ADR-008 §5).
    /// </summary>
    public class MergingStepEventChannelTests
    {
        private const int Actors = 4;
        private const int KeysPerActor = 3;

        private struct KeyedEvent
        {
            public int Slot;
            public int Index;
            public int Value;

            public KeyedEvent(int slot, int index, int value)
            {
                Slot = slot;
                Index = index;
                Value = value;
            }
        }

        private static EventKey KeyOf(in KeyedEvent e) => new EventKey(e.Slot, e.Index);

        /// <summary>Fusão que registra cada chamada e concatena os valores (1, 2, 3 → 123): prova a ordem.</summary>
        private sealed class RecordingMerge
        {
            public readonly List<(int Accumulated, int Incoming)> Calls = new List<(int, int)>();

            public KeyedEvent Merge(in KeyedEvent accumulated, in KeyedEvent incoming)
            {
                Calls.Add((accumulated.Value, incoming.Value));
                return new KeyedEvent(accumulated.Slot, accumulated.Index, accumulated.Value * 10 + incoming.Value);
            }
        }

        /// <summary>Fusão sem alocação: o novo substitui o acumulado e conta chamadas.</summary>
        private sealed class CountingMerge
        {
            public int Calls;

            public KeyedEvent Merge(in KeyedEvent accumulated, in KeyedEvent incoming)
            {
                Calls++;
                return new KeyedEvent(accumulated.Slot, accumulated.Index, accumulated.Value + incoming.Value);
            }
        }

        /// <summary>Sink de diagnóstico falso, sem alocação.</summary>
        private sealed class FakeDiagnosticSink : IDiagnosticSink
        {
            public int Count;
            public DiagnosticCode LastCode;
            public ActorId LastActor;
            public int LastDetail;

            public void Report(DiagnosticCode code, ActorId actor, int detail)
            {
                Count++;
                LastCode = code;
                LastActor = actor;
                LastDetail = detail;
            }
        }

        /// <summary>Callback com o lote; <c>Action&lt;ReadOnlySpan&lt;T&gt;&gt;</c> não compila (ref struct).</summary>
        private delegate void BatchHandler<T>(ReadOnlySpan<T> events) where T : unmanaged;

        /// <summary>Copia cada lote recebido. Aloca: só para testes de conteúdo e ordem.</summary>
        private sealed class RecordingSink<T> : IStepEventSink<T> where T : unmanaged
        {
            public readonly List<T[]> Batches = new List<T[]>();

            public BatchHandler<T> OnReceive { get; set; }

            public T[] Last => Batches[Batches.Count - 1];

            public void OnEvents(ReadOnlySpan<T> events)
            {
                Batches.Add(events.ToArray());
                OnReceive?.Invoke(events);
            }
        }

        /// <summary>Assinante sem alocação.</summary>
        private sealed class CountingSink : IStepEventSink<KeyedEvent>
        {
            public int Calls;
            public int Received;
            public int Sum;

            public void OnEvents(ReadOnlySpan<KeyedEvent> events)
            {
                Calls++;
                Received += events.Length;
                for (int i = 0; i < events.Length; i++) Sum += events[i].Value;
            }
        }

        private static MergingStepEventChannel<KeyedEvent> NewChannel(EventMerge<KeyedEvent> merge, IDiagnosticSink sink) =>
            new MergingStepEventChannel<KeyedEvent>(Actors, KeysPerActor, KeyOf, merge, sink);

        private static (int Slot, int Index)[] Keys(KeyedEvent[] batch)
        {
            var keys = new (int, int)[batch.Length];
            for (int i = 0; i < batch.Length; i++) keys[i] = (batch[i].Slot, batch[i].Index);
            return keys;
        }

        // ---- AC-1: fusão por chave ------------------------------------------------------------------------

        [Test]
        public void test_merging_channel_same_key_three_events_delivers_one_and_merges_twice_in_insertion_order()
        {
            // Arrange
            var merge = new RecordingMerge();
            var diagnostics = new FakeDiagnosticSink();
            var channel = NewChannel(merge.Merge, diagnostics);
            var sink = new RecordingSink<KeyedEvent>();
            channel.Subscribe(sink);

            // Act
            channel.Publish(new KeyedEvent(2, 1, 1));
            channel.Publish(new KeyedEvent(2, 1, 2));
            channel.Publish(new KeyedEvent(2, 1, 3));
            channel.Flush();

            // Assert
            Assert.That(sink.Batches.Count, NUnit.Framework.Is.EqualTo(1));
            Assert.That(sink.Last.Length, NUnit.Framework.Is.EqualTo(1));
            Assert.That(sink.Last[0].Slot, NUnit.Framework.Is.EqualTo(2));
            Assert.That(sink.Last[0].Index, NUnit.Framework.Is.EqualTo(1));
            Assert.That(sink.Last[0].Value, NUnit.Framework.Is.EqualTo(123));
            Assert.That(merge.Calls, NUnit.Framework.Is.EqualTo(new[] { (1, 2), (12, 3) }));
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void test_merging_channel_keys_published_out_of_order_delivered_by_slot_then_index()
        {
            // Arrange
            var merge = new RecordingMerge();
            var channel = new MergingStepEventChannel<KeyedEvent>(6, KeysPerActor, KeyOf, merge.Merge, new FakeDiagnosticSink());
            var sink = new RecordingSink<KeyedEvent>();
            channel.Subscribe(sink);

            // Act
            channel.Publish(new KeyedEvent(5, 0, 1));
            channel.Publish(new KeyedEvent(1, 2, 2));
            channel.Publish(new KeyedEvent(1, 0, 3));
            channel.Flush();

            // Assert
            Assert.That(Keys(sink.Last), NUnit.Framework.Is.EqualTo(new[] { (1, 0), (1, 2), (5, 0) }));
            Assert.That(sink.Last[0].Value, NUnit.Framework.Is.EqualTo(3));
            Assert.That(sink.Last[1].Value, NUnit.Framework.Is.EqualTo(2));
            Assert.That(sink.Last[2].Value, NUnit.Framework.Is.EqualTo(1));
        }

        [Test]
        public void test_merging_channel_reference_merge_takes_before_from_first_and_rest_from_last()
        {
            // Arrange
            var channel = new MergingStepEventChannel<ReferenceMergeEvent>(
                Actors, KeysPerActor, ReferenceMergeEvent.KeyOf, ReferenceMergeEvent.Merge, new FakeDiagnosticSink());
            var sink = new RecordingSink<ReferenceMergeEvent>();
            channel.Subscribe(sink);

            // Act: dano 100→60, dano 60→0 (zerou), cura 0→30 com máximo novo e outra fonte.
            channel.Publish(new ReferenceMergeEvent(1, 0, before: 100, after: 60, max: 100, zeroed: false, lastSource: 7));
            channel.Publish(new ReferenceMergeEvent(1, 0, before: 60, after: 0, max: 100, zeroed: true, lastSource: 8));
            channel.Publish(new ReferenceMergeEvent(1, 0, before: 0, after: 30, max: 120, zeroed: false, lastSource: 9));
            channel.Flush();

            // Assert
            Assert.That(sink.Last.Length, NUnit.Framework.Is.EqualTo(1));
            ReferenceMergeEvent merged = sink.Last[0];
            Assert.That(merged.Before, NUnit.Framework.Is.EqualTo(100));
            Assert.That(merged.After, NUnit.Framework.Is.EqualTo(30));
            Assert.That(merged.Max, NUnit.Framework.Is.EqualTo(120));
            Assert.That(merged.LastSource, NUnit.Framework.Is.EqualTo(9));
            Assert.That(merged.Zeroed, NUnit.Framework.Is.True, "cura posterior não retira o 'zerou'");
        }

        [Test]
        public void test_merging_channel_reference_merge_zeroed_false_when_no_event_zeroed()
        {
            // Arrange
            var channel = new MergingStepEventChannel<ReferenceMergeEvent>(
                Actors, KeysPerActor, ReferenceMergeEvent.KeyOf, ReferenceMergeEvent.Merge, new FakeDiagnosticSink());
            var sink = new RecordingSink<ReferenceMergeEvent>();
            channel.Subscribe(sink);

            // Act
            channel.Publish(new ReferenceMergeEvent(2, 2, before: 50, after: 40, max: 50, zeroed: false, lastSource: 1));
            channel.Publish(new ReferenceMergeEvent(2, 2, before: 40, after: 45, max: 50, zeroed: false, lastSource: 2));
            channel.Flush();

            // Assert
            Assert.That(sink.Last[0].Zeroed, NUnit.Framework.Is.False);
            Assert.That(sink.Last[0].Before, NUnit.Framework.Is.EqualTo(50));
            Assert.That(sink.Last[0].After, NUnit.Framework.Is.EqualTo(45));
        }

        [Test]
        public void test_merging_channel_worst_case_all_keys_of_all_actors_delivered_without_diagnostic()
        {
            // Arrange
            var merge = new RecordingMerge();
            var diagnostics = new FakeDiagnosticSink();
            var channel = NewChannel(merge.Merge, diagnostics);
            var sink = new RecordingSink<KeyedEvent>();
            channel.Subscribe(sink);

            // Act: as 12 chaves em ordem inversa, cada uma duas vezes.
            for (int pass = 0; pass < 2; pass++)
            {
                for (int slot = Actors - 1; slot >= 0; slot--)
                {
                    for (int index = KeysPerActor - 1; index >= 0; index--)
                    {
                        Assert.That(channel.Publish(new KeyedEvent(slot, index, 1)), NUnit.Framework.Is.True);
                    }
                }
            }

            channel.Flush();

            // Assert
            Assert.That(channel.Capacity, NUnit.Framework.Is.EqualTo(Actors * KeysPerActor));
            Assert.That(sink.Last.Length, NUnit.Framework.Is.EqualTo(12));
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(0));
            int i = 0;
            for (int slot = 0; slot < Actors; slot++)
            {
                for (int index = 0; index < KeysPerActor; index++, i++)
                {
                    Assert.That((sink.Last[i].Slot, sink.Last[i].Index), NUnit.Framework.Is.EqualTo((slot, index)));
                    Assert.That(sink.Last[i].Value, NUnit.Framework.Is.EqualTo(11));
                }
            }
        }

        [Test]
        public void test_merging_channel_bitset_order_holds_past_64_keys()
        {
            // Arrange: 10 × 13 = 130 chaves, três palavras de bitset.
            var merge = new CountingMerge();
            var channel = new MergingStepEventChannel<KeyedEvent>(10, 13, KeyOf, merge.Merge, new FakeDiagnosticSink());
            var sink = new RecordingSink<KeyedEvent>();
            channel.Subscribe(sink);

            // Act
            channel.Publish(new KeyedEvent(9, 12, 1));
            channel.Publish(new KeyedEvent(4, 12, 2));
            channel.Publish(new KeyedEvent(4, 11, 3));
            channel.Publish(new KeyedEvent(0, 0, 4));
            channel.Publish(new KeyedEvent(5, 0, 5));
            channel.Flush();

            // Assert
            Assert.That(Keys(sink.Last), NUnit.Framework.Is.EqualTo(new[] { (0, 0), (4, 11), (4, 12), (5, 0), (9, 12) }));
        }

        // ---- Edge cases -----------------------------------------------------------------------------------

        [TestCase(Actors, 0, DiagnosticCode.EventKeySlotOutOfRange, Actors)]
        [TestCase(-1, 0, DiagnosticCode.EventKeySlotOutOfRange, -1)]
        [TestCase(0, KeysPerActor, DiagnosticCode.EventKeyIndexOutOfRange, KeysPerActor)]
        [TestCase(0, -1, DiagnosticCode.EventKeyIndexOutOfRange, -1)]
        public void test_merging_channel_out_of_range_key_dropped_with_one_diagnostic_and_others_delivered(
            int slot, int index, DiagnosticCode expectedCode, int expectedDetail)
        {
            // Arrange
            var merge = new RecordingMerge();
            var diagnostics = new FakeDiagnosticSink();
            var channel = NewChannel(merge.Merge, diagnostics);
            var sink = new RecordingSink<KeyedEvent>();
            channel.Subscribe(sink);
            channel.Publish(new KeyedEvent(1, 1, 1));

            // Act
            bool accepted = true;
            Assert.DoesNotThrow(() => accepted = channel.Publish(new KeyedEvent(slot, index, 9)));
            channel.Publish(new KeyedEvent(3, 2, 2));
            channel.Flush();

            // Assert
            Assert.That(accepted, NUnit.Framework.Is.False);
            Assert.That(diagnostics.Count, NUnit.Framework.Is.EqualTo(1));
            Assert.That(diagnostics.LastCode, NUnit.Framework.Is.EqualTo(expectedCode));
            Assert.That(diagnostics.LastDetail, NUnit.Framework.Is.EqualTo(expectedDetail));
            Assert.That(diagnostics.LastActor, NUnit.Framework.Is.EqualTo(ActorId.None));
            Assert.That(Keys(sink.Last), NUnit.Framework.Is.EqualTo(new[] { (1, 1), (3, 2) }));
            Assert.That(merge.Calls.Count, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void test_merging_channel_single_event_on_key_does_not_call_merge()
        {
            // Arrange
            var merge = new RecordingMerge();
            var channel = NewChannel(merge.Merge, new FakeDiagnosticSink());
            var sink = new RecordingSink<KeyedEvent>();
            channel.Subscribe(sink);

            // Act
            channel.Publish(new KeyedEvent(0, 0, 5));
            channel.Publish(new KeyedEvent(0, 1, 6));
            channel.Flush();

            // Assert
            Assert.That(merge.Calls.Count, NUnit.Framework.Is.EqualTo(0));
            Assert.That(sink.Last.Length, NUnit.Framework.Is.EqualTo(2));
            Assert.That(sink.Last[0].Value, NUnit.Framework.Is.EqualTo(5));
            Assert.That(sink.Last[1].Value, NUnit.Framework.Is.EqualTo(6));
        }

        [Test]
        public void test_merging_channel_consecutive_batches_do_not_carry_accumulated_state()
        {
            // Arrange
            var merge = new RecordingMerge();
            var channel = NewChannel(merge.Merge, new FakeDiagnosticSink());
            var sink = new RecordingSink<KeyedEvent>();
            channel.Subscribe(sink);

            // Act
            channel.Publish(new KeyedEvent(2, 1, 1));
            channel.Publish(new KeyedEvent(2, 1, 2));
            channel.Flush();
            channel.Publish(new KeyedEvent(2, 1, 7));
            channel.Flush();

            // Assert
            Assert.That(sink.Batches.Count, NUnit.Framework.Is.EqualTo(2));
            Assert.That(sink.Batches[0][0].Value, NUnit.Framework.Is.EqualTo(12));
            Assert.That(sink.Batches[1].Length, NUnit.Framework.Is.EqualTo(1));
            Assert.That(sink.Batches[1][0].Value, NUnit.Framework.Is.EqualTo(7));
            Assert.That(merge.Calls.Count, NUnit.Framework.Is.EqualTo(1));
        }

        [Test]
        public void test_merging_channel_flush_without_subscribers_discards_and_resets_accumulated_state()
        {
            // Arrange
            var merge = new RecordingMerge();
            var channel = NewChannel(merge.Merge, new FakeDiagnosticSink());
            channel.Publish(new KeyedEvent(1, 1, 1));
            channel.Flush();
            var sink = new RecordingSink<KeyedEvent>();
            channel.Subscribe(sink);

            // Act
            channel.Publish(new KeyedEvent(1, 1, 4));
            channel.Flush();

            // Assert
            Assert.That(sink.Last.Length, NUnit.Framework.Is.EqualTo(1));
            Assert.That(sink.Last[0].Value, NUnit.Framework.Is.EqualTo(4));
            Assert.That(merge.Calls.Count, NUnit.Framework.Is.EqualTo(0));
        }

        [Test]
        public void test_merging_channel_publish_inside_on_events_starts_fresh_next_batch()
        {
            // Arrange
            var merge = new RecordingMerge();
            var channel = NewChannel(merge.Merge, new FakeDiagnosticSink());
            var sink = new RecordingSink<KeyedEvent>();
            bool republished = false;
            sink.OnReceive = events =>
            {
                if (republished) return;
                republished = true;
                channel.Publish(new KeyedEvent(0, 2, 8));
                Assert.That(events.Length, NUnit.Framework.Is.EqualTo(1), "o lote corrente não muda");
            };
            channel.Subscribe(sink);

            // Act
            channel.Publish(new KeyedEvent(0, 2, 1));
            channel.Publish(new KeyedEvent(0, 2, 2));
            channel.Flush();
            channel.Flush();

            // Assert
            Assert.That(sink.Batches.Count, NUnit.Framework.Is.EqualTo(2));
            Assert.That(sink.Batches[0][0].Value, NUnit.Framework.Is.EqualTo(12));
            Assert.That(sink.Batches[1][0].Value, NUnit.Framework.Is.EqualTo(8));
        }

        [Test]
        public void test_merging_channel_publish_and_flush_do_not_allocate()
        {
            // Arrange
            var merge = new CountingMerge();
            var diagnostics = new FakeDiagnosticSink();
            var channel = NewChannel(merge.Merge, diagnostics);
            var counter = new CountingSink();
            channel.Subscribe(counter);

            void Batch()
            {
                for (int slot = 0; slot < Actors; slot++)
                {
                    for (int index = 0; index < KeysPerActor; index++)
                    {
                        channel.Publish(new KeyedEvent(slot, index, 1));
                        channel.Publish(new KeyedEvent(slot, index, 1));
                    }
                }

                channel.Publish(new KeyedEvent(Actors, 0, 1));   // fora da faixa: diagnóstico sem alocar
                channel.Flush();
            }

            TestDelegate batch = Batch;
            for (int warm = 0; warm < 3; warm++) batch();
            int callsBefore = counter.Calls;

            // Act / Assert
            Assert.That(batch, Is.Not.AllocatingGCMemory());
            Assert.That(counter.Calls, NUnit.Framework.Is.EqualTo(callsBefore + 1));
            Assert.That(counter.Received, NUnit.Framework.Is.EqualTo(12 * (callsBefore + 1)));
        }

        // ---- Construção -----------------------------------------------------------------------------------

        [Test]
        public void test_merging_channel_constructor_validates_arguments()
        {
            var merge = new CountingMerge();
            var sink = new FakeDiagnosticSink();

            Assert.Throws<ArgumentOutOfRangeException>(() => new MergingStepEventChannel<KeyedEvent>(0, 3, KeyOf, merge.Merge, sink));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MergingStepEventChannel<KeyedEvent>(4, 0, KeyOf, merge.Merge, sink));
            Assert.Throws<ArgumentOutOfRangeException>(() => new MergingStepEventChannel<KeyedEvent>(int.MaxValue, 2, KeyOf, merge.Merge, sink));
            Assert.Throws<ArgumentNullException>(() => new MergingStepEventChannel<KeyedEvent>(4, 3, null, merge.Merge, sink));
            Assert.Throws<ArgumentNullException>(() => new MergingStepEventChannel<KeyedEvent>(4, 3, KeyOf, null, sink));
            Assert.Throws<ArgumentNullException>(() => new MergingStepEventChannel<KeyedEvent>(4, 3, KeyOf, merge.Merge, null));

            var channel = new MergingStepEventChannel<KeyedEvent>(4, 3, KeyOf, merge.Merge, sink);
            Assert.That(channel.Capacity, NUnit.Framework.Is.EqualTo(12));
            Assert.That(channel.Actors, NUnit.Framework.Is.EqualTo(4));
            Assert.That(channel.KeysPerActor, NUnit.Framework.Is.EqualTo(3));
        }
    }
}
