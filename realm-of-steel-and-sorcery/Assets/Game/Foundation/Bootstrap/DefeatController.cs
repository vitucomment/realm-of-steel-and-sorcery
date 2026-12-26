using System;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Timers da Derrota (GDD 59, regra 14 e F3), em UiTime. <see cref="Continue"/> antes de t_derrota_min é
    /// ignorado e não fica guardado; a partir dele pede a recarga no mesmo quadro; sem aperto, <see cref="Tick"/>
    /// pede a recarga em t_derrota_auto. Uma carga por Derrota. MVP: continuar recarrega a arena atual do zero.
    /// O GameRoot chama <see cref="Tick"/> a cada quadro, depois da fila de transições. Thread principal.
    /// </summary>
    public sealed class DefeatController
    {
        // UiTime é soma de quadros; os limites toleram 1 µs (1,5 s exatos são aceitos).
        private const double Epsilon = 1e-6;

        private readonly IGameClock _clock;
        private readonly IGameState _state;
        private readonly Func<string> _currentScene;
        private readonly double _min;
        private readonly double _auto;
        private bool _inDefeat;
        private double _enteredAt;
        private bool _requested;

        /// <summary>Cria o controlador.</summary>
        /// <param name="currentScene">Id da cena a recarregar (a arena atual).</param>
        /// <param name="minSeconds">t_derrota_min.</param>
        /// <param name="autoSeconds">t_derrota_auto; não pode ser menor que <paramref name="minSeconds"/>.</param>
        public DefeatController(IGameClock clock, IGameState state, Func<string> currentScene, float minSeconds, float autoSeconds)
        {
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _currentScene = currentScene ?? throw new ArgumentNullException(nameof(currentScene));
            if (!(minSeconds >= 0f) || !(autoSeconds >= minSeconds)) throw new ArgumentOutOfRangeException(nameof(autoSeconds));
            _min = minSeconds;
            _auto = autoSeconds;
        }

        /// <summary>Segundos reais desde a entrada em Derrota; zero fora dela.</summary>
        public double SecondsInDefeat => _inDefeat ? _clock.UiTime - _enteredAt : 0;

        /// <summary>"Continuar" já é aceito (a tela de derrota mostra a dica a partir daqui).</summary>
        public bool CanContinue => _inDefeat && !_requested && SecondsInDefeat >= _min - Epsilon;

        /// <summary>Comando "continuar" da tela de derrota. Devolve verdadeiro se pediu a recarga.</summary>
        public bool Continue()
        {
            Sync();
            if (!CanContinue) return false;
            Reload();
            return true;
        }

        /// <summary>Acompanha o estado e dispara o automático. Ex.: <c>defeat.Tick();</c> no Update do GameRoot.</summary>
        public void Tick()
        {
            Sync();
            if (_inDefeat && !_requested && SecondsInDefeat >= _auto - Epsilon) Reload();
        }

        private void Sync()
        {
            bool inDefeat = _state.Current == GameStateId.Defeat;
            if (inDefeat && !_inDefeat)
            {
                _enteredAt = _clock.UiTime;
                _requested = false;
            }
            _inDefeat = inDefeat;
        }

        private void Reload()
        {
            _requested = true;
            _state.RequestTransition(TransitionRequest.Load(_currentScene()));
        }
    }
}
