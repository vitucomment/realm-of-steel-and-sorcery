using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Pedido de nascimento de ator (ADR-009; leva o <see cref="ISpawnResultSink"/> e a facção, decisão 22).
    /// Imutável; o registro o copia para a fila e solta a referência ao sink depois de aplicá-lo.
    /// </summary>
    /// <example>
    /// <code>
    /// var request = new SpawnRequest(ActorKind.Enemy, archetype, FactionId.Enemy, sink: this);
    /// SpawnTicket ticket = registry.RequestSpawn(in request);
    /// </code>
    /// </example>
    public readonly struct SpawnRequest
    {
        /// <summary>Tipo do ator. <c>Environment</c> não é pedido: o registro cria o ambiente na construção.</summary>
        public readonly ActorKind Kind;

        /// <summary>Arquétipo do ator, repassado a <see cref="IActorLifecycleParticipant.OnSpawned"/>.</summary>
        public readonly DefHandle Archetype;

        /// <summary>Facção do ator, guardada por slot para <see cref="IFactionQuery"/> (decisão 22).</summary>
        public readonly FactionId Faction;

        /// <summary>Recebe o resultado quando a fila é aplicada; pré-alocado, nunca uma lambda com captura.</summary>
        public readonly ISpawnResultSink Sink;

        /// <summary>Cria um pedido.</summary>
        /// <param name="kind">Tipo do ator.</param>
        /// <param name="archetype">Arquétipo do ator.</param>
        /// <param name="faction">Facção do ator.</param>
        /// <param name="sink">Destino obrigatório. Sem ele, o registro recusa o pedido com diagnóstico.</param>
        public SpawnRequest(ActorKind kind, DefHandle archetype, FactionId faction, ISpawnResultSink sink)
        {
            Kind = kind;
            Archetype = archetype;
            Faction = faction;
            Sink = sink;
        }
    }
}
