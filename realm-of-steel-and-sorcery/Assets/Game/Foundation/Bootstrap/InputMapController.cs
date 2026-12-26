using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Ativa os mapas de ação pela situação (ADR-003 §5): a tabela de dados escolhe por estado e pausa; o mapa
    /// <c>ui</c> é retirado sem tela no topo da pilha; <c>debug</c> entra junto do mapa ativo só em desenvolvimento.
    /// Situação sem linha na tabela liga nenhum mapa. Só chama o <see cref="IInputMapSwitch"/> quando o conjunto muda,
    /// para não gerar bordas canceled à toa.
    /// </summary>
    public sealed class InputMapController : IDisposable
    {
        private readonly IInputMapSwitch _switch;
        private readonly IReadOnlyList<InputMapRule> _rules;
        private readonly bool _development;
        private readonly GameStateMachine _states;
        private readonly Func<bool> _paused;
        private bool _screenOnTop;
        private bool _applied;

        /// <summary>Cria o controlador e aplica a situação atual.</summary>
        public InputMapController(IInputMapSwitch mapSwitch, IReadOnlyList<InputMapRule> rules, bool development,
            GameStateMachine states, Func<bool> paused)
        {
            _switch = mapSwitch ?? throw new ArgumentNullException(nameof(mapSwitch));
            _rules = rules ?? Array.Empty<InputMapRule>();
            _development = development;
            _states = states ?? throw new ArgumentNullException(nameof(states));
            _paused = paused ?? throw new ArgumentNullException(nameof(paused));
            _states.StateChanged += OnStateChanged;
            Sync();
        }

        /// <summary>Mapas ligados por último.</summary>
        public InputMaps Current { get; private set; }

        /// <summary>A base de UI avisa se há tela no topo da pilha.</summary>
        public void SetScreenOnTop(bool hasScreen)
        {
            _screenOnTop = hasScreen;
            Sync();
        }

        /// <summary>Reaplica se a situação mudou (chamado também a cada quadro, para pegar a mudança de pausa).</summary>
        public void Sync()
        {
            InputMaps maps = Resolve(_states.Current, _paused(), _screenOnTop);
            if (_applied && maps == Current) return;
            _switch.Apply(maps);
            Current = maps;
            _applied = true;
        }

        /// <summary>Mapas da situação pela tabela, pela regra da tela e pelo debug.</summary>
        public InputMaps Resolve(GameStateId state, bool paused, bool screenOnTop)
        {
            InputMaps maps = InputMaps.None;
            for (int i = 0; i < _rules.Count; i++)
            {
                if (_rules[i].State != state || _rules[i].Paused != paused) continue;
                maps = _rules[i].Maps;
                break;
            }
            if (!screenOnTop) maps &= ~InputMaps.Ui;
            maps &= ~InputMaps.Debug;
            if (_development && maps != InputMaps.None) maps |= InputMaps.Debug;
            return maps;
        }

        /// <summary>Para de ouvir as trocas de estado.</summary>
        public void Dispose() => _states.StateChanged -= OnStateChanged;

        private void OnStateChanged(GameStateId previous, GameStateId current, TransitionReason reason) => Sync();
    }
}
