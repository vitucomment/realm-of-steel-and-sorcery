using System;

namespace Realm.Foundation.Abstractions
{
    /// <summary>Mapas de ação do asset do projeto (ADR-003 §5, emenda do ADR-013).</summary>
    [Flags]
    public enum InputMaps : byte
    {
        /// <summary>Nenhum mapa.</summary>
        None = 0,
        /// <summary>Mapa <c>gameplay</c>.</summary>
        Gameplay = 1 << 0,
        /// <summary>Mapa <c>ui</c>; só liga com tela no topo da pilha.</summary>
        Ui = 1 << 1,
        /// <summary>Mapa <c>sistema</c> (pausa, inventário).</summary>
        System = 1 << 2,
        /// <summary>Mapa <c>debug</c>; só em build de desenvolvimento.</summary>
        Debug = 1 << 3,
    }
}
