using System;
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
    /// <para>Estado da story atores/001: <see cref="RequestSpawn"/> e <see cref="ApplyPending"/> são o mínimo
    /// para pôr Player, Enemy e Boss nos slots. Menor slot livre e geração (002), ordem e reconstrução de
    /// <see cref="ActiveSlots"/> (003), fila com liberações antes de nascimentos (004), sink (005), recusa com
    /// diagnóstico (006) e liberação ficam para as stories seguintes. <see cref="RequestRelease"/> ainda lança
    /// <see cref="NotImplementedException"/>.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var registry = new ActorRegistry(limits.MaxActors);       // slot 0 = ambiente, já vivo
    /// registry.RequestSpawn(new SpawnRequest(ActorKind.Player, archetype, FactionId.Player, sink));
    /// registry.ApplyPending();                                  // início do passo ou LateUpdate
    /// foreach (int slot in registry.ActiveSlots) { ActorId id = registry.FromSlot(slot); }
    /// </code>
    /// </example>
    public sealed class ActorRegistry : IActorRegistry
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
        private readonly ActorKind[] _kinds;
        private readonly int[] _activeSlots;
        private int _activeCount;

        private readonly SpawnRequest[] _pendingSpawns;
        private int _pendingSpawnCount;
        private int _lastTicket;

        /// <summary>Cria o registro com o ambiente já vivo no slot 0, com geração 1, fora da fila.</summary>
        /// <param name="maxActors">
        /// <c>max_atores</c> da arena (<see cref="IArenaLimits.MaxActors"/>), incluindo o slot 0; mínimo 2
        /// (ambiente e jogador).
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">Se <paramref name="maxActors"/> for menor que 2.</exception>
        /// <example><code>var registry = new ActorRegistry(maxActors: 32);</code></example>
        public ActorRegistry(int maxActors)
        {
            if (maxActors < FirstNonPlayerSlot)
                throw new ArgumentOutOfRangeException(nameof(maxActors), maxActors,
                    "max_atores inclui o ambiente e o jogador; precisa ser pelo menos 2.");

            _maxActors = maxActors;
            _occupied = new bool[maxActors];
            _generations = new int[maxActors];
            _kinds = new ActorKind[maxActors];
            _activeSlots = new int[maxActors];
            _pendingSpawns = new SpawnRequest[maxActors];

            // Geração ≥ 1: default(ActorId) = (0, 0) nunca é o ambiente (estrutura/001).
            _occupied[EnvironmentSlot] = true;
            _generations[EnvironmentSlot] = 1;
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
        /// <exception cref="ArgumentException">Se o ator não estiver vivo.</exception>
        public ActorKind GetKind(ActorId actor)
        {
            if (!IsAlive(actor))
                throw new ArgumentException("GetKind só vale para ator vivo (IsAlive).", nameof(actor));
            return _kinds[actor.Slot];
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
        /// <remarks>
        /// Story 001: o pedido só entra na fila; o slot é decidido em <see cref="ApplyPending"/>. Fila cheia
        /// lança <see cref="InvalidOperationException"/> até a story 004 trocar por recusa com diagnóstico.
        /// </remarks>
        public SpawnTicket RequestSpawn(in SpawnRequest request)
        {
            if (_pendingSpawnCount == _pendingSpawns.Length)
                throw new InvalidOperationException("Fila de nascimentos cheia (recusa com diagnóstico: story 004).");
            _pendingSpawns[_pendingSpawnCount++] = request;
            return new SpawnTicket(++_lastTicket);
        }

        /// <inheritdoc/>
        /// <exception cref="NotImplementedException">Sempre, até a story atores/004.</exception>
        public void RequestRelease(ActorId actor) =>
            throw new NotImplementedException("RequestRelease: story atores/004.");

        /// <summary>
        /// Aplica os nascimentos pendentes, na ordem dos pedidos: <c>Player</c> vai para o slot 1 e
        /// <c>Enemy</c>/<c>Boss</c> para o primeiro slot livre a partir do 2. Um <c>Player</c> com o slot 1
        /// ocupado, um pedido de <c>Environment</c> ou um pedido sem slot livre não ocupam slot.
        /// </summary>
        /// <remarks>Chamado pelo dono do passo: no início do passo ou no <c>LateUpdate</c> sem passo (ADR-009 §1).</remarks>
        /// <example><code>registry.ApplyPending(); // antes da etapa 1</code></example>
        public void ApplyPending()
        {
            for (int i = 0; i < _pendingSpawnCount; i++)
            {
                int slot = FindSlotFor(_pendingSpawns[i].Kind);
                if (slot >= 0)
                {
                    _occupied[slot] = true;
                    _generations[slot]++;
                    _kinds[slot] = _pendingSpawns[i].Kind;
                }
                _pendingSpawns[i] = default; // solta a referência ao sink
            }
            _pendingSpawnCount = 0;
            RebuildActiveSlots();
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
