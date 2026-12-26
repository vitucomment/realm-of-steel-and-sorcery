using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Realm.Core.Attributes;
using Realm.Core.Attributes.Writing;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Events;
using Realm.Shared;
using Realm.Tests.Support.Attributes;

namespace Realm.Tests.EditMode.Core.Attributes
{
    /// <summary>
    /// Story atributos-013: alterar(vida, −25) com vida 10 deixa 0 com um único zerou; alterar(vida, +500) com
    /// máximo 200 deixa 200 (GDD 58, regras 8 e 10, AC 9; ADR-008 §4, §5).
    /// </summary>
    public sealed class ResourceAlterTests
    {
        private const float LifeMax = 200f;
        private const float PostureMax = 40f;
        private const int Actors = 8;
        private static readonly ActorId Actor = new ActorId(3, 1);
        private static readonly SourceId Hit = new SourceId(SourceKind.Item, 9);

        private sealed class NullDiagnostics : IDiagnosticSink
        {
            public void Report(DiagnosticCode code, ActorId actor, int detail) { }
        }

        private sealed class RecordingSubscriber : IStepEventSink<ResourceChanged>
        {
            public readonly List<ResourceChanged> Received = new List<ResourceChanged>();
            public int Batches;

            public void OnEvents(ReadOnlySpan<ResourceChanged> events)
            {
                Batches++;
                foreach (ResourceChanged e in events) Received.Add(e);
            }
        }

        private AttributeService _service;
        private AttributeKeys _keys;
        private MergingStepEventChannel<ResourceChanged> _channel;
        private RecordingSubscriber _subscriber;

        private IResourceWriter Writer => _service;
        private IResourceReader Reader => _service;
        private ResourceKey Life => _keys.Life;

        [SetUp]
        public void SetUp()
        {
            var content = new TestAttributeCatalog();
            content.ArchetypeOf(TestAttributeCatalog.EnemyId).bases.First(b => b.attribute == "vida_max").value = LifeMax;
            _keys = new AttributeKeys();
            AttributeCatalog catalog = AttributeCatalog.Build(content, _keys);
            _channel = new MergingStepEventChannel<ResourceChanged>(Actors, AttributeService.ResourceCount,
                (in ResourceChanged e) => new EventKey(e.Actor.Slot, e.Resource.Index),
                (in ResourceChanged a, in ResourceChanged b) => b,
                new NullDiagnostics());
            _subscriber = new RecordingSubscriber();
            _channel.Subscribe(_subscriber);
            _channel.Seal();
            _service = new AttributeService(catalog, Actors, _keys, _channel);
            Assert.IsTrue(catalog.Archetypes.TryGet(content.HandleOf(TestAttributeCatalog.EnemyId), out ArchetypeDefinition enemy));
            _service.CreateSheet(Actor, enemy);
        }

        /// <summary>Leva o atual ao valor pedido a partir do máximo e esvazia o canal.</summary>
        private void SetLife(float value)
        {
            float current = Reader.Get(Actor, Life).Current;
            Writer.Alter(Actor, Life, value - current, Hit, ResourceWriteReason.Debug);
            _channel.Flush();
            _subscriber.Received.Clear();
            _subscriber.Batches = 0;
        }

        [Test]
        public void AtBirth_ResourcesStartAtMax()
        {
            Assert.That(Reader.Get(Actor, Life).Current, Is.EqualTo(LifeMax));
            Assert.That(Reader.Get(Actor, Life).Max, Is.EqualTo(LifeMax));
            Assert.That(Reader.Get(Actor, _keys.Posture).Current, Is.EqualTo(PostureMax));
        }

        [Test]
        public void Life10_AlterMinus25_ReturnsBefore10After0ZeroedAndOneEventAfterFlush()
        {
            SetLife(10f);

            ResourceChange change = Writer.Alter(Actor, Life, -25f, Hit, ResourceWriteReason.Damage);

            Assert.That(change.IsValid, Is.True);
            Assert.That(change.Before, Is.EqualTo(10f));
            Assert.That(change.After, Is.EqualTo(0f));
            Assert.That(change.Max, Is.EqualTo(LifeMax));
            Assert.That(change.Zeroed, Is.True);
            Assert.That(Reader.Get(Actor, Life).Current, Is.EqualTo(0f), "leitura imediata, antes do flush");
            Assert.That(_subscriber.Received, Is.Empty, "nada antes do flush");

            _channel.Flush();

            Assert.That(_subscriber.Received.Count, Is.EqualTo(1));
            ResourceChanged evt = _subscriber.Received[0];
            Assert.That(evt.Actor, Is.EqualTo(Actor));
            Assert.That(evt.Resource, Is.EqualTo(Life));
            Assert.That(evt.Zeroed, Is.True);
            Assert.That(evt.Before, Is.EqualTo(10f));
            Assert.That(evt.After, Is.EqualTo(0f));
            Assert.That(evt.LastSource, Is.EqualTo(Hit));
        }

        [Test]
        public void Life150_AlterPlus500_ClampsTo200NotZeroed()
        {
            SetLife(150f);

            ResourceChange change = Writer.Alter(Actor, Life, 500f, Hit, ResourceWriteReason.Heal);

            Assert.That(change.After, Is.EqualTo(LifeMax));
            Assert.That(change.Zeroed, Is.False);
        }

        [Test]
        public void LifeAlreadyZero_NegativeAlter_NotZeroedAgain()
        {
            SetLife(0f);

            ResourceChange change = Writer.Alter(Actor, Life, -5f, Hit, ResourceWriteReason.Damage);

            Assert.That(change.After, Is.EqualTo(0f));
            Assert.That(change.Zeroed, Is.False, "zerou é só a transição");
        }

        [Test]
        public void FromZero_AlterPlus10_LeftZero()
        {
            SetLife(0f);

            ResourceChange change = Writer.Alter(Actor, Life, 10f, Hit, ResourceWriteReason.Heal);

            Assert.That(change.LeftZero, Is.True);
            Assert.That(change.After, Is.EqualTo(10f));
        }

        [Test]
        public void DeltaZero_BeforeEqualsAfterNotZeroed()
        {
            SetLife(80f);

            ResourceChange change = Writer.Alter(Actor, Life, 0f, Hit, ResourceWriteReason.Debug);

            Assert.That(change.Before, Is.EqualTo(change.After));
            Assert.That(change.Zeroed, Is.False);
            Assert.That(change.LeftZero, Is.False);
        }

        [Test]
        public void Posture_FollowsSameRule()
        {
            ResourceChange change = Writer.Alter(Actor, _keys.Posture, -100f, Hit, ResourceWriteReason.Posture);

            Assert.That(change.Before, Is.EqualTo(PostureMax));
            Assert.That(change.After, Is.EqualTo(0f));
            Assert.That(change.Zeroed, Is.True);
        }

        [Test]
        public void ActorWithoutSheet_InvalidAndNoEvent()
        {
            ResourceChange change = Writer.Alter(new ActorId(5, 1), Life, -10f, Hit, ResourceWriteReason.Damage);
            _channel.Flush();

            Assert.That(change.IsValid, Is.False);
            Assert.That(_subscriber.Received, Is.Empty);
        }

        [Test]
        public void NonFiniteDelta_InvalidAndValueUnchanged()
        {
            ResourceChange change = Writer.Alter(Actor, Life, float.NaN, Hit, ResourceWriteReason.Damage);

            Assert.That(change.IsValid, Is.False);
            Assert.That(Reader.Get(Actor, Life).Current, Is.EqualTo(LifeMax));
        }
    }
}
