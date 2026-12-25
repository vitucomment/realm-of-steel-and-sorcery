using NUnit.Framework;
using Realm.Foundation.Actors;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>atores-010. Cada etapa lê os slots na ordem publicada, com a geração corrente.</summary>
    public sealed class ActorRegistryMidStepTests
    {
        private const int Stages = 6;
        private const int Change = Stages + 2;
        private const int NextStep = 2 * Stages;

        private static ActorId[][] Replay(bool release, bool spawn)
        {
            var log = new ActorTestLog();
            var registry = new ActorRegistry(6, log);
            var script = new (bool Release, bool Spawn)[3 * Stages];
            script[Change] = (release, spawn);
            var trace = new ActorId[script.Length][];
            for (int i = 0; i < 3; i++)
                log.Spawn(registry);

            for (int stage = 0; stage < script.Length; stage++)
            {
                if (stage % Stages == 0)
                    registry.ApplyPending();

                var actors = new ActorId[registry.ActiveSlots.Length];
                int index = 0;
                foreach (int slot in registry.ActiveSlots)
                    actors[index++] = registry.FromSlot(slot);
                trace[stage] = actors;

                if (script[stage].Release)
                    registry.RequestRelease(registry.FromSlot(3));
                if (script[stage].Spawn)
                    log.Spawn(registry);
            }

            Assert.IsEmpty(log.Codes);
            return trace;
        }

        [Test]
        public void MidStepReplacement_ChangesGenerationOnlyNextStepAndReplaysIdentically()
        {
            var control = Replay(false, false);
            ActorId previous = control[Change][2];
            Assert.AreEqual(3, previous.Slot);

            var trace = Replay(true, true);

            for (int i = Change + 1; i < NextStep; i++)
                CollectionAssert.AreEqual(control[i], trace[i]);
            var expected = (ActorId[])control[Change].Clone();
            expected[2] = new ActorId(3, previous.Generation + 1);
            for (int i = NextStep; i < trace.Length; i++)
                CollectionAssert.AreEqual(expected, trace[i]);
            for (int run = 1; run < 100; run++)
                Assert.AreEqual(trace, Replay(true, true));
        }

        [TestCase(true, false)]
        [TestCase(false, true)]
        public void SingleRequest_ChangesMembershipOnlyAtNextStep(bool release, bool spawn)
        {
            var control = Replay(false, false);
            int[] expected = release ? new[] { 0, 2, 4 } : new[] { 0, 2, 3, 4, 5 };

            var trace = Replay(release, spawn);

            for (int i = Change + 1; i < NextStep; i++)
                CollectionAssert.AreEqual(control[i], trace[i]);
            for (int i = NextStep; i < trace.Length; i++)
                CollectionAssert.AreEqual(expected, System.Array.ConvertAll(trace[i], actor => actor.Slot));
        }
    }
}
