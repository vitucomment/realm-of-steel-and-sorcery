using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Actors
{
    /// <summary>Captura os resultados e diagnósticos de um único cenário.</summary>
    internal sealed class ActorTestLog : ISpawnResultSink, IDiagnosticSink
    {
        public readonly List<SpawnTicket> Tickets = new List<SpawnTicket>();
        public readonly List<ActorId> Actors = new List<ActorId>();
        public readonly List<DiagnosticCode> Codes = new List<DiagnosticCode>();

        /// <inheritdoc/>
        public void OnSpawnResolved(SpawnTicket ticket, ActorId actor)
        {
            Tickets.Add(ticket);
            Actors.Add(actor);
        }

        /// <inheritdoc/>
        public void Report(DiagnosticCode code, ActorId actor, int detail) => Codes.Add(code);

        /// <summary>Enfileira com este observador como destino da resposta.</summary>
        public SpawnTicket Spawn(ActorRegistry registry, ActorKind kind = ActorKind.Enemy) =>
            registry.RequestSpawn(new SpawnRequest(kind, new DefHandle(1), FactionId.Enemy, this));
    }
}
