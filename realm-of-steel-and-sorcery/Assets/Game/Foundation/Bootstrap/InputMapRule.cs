using System;
using Realm.Foundation.Abstractions;
using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Uma linha da tabela estado × pausa → mapas de ação, editada no <see cref="BootstrapConfig"/>.</summary>
    [Serializable]
    public struct InputMapRule
    {
        /// <summary>Estado de jogo.</summary>
        [SerializeField] internal GameStateId state;
        /// <summary>Com pausa ativa.</summary>
        [SerializeField] internal bool paused;
        /// <summary>Mapas ligados nessa situação (antes da regra da tela e do debug).</summary>
        [SerializeField] internal InputMaps maps;

        /// <summary>Cria a linha.</summary>
        public InputMapRule(GameStateId state, bool paused, InputMaps maps)
        {
            this.state = state;
            this.paused = paused;
            this.maps = maps;
        }

        /// <summary>Estado.</summary>
        public GameStateId State => state;
        /// <summary>Pausado.</summary>
        public bool Paused => paused;
        /// <summary>Mapas.</summary>
        public InputMaps Maps => maps;
    }
}
