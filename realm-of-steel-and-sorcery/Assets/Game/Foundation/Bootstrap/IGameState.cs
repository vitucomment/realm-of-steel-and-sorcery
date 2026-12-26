using System;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Acesso ao estado na thread principal. Ex.: <c>if (state.Current == GameStateId.Playing) Tick();</c></summary>
    public interface IGameState
    {
        /// <summary>Estado resolvido. Ex.: <c>bool loading = state.Current == GameStateId.Loading;</c></summary>
        GameStateId Current { get; }

        /// <summary>Enfileira sem trocar o estado. Ex.: <c>state.RequestTransition(new TransitionRequest(TransitionReason.Quit));</c></summary>
        void RequestTransition(TransitionRequest request);

        /// <summary>Anterior, novo e motivo após resolver pausas. Ex.: <c>state.StateChanged += OnStateChanged;</c></summary>
        event Action<GameStateId, GameStateId, TransitionReason> StateChanged;
    }
}
