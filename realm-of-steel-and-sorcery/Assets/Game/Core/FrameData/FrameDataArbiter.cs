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

        /// <summary>Slot zerado: Livre, sem ação, buffer e forçados vazios.</summary>
        internal static ArbiterSlot Empty() => new ArbiterSlot { State = CombatState.Free, CurrentAction = ActionId.None };
    }

    /// <summary>
    /// Arbitragem do Frame data (ADR-009): arrays por slot dimensionados com <see cref="IArenaLimits.MaxActors"/>; todo
    /// acesso por <see cref="ActorId"/> confere a geração no registro, e ID velho é ignorado (consultas neutras).
    /// Esta versão cobre o ciclo de vida do slot; a etapa 2, janelas e consultas vêm nas stories seguintes.
    /// </summary>
    internal sealed class FrameDataArbiter : IActionArbiter, IActionRequestSink, IForcedRequestSink, IActorLifecycleParticipant
    {
        private readonly IActorRegistry _registry;
        private readonly ArbiterSlot[] _slots;

        internal FrameDataArbiter(IArenaLimits limits, IActorRegistry registry)
        {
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

        public CombatState GetState(ActorId actor) => Owns(actor) ? _slots[actor.Slot].State : CombatState.Free;

        public ActionId GetCurrentAction(ActorId actor) => Owns(actor) ? _slots[actor.Slot].CurrentAction : ActionId.None;

        public int GetReferenceFrame(ActorId actor) => Owns(actor) ? _slots[actor.Slot].CurFrame : 0;

        // Consultas de janela: neutras até as stories de janelas e intervalos (005 em diante).
        public bool IsWindowActive(ActorId actor, WindowKind kind) => false;
        public bool IsInvulnerable(ActorId actor) => false;
        public int GetSuperArmorLevel(ActorId actor) => 0;
        public float GetTurnLimit(ActorId actor) => 0f;
        public bool HasMobility(ActorId actor) => GetMobilitySpeed(actor) > 0f;
        public float GetMobilitySpeed(ActorId actor) => 0f;
        public ActionPhase GetPhase(ActorId actor) => ActionPhase.None;
        public bool WouldAccept(ActorId actor, in ActionRequest request) => false;
        public int FramesUntilWindowAccepting(ActorId actor, in ActionRequest request) => -1;

        private bool InRange(int slot) => (uint)slot < (uint)_slots.Length;

        private bool Owns(ActorId actor) => InRange(actor.Slot) && _registry.IsAlive(actor);
    }
}
