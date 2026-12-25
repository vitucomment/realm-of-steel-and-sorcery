using Realm.Foundation.Abstractions;

namespace Realm.Foundation.Actors
{
    /// <summary>Códigos do registro. Uso: <c>code == ActorDiagnostics.SpawnQueueFull</c>.</summary>
    public static class ActorDiagnostics
    {
        /// <summary>Fila cheia ao pedir nascimento.</summary>
        public const DiagnosticCode SpawnQueueFull = DiagnosticCode.SpawnQueueFull;
        /// <summary>Identidade morta, obsoleta ou repetida.</summary>
        public const DiagnosticCode ReleaseInvalid = DiagnosticCode.ReleaseInvalid;
        /// <summary>O ambiente é permanente.</summary>
        public const DiagnosticCode ReleaseEnvironment = DiagnosticCode.ReleaseEnvironment;
        /// <summary>Pedido sem destino de resultado.</summary>
        public const DiagnosticCode SpawnMissingSink = DiagnosticCode.SpawnMissingSink;
        /// <summary>Tipo de ator não pode nascer.</summary>
        public const DiagnosticCode SpawnInvalidKind = DiagnosticCode.SpawnInvalidKind;
        /// <summary>O jogador já ocupa o slot 1.</summary>
        public const DiagnosticCode SpawnRefusedPlayerSlotTaken = DiagnosticCode.SpawnRefusedPlayerSlotTaken;
        /// <summary>Não há slot livre para inimigo ou chefe.</summary>
        public const DiagnosticCode SpawnRefusedMaxActors = DiagnosticCode.SpawnRefusedMaxActors;

        /// <summary>Composição encerrada na primeira aplicação.</summary>
        public const DiagnosticCode ParticipantRegistrationClosed = DiagnosticCode.ParticipantRegistrationClosed;

        /// <summary>O slot atingiu a geração máxima e não pode ser reutilizado.</summary>
        public const DiagnosticCode GenerationExhausted = DiagnosticCode.GenerationExhausted;
    }
}
