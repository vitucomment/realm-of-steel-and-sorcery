using System;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Foundation.Bootstrap;
using Realm.Foundation.Events;
using Realm.Shared;
using Realm.Tests.EditMode.Foundation.Actors;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>Integra os canais, o pré-passo e a entrega sem Tick, sem depender de cena.</summary>
    public sealed class ActorFrameBoundaryTests
    {
        private sealed class BirthOnFlush : IStepEventSink<int>
        {
            internal ActorRegistry Registry;
            internal ActorTestLog Log;

            public void OnEvents(ReadOnlySpan<int> events)
            {
                foreach (int unused in events) Log.Spawn(Registry);
            }
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void BirthDuringFlush_BecomesVisibleAtNextQueueBoundary(int ticks)
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(4, log);
            var channel = new StepEventChannel<int>(2, OverflowPolicy.Throw, log);
            using var subscription = channel.Subscribe(new BirthOnFlush { Registry = registry, Log = log });
            channel.Seal();
            var loop = new SimulationLoop(new GameClock(), 4, diagnostics: log,
                actorQueue: registry, flushChannels: new Action[] { channel.Flush });
            var late = new LateFrameOrchestrator(loop);
            channel.Publish(1);

            loop.Advance(ticks / 60d);
            Assert.AreEqual(ticks, loop.StepsLastFrame);
            Assert.AreEqual(ticks == 2 ? 1 : 0, log.Actors.Count);
            late.LateTick();

            Assert.AreEqual(ticks == 1 ? 0 : 1, log.Actors.Count);
            loop.Advance(1d / 60d);
            late.LateTick();
            CollectionAssert.AreEqual(new[] { new ActorId(2, 1) }, log.Actors);
            Assert.IsEmpty(log.Codes);
        }
    }
}
