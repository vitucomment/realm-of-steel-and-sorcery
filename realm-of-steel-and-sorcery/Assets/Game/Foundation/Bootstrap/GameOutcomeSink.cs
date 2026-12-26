using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Adaptador da thread principal. Ex.: <c>IGameOutcomeSink outcome = new GameOutcomeSink(state);</c></summary>
    public sealed class GameOutcomeSink : IGameOutcomeSink
    {
        private readonly IGameState _state;

        /// <summary>Recebe a fila de transições. Ex.: <c>new GameOutcomeSink(state)</c>.</summary>
        public GameOutcomeSink(IGameState state) => _state = state ?? throw new ArgumentNullException(nameof(state));

        /// <summary>Desfecho do jogador já identificado pelo chamador. Ex.: <c>outcome.ReportDefeat();</c></summary>
        public void ReportDefeat() => _state.RequestTransition(new TransitionRequest(TransitionReason.PlayerDeath));

        /// <summary>Filtra o evento genérico antes da liberação do ator. Ex.: <c>outcome.ReportDeath(actor, registry);</c></summary>
        public void ReportDeath(ActorId actor, IActorRegistry registry)
        {
            if (registry == null) throw new ArgumentNullException(nameof(registry));
            if (registry.GetKind(actor) == ActorKind.Player) ReportDefeat();
        }
    }
}
