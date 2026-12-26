namespace Realm.Foundation.Bootstrap
{
    /// <summary>Origem de um pedido independente, como <c>clock.RequestPause(PauseReason.Menu)</c>.</summary>
    public enum PauseReason
    {
        /// <summary>Menu de pausa.</summary>
        Menu,
        /// <summary>Menu dentro do jogo.</summary>
        GameMenu,
        /// <summary>Janela sem foco.</summary>
        Focus,
        /// <summary>Controle desconectado.</summary>
        ControllerDisconnected,
        /// <summary>Depuração com suporte a passo manual.</summary>
        Debug
    }
}
