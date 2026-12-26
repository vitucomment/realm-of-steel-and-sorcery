using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Tests.EditMode.Core.Damage.Fakes
{
    /// <summary>Árbitro falso: só a invencibilidade por alvo é configurável; grava as consultas.</summary>
    internal sealed class FakeArbiter : IActionArbiter
    {
        internal readonly HashSet<ActorId> Invulnerable = new HashSet<ActorId>();
        internal readonly List<ActorId> InvulnerableQueries = new List<ActorId>();
        internal readonly Dictionary<ActorId, CombatState> States = new Dictionary<ActorId, CombatState>();

        public bool IsInvulnerable(ActorId actor)
        {
            InvulnerableQueries.Add(actor);
            return Invulnerable.Contains(actor);
        }

        public CombatState GetState(ActorId actor) => States.TryGetValue(actor, out CombatState s) ? s : CombatState.Free;
        public ActionId GetCurrentAction(ActorId actor) => default;
        public int GetReferenceFrame(ActorId actor) => 0;
        public bool IsWindowActive(ActorId actor, WindowKind kind) => false;
        public int GetSuperArmorLevel(ActorId actor) => 0;
        public float GetTurnLimit(ActorId actor) => 0f;
        public bool HasMobility(ActorId actor) => false;
        public float GetMobilitySpeed(ActorId actor) => 0f;
        public ActionPhase GetPhase(ActorId actor) => default;
        public bool WouldAccept(ActorId actor, in ActionRequest request) => false;
        public int FramesUntilWindowAccepting(ActorId actor, in ActionRequest request) => -1;
    }
}
