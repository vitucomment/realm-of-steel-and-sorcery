using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Actors
{
    /// <summary>
    /// Registro de atores de uma arena (ADR-009 §1): atribui <see cref="ActorId"/> (Slot, Generation), com o
    /// slot 0 reservado ao ambiente desde a construção e o slot 1 ao jogador. Inimigos e chefes ocupam do
    /// slot 2 em diante, até <c>max_atores</c> (que inclui o 0). C# puro, sem estado estático.
    /// </summary>
    /// <remarks>
    /// <para>Só para uma thread: a simulação chama tudo da thread principal, sem trava.</para>
    /// <para>Pedidos feitos por um sink ficam para a aplicação seguinte. Sinks não devem lançar.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var registry = new ActorRegistry(limits.MaxActors, diagnostics);       // slot 0 = ambiente, já vivo
    /// registry.RequestSpawn(new SpawnRequest(ActorKind.Player, archetype, FactionId.Player, sink));
    /// registry.ApplyPending();                                  // início do passo ou LateUpdate
    /// foreach (int slot in registry.ActiveSlots) { ActorId id = registry.FromSlot(slot); }
    /// </code>
    /// </example>
    public sealed class ActorRegistry : IActorRegistry, IFactionQuery, IActorQueue
    {
        /// <summary>Slot do ambiente, o atacante 0 do ADR-001.</summary>
        public const int EnvironmentSlot = 0;

        /// <summary>Slot reservado ao jogador.</summary>
        public const int PlayerSlot = 1;

        /// <summary>Primeiro slot de inimigos e chefes.</summary>
        public const int FirstNonPlayerSlot = 2;

        private readonly int _maxActors;
        private readonly bool[] _occupied;
        private readonly int[] _generations;
        private readonly ActorGenerationStore _store;
        private readonly FactionId[] _factions;
        private readonly List<IActorLifecycleParticipant> _participants = new List<IActorLifecycleParticipant>();
        private bool _compositionClosed;
        private readonly DefHandle[] _archetypes;
        private readonly IDiagnosticSink _diagnostics;
        private readonly ActorKind[] _kinds;
        private readonly int[] _activeSlots;
        private int _activeCount;

        private sealed class Batch
        {
            internal readonly ActorId[] Releases;
            internal readonly bool[] Marked;
            internal readonly (SpawnTicket Ticket, SpawnRequest Request)[] Spawns;
            internal int ReleaseCount;
            internal int SpawnCount;

            internal Batch(int capacity)
            {
                Releases = new ActorId[capacity];
                Marked = new bool[capacity];
                // A segunda metade guarda apenas os resultados das recusas por fila cheia.
                Spawns = new (SpawnTicket, SpawnRequest)[checked(capacity * 2)];
            }
        }

        private Batch _pending;
        private Batch _spare;
        private bool _applying;
        private int _lastTicket;

        /// <summary>Cria o registro com o ambiente já vivo no slot 0, com geração 1, fora da fila.</summary>
        /// <param name="maxActors">
        /// <c>max_atores</c> da arena (<see cref="IArenaLimits.MaxActors"/>), incluindo o slot 0; mínimo 2
        /// (ambiente e jogador).
        /// </param>
        /// <param name="diagnostics">Destino obrigatório de recusas e liberações inválidas.</param>
        /// <exception cref="ArgumentOutOfRangeException">Se <paramref name="maxActors"/> for menor que 2.</exception>
        /// <example><code>var registry = new ActorRegistry(limits.MaxActors, diagnostics);</code></example>
        public ActorRegistry(int maxActors, IDiagnosticSink diagnostics)
            : this(maxActors, diagnostics, new ActorGenerationStore()) { }

        /// <summary>Reutiliza os contadores do contexto persistente, inclusive no slot do ambiente.</summary>
        /// <exception cref="InvalidOperationException">O ambiente esgotou as gerações disponíveis.</exception>
        /// <example><code>var registry = new ActorRegistry(limits.MaxActors, diagnostics, store);</code></example>
        public ActorRegistry(int maxActors, IDiagnosticSink diagnostics, ActorGenerationStore generations)
        {
            if (maxActors < FirstNonPlayerSlot)
                throw new ArgumentOutOfRangeException(nameof(maxActors), maxActors,
                    "max_atores inclui o ambiente e o jogador; precisa ser pelo menos 2.");

            _maxActors = maxActors;
            _occupied = new bool[maxActors];
            _store = generations ?? throw new ArgumentNullException(nameof(generations));
            _generations = new int[maxActors];
            _factions = new FactionId[maxActors];
            _diagnostics = diagnostics ?? throw new ArgumentNullException(nameof(diagnostics));
            _archetypes = new DefHandle[maxActors];
            _kinds = new ActorKind[maxActors];
            _activeSlots = new int[maxActors];
            _pending = new Batch(maxActors);
            _spare = new Batch(maxActors);

            // Geração ≥ 1: default(ActorId) = (0, 0) nunca é o ambiente (estrutura/001).
            _occupied[EnvironmentSlot] = true;
            _store.EnsureCapacity(maxActors);
            if (!AdvanceGeneration(EnvironmentSlot))
                throw new InvalidOperationException("Gerações esgotadas para o ambiente.");
            _factions[EnvironmentSlot] = FactionId.Neutral;
            _kinds[EnvironmentSlot] = ActorKind.Environment;
            RebuildActiveSlots();
        }

        /// <inheritdoc/>
        public ReadOnlySpan<int> ActiveSlots => new ReadOnlySpan<int>(_activeSlots, 0, _activeCount);

        /// <inheritdoc/>
        public bool IsAlive(ActorId actor)
        {
            int slot = actor.Slot;
            return (uint)slot < (uint)_maxActors && _occupied[slot] && _generations[slot] == actor.Generation;
        }

        /// <inheritdoc/>
        public ActorKind GetKind(ActorId actor) =>
            IsAlive(actor) ? _kinds[actor.Slot] : ActorKind.None;

        /// <inheritdoc/>
        public FactionId GetFaction(ActorId actor) =>
            IsAlive(actor) ? _factions[actor.Slot] : FactionId.Neutral;

        private bool AdvanceGeneration(int slot)
        {
            if (_store.TryAdvance(slot, out _generations[slot])) return true;
            _diagnostics.Report(ActorDiagnostics.GenerationExhausted, ActorId.None, slot);
            return false;
        }

        /// <summary>Inscreve na ordem da composição até a primeira aplicação, mesmo vazia.</summary>
        /// <example><code>registry.RegisterParticipant(attributes);</code></example>
        public void RegisterParticipant(IActorLifecycleParticipant participant)
        {
            if (participant == null) throw new ArgumentNullException(nameof(participant));
            if (_compositionClosed)
            {
                _diagnostics.Report(ActorDiagnostics.ParticipantRegistrationClosed, ActorId.None, _participants.Count);
                return;
            }
            _participants.Add(participant);
        }

        /// <inheritdoc/>
        /// <remarks>Slot livre ou fora de <c>[0, max_atores)</c> devolve <see cref="ActorId.None"/>.</remarks>
        public ActorId FromSlot(int slot)
        {
            if ((uint)slot >= (uint)_maxActors || !_occupied[slot])
                return ActorId.None;
            return new ActorId(slot, _generations[slot]);
        }

        /// <inheritdoc/>
        /// <remarks>Fila cheia gera diagnóstico imediato. Há espaço para mais max_atores
        /// recusas diferidas por lote. Esgotada essa reserva, o sink recebe a recusa
        /// imediatamente, antes do retorno, sem alocar ou perder o ticket.</remarks>
        public SpawnTicket RequestSpawn(in SpawnRequest request)
        {
            var ticket = new SpawnTicket(checked(++_lastTicket));
            if (_pending.SpawnCount == _pending.Spawns.Length)
            {
                _diagnostics.Report(ActorDiagnostics.SpawnQueueFull, ActorId.None, ticket.Value);
                request.Sink?.OnSpawnResolved(ticket, ActorId.None);
                return ticket;
            }

            int index = _pending.SpawnCount++;
            _pending.Spawns[index] = (ticket, request);
            if (index >= _maxActors)
                _diagnostics.Report(ActorDiagnostics.SpawnQueueFull, ActorId.None, ticket.Value);
            return ticket;
        }

        /// <inheritdoc/>
        public void RequestRelease(ActorId actor)
        {
            if (!IsAlive(actor) || _pending.Marked[actor.Slot] || (_applying && _spare.Marked[actor.Slot]))
                _diagnostics.Report(ActorDiagnostics.ReleaseInvalid, actor, actor.Slot);
            else if (actor.Slot == EnvironmentSlot)
                _diagnostics.Report(ActorDiagnostics.ReleaseEnvironment, actor, actor.Slot);
            else
            {
                _pending.Marked[actor.Slot] = true;
                _pending.Releases[_pending.ReleaseCount++] = actor;
            }
        }

        /// <summary>Libera antes de nascer. Cada grupo segue a ordem de solicitação.</summary>
        /// <example><code>registry.ApplyPending(); // início do passo ou LateUpdate sem passo</code></example>
        public void ApplyPending()
        {
            if (_applying) throw new InvalidOperationException("Aplicação recursiva da fila.");
            _compositionClosed = true;
            if (_pending.ReleaseCount == 0 && _pending.SpawnCount == 0) return;

            Batch batch = _pending;
            _pending = _spare;
            _spare = batch;
            _applying = true;
            try
            {
                ExceptionDispatchInfo firstFailure = null;
                for (int i = 0; i < batch.ReleaseCount; i++)
                {
                    int slot = batch.Releases[i].Slot;
                    NotifyParticipants(batch.Releases[i], false, ref firstFailure);
                    batch.Marked[slot] = false;
                    _factions[slot] = FactionId.Neutral;
                    _occupied[slot] = false;
                    _archetypes[slot] = default;
                    // O próximo participante já precisa enxergar a saída deste ator.
                    RebuildActiveSlots();
                }

                for (int i = 0; i < batch.SpawnCount; i++)
                {
                    var (ticket, request) = batch.Spawns[i];
                    ActorId result = i >= _maxActors ? ActorId.None : Spawn(request, ticket);
                    if (result != ActorId.None) NotifyParticipants(result, true, ref firstFailure);
                    try
                    {
                        request.Sink?.OnSpawnResolved(ticket, result);
                    }
                    catch (Exception error)
                    {
                        // O erro do consumidor não cancela os tickets seguintes.
                        firstFailure ??= ExceptionDispatchInfo.Capture(error);
                    }
                }
                firstFailure?.Throw();
            }
            finally
            {
                Array.Clear(batch.Spawns, 0, batch.SpawnCount);
                batch.SpawnCount = batch.ReleaseCount = 0;
                _applying = false;
            }
        }

        private void NotifyParticipants(ActorId actor, bool spawning, ref ExceptionDispatchInfo failure)
        {
            for (int i = 0; i < _participants.Count; i++)
            {
                try
                {
                    if (spawning)
                        _participants[i].OnSpawned(actor, _kinds[actor.Slot], _archetypes[actor.Slot]);
                    else
                        _participants[_participants.Count - 1 - i].OnReleased(actor);
                }
                catch (Exception error)
                {
                    failure ??= ExceptionDispatchInfo.Capture(error);
                }
            }
        }

        private ActorId Spawn(in SpawnRequest request, SpawnTicket ticket)
        {
            DiagnosticCode refusal;
            if (request.Sink == null)
                refusal = ActorDiagnostics.SpawnMissingSink;
            else
            {
                int slot = FindSlotFor(request.Kind);
                if (slot >= 0)
                {
                    if (!AdvanceGeneration(slot)) return ActorId.None;
                    _factions[slot] = request.Faction;
                    _kinds[slot] = request.Kind;
                    _archetypes[slot] = request.Archetype;
                    _occupied[slot] = true;
                    RebuildActiveSlots();
                    return new ActorId(slot, _generations[slot]);
                }

                switch (request.Kind)
                {
                    case ActorKind.Player: refusal = ActorDiagnostics.SpawnRefusedPlayerSlotTaken; break;
                    case ActorKind.Enemy:
                    case ActorKind.Boss: refusal = ActorDiagnostics.SpawnRefusedMaxActors; break;
                    default: refusal = ActorDiagnostics.SpawnInvalidKind; break;
                }
            }
            _diagnostics.Report(refusal, ActorId.None, ticket.Value);
            return ActorId.None;
        }

        private int FindSlotFor(ActorKind kind)
        {
            switch (kind)
            {
                case ActorKind.Player:
                    return _occupied[PlayerSlot] ? -1 : PlayerSlot;
                case ActorKind.Enemy:
                case ActorKind.Boss:
                    for (int slot = FirstNonPlayerSlot; slot < _maxActors; slot++)
                    {
                        if (!_occupied[slot])
                            return slot;
                    }
                    return -1;
                default:
                    return -1; // Environment só existe no slot 0, criado na construção
            }
        }

        private void RebuildActiveSlots()
        {
            _activeCount = 0;
            for (int slot = 0; slot < _maxActors; slot++)
            {
                if (_occupied[slot])
                    _activeSlots[_activeCount++] = slot;
            }
        }
    }
}
