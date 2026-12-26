using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Realm.Core.Damage;
using Realm.Shared;
using Realm.Tests.EditMode.Core.Damage.Fakes;

namespace Realm.Tests.EditMode.Core.Damage
{
    /// <summary>dano-002: ordem determinística do lote (GDD 15, AC 9).</summary>
    public sealed class HitOrderTests
    {
        private const int Seed = 15015;
        private const int Runs = 100;

        private FakeStages _stages;
        private HitBatchResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            _stages = new FakeStages();
            _resolver = new HitBatchResolver(8, new FakeArbiter(), _stages, _stages, _stages, _stages);
        }

        private static HitPacket Packet(int frame, int attackerSlot, int targetSlot, uint hitId) =>
            new HitPacket(new ActorId(attackerSlot, 1), new ActorId(targetSlot, 1), new ActionId(1), 0, hitId,
                new DefHandle(1), 1f, 0f, 0, HitPacketFlags.None, default, default, default, HitPart.Normal, frame, 0f);

        private uint[] RunBatch(IEnumerable<HitPacket> packets)
        {
            _stages.Clear();
            foreach (HitPacket p in packets) _resolver.Submit(in p);
            _resolver.ResolveBatch();
            return _stages.DefenseOrder.ToArray();
        }

        private static IEnumerable<int[]> Permutations3()
        {
            int[][] all = { new[] { 0, 1, 2 }, new[] { 0, 2, 1 }, new[] { 1, 0, 2 }, new[] { 1, 2, 0 }, new[] { 2, 0, 1 }, new[] { 2, 1, 0 } };
            return all;
        }

        [Test]
        public void ThreeHits_ResolveInSameOrderAcrossHundredRuns()
        {
            // Arrange: P1 e P2 empatam em quadro, atacante e alvo; P3 é ambiental (slot 0).
            HitPacket[] packets = { Packet(10, 1, 2, 5), Packet(10, 1, 2, 3), Packet(10, 0, 2, 9) };
            uint[] expected = { 9, 3, 5 };
            var random = new Random(Seed);
            int runs = 0;

            // Act / Assert: as 6 permutações, depois Fisher-Yates até 100, sempre no mesmo resolvedor.
            foreach (int[] order in Permutations3())
            {
                CollectionAssert.AreEqual(expected, RunBatch(order.Select(i => packets[i])), $"permutação {string.Join(",", order)}");
                runs++;
            }
            var shuffled = (HitPacket[])packets.Clone();
            for (; runs < Runs; runs++)
            {
                for (int i = shuffled.Length - 1; i > 0; i--)
                {
                    int j = random.Next(i + 1);
                    (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
                }
                CollectionAssert.AreEqual(expected, RunBatch(shuffled), $"execução {runs}");
            }
            Assert.AreEqual(Runs, runs);
        }

        [Test]
        public void LowerFrame_ComesFirstEvenWithHigherAttackerSlot()
        {
            // Act
            uint[] order = RunBatch(new[] { Packet(11, 1, 2, 1), Packet(10, 7, 2, 2) });

            // Assert
            CollectionAssert.AreEqual(new uint[] { 2, 1 }, order);
        }

        [Test]
        public void TargetSlot_BreaksTieOfFrameAndAttacker()
        {
            // Act
            uint[] order = RunBatch(new[] { Packet(10, 1, 6, 1), Packet(10, 1, 3, 2) });

            // Assert
            CollectionAssert.AreEqual(new uint[] { 2, 1 }, order);
        }

        [Test]
        public void ResolveBatch_ResetsCountAndEmptyBatchCallsNoStage()
        {
            // Arrange
            RunBatch(new[] { Packet(10, 1, 2, 1) });
            Assert.AreEqual(0, _resolver.Pending);

            // Act
            _stages.Clear();
            _resolver.ResolveBatch();

            // Assert
            CollectionAssert.IsEmpty(_stages.Calls);
            Assert.AreEqual(0, _resolver.LastCount);
        }

        [Test]
        public void Stages_RunInFixedOrderAndStopEndsTheRest()
        {
            // Act
            RunBatch(new[] { Packet(10, 1, 2, 1) });
            string[] full = _stages.Calls.ToArray();
            _stages.DefenseVerdict = StageVerdict.Stop;
            RunBatch(new[] { Packet(10, 1, 2, 1) });

            // Assert
            CollectionAssert.AreEqual(new[] { "defesa", "postura", "efeitos", "impacto" }, full);
            CollectionAssert.AreEqual(new[] { "defesa" }, _stages.Calls);
        }

        [Test]
        public void Comparer_IsSingleCachedInstance()
        {
            // Act
            var fields = typeof(HitBatchResolver).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Where(f => f.FieldType == typeof(HitOrderComparer)).ToArray();

            // Assert
            Assert.AreEqual(1, fields.Length);
            Assert.IsTrue(fields[0].IsInitOnly);
        }
    }
}
