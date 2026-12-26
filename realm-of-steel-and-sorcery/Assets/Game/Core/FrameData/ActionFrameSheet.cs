using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.FrameData
{
    /// <summary>Janela de runtime: imutável, com o dado do tipo já convertido.</summary>
    public readonly struct FrameWindow
    {
        /// <summary>Tipo.</summary>
        public readonly WindowKind Kind;
        /// <summary>Início, inclusivo.</summary>
        public readonly int Start;
        /// <summary>Fim, inclusivo.</summary>
        public readonly int End;
        /// <summary>Categorias aceitas como bitmask (<see cref="ActionFrameSheet.Bit"/>).</summary>
        public readonly uint Categories;
        /// <summary>Nível de super armor.</summary>
        public readonly int SuperArmorLevel;
        /// <summary>Velocidade de giro.</summary>
        public readonly float TurnSpeed;
        /// <summary>Tipo de sinal.</summary>
        public readonly SignalType Signal;
        /// <summary>Multiplicador de mobilidade.</summary>
        public readonly float MobilitySpeed;
        /// <summary>ID da forma de acerto (golpe).</summary>
        public readonly string StrikeShapeId;
        internal readonly int LinkStart;
        internal readonly int LinkCount;

        internal FrameWindow(WindowKind kind, int start, int end, uint categories, int superArmorLevel, float turnSpeed,
            SignalType signal, float mobilitySpeed, string strikeShapeId, int linkStart, int linkCount)
        {
            Kind = kind;
            Start = start;
            End = end;
            Categories = categories;
            SuperArmorLevel = superArmorLevel;
            TurnSpeed = turnSpeed;
            Signal = signal;
            MobilitySpeed = mobilitySpeed;
            StrikeShapeId = strikeShapeId;
            LinkStart = linkStart;
            LinkCount = linkCount;
        }

        /// <summary>F1: ativa quando <c>Start ≤ frame ≤ End</c>.</summary>
        public bool Contains(int frame) => Start <= frame && frame <= End;

        /// <summary>Verdadeiro quando a janela aceita a categoria.</summary>
        public bool Accepts(ActionCategory category) => (Categories & ActionFrameSheet.Bit(category)) != 0;
    }

    /// <summary>Ligação de combo resolvida.</summary>
    public readonly struct ComboLink
    {
        /// <summary>Categoria pedida.</summary>
        public readonly ActionCategory Category;
        /// <summary>Ação de destino.</summary>
        public readonly ActionId Target;

        /// <summary>Cria a ligação.</summary>
        public ComboLink(ActionCategory category, ActionId target)
        {
            Category = category;
            Target = target;
        }
    }

    /// <summary>
    /// Ficha de quadros de runtime (ADR-009 §2): imutável, montada uma vez a partir do <see cref="ActionFrameData"/>,
    /// sem referência ao DTO. Janelas agrupadas por tipo e ordenadas por início; leitura sem alocação.
    /// </summary>
    public sealed class ActionFrameSheet
    {
        private static readonly int KindCount = Enum.GetValues(typeof(WindowKind)).Length;

        private readonly FrameWindow[] _windows;
        private readonly int[] _kindOffsets;
        private readonly ComboLink[] _links;

        internal ActionFrameSheet(int actionEnd, int activeStart, int activeEnd, ActionCategory category, int forcedPriority,
            bool unblockable, bool parryable, FrameWindow[] windowsByKindThenStart, int[] kindOffsets, ComboLink[] links)
        {
            ActionEnd = actionEnd;
            ActiveStart = activeStart;
            ActiveEnd = activeEnd;
            Category = category;
            ForcedPriority = forcedPriority;
            Unblockable = unblockable;
            Parryable = parryable;
            _windows = windowsByKindThenStart;
            _kindOffsets = kindOffsets;
            _links = links;
        }

        /// <summary>Quantos tipos de janela existem; tamanho de <c>kindOffsets</c> menos um.</summary>
        internal static int Kinds => KindCount;

        /// <summary>Último quadro da ação.</summary>
        public int ActionEnd { get; }
        /// <summary>Início da fase ativa; negativo sem fase ativa.</summary>
        public int ActiveStart { get; }
        /// <summary>Fim da fase ativa.</summary>
        public int ActiveEnd { get; }
        /// <summary>Categoria da ação.</summary>
        public ActionCategory Category { get; }
        /// <summary>Prioridade forçada.</summary>
        public int ForcedPriority { get; }
        /// <summary>Imbloqueável.</summary>
        public bool Unblockable { get; }
        /// <summary>Aparável.</summary>
        public bool Parryable { get; }

        /// <summary>Bit de uma categoria na bitmask.</summary>
        public static uint Bit(ActionCategory category) => 1u << (int)category;

        /// <summary>Janelas do tipo, ordenadas por início (estável); vazio quando não há.</summary>
        public ReadOnlySpan<FrameWindow> Windows(WindowKind kind)
        {
            int k = (int)kind;
            if ((uint)k >= (uint)KindCount) return ReadOnlySpan<FrameWindow>.Empty;
            return new ReadOnlySpan<FrameWindow>(_windows, _kindOffsets[k], _kindOffsets[k + 1] - _kindOffsets[k]);
        }

        /// <summary>Ligações de combo de uma janela.</summary>
        public ReadOnlySpan<ComboLink> Links(in FrameWindow window) =>
            new ReadOnlySpan<ComboLink>(_links, window.LinkStart, window.LinkCount);

        /// <summary>Fase no quadro, pela regra 2 do GDD 5.</summary>
        public ActionPhase PhaseAt(int frame)
        {
            if (frame < 0 || frame > ActionEnd) return ActionPhase.None;
            if (ActiveStart < 0) return ActionPhase.Preparacao;
            if (frame < ActiveStart) return ActionPhase.Preparacao;
            return frame <= ActiveEnd ? ActionPhase.Ativa : ActionPhase.Recuperacao;
        }
    }
}
