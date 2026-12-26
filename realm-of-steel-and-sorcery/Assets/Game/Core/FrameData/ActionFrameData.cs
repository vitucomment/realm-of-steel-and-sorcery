using System;
using Realm.Foundation.Abstractions;

namespace Realm.Core.FrameData
{
    /// <summary>
    /// DTO da ficha de quadros (regra 2 do GDD 5), embrulhado pelo <c>ActionDefinition</c> no padrão Authoring
    /// (ADR-007). Quadros de referência a 60 Hz. O runtime nunca lê o DTO no passo: lê a <see cref="ActionFrameSheet"/>.
    /// </summary>
    [Serializable]
    public sealed class ActionFrameData
    {
        /// <summary>Último quadro da ação (fim_acao).</summary>
        public int actionEnd;
        /// <summary>Início da fase ativa; negativo quando a ação não tem fase ativa.</summary>
        public int activeStart = -1;
        /// <summary>Fim da fase ativa, inclusivo.</summary>
        public int activeEnd = -1;
        /// <summary>Janelas, em qualquer ordem.</summary>
        public FrameWindowData[] windows = Array.Empty<FrameWindowData>();
        /// <summary>categoria da ação.</summary>
        public ActionCategory category;
        /// <summary>prioridade_forcada (reações).</summary>
        public int forcedPriority;
        /// <summary>imbloqueavel.</summary>
        public bool unblockable;
        /// <summary>parryavel.</summary>
        public bool parryable;
    }

    /// <summary>Janela da ficha: início e fim inclusivos e o dado do tipo.</summary>
    [Serializable]
    public sealed class FrameWindowData
    {
        /// <summary>Tipo.</summary>
        public WindowKind kind;
        /// <summary>Início, inclusivo.</summary>
        public int start;
        /// <summary>Fim, inclusivo.</summary>
        public int end;
        /// <summary>golpe: ID da forma de acerto (dono 12/22).</summary>
        public string strikeShapeId = string.Empty;
        /// <summary>cancelamento_combo e cancelamento_defesa: categorias aceitas.</summary>
        public ActionCategory[] categories = Array.Empty<ActionCategory>();
        /// <summary>cancelamento_combo: ligações (categoria pedida → ação de destino).</summary>
        public ComboLinkData[] links = Array.Empty<ComboLinkData>();
        /// <summary>super_armor: nível.</summary>
        public int superArmorLevel;
        /// <summary>giro: velocidade máxima, graus por segundo de ação.</summary>
        public float turnSpeed;
        /// <summary>sinal: tipo.</summary>
        public SignalType signal;
        /// <summary>mobilidade: multiplicador da velocidade de locomoção, 0–1.</summary>
        public float mobilitySpeed = 1f;
    }

    /// <summary>Ligação de combo autorada por ID textual.</summary>
    [Serializable]
    public sealed class ComboLinkData
    {
        /// <summary>Categoria pedida.</summary>
        public ActionCategory category;
        /// <summary>ID textual da ação de destino (ex.: <c>acao.guerreiro.fraco_2</c>).</summary>
        public string targetActionId = string.Empty;
    }
}
