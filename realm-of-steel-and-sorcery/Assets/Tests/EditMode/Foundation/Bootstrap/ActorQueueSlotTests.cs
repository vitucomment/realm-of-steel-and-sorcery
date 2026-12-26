using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Foundation.Bootstrap;
using Realm.Foundation.Bootstrap.Arena;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>atores-012: pré-passo na etapa 0 de cada Tick e no LateUpdate sem passo, por um único caminho.</summary>
    public sealed class ActorQueueSlotTests
    {
        private sealed class Trace : ISpawnResultSink, IDiagnosticSink
        {
            internal readonly List<string> Events = new List<string>();
            public void OnSpawnResolved(SpawnTicket ticket, ActorId actor) => Events.Add("spawn");
            public void Report(DiagnosticCode code, ActorId actor, int detail) => Events.Add("diag " + code);
        }

        private sealed class Marker : ISimulationStep, ILateFrameParticipant
        {
            private readonly Trace _trace;
            private readonly string _label;
            SimStage ISimulationStep.Stage => SimStage.Input;
            LateStage ILateFrameParticipant.Stage => LateStage.Presentation;
            internal Marker(Trace trace, string label) { _trace = trace; _label = label; }
            public void Step(in SimTick tick) => _trace.Events.Add(_label + " stage1");
            public void LateTick() => _trace.Events.Add(_label + " presentation");
        }

        private Trace _trace;
        private ActorQueueSlot _slot;
        private ActorRegistry _registry;
        private GameClock _clock;
        private SimulationLoop _loop;
        private LateFrameOrchestrator _late;

        [SetUp]
        public void SetUp()
        {
            _trace = new Trace();
            _slot = new ActorQueueSlot();
            _registry = new ActorRegistry(8, _trace, new ActorGenerationStore());
            new ActorRegistryPreStep(_slot, _registry);
            _clock = new GameClock();
            var marker = new Marker(_trace, "m");
            _loop = new SimulationLoop(_clock, 4, new ISimulationStep[] { marker }, diagnostics: _trace, actorQueue: _slot);
            _late = new LateFrameOrchestrator(_loop, new ILateFrameParticipant[] { marker });
        }

        private void Spawn() => _registry.RequestSpawn(new SpawnRequest(ActorKind.Enemy, new DefHandle(1), FactionId.Enemy, _trace));

        [Test]
        public void SpawnBetweenSteps_IsAppliedBeforeStageOneOfNextTick()
        {
            Spawn();
            _loop.Advance(SimulationLoop.StepSeconds);
            _late.LateTick();

            CollectionAssert.AreEqual(new[] { "spawn", "m stage1", "m presentation" }, _trace.Events);
        }

        [Test]
        public void FrameWithoutStep_AppliesInLateUpdateBeforePresentation()
        {
            Spawn();
            _loop.Advance(SimulationLoop.StepSeconds / 4);
            _late.LateTick();

            CollectionAssert.AreEqual(new[] { "spawn", "m presentation" }, _trace.Events);
        }

        [Test]
        public void TwoStepFrame_AppliesOncePerStepAndNothingInLateUpdate()
        {
            _loop.Advance(2 * SimulationLoop.StepSeconds);
            Assert.AreEqual(2, _slot.AppliedCount);

            _late.LateTick();
            Assert.AreEqual(2, _slot.AppliedCount, "Com passo no quadro, o LateUpdate não aplica a fila.");

            _loop.Advance(0);
            _late.LateTick();
            Assert.AreEqual(3, _slot.AppliedCount, "O quadro sem passo usa o mesmo método.");
        }

        [Test]
        public void DisposedPreStep_UnbindsAndSecondRegistryCanBind()
        {
            var slot = new ActorQueueSlot();
            var first = new ActorRegistryPreStep(slot, _registry);
            var other = new ActorRegistry(8, _trace, new ActorGenerationStore());
            Assert.Throws<System.InvalidOperationException>(() => new ActorRegistryPreStep(slot, other));

            first.Dispose();
            new ActorRegistryPreStep(slot, other);

            Assert.AreSame(other, slot.Bound);
        }
    }
}
