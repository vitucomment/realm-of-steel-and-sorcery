using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Laço da thread principal. O GameRoot chama loop.Advance(deltaReal) uma vez por Update.</summary>
    public sealed class SimulationLoop : ISimulationDebugControl
    {
        /// <summary>Passo fixo do ADR-003 §4. Ex.: loop.Advance(SimulationLoop.StepSeconds).</summary>
        public const double StepSeconds = 1.0 / 60.0;

        private readonly GameClock _clock;
        private readonly int _maxSteps;
        private readonly ISimulationStep[][] _steps;
        private readonly IInterpolated[] _interpolated;
        private readonly Action[] _flushChannels;
        private readonly IDiagnosticSink _diagnostics;
        private readonly IActorQueue _actorQueue;
        private bool _singleStepPending;
        private bool _holdManualAlpha;

        /// <summary>Congela a composição. Ex.: new SimulationLoop(clock, config.MaxStepsPerFrame, steps).</summary>
        public SimulationLoop(GameClock clock, int maxStepsPerFrame, ISimulationStep[] steps = null,
            IInterpolated[] interpolated = null, Action[] flushChannels = null,
            IDiagnosticSink diagnostics = null, IActorQueue actorQueue = null)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            if (maxStepsPerFrame <= 0) throw new ArgumentOutOfRangeException(nameof(maxStepsPerFrame));
            _maxSteps = maxStepsPerFrame;
            _actorQueue = actorQueue;
            _diagnostics = diagnostics;
            _interpolated = interpolated == null ? Array.Empty<IInterpolated>() : (IInterpolated[])interpolated.Clone();
            _flushChannels = flushChannels == null ? Array.Empty<Action>() : (Action[])flushChannels.Clone();
            var order = new[] { SimStage.PreStep, SimStage.Input, SimStage.Arbitration, SimStage.Movement,
                SimStage.PhysicsSync, SimStage.HitScan, SimStage.Damage, SimStage.ForcedActions, SimStage.EventFlush };
            _steps = new ISimulationStep[order.Length][];
            var stages = new List<ISimulationStep>[order.Length];
            foreach (var step in steps ?? Array.Empty<ISimulationStep>())
            {
                int index = Array.IndexOf(order, step.Stage);
                if (index < 0) throw new ArgumentOutOfRangeException(nameof(steps));
                (stages[index] ??= new List<ISimulationStep>()).Add(step);
            }
            for (int i = 0; i < order.Length; i++)
                _steps[i] = stages[i]?.ToArray() ?? Array.Empty<ISimulationStep>();
        }

        /// <summary>Passos publicados desde a composição, por exemplo 2 após 1/30 s.</summary>
        public long TickIndex { get; private set; }
        /// <summary>Passos executados no último quadro. Ex.: StepsLastFrame == 0 ativa a etapa tardia 5.</summary>
        public int StepsLastFrame { get; private set; }
        /// <summary>Segundos restantes, por exemplo 1/120 após meio passo.</summary>
        public double Accumulator { get; private set; }
        /// <summary>Fração para interpolação, por exemplo 0,5 após meio passo.</summary>
        public float Alpha { get; private set; }
        /// <inheritdoc/>
        public int StepsClippedLastFrame { get; private set; }
        /// <inheritdoc/>
        public float DebugTimeScale => _clock.DebugTimeScale;
        /// <inheritdoc/>
        public void SetDebugTimeScale(float multiplier) => _clock.SetDebugTimeScale(multiplier);
        /// <inheritdoc/>
        /// <remarks>Aceito só em Jogando com a pausa de debug como único pedido ativo. Vários pedidos no
        /// mesmo quadro executam um único passo; o recusado é descartado na hora, com diagnóstico.</remarks>
        public bool RequestSingleStep()
        {
            if (CanSingleStep())
            {
                _singleStepPending = true;
                return true;
            }
            _diagnostics?.Report(DiagnosticCode.SingleStepRejected, ActorId.None, _clock.PauseCount);
            return false;
        }

        private bool CanSingleStep() => _clock.IsPlaying && _clock.OnlyDebugPause;

        /// <summary>Avança o quadro. Ex.: loop.Advance(1.0 / 30.0).</summary>
        public void Advance(double unscaledDelta)
        {
            double frameStart = _clock.UiTime;
            _clock.BeginFrame(unscaledDelta);
            StepsLastFrame = 0;
            StepsClippedLastFrame = 0;
            double scale = _clock.GameScale;
            double previous = Accumulator;
            double total = previous + unscaledDelta * scale;
            // Conta de uma só vez para não acumular erros de subtração em quadros longos.
            // A soma de 144 deltas de 1/144 perde alguns ulps. Tolerância em fração de passo.
            const double roundoff = 1e-14;
            double available = Math.Floor(total / StepSeconds + roundoff);
            int count = (int)Math.Min(available, _maxSteps);
            Accumulator = Math.Max(0, total - available * StepSeconds);
            Alpha = (float)(Accumulator / StepSeconds);
            for (int i = 1; i <= count; i++)
                Tick(Math.Min(_clock.UiTime, frameStart + (i * StepSeconds - previous) / scale));
            if (count > 0) _holdManualAlpha = false;

            // Passo manual de debug (ADR-003 §4): depois da fila de transições, fora do acumulador.
            // As condições são conferidas de novo, porque a fila deste quadro pode ter mudado as pausas.
            if (_singleStepPending)
            {
                _singleStepPending = false;
                if (CanSingleStep())
                {
                    Tick(_clock.UiTime);
                    _holdManualAlpha = true;
                }
                else
                {
                    _diagnostics?.Report(DiagnosticCode.SingleStepRejected, ActorId.None, _clock.PauseCount);
                }
            }
            // Depois de um passo manual a pose lógica já é a final: alpha fica em 1 até um passo normal.
            if (_holdManualAlpha) Alpha = 1f;

            if (available > count)
            {
                StepsClippedLastFrame = (int)Math.Min(int.MaxValue, available - count);
                if (_diagnostics != null)
                    _diagnostics.Report(DiagnosticCode.StepsClipped, ActorId.None, StepsClippedLastFrame);
                else
                    Debug.LogWarning($"SimulationLoop: {StepsClippedLastFrame} passos descartados.");
            }
        }

        private void Tick(double realEndTime)
        {
            var tick = new SimTick(++TickIndex, (float)StepSeconds, realEndTime);
            StepsLastFrame++;
            _clock.AdvanceGameTime(StepSeconds);
            _actorQueue?.ApplyPending();
            for (int i = 0; i < _steps.Length - 1; i++)
                foreach (var step in _steps[i]) step.Step(in tick);
            Flush(in tick);
            foreach (var visual in _interpolated) visual.Capture();
        }

        private void Flush(in SimTick tick)
        {
            foreach (var step in _steps[_steps.Length - 1])
            {
                try { step.Step(in tick); }
                catch (Exception error) { Debug.LogException(error); }
            }
            foreach (var flush in _flushChannels)
            {
                try { flush(); }
                catch (Exception error) { Debug.LogException(error); }
            }
        }

        internal void Interpolate()
        {
            foreach (var visual in _interpolated) visual.Interpolate(Alpha);
        }

        internal void ApplyWithoutStep()
        {
            if (StepsLastFrame != 0) return;
            var tick = new SimTick(TickIndex, 0, _clock.UiTime);
            Flush(in tick);
            _actorQueue?.ApplyPending();
        }
    }
}
