using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Relógio da thread principal. A máquina resolve as pausas antes do laço de passos.</summary>
    /// <example><code>machine.ResolvePending(); loop.Advance(realDelta);</code></example>
    public sealed class GameClock : IGameClock
    {
        private sealed class Pause : IDisposable
        {
            internal readonly PauseReason Reason;
            internal List<Pause> Owner;

            internal Pause(PauseReason reason, List<Pause> owner)
            {
                Reason = reason;
                Owner = owner;
            }

            public void Dispose()
            {
                Owner?.Remove(this);
                Owner = null;
            }
        }

        private readonly List<Pause> _pending = new List<Pause>();
        private readonly List<Pause> _active = new List<Pause>();
        private readonly List<SlowdownRequest> _slowdowns = new List<SlowdownRequest>();
        private readonly float _floor;
        private readonly bool _development = BootstrapConfig.Development;
        private bool _playing = true;
        private double _defeatRunsUntil = double.NegativeInfinity;

        /// <summary>Valores padrão de BootstrapConfig sem criar um asset temporário.</summary>
        public GameClock() => _floor = BootstrapConfig.DefaultMinimumSlowdown;

        /// <summary>Copia o piso de lentidão na composição.</summary>
        public GameClock(BootstrapConfig config) =>
            _floor = config != null ? config.MinimumSlowdown : throw new ArgumentNullException(nameof(config));

        /// <inheritdoc/>
        public double GameTime { get; private set; }

        /// <inheritdoc/>
        public double UiTime { get; private set; }

        /// <summary>Multiplicador F1 de desenvolvimento. Em release vale sempre 1.</summary>
        public float DebugTimeScale { get; private set; } = 1f;

        /// <summary>Quantidade de pedidos aceitos ainda não descartados.</summary>
        public int PauseCount => _active.Count;

        /// <summary>O último ResolvePauses viu o estado Jogando.</summary>
        internal bool IsPlaying => _playing;

        /// <inheritdoc/>
        public bool IsPaused => PauseCount != 0;

        /// <summary>O único pedido ativo permite o passo manual do depurador.</summary>
        public bool OnlyDebugPause => PauseCount == 1 && _active[0].Reason == PauseReason.Debug;

        /// <inheritdoc/>
        public float GameScale
        {
            get
            {
                float slowest = 1f;
                foreach (var request in _slowdowns)
                    slowest = Math.Min(slowest, request.Scale);
                // Derrota: a fonte interna espera t_congelar_derrota antes de zerar; até lá o mundo corre a 1× (ADR-003).
                if (!_playing && UiTime < _defeatRunsUntil - 1e-6)
                    return GameScaleFormula.Evaluate(false, 1f, _floor, DebugTimeScale);
                return GameScaleFormula.Evaluate(!_playing || IsPaused, slowest, _floor, DebugTimeScale);
            }
        }

        /// <inheritdoc/>
        public IDisposable RequestPause(PauseReason reason)
        {
            var request = new Pause(reason, _pending);
            _pending.Add(request);
            return request;
        }

        /// <summary>A máquina chama ao entrar em Derrota (segundos reais) e ao sair dela (zero).</summary>
        internal void SetDefeatFreeze(double seconds) =>
            _defeatRunsUntil = seconds > 0 ? UiTime + seconds : double.NegativeInfinity;

        internal void ClearPauses()
        {
            foreach (var request in _active)
                request.Owner = null;
            _active.Clear();
        }

        internal void ResolvePauses(bool playing, IDiagnosticSink diagnostics)
        {
            _playing = playing;
            if (!playing) ClearPauses();
            int count = _pending.Count;
            for (int i = 0; i < count; i++)
            {
                var request = _pending[i];
                if (playing)
                {
                    request.Owner = _active;
                    _active.Add(request);
                }
                else
                {
                    request.Owner = null;
                    diagnostics.Report(DiagnosticCode.PauseRejected, ActorId.None, (int)request.Reason);
                }
            }
            if (count > 0) _pending.RemoveRange(0, count);
        }

        /// <inheritdoc/>
        public IDisposable RequestSlowdown(float value, float gameSeconds)
        {
            if (float.IsNaN(value)) throw new ArgumentOutOfRangeException(nameof(value));
            if (!(gameSeconds > 0f) || float.IsInfinity(gameSeconds))
                throw new ArgumentOutOfRangeException(nameof(gameSeconds));
            var request = new SlowdownRequest(this, value, gameSeconds);
            _slowdowns.Add(request);
            return request;
        }

        internal void Remove(SlowdownRequest request) => _slowdowns.Remove(request);

        /// <summary>Avança a interface e remove pedidos vencidos antes de calcular F1.</summary>
        public void BeginFrame(double unscaledDelta)
        {
            ValidateDelta(unscaledDelta);
            UiTime += unscaledDelta;
            for (int i = _slowdowns.Count - 1; i >= 0; i--)
                if (_slowdowns[i].HasExpired(GameTime))
                    _slowdowns[i].Dispose();
        }

        /// <summary>O laço informa um passo já simulado, inclusive no avanço manual de debug.</summary>
        public void AdvanceGameTime(double dt)
        {
            ValidateDelta(dt);
            GameTime += dt;
        }

        /// <summary>Aplica os limites do ADR-003 ao multiplicador de desenvolvimento.</summary>
        public void SetDebugTimeScale(float multiplier)
        {
            if (!_development) return;
            if (float.IsNaN(multiplier)) throw new ArgumentOutOfRangeException(nameof(multiplier));
            DebugTimeScale = Math.Clamp(multiplier, GameScaleFormula.MinimumDebug, GameScaleFormula.Maximum);
        }

        private static void ValidateDelta(double delta)
        {
            if (!(delta >= 0d) || double.IsInfinity(delta))
                throw new ArgumentOutOfRangeException(nameof(delta));
        }
    }
}
