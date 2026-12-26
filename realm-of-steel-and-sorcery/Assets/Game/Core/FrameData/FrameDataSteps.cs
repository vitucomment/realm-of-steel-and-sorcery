using System;
using Realm.Foundation.Abstractions;

namespace Realm.Core.FrameData
{
    /// <summary>Etapa 2 do passo: aceitação dos pedidos pelo árbitro (ADR-009 §3).</summary>
    internal sealed class ArbitrationStep : ISimulationStep
    {
        private readonly FrameDataArbiter _arbiter;

        internal ArbitrationStep(FrameDataArbiter arbiter) => _arbiter = arbiter ?? throw new ArgumentNullException(nameof(arbiter));

        public SimStage Stage => SimStage.Arbitration;

        public void Step(in SimTick tick) => _arbiter.Arbitrate();
    }

    /// <summary>
    /// Fim da etapa 3: lê os quadros do relógio de cada ator depois do <c>ActionPlayer.Tick</c> (a ordem dentro da etapa
    /// é dos dados da composição, épico bootstrap).
    /// </summary>
    internal sealed class FrameClockStep : ISimulationStep
    {
        private readonly FrameDataArbiter _arbiter;
        private readonly IActionClockProvider _clocks;

        internal FrameClockStep(FrameDataArbiter arbiter, IActionClockProvider clocks)
        {
            _arbiter = arbiter ?? throw new ArgumentNullException(nameof(arbiter));
            _clocks = clocks ?? throw new ArgumentNullException(nameof(clocks));
        }

        public SimStage Stage => SimStage.Movement;

        public void Step(in SimTick tick) => _arbiter.ReadClocks(_clocks);
    }
}
