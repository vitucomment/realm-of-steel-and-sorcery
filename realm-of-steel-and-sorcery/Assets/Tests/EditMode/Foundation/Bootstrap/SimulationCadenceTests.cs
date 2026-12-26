using NUnit.Framework;
using Realm.Foundation.Bootstrap;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>Mesma duração de simulação sob frequências de apresentação diferentes.</summary>
    public sealed class SimulationCadenceTests
    {
        [TestCase(30)]
        [TestCase(60)]
        [TestCase(90)]
        [TestCase(120)]
        [TestCase(144)]
        [TestCase(165)]
        [TestCase(240)]
        public void TenSeconds_ProduceSixHundredTicks(int hz)
        {
            var clock = new GameClock();
            var loop = new SimulationLoop(clock, 4);
            for (int i = 0; i < 10 * hz; i++) loop.Advance(1d / hz);

            Assert.AreEqual(600, loop.TickIndex);
            Assert.AreEqual(10d, clock.GameTime, 1e-10);
            Assert.AreEqual(0d, loop.Alpha, 1e-9);
        }

        [Test]
        public void ActualFraction_RemainsInAccumulator()
        {
            var loop = new SimulationLoop(new GameClock(), 4);
            loop.Advance(SimulationLoop.StepSeconds - 1e-9);
            Assert.AreEqual(0, loop.TickIndex);
            Assert.Greater(loop.Alpha, 0.99f);
            loop.Advance(1e-9);
            Assert.AreEqual(1, loop.TickIndex);
        }
    }
}
