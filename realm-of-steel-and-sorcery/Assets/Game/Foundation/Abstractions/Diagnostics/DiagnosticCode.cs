namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Código de um diagnóstico relatado a <see cref="IDiagnosticSink"/> (ADR-008; ADR-001 cita <c>HitBatchFull</c>).
    /// </summary>
    /// <remarks>Uso: <c>sink.Report(code, actor, detail)</c>.</remarks>
    public enum DiagnosticCode
    {
        // demais valores: story do épico bootstrap

        /// <summary>
        /// Canal fundido (<c>MergingStepEventChannel</c>, estrutura-004): a chave do evento tem slot negativo ou
        /// ≥ atores do canal; o evento foi descartado. <c>detail</c> = slot recebido.
        /// </summary>
        EventKeySlotOutOfRange = 1,

        /// <summary>
        /// Canal fundido (<c>MergingStepEventChannel</c>, estrutura-004): a chave do evento tem índice negativo ou
        /// ≥ chaves por ator do canal; o evento foi descartado. <c>detail</c> = índice recebido.
        /// </summary>
        EventKeyIndexOutOfRange = 2,

        /// <summary>
        /// Canal de eventos de passo com <c>OverflowPolicy.DropNewest</c> (estrutura-005): o lote estava cheio e o
        /// evento novo foi descartado. Defeito de capacidade a corrigir nos dados (ADR-008 §5).
        /// <c>detail</c> = capacidade do lote.
        /// </summary>
        EventChannelOverflow = 3,

        /// <summary>
        /// Canal de eventos de passo (estrutura-006): <c>Subscribe</c> chamado depois de <c>Seal()</c>, fora da
        /// composição; a inscrição foi recusada e o token devolvido é <c>default</c> (ADR-008 §5).
        /// <c>detail</c> = assinantes inscritos no momento da recusa.
        /// </summary>
        SubscribeAfterSeal = 4,

        /// <summary>Registro de atores: SpawnQueueFull.</summary>
        SpawnQueueFull = 5,

        /// <summary>Registro de atores: ReleaseInvalid.</summary>
        ReleaseInvalid = 6,

        /// <summary>Registro de atores: ReleaseEnvironment.</summary>
        ReleaseEnvironment = 7,

        /// <summary>Registro de atores: SpawnMissingSink.</summary>
        SpawnMissingSink = 8,

        /// <summary>Registro de atores: SpawnInvalidKind.</summary>
        SpawnInvalidKind = 9,

        /// <summary>Registro de atores: SpawnRefusedPlayerSlotTaken.</summary>
        SpawnRefusedPlayerSlotTaken = 10,

        /// <summary>Registro de atores: SpawnRefusedMaxActors.</summary>
        SpawnRefusedMaxActors = 11,

        /// <summary>Composição encerrada na primeira aplicação.</summary>
        ParticipantRegistrationClosed = 12,

        /// <summary>O slot atingiu a geração máxima e não pode ser reutilizado.</summary>
        GenerationExhausted = 13,

        /// <summary>Transição inválida ou preterida na resolução.</summary>
        TransitionRejected = 14,

        /// <summary>Pausa recusada fora da partida.</summary>
        PauseRejected = 15,

        /// <summary>Capacidade da fila de transições atingida.</summary>
        TransitionQueueFull = 16,

        /// <summary>Excesso de passos descartado ao atingir o teto do quadro.</summary>
        StepsClipped = 17,

        /// <summary>Passo manual de debug recusado: fora de Jogando ou com pausa que não é só de debug.</summary>
        SingleStepRejected = 18,

        /// <summary>Carga pendente substituída ou descartada durante Carregando.</summary>
        PendingLoadDiscarded = 19,

        /// <summary>Instalador de dev tentou publicar um tipo que o runtime já registra.</summary>
        DevPublishRejected = 20,

        /// <summary>Instalador de dev lançou exceção; o jogo segue sem ele.</summary>
        DevInstallerFailed = 21,

        /// <summary>Ligação de combo da ficha aponta para ação inexistente; omitida (detail = handle da ação).</summary>
        FrameDataLinkUnresolved = 22,

        /// <summary>Comando de dev com nome repetido; o primeiro registro continua valendo.</summary>
        DevCommandRejected = 23,

        /// <summary>Definição do Input ausente do catálogo (detail = handle pedido); sem constante de reserva.</summary>
        InputDefinitionMissing = 24,

        /// <summary>Anel de bordas do Input cheio: a borda mais velha foi descartada (detail = índice da ação).</summary>
        InputEdgeOverflow = 25,

        /// <summary>Ajuste do Input degenerado, como 1 − zona_morta − zona_externa ≤ 0; a intenção sai nula.</summary>
        InputTuningInvalid = 26,
    }
}
