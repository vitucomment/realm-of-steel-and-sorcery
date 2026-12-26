using System;
using System.Collections.Generic;
using System.Text;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Estado Encerrando (GDD 59, regra 15 e F4): ao ver a máquina entrar em Encerrando, chama <c>Begin()</c> de
    /// cada ouvinte e fecha o processo quando todos terminam ou quando
    /// <c>fechar_forcado = t_encerrando &gt; timeout_encerramento</c>, registrando os pendentes. O GameRoot chama
    /// <see cref="Tick"/> a cada quadro, depois da fila de transições. Tempo em UiTime. Thread principal.
    /// </summary>
    /// <remarks>Encerrar durante a Inicialização fecha direto pela máquina, sem ouvintes; esta sequência não age.</remarks>
    public sealed class ShutdownSequence
    {
        // UiTime é soma de quadros; o prazo tolera 1 µs, como no SceneTransitioner.
        private const double Epsilon = 1e-6;

        private readonly IGameClock _clock;
        private readonly IGameState _state;
        private readonly IApplicationQuitter _quitter;
        private readonly ShutdownListenerSet _listeners;
        private readonly double _timeout;
        private GameStateId _last;
        private bool _started;
        private double _start;

        /// <summary>Cria a sequência da composição.</summary>
        /// <param name="timeoutSeconds">timeout_encerramento, em segundos reais.</param>
        public ShutdownSequence(IGameClock clock, IGameState state, IApplicationQuitter quitter, ShutdownListenerSet listeners,
            float timeoutSeconds)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _quitter = quitter ?? throw new ArgumentNullException(nameof(quitter));
            _listeners = listeners ?? throw new ArgumentNullException(nameof(listeners));
            if (!(timeoutSeconds > 0f)) throw new ArgumentOutOfRangeException(nameof(timeoutSeconds));
            _timeout = timeoutSeconds;
            _last = state.Current;
        }

        /// <summary>Destino da linha de log dos ouvintes pendentes no fechamento forçado; nulo não registra.</summary>
        public Action<string> Log { get; set; }

        /// <summary>O processo já recebeu o pedido de fechar.</summary>
        public bool QuitIssued { get; private set; }

        /// <summary>Avança o encerramento. Ex.: <c>shutdown.Tick();</c> no Update do GameRoot.</summary>
        public void Tick()
        {
            GameStateId previous = _last;
            _last = _state.Current;
            if (QuitIssued || _last != GameStateId.ShuttingDown) return;
            if (!_started)
            {
                _started = true;
                if (previous == GameStateId.Initializing)
                {
                    QuitIssued = true; // a máquina já fechou direto, sem ouvintes.
                    return;
                }
                _start = _clock.UiTime;
                IReadOnlyList<IShutdownListener> listeners = _listeners.Listeners;
                for (int i = 0; i < listeners.Count; i++) listeners[i].Begin();
            }

            string pending = Pending();
            if (pending == null) Quit();
            else if (_clock.UiTime - _start > _timeout - Epsilon)
            {
                Log?.Invoke("[Bootstrap] Encerramento forçado após " + _timeout.ToString("0.##") + " s; pendentes: " + pending);
                Quit();
            }
        }

        private void Quit()
        {
            QuitIssued = true;
            _quitter.Quit();
        }

        private string Pending()
        {
            StringBuilder names = null;
            IReadOnlyList<IShutdownListener> listeners = _listeners.Listeners;
            for (int i = 0; i < listeners.Count; i++)
            {
                if (listeners[i].IsDone) continue;
                names = names == null ? new StringBuilder() : names.Append(", ");
                names.Append(listeners[i].Name);
            }
            return names?.ToString();
        }
    }
}
