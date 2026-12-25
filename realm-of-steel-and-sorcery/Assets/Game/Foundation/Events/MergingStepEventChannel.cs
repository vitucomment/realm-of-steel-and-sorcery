using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Events
{
    /// <summary>
    /// Chave de fusão de um evento: (slot do ator, índice da chave dentro do ator). ADR-008 §5.
    /// </summary>
    /// <example><code>var key = new EventKey(actor.Slot, (int)resource);</code></example>
    public readonly struct EventKey
    {
        /// <summary>Slot do ator (<c>ActorId.Slot</c>).</summary>
        public readonly int Slot;

        /// <summary>Índice da chave (recurso ou atributo) dentro do ator.</summary>
        public readonly int Index;

        /// <summary>Cria a chave.</summary>
        /// <param name="slot">Slot do ator.</param>
        /// <param name="index">Índice da chave.</param>
        /// <example><code>var key = new EventKey(2, 1);</code></example>
        public EventKey(int slot, int index)
        {
            Slot = slot;
            Index = index;
        }
    }

    /// <summary>Extrai a chave de fusão de um evento. Não pode alocar.</summary>
    /// <typeparam name="T">Evento.</typeparam>
    /// <param name="evt">Evento.</param>
    /// <returns>Chave (slot, índice).</returns>
    /// <example><code>EventKeySelector&lt;ResourceChanged&gt; keyOf = (in ResourceChanged e) =&gt; new EventKey(e.Actor.Slot, (int)e.Key);</code></example>
    public delegate EventKey EventKeySelector<T>(in T evt) where T : unmanaged;

    /// <summary>
    /// Funde o evento novo no acumulado da mesma chave e devolve o novo acumulado. Não pode alocar.
    /// </summary>
    /// <typeparam name="T">Evento.</typeparam>
    /// <param name="accumulated">Acumulado do lote (o primeiro evento da chave, ou o resultado da fusão anterior).</param>
    /// <param name="incoming">Evento publicado agora.</param>
    /// <returns>Novo acumulado.</returns>
    /// <example><code>EventMerge&lt;ResourceChanged&gt; merge = ResourceChanged.Merge;</code></example>
    public delegate T EventMerge<T>(in T accumulated, in T incoming) where T : unmanaged;

    /// <summary>
    /// Canal de eventos de passo que funde por chave (ADR-008 §5, canais do 58): no lote, eventos de mesma
    /// chave (slot, índice) viram um só, via <see cref="EventMerge{T}"/> chamado na ordem de inserção; a entrega
    /// sai ordenada por (Slot, índice). Herda o buffer duplo, os assinantes e o flush de <see cref="StepEventChannel{T}"/>.
    /// </summary>
    /// <remarks>
    /// <para>Capacidade = atores × chaves por ator. Cada chave ocupa a posição <c>slot * chaves + índice</c>
    /// de um array pré-alocado; um bitset marca as ocupadas. No flush, o gancho
    /// <see cref="StepEventChannel{T}.OnBeforeDeliver"/> percorre o bitset em ordem crescente de posição, que é a
    /// ordem (Slot, índice), e reescreve o lote no lugar. Sem ordenação por comparação e sem alocação.</para>
    /// <para>O lote nunca transborda: no pior caso (todas as chaves de todos os atores) cabem exatamente
    /// <see cref="StepEventChannel{T}.Capacity"/> eventos. Chave fora da faixa é descartada, com um diagnóstico
    /// (<see cref="DiagnosticCode.EventKeySlotOutOfRange"/> ou <see cref="DiagnosticCode.EventKeyIndexOutOfRange"/>)
    /// no <see cref="IDiagnosticSink"/>, sem exceção; <see cref="StepEventChannel{T}.Publish"/> devolve <c>false</c>.</para>
    /// <para>O acumulado zera no flush: lotes seguidos não carregam fusão anterior. O que um assinante publicar
    /// dentro de <c>OnEvents</c> abre o acumulado do lote seguinte.</para>
    /// <para>Thread-safety: não é thread-safe. Use só na thread principal.</para>
    /// </remarks>
    /// <typeparam name="T">Evento não gerenciado do dono do domínio.</typeparam>
    /// <example>
    /// <code>
    /// var channel = new MergingStepEventChannel&lt;ResourceChanged&gt;(
    ///     actors: 64, keysPerActor: ResourceCount,
    ///     keyOf: (in ResourceChanged e) =&gt; new EventKey(e.Actor.Slot, (int)e.Key),
    ///     merge: ResourceChanged.Merge,
    ///     diagnostics: diagnosticSink);
    /// channel.Subscribe(hud);                 // composição
    /// channel.Publish(new ResourceChanged(...)); // passo
    /// channel.Flush();                        // subetapa 6b: um evento por (ator, recurso)
    /// </code>
    /// </example>
    public class MergingStepEventChannel<T> : StepEventChannel<T> where T : unmanaged
    {
        private readonly int _actors;
        private readonly int _keysPerActor;
        private readonly EventKeySelector<T> _keyOf;
        private readonly EventMerge<T> _merge;
        private readonly IDiagnosticSink _diagnostics;
        private readonly T[] _accumulated;
        private readonly ulong[] _occupied;

        /// <summary>Cria o canal com todo o armazenamento pré-alocado.</summary>
        /// <param name="actors">Slots de ator cobertos (slot válido: 0 a <paramref name="actors"/> − 1). Maior que zero.</param>
        /// <param name="keysPerActor">Chaves por ator (índice válido: 0 a <paramref name="keysPerActor"/> − 1). Maior que zero.</param>
        /// <param name="keyOf">Função de chave (slot, índice).</param>
        /// <param name="merge">Função <c>merge(acumulado, novo)</c>.</param>
        /// <param name="diagnostics">Destino dos diagnósticos de chave fora da faixa.</param>
        /// <param name="maxSubscribers">Assinantes que cabem na tabela. Maior que zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">Se <paramref name="actors"/> ou <paramref name="keysPerActor"/>
        /// for menor ou igual a zero, ou se o produto transbordar <c>int</c>.</exception>
        /// <exception cref="ArgumentNullException">Se <paramref name="keyOf"/>, <paramref name="merge"/> ou
        /// <paramref name="diagnostics"/> for nulo.</exception>
        /// <example><code>var ch = new MergingStepEventChannel&lt;AttributeChanged&gt;(64, 12, keyOf, merge, sink);</code></example>
        public MergingStepEventChannel(
            int actors,
            int keysPerActor,
            EventKeySelector<T> keyOf,
            EventMerge<T> merge,
            IDiagnosticSink diagnostics,
            int maxSubscribers = DefaultMaxSubscribers)
            : base(CheckedCapacity(actors, keysPerActor), diagnostics, maxSubscribers)
        {
            _keyOf = keyOf ?? throw new ArgumentNullException(nameof(keyOf));
            _merge = merge ?? throw new ArgumentNullException(nameof(merge));
            _diagnostics = diagnostics ?? throw new ArgumentNullException(nameof(diagnostics));
            _actors = actors;
            _keysPerActor = keysPerActor;
            _accumulated = new T[Capacity];
            _occupied = new ulong[(Capacity + 63) >> 6];
        }

        /// <summary>Slots de ator cobertos.</summary>
        /// <example><code>bool fits = slot &lt; channel.Actors;</code></example>
        public int Actors => _actors;

        /// <summary>Chaves por ator.</summary>
        /// <example><code>bool fits = index &lt; channel.KeysPerActor;</code></example>
        public int KeysPerActor => _keysPerActor;

        /// <summary>
        /// Funde o evento no acumulado da chave ou abre a chave no lote. Chave fora da faixa: diagnóstico e
        /// <c>false</c>. Não aloca.
        /// </summary>
        /// <param name="evt">Evento.</param>
        /// <returns><c>true</c> se o evento entrou no lote (aberto ou fundido).</returns>
        protected override bool Append(in T evt)
        {
            EventKey key = _keyOf(in evt);

            if ((uint)key.Slot >= (uint)_actors)
            {
                _diagnostics.Report(DiagnosticCode.EventKeySlotOutOfRange, ActorId.None, key.Slot);
                return false;
            }

            if ((uint)key.Index >= (uint)_keysPerActor)
            {
                _diagnostics.Report(DiagnosticCode.EventKeyIndexOutOfRange, ActorId.None, key.Index);
                return false;
            }

            int position = key.Slot * _keysPerActor + key.Index;
            int word = position >> 6;
            ulong bit = 1UL << (position & 63);

            if ((_occupied[word] & bit) != 0)
            {
                _accumulated[position] = _merge(in _accumulated[position], in evt);
                return true;
            }

            // Primeira vez da chave no lote: reserva uma posição no lote da base (sempre cabe, capacidade =
            // atores × chaves); o conteúdo é reescrito em ordem de chave no OnBeforeDeliver.
            if (!base.Append(in evt)) return false;
            _occupied[word] |= bit;
            _accumulated[position] = evt;
            return true;
        }

        /// <summary>
        /// Recusa já diagnosticada em <see cref="Append"/>; não relata de novo (um diagnóstico por evento descartado).
        /// </summary>
        /// <param name="evt">Evento descartado.</param>
        protected override void OnOverflow(in T evt)
        {
        }

        /// <summary>
        /// Reescreve o lote em ordem (Slot, índice) a partir dos acumulados e zera o bitset. Não aloca.
        /// </summary>
        protected override void OnBeforeDeliver()
        {
            Span<T> pending = PendingEvents;
            int written = 0;

            for (int word = 0; word < _occupied.Length; word++)
            {
                ulong bits = _occupied[word];
                if (bits == 0) continue;

                _occupied[word] = 0;
                int position = word << 6;
                while (bits != 0)
                {
                    if ((bits & 1UL) != 0)
                    {
                        pending[written++] = _accumulated[position];
                    }

                    bits >>= 1;
                    position++;
                }
            }

            System.Diagnostics.Debug.Assert(written == pending.Length, "Lote fundido com tamanho diferente do número de chaves ocupadas.");
        }

        private static int CheckedCapacity(int actors, int keysPerActor)
        {
            if (actors <= 0) throw new ArgumentOutOfRangeException(nameof(actors), actors, "Os atores devem ser maiores que zero.");
            if (keysPerActor <= 0) throw new ArgumentOutOfRangeException(nameof(keysPerActor), keysPerActor, "As chaves por ator devem ser maiores que zero.");

            long capacity = (long)actors * keysPerActor;
            if (capacity > int.MaxValue) throw new ArgumentOutOfRangeException(nameof(keysPerActor), keysPerActor, "Atores × chaves transborda int.");
            return (int)capacity;
        }
    }
}
