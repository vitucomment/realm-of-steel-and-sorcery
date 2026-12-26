using System;
using Realm.Foundation.Abstractions;

namespace Realm.Core.Input
{
    /// <summary>Gesto de um botão (GDD 1, regra 6); interpretado pelas stories 010 e 011.</summary>
    public enum InputGesture
    {
        /// <summary>aperto: no instante do aperto.</summary>
        Press,
        /// <summary>toque: apertou e soltou antes de t_segurar.</summary>
        Tap,
        /// <summary>segurar: ainda apertado em t_segurar.</summary>
        Hold,
        /// <summary>soltar: depois de um segurar.</summary>
        Release,
    }

    /// <summary>Um par ação de input + gesto → pedido.</summary>
    [Serializable]
    public sealed class ControlBindingDef
    {
        /// <summary>Ação do mapa gameplay (ex.: <c>Defesa</c>).</summary>
        public string inputAction = string.Empty;
        /// <summary>Gesto.</summary>
        public InputGesture gesture;
        /// <summary>Nome do pedido na tabela da regra 7 (ex.: <c>parry</c>).</summary>
        public string request = string.Empty;
        /// <summary>Categoria do <see cref="ActionRequest"/>.</summary>
        public ActionCategory category;
        /// <summary>ID textual de uma ação específica (vazio = só categoria).</summary>
        public string specificAction = string.Empty;
    }

    /// <summary>DTO de <c>controle.&lt;classe&gt;</c>: a tabela ação de input → gesto → pedido (GDD 1, regra 7).</summary>
    [Serializable]
    public sealed class ControlTableDef
    {
        /// <summary>Pares; ação sem par (Contramágica no MVP) não pede nada.</summary>
        public ControlBindingDef[] bindings = Array.Empty<ControlBindingDef>();
    }
}
