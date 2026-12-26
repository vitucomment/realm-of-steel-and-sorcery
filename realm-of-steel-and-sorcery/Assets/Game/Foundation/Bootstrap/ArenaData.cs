using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Uma entrada da lista de nascimento da arena (decisão 15 do lote do TD).</summary>
    public readonly struct SpawnEntry
    {
        /// <summary>Arquétipo do ator.</summary>
        public readonly DefHandle Archetype;

        /// <summary>Tipo do ator.</summary>
        public readonly ActorKind Kind;

        /// <summary>Ponto de nascimento, em coordenadas da cena.</summary>
        public readonly Vector3 Point;

        /// <summary>Cria a entrada. Ex.: <c>new SpawnEntry(handle, ActorKind.Player, Vector3.zero)</c>.</summary>
        public SpawnEntry(DefHandle archetype, ActorKind kind, Vector3 point)
        {
            Archetype = archetype;
            Kind = kind;
            Point = point;
        }
    }

    /// <summary>
    /// Dados de runtime da arena (decisão 15): limites e lista de nascimento. O tipo de definição
    /// (<c>ArenaDefinition</c>, prefixo <c>arena</c>) que o produz fica para o catálogo; até lá, fixtures o montam.
    /// A ordem de <see cref="SpawnList"/> decide os slots, nunca a hierarquia da cena.
    /// </summary>
    public sealed class ArenaData : IArenaLimits
    {
        private readonly SpawnEntry[] _spawnList;

        /// <summary>Cria os dados. A lista é copiada.</summary>
        public ArenaData(int maxActors, SpawnEntry[] spawnList, int maxActiveHitWindows, int maxTargets)
        {
            if (maxActors < 2) throw new ArgumentOutOfRangeException(nameof(maxActors));
            _spawnList = (SpawnEntry[])(spawnList ?? throw new ArgumentNullException(nameof(spawnList))).Clone();
            MaxActors = maxActors;
            MaxActiveHitWindows = maxActiveHitWindows;
            MaxTargets = maxTargets;
        }

        /// <inheritdoc/>
        public int MaxActors { get; }

        /// <inheritdoc/>
        public int MaxActiveHitWindows { get; }

        /// <inheritdoc/>
        public int MaxTargets { get; }

        /// <summary>Lista de nascimento, na ordem que decide os slots.</summary>
        public ReadOnlySpan<SpawnEntry> SpawnList => _spawnList;
    }
}
