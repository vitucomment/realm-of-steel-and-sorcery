namespace Realm.Foundation.Bootstrap
{
    /// <summary>Estado global. Ex.: <c>state.Current == GameStateId.Playing</c>. A pausa é um modificador.</summary>
    public enum GameStateId
    {
        /// <summary>Inicialização dos serviços.</summary>
        Initializing,
        /// <summary>Transição de cena em curso.</summary>
        Loading,
        /// <summary>Arena ativa.</summary>
        Playing,
        /// <summary>Fim da tentativa por morte do jogador.</summary>
        Defeat,
        /// <summary>Encerramento definitivo.</summary>
        ShuttingDown,
        /// <summary>Falha de inicialização ou carga.</summary>
        Error,
        /// <summary>Reservado ao menu do Vertical Slice.</summary>
        MainMenu
    }
}
