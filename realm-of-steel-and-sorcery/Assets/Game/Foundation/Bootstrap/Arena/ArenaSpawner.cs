using System;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Actors;
using Realm.Shared;
using UnityEngine;

namespace Realm.Foundation.Bootstrap.Arena
{
    /// <summary>
    /// População inicial da arena (ADR-009 §1, Implementation Guideline 4). Com os serviços da cena prontos,
    /// emite um RequestSpawn por entrada de <see cref="ArenaData.SpawnList"/>, na ordem da lista, sem esperar
    /// prefabs, e aplica a fila num passo 0 explícito: os slots saem da lista, nunca da ordem de término das
    /// cargas nem da hierarquia. Fica pronto (prontidão, GDD 59 regra 13) quando os prefabs terminam, e só
    /// então a carga libera o primeiro Tick.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ArenaSpawner : MonoBehaviour, ISceneContextListener, IReadinessParticipant, ISpawnResultSink
    {
        private IArchetypeLoad[] _loads = Array.Empty<IArchetypeLoad>();
        private ActorId[] _actors = Array.Empty<ActorId>();
        private long _firstTicket;
        private bool _populated;

        /// <inheritdoc/>
        public string ParticipantName => "ArenaSpawner";

        /// <summary>O passo 0 já foi aplicado.</summary>
        public bool Populated => _populated;

        /// <inheritdoc/>
        public bool IsReady
        {
            get
            {
                if (!_populated) return false;
                for (int i = 0; i < _loads.Length; i++)
                    if (!_loads[i].IsDone) return false;
                return true;
            }
        }

        /// <summary>Ator da entrada <paramref name="index"/> da lista, ou <c>ActorId.None</c>.</summary>
        public ActorId ActorOf(int index) => (uint)index < (uint)_actors.Length ? _actors[index] : ActorId.None;

        /// <inheritdoc/>
        public void OnContextBound(IServiceResolver services)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            Populate(services.Resolve<ArenaData>(), services.Resolve<IArchetypeSource>(), services.Resolve<ActorRegistry>());
        }

        /// <summary>Pedidos na ordem da lista, cargas em paralelo, depois o passo 0. Uma vez por cena.</summary>
        internal void Populate(ArenaData arena, IArchetypeSource source, ActorRegistry registry)
        {
            if (_populated) throw new InvalidOperationException("População inicial aplicada duas vezes.");
            if (arena == null) throw new ArgumentNullException(nameof(arena));
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (registry == null) throw new ArgumentNullException(nameof(registry));

            ReadOnlySpan<SpawnEntry> list = arena.SpawnList;
            _actors = new ActorId[list.Length];
            _loads = new IArchetypeLoad[list.Length];
            for (int i = 0; i < list.Length; i++)
            {
                SpawnEntry entry = list[i];
                var request = new SpawnRequest(entry.Kind, entry.Archetype, source.FactionOf(entry.Archetype), this);
                SpawnTicket ticket = registry.RequestSpawn(request);
                if (i == 0) _firstTicket = ticket.Value;
                _actors[i] = ActorId.None;
            }
            for (int i = 0; i < list.Length; i++)
                _loads[i] = source.Load(list[i].Archetype) ?? throw new InvalidOperationException("Carga nula: " + list[i].Archetype);

            registry.ApplyPending(); // passo 0
            _populated = true;
        }

        /// <inheritdoc/>
        public void OnSpawnResolved(SpawnTicket ticket, ActorId actor)
        {
            long index = ticket.Value - _firstTicket;
            if (index >= 0 && index < _actors.Length) _actors[index] = actor;
        }
    }
}
