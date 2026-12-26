using System;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Recebe as mudanças de foco encaminhadas pelo GameRoot na thread principal, sem eventos estáticos.</summary>
    /// <example><code>adapter.OnApplicationFocus(hasFocus);</code></example>
    public sealed class FocusPauseAdapter : IDisposable
    {
        private readonly IGameClock _clock;
        private readonly IGameState _state;
        private readonly bool _enabled;
        private IDisposable _pause;
        private bool _disposed;

        /// <summary>Lê a política de foco na composição.</summary>
        public FocusPauseAdapter(IGameClock clock, IGameState state, BootstrapConfig config)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _enabled = config != null ? config.PauseOnFocusLoss : throw new ArgumentNullException(nameof(config));
        }

        /// <summary>Eventos repetidos de perda ou retorno de foco são idempotentes.</summary>
        public void OnApplicationFocus(bool hasFocus)
        {
            if (_disposed || !_enabled) return;
            if (hasFocus)
            {
                _pause?.Dispose();
                _pause = null;
            }
            else if (_state.Current == GameStateId.Playing)
                _pause ??= _clock.RequestPause(PauseReason.Focus);
        }

        /// <summary>Retira o pedido de foco, inclusive se ainda estiver na fila.</summary>
        public void Dispose()
        {
            OnApplicationFocus(true);
            _disposed = true;
        }
    }
}
