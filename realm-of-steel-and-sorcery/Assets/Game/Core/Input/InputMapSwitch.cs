using System;
using Realm.Foundation.Abstractions;
using UnityEngine.InputSystem;

namespace Realm.Core.Input
{
    /// <summary>
    /// <see cref="IInputMapSwitch"/> sobre o asset de ações do projeto: mapas <c>gameplay</c>, <c>ui</c>, <c>sistema</c>
    /// e <c>debug</c>. Desliga antes de ligar, para que nenhuma ação dos dois conjuntos fique ativa ao mesmo tempo.
    /// </summary>
    public sealed class InputMapSwitch : IInputMapSwitch
    {
        /// <summary>Nomes dos mapas no asset.</summary>
        public const string GameplayMap = "gameplay", UiMap = "ui", SystemMap = "sistema", DebugMap = "debug";

        private readonly InputActionMap[] _maps;
        private readonly InputMaps[] _flags = { InputMaps.Gameplay, InputMaps.Ui, InputMaps.System, InputMaps.Debug };

        /// <summary>Cria a chave sobre o asset; mapa ausente no asset é ignorado.</summary>
        public InputMapSwitch(InputActionAsset asset)
        {
            if (asset == null) throw new ArgumentNullException(nameof(asset));
            _maps = new[]
            {
                asset.FindActionMap(GameplayMap), asset.FindActionMap(UiMap), asset.FindActionMap(SystemMap), asset.FindActionMap(DebugMap),
            };
        }

        /// <inheritdoc/>
        public void Apply(InputMaps maps)
        {
            for (int i = 0; i < _maps.Length; i++)
                if (_maps[i] != null && (maps & _flags[i]) == 0 && _maps[i].enabled) _maps[i].Disable();
            for (int i = 0; i < _maps.Length; i++)
                if (_maps[i] != null && (maps & _flags[i]) != 0 && !_maps[i].enabled) _maps[i].Enable();
        }
    }
}
