namespace Realm.Foundation.Bootstrap
{
    /// <summary>Causa da transição. Ex.: <c>new TransitionRequest(TransitionReason.PlayerDeath)</c>.</summary>
    public enum TransitionReason : byte
    {
        /// <summary>Pedido vazio, inválido.</summary>
        None,
        /// <summary>Serviços instalados, iniciar carga de entrada.</summary>
        ServicesReady,
        /// <summary>Cena de jogo pronta.</summary>
        LoadComplete,
        /// <summary>Carregar ou recarregar cena por pedido externo.</summary>
        LoadScene,
        /// <summary>Morte do jogador.</summary>
        PlayerDeath,
        /// <summary>Falha de serviço ou de carga.</summary>
        Failure,
        /// <summary>Fechar a aplicação.</summary>
        Quit
    }

    /// <summary>Pedido imutável. Ex.: <c>state.RequestTransition(new TransitionRequest(TransitionReason.Quit));</c></summary>
    public readonly struct TransitionRequest
    {
        /// <summary>Cria um pedido. Ex.: <c>new TransitionRequest(TransitionReason.LoadScene)</c>.</summary>
        public TransitionRequest(TransitionReason reason) : this(reason, null) { }

        /// <summary>Cria um pedido com cena. Ex.: <c>new TransitionRequest(TransitionReason.LoadScene, "Arena")</c>.</summary>
        public TransitionRequest(TransitionReason reason, string scene)
        {
            Reason = reason;
            Scene = scene;
        }

        /// <summary>Pedido de carga. Ex.: <c>state.RequestTransition(TransitionRequest.Load("Arena"));</c></summary>
        public static TransitionRequest Load(string scene) => new TransitionRequest(TransitionReason.LoadScene, scene);

        /// <summary>Pedido de falha com mensagem. Ex.: <c>TransitionRequest.Fail("Falha ao iniciar: Catalogo")</c>.</summary>
        public static TransitionRequest Fail(string message) => new TransitionRequest(TransitionReason.Failure, message);

        /// <summary>Mensagem do pedido de falha (o mesmo campo da cena).</summary>
        public string Message => Reason == TransitionReason.Failure ? Scene : null;

        /// <summary>Cena do pedido de carga; nula nos outros motivos.</summary>
        public string Scene { get; }

        /// <summary>Motivo recebido. Ex.: <c>request.Reason == TransitionReason.Quit</c>.</summary>
        public TransitionReason Reason { get; }

        /// <summary>Destino derivado do motivo. Ex.: <c>request.Target == GameStateId.Loading</c>.</summary>
        public GameStateId Target => Reason switch
        {
            TransitionReason.ServicesReady => GameStateId.Loading,
            TransitionReason.LoadScene => GameStateId.Loading,
            TransitionReason.LoadComplete => GameStateId.Playing,
            TransitionReason.PlayerDeath => GameStateId.Defeat,
            TransitionReason.Failure => GameStateId.Error,
            TransitionReason.Quit => GameStateId.ShuttingDown,
            _ => GameStateId.Initializing
        };

        /// <summary>Detalhe do diagnóstico. Ex.: <c>detail == request.DiagnosticDetail</c> (destino × 256 + motivo).</summary>
        public int DiagnosticDetail => ((int)Target << 8) | (byte)Reason;
    }
}
