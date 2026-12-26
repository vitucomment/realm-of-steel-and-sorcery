using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Realm.Core.FrameData;
using Realm.Core.Input;
using Realm.Core.Input.Authoring;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>
    /// Story input-010: com o botão de fraco sem segurar mapeado, um aperto no quadro 100 põe o pedido fraco no
    /// buffer do Frame data no quadro 100 (GDD 1, F3, critério 4; ADR-003 §5; ADR-009).
    /// </summary>
    public class TapGestureTests
    {
        private const string TuningPath = "Assets/Content/Definitions/input/input.ajustes.asset";
        private const string ControlsPath = "Assets/Content/Definitions/controle/controle.guerreiro.asset";
        private const string ActionsPath = "Assets/Game/Core/Input/RealmInputActions.inputactions";
        private const double Step = 1.0 / 60.0;
        private const int EdgesPerStep = 32;
        private static readonly ActorId Player = new ActorId(1, 1);

        private sealed class FakeCatalog<T> : IDataCatalog<T>
        {
            private readonly Dictionary<int, T> _data = new Dictionary<int, T>();
            public FakeCatalog<T> With(int handle, T value) { _data[handle] = value; return this; }
            public bool TryGet(DefHandle handle, out T data) => _data.TryGetValue(handle.Value, out data);
        }

        /// <summary>Buffer falso do Frame data: grava (passo, ator, pedido).</summary>
        private sealed class RecordingRequestSink : IActionRequestSink
        {
            public long CurrentStep;
            public readonly List<(long Step, ActorId Actor, ActionRequest Request)> Received =
                new List<(long, ActorId, ActionRequest)>();

            public void Request(ActorId actor, in ActionRequest request) => Received.Add((CurrentStep, actor, request));
        }

        private sealed class NoAllocSink : IActionRequestSink
        {
            public int Count;
            public void Request(ActorId actor, in ActionRequest request) => Count++;
        }

        private string[] _names;
        private InputDefinitions _defs;
        private InputEdgeBuffer _edges;

        [SetUp]
        public void SetUp()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath);
            Assert.IsNotNull(asset, ActionsPath);
            _names = asset.FindActionMap("gameplay", true).actions.Select(a => a.name).ToArray();
            var tuning = AssetDatabase.LoadAssetAtPath<InputTuningAsset>(TuningPath);
            var controls = AssetDatabase.LoadAssetAtPath<ControlTableAsset>(ControlsPath);
            _defs = InputDefinitions.Load(new FakeCatalog<InputTuningDef>().With(1, tuning.Data), new DefHandle(1),
                new FakeCatalog<ControlTableDef>().With(2, controls.Data), new DefHandle(2), null);
            _edges = new InputEdgeBuffer(64);
        }

        private int Index(string action) => Array.IndexOf(_names, action);

        private GestureRequestRouter NewRouter(IActionRequestSink sink) =>
            new GestureRequestRouter(_names, _defs.Controls, _defs.Tuning.HoldTime, null, sink, EdgesPerStep);

        private static double StepEnd(long step) => (step + 1) * Step;

        private void RunStep(GestureRequestRouter router, RecordingRequestSink sink, long step)
        {
            sink.CurrentStep = step;
            router.Consume(StepEnd(step), _edges, Player);
        }

        [Test]
        public void GuerreiroFraco_HasNoHold()
        {
            Assert.That(_defs.Controls.HasHold("Fraco"), Is.False);
            Assert.That(_defs.Controls.HasHold("Interagir"), Is.True);
        }

        [Test]
        public void FracoPressedInStep100_RequestArrivesInStage1OfStep100WithoutRelease()
        {
            var sink = new RecordingRequestSink();
            var router = NewRouter(sink);
            _edges.Record(Index("Fraco"), EdgePhase.Started, StepEnd(99) + Step * 0.4);
            _edges.Record(Index("Fraco"), EdgePhase.Performed, StepEnd(99) + Step * 0.4);

            RunStep(router, sink, 100);

            Assert.That(sink.Received.Count, Is.EqualTo(1));
            Assert.That(sink.Received[0].Step, Is.EqualTo(100));
            Assert.That(sink.Received[0].Actor, Is.EqualTo(Player));
            Assert.That(sink.Received[0].Request.Category, Is.EqualTo(ActionCategory.LightAttack));
            Assert.That(sink.Received[0].Request.Source, Is.EqualTo(RequestSource.Input));
            Assert.That(sink.Received[0].Request.Specific, Is.EqualTo(ActionId.None));

            _edges.Record(Index("Fraco"), EdgePhase.Canceled, StepEnd(100) + Step * 0.5);
            RunStep(router, sink, 101);
            Assert.That(sink.Received.Count, Is.EqualTo(1), "a soltura não entrega nada");
        }

        [Test]
        public void PressStampedExactlyAtEndOfStep99_LeavesInStep99()
        {
            var sink = new RecordingRequestSink();
            var router = NewRouter(sink);
            _edges.Record(Index("Fraco"), EdgePhase.Started, StepEnd(99));

            RunStep(router, sink, 99);

            Assert.That(sink.Received.Count, Is.EqualTo(1));
            Assert.That(sink.Received[0].Step, Is.EqualTo(99));
        }

        [Test]
        public void TwoFracoPressesInSameStep_TwoRequestsInStampOrder()
        {
            var sink = new RecordingRequestSink();
            var router = NewRouter(sink);
            double t0 = StepEnd(99);
            _edges.Record(Index("Fraco"), EdgePhase.Started, t0 + Step * 0.1);
            _edges.Record(Index("Fraco"), EdgePhase.Canceled, t0 + Step * 0.3);
            _edges.Record(Index("Forte"), EdgePhase.Started, t0 + Step * 0.2);
            _edges.Record(Index("Fraco"), EdgePhase.Started, t0 + Step * 0.6);

            RunStep(router, sink, 100);

            Assert.That(sink.Received.Select(r => r.Request.Category).ToArray(), Is.EqualTo(new[]
            {
                ActionCategory.LightAttack, ActionCategory.HeavyAttack, ActionCategory.LightAttack,
            }));
        }

        [Test]
        public void EmptySlot_DeliveredJustTheSame()
        {
            var sink = new RecordingRequestSink();
            var router = NewRouter(sink);
            _edges.Record(Index("Slot1"), EdgePhase.Started, StepEnd(99) + Step * 0.5);

            RunStep(router, sink, 100);

            Assert.That(sink.Received.Count, Is.EqualTo(1));
            Assert.That(sink.Received[0].Request.Category, Is.EqualTo(ActionCategory.Skill));
        }

        [Test]
        public void ButtonWithHold_NoRequestOnPress_TapOnReleaseBeforeHoldTime()
        {
            var sink = new RecordingRequestSink();
            var router = NewRouter(sink);
            double t0 = StepEnd(99) + Step * 0.5;
            _edges.Record(Index("Interagir"), EdgePhase.Started, t0);

            RunStep(router, sink, 100);
            Assert.That(sink.Received, Is.Empty, "com segurar mapeado, o aperto não emite");

            _edges.Record(Index("Interagir"), EdgePhase.Canceled, t0 + 0.1);
            for (long s = 101; s < 110; s++) RunStep(router, sink, s);

            Assert.That(sink.Received.Count, Is.EqualTo(1));
            Assert.That(sink.Received[0].Step, Is.EqualTo(106));
            Assert.That(sink.Received[0].Request.Category, Is.EqualTo(ActionCategory.None));
        }

        [Test]
        public void ButtonWithHold_ReleaseAfterHoldTime_NoTap()
        {
            var sink = new RecordingRequestSink();
            var router = NewRouter(sink);
            double t0 = StepEnd(99) + Step * 0.5;
            _edges.Record(Index("Interagir"), EdgePhase.Started, t0);
            _edges.Record(Index("Interagir"), EdgePhase.Canceled, t0 + _defs.Tuning.HoldTime + 0.05);

            for (long s = 100; s < 140; s++) RunStep(router, sink, s);

            Assert.That(sink.Received, Is.Empty);
        }

        [Test]
        public void UnmappedButton_NoRequest()
        {
            var sink = new RecordingRequestSink();
            var router = NewRouter(sink);
            _edges.Record(Index("Correr"), EdgePhase.Started, StepEnd(99) + Step * 0.5);

            RunStep(router, sink, 100);

            Assert.That(sink.Received, Is.Empty);
        }

        [Test]
        public void WarmedConsume_DoesNotAllocate()
        {
            var sink = new NoAllocSink();
            var router = NewRouter(sink);
            int fraco = Index("Fraco");
            router.Consume(0.0, _edges, Player);
            _edges.Record(fraco, EdgePhase.Started, 0.5);
            _edges.Record(fraco, EdgePhase.Canceled, 0.6);

            Assert.That((TestDelegate)(() => router.Consume(1.0, _edges, Player)), Is.Not.AllocatingGCMemory());
            Assert.That(sink.Count, Is.EqualTo(1));
        }
    }
}
