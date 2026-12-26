using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.FrameData
{
    /// <summary>Estado de arbitragem de um slot (ADR-009 §2).</summary>
    internal struct ArbiterSlot
    {
        internal CombatState State;
        internal ActionId CurrentAction;
        internal int PrevFrame;
        internal int CurFrame;
        internal VoluntaryRequest Buffer;
        internal ForcedRequest ForcedNext;
        internal ForcedRequest ForcedNow;
        /// <summary>A etapa 2 trocou de ação neste passo; consumido pela leitura dos relógios (prevFrame = −1).</summary>
        internal bool SwitchedThisStep;

        /// <summary>Slot zerado: Livre, sem ação, buffer e forçados vazios.</summary>
        internal static ArbiterSlot Empty() => new ArbiterSlot { State = CombatState.Free, CurrentAction = ActionId.None };
    }

    /// <summary>
    /// Arbitragem do Frame data (ADR-009): arrays por slot dimensionados com <see cref="IArenaLimits.MaxActors"/>; todo
    /// acesso por <see cref="ActorId"/> confere a geração no registro, e ID velho é ignorado (consultas neutras).
    /// Cobre o ciclo de vida do slot, a aceitação em Livre na etapa 2, o fim natural da ação e a leitura dos quadros do
    /// relógio no fim da etapa 3; janelas, cancelamentos e forçados vêm nas stories seguintes.
    /// </summary>
    internal sealed class FrameDataArbiter : IActionArbiter, IActionRequestSink, IForcedRequestSink, IActorLifecycleParticipant, IActionFinishedSink
    {
        private readonly IActorRegistry _registry;
        private readonly IActionCommandSink _commands;
        private readonly IActionSheetTable _sheets;
        private readonly ArbiterSlot[] _slots;

        internal FrameDataArbiter(IArenaLimits limits, IActorRegistry registry, IActionCommandSink commands = null,
            IActionSheetTable sheets = null)
        {
            _commands = commands;
            _sheets = sheets;
            if (limits == null) throw new ArgumentNullException(nameof(limits));
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            if (limits.MaxActors <= 0) throw new ArgumentOutOfRangeException(nameof(limits), "MaxActors precisa ser positivo.");
            _slots = new ArbiterSlot[limits.MaxActors];
            for (int i = 0; i < _slots.Length; i++) _slots[i] = ArbiterSlot.Empty();
        }

        /// <summary>Quantos slots existem.</summary>
        internal int Capacity => _slots.Length;

        /// <summary>Estado do slot, para as etapas do passo e os testes.</summary>
        internal ref ArbiterSlot Slot(int slot) => ref _slots[slot];

        public void OnSpawned(ActorId actor, ActorKind kind, DefHandle archetype)
        {
            if (InRange(actor.Slot)) _slots[actor.Slot] = ArbiterSlot.Empty();
        }

        public void OnReleased(ActorId actor)
        {
            if (InRange(actor.Slot)) _slots[actor.Slot] = ArbiterSlot.Empty();
        }

        public void Request(ActorId actor, in ActionRequest request)
        {
            if (!Owns(actor)) return;
            _slots[actor.Slot].Buffer = new VoluntaryRequest { Request = request, AgeFrames = 0, Valid = true, BornThisStep = true };
        }

        public void RequestForced(ActorId actor, in ForcedRequest request)
        {
            if (!Owns(actor) || request.Kind == ForcedKind.None) return;
            ref ForcedRequest next = ref _slots[actor.Slot].ForcedNext;
            if (request.Kind > next.Kind) next = request;
        }

        /// <summary>
        /// Etapa 2 (ADR-009 §3): ator em Livre com pedido válido no buffer toca a ação no mesmo passo
        /// (<c>PlayAction(ação, isCancel: false)</c>), passa a EmAcao e o buffer é limpo. Só pedidos com ação específica
        /// resolvem por ora; o mapa categoria → ação de entrada é conteúdo de outro épico.
        /// </summary>
        internal void Arbitrate()
        {
            if (_commands == null) return;
            ReadOnlySpan<int> active = _registry.ActiveSlots;
            for (int i = 0; i < active.Length; i++)
            {
                int slot = active[i];
                if (!InRange(slot)) continue;
                ActorId actor = _registry.FromSlot(slot);
                if (!_registry.IsAlive(actor)) continue;
                ref ArbiterSlot s = ref _slots[slot];
                if (s.State != CombatState.Free || !s.Buffer.Valid) continue;
                ActionId action = s.Buffer.Request.Specific;
                if (action == ActionId.None) continue;
                PlayResult result = _commands.PlayAction(actor, action, false);
                s.Buffer = default;
                if (result != PlayResult.Played) continue;
                s.State = CombatState.InAction;
                s.CurrentAction = action;
                s.SwitchedThisStep = true;
            }
        }

        /// <summary>
        /// Fim natural de ações (lote ordenado por <see cref="ActorId"/>, fim da etapa 3): só o da ação corrente devolve o
        /// ator a Livre; o pedido pendente sai na etapa 2 seguinte.
        /// </summary>
        public void OnActionsFinished(ReadOnlySpan<ActionFinished> orderedBatch)
        {
            for (int i = 0; i < orderedBatch.Length; i++)
            {
                ActionFinished finished = orderedBatch[i];
                if (!Owns(finished.ActorId)) continue;
                ref ArbiterSlot s = ref _slots[finished.ActorId.Slot];
                if (s.State != CombatState.InAction || s.CurrentAction != finished.ActionId) continue;
                s.State = CombatState.Free;
                s.CurrentAction = ActionId.None;
            }
        }

        /// <summary>
        /// Fim da etapa 3 (ADR-009 §2 e §5): <c>curFrame</c> = quadro de referência do relógio do ator e
        /// <c>prevFrame</c> = o <c>curFrame</c> anterior, ou −1 se a etapa 2 trocou de ação neste passo. Relógio
        /// congelado dá <c>prevFrame = curFrame</c>. A referência do relógio não é guardada.
        /// </summary>
        internal void ReadClocks(IActionClockProvider clocks)
        {
            if (clocks == null) throw new ArgumentNullException(nameof(clocks));
            ReadOnlySpan<int> active = _registry.ActiveSlots;
            for (int i = 0; i < active.Length; i++)
            {
                int slot = active[i];
                if (!InRange(slot)) continue;
                ActorId actor = _registry.FromSlot(slot);
                if (!_registry.IsAlive(actor)) continue;
                IActionClock clock = clocks.Get(actor);
                if (clock == null) continue;
                ref ArbiterSlot s = ref _slots[slot];
                s.PrevFrame = s.SwitchedThisStep ? -1 : s.CurFrame;
                s.CurFrame = clock.ReferenceFrame;
                s.SwitchedThisStep = false;
            }
        }

        public CombatState GetState(ActorId actor) => Owns(actor) ? _slots[actor.Slot].State : CombatState.Free;

        public ActionId GetCurrentAction(ActorId actor) => Owns(actor) ? _slots[actor.Slot].CurrentAction : ActionId.None;

        public int GetReferenceFrame(ActorId actor) => Owns(actor) ? _slots[actor.Slot].CurFrame : 0;

        /// <summary>
        /// Janela ativa no passo (ADR-009 §5). Janelas de estado usam o intervalo <c>(prevFrame, curFrame]</c>, que pega
        /// janela curta pulada na queda de quadros; relógio congelado vale o ponto <c>curFrame</c>. A janela de golpe é
        /// avaliada por <c>curFrame</c>.
        /// </summary>
        public bool IsWindowActive(ActorId actor, WindowKind kind)
        {
            if (!TryGetSheet(actor, out ActionFrameSheet sheet, out ArbiterSlot s)) return false;
            ReadOnlySpan<FrameWindow> windows = sheet.Windows(kind);
            for (int i = 0; i < windows.Length; i++)
            {
                bool active = kind == WindowKind.Strike
                    ? windows[i].Contains(s.CurFrame)
                    : IntervalActive(windows[i].Start, windows[i].End, s.PrevFrame, s.CurFrame);
                if (active) return true;
            }
            return false;
        }

        /// <summary>Estágio 1 do Dano: invencibilidade pelo mesmo predicado de intervalo.</summary>
        public bool IsInvulnerable(ActorId actor) => IsWindowActive(actor, WindowKind.Invulnerability);

        /// <summary>
        /// Interseção de <c>[start, end]</c> com <c>(prev, cur]</c>; com o relógio parado (<c>cur ≤ prev</c>) vale o ponto
        /// <c>[cur, cur]</c> (emenda do ADR-009 de 2026-12-25).
        /// </summary>
        internal static bool IntervalActive(int start, int end, int prev, int cur) =>
            cur > prev ? start <= cur && end > prev : start <= cur && cur <= end;
        public int GetSuperArmorLevel(ActorId actor) => 0;
        public float GetTurnLimit(ActorId actor) => 0f;
        public bool HasMobility(ActorId actor) => GetMobilitySpeed(actor) > 0f;
        public float GetMobilitySpeed(ActorId actor) => 0f;
        public ActionPhase GetPhase(ActorId actor) => ActionPhase.None;
        public bool WouldAccept(ActorId actor, in ActionRequest request) => false;
        public int FramesUntilWindowAccepting(ActorId actor, in ActionRequest request) => -1;

        private bool TryGetSheet(ActorId actor, out ActionFrameSheet sheet, out ArbiterSlot slot)
        {
            sheet = null;
            slot = default;
            if (_sheets == null || !Owns(actor)) return false;
            slot = _slots[actor.Slot];
            if (slot.CurrentAction == ActionId.None) return false;
            sheet = _sheets.Get(slot.CurrentAction);
            return sheet != null;
        }

        private bool InRange(int slot) => (uint)slot < (uint)_slots.Length;

        private bool Owns(ActorId actor) => InRange(actor.Slot) && _registry.IsAlive(actor);
    }
}
