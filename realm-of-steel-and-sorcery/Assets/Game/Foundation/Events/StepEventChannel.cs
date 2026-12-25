using System;
using Realm.Foundation.Abstractions;

namespace Realm.Foundation.Events
{
    /// <summary>
    /// Canal de eventos de passo com buffer duplo e flush sem alocação (ADR-008 §5).
    /// O dono do domínio chama <see cref="Publish"/> durante o passo; o <c>SimulationLoop</c>
    /// (subetapa 6b) ou o <c>GameRoot</c> (<c>LateUpdate</c> sem passo) chama <see cref="Flush"/>,
    /// que entrega o lote corrente a cada assinante, na ordem de inscrição.
    /// </summary>
    /// <remarks>
    /// <para>Buffer duplo: no flush o canal entrega o buffer de escrita como <see cref="ReadOnlySpan{T}"/>
    /// e passa a gravar no outro. O que um assinante publicar dentro de
    /// <see cref="IStepEventSink{T}.OnEvents"/> vai para o lote seguinte; o lote corrente não muda.</para>
    /// <para>Os dois buffers e a tabela de assinantes são alocados no construtor e nunca crescem.
    /// <see cref="Publish"/> e <see cref="Flush"/> não alocam.</para>
    /// <para>Thread-safety: não é thread-safe. Use só na thread principal (passo de simulação e LateUpdate).</para>
    /// <para>Pontos de extensão: a fusão por chave (story 004) sobrescreve <see cref="Append"/> e
    /// <see cref="OnBeforeDeliver"/>;
    /// o transbordo com diagnóstico e o <c>Sequence</c> (story 005) sobrescrevem <see cref="Append"/>
    /// e/ou <see cref="OnOverflow"/>.</para>
    /// </remarks>
    /// <typeparam name="T">Evento não gerenciado, definido no assembly do dono do domínio.</typeparam>
    /// <example>
    /// <code>
    /// var channel = new StepEventChannel&lt;ItemChanged&gt;(capacity: 32);
    /// SubscriptionToken token = channel.Subscribe(inventoryHud);   // só na composição
    /// channel.Publish(new ItemChanged(...));                       // durante o passo
    /// channel.Flush();                                             // subetapa 6b
    /// </code>
    /// </example>
    public class StepEventChannel<T> : IStepEventSource<T> where T : unmanaged
    {
        /// <summary>Máximo de assinantes quando o construtor não informa outro valor.</summary>
        public const int DefaultMaxSubscribers = 8;

        private readonly T[] _bufferA;
        private readonly T[] _bufferB;
        private readonly IStepEventSink<T>[] _subscribers;
        private T[] _write;
        private int _writeCount;
        private int _subscriberCount;
        private bool _flushing;

        /// <summary>Cria o canal com os buffers pré-alocados.</summary>
        /// <param name="capacity">Eventos que cabem num lote (capacidade declarada pelo dono). Maior que zero.</param>
        /// <param name="maxSubscribers">Assinantes que cabem na tabela. Maior que zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">Se algum valor for menor ou igual a zero.</exception>
        /// <example><code>var channel = new StepEventChannel&lt;BossPhaseChanged&gt;(capacity: 8, maxSubscribers: 4);</code></example>
        public StepEventChannel(int capacity, int maxSubscribers = DefaultMaxSubscribers)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "A capacidade deve ser maior que zero.");
            if (maxSubscribers <= 0) throw new ArgumentOutOfRangeException(nameof(maxSubscribers), maxSubscribers, "O máximo de assinantes deve ser maior que zero.");

            _bufferA = new T[capacity];
            _bufferB = new T[capacity];
            _subscribers = new IStepEventSink<T>[maxSubscribers];
            _write = _bufferA;
        }

        /// <summary>Eventos que cabem num lote.</summary>
        /// <example><code>int room = channel.Capacity - channel.PendingCount;</code></example>
        public int Capacity => _bufferA.Length;

        /// <summary>Eventos já publicados que sairão no próximo <see cref="Flush"/>.</summary>
        /// <example><code>bool hasWork = channel.PendingCount &gt; 0;</code></example>
        public int PendingCount => _writeCount;

        /// <summary>Assinantes inscritos.</summary>
        /// <example><code>int n = channel.SubscriberCount;</code></example>
        public int SubscriberCount => _subscriberCount;

        /// <summary>Máximo de assinantes da tabela.</summary>
        /// <example><code>bool full = channel.SubscriberCount == channel.MaxSubscribers;</code></example>
        public int MaxSubscribers => _subscribers.Length;

        /// <summary>
        /// Lote em construção, só para as subclasses (por exemplo, para fundir por chave na story 004).
        /// </summary>
        protected Span<T> PendingEvents => new Span<T>(_write, 0, _writeCount);

        /// <summary>
        /// Inscreve um assinante; a ordem de inscrição é a ordem de entrega. Só na composição (ADR-008 §5).
        /// </summary>
        /// <param name="sink">Assinante. A mesma instância inscrita duas vezes recebe o lote duas vezes.</param>
        /// <returns>Token da inscrição (nesta versão, <c>default</c>; o descarte vem na story 006).</returns>
        /// <exception cref="ArgumentNullException">Se <paramref name="sink"/> for nulo.</exception>
        /// <exception cref="InvalidOperationException">Se a tabela de assinantes estiver cheia ou se chamado durante o flush.</exception>
        /// <example><code>SubscriptionToken token = channel.Subscribe(hud);</code></example>
        public SubscriptionToken Subscribe(IStepEventSink<T> sink)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            if (_flushing) throw new InvalidOperationException("Subscribe não pode ser chamado durante o flush.");
            if (_subscriberCount == _subscribers.Length)
                throw new InvalidOperationException($"Tabela de assinantes cheia ({_subscribers.Length}) em StepEventChannel<{typeof(T).Name}>.");

            _subscribers[_subscriberCount++] = sink;
            return default;
        }

        /// <summary>
        /// Publica um evento no lote em construção. Chamado pelo dono do domínio durante o passo, ou por um
        /// assinante dentro de <see cref="IStepEventSink{T}.OnEvents"/> (sai no lote seguinte). Não aloca.
        /// </summary>
        /// <param name="evt">Evento.</param>
        /// <returns><c>true</c> se o evento entrou no lote; <c>false</c> se o lote estava cheio e o evento foi descartado.</returns>
        /// <example><code>channel.Publish(new ItemChanged(slot, item));</code></example>
        public bool Publish(in T evt)
        {
            if (Append(in evt)) return true;
            OnOverflow(in evt);
            return false;
        }

        /// <summary>
        /// Entrega o lote corrente a cada assinante, na ordem de inscrição, e troca de buffer.
        /// Lote vazio não chama ninguém; sem assinantes o lote é descartado. Não aloca.
        /// </summary>
        /// <exception cref="InvalidOperationException">Se chamado de dentro de <see cref="IStepEventSink{T}.OnEvents"/>.</exception>
        /// <remarks>Se um assinante lançar exceção, ela se propaga e os assinantes seguintes não recebem o lote.</remarks>
        /// <example><code>foreach (var channel in channelsInFlushOrder) channel.Flush();</code></example>
        public void Flush()
        {
            if (_flushing) throw new InvalidOperationException("Flush reentrante: não chame Flush dentro de OnEvents.");

            if (_writeCount == 0) return;

            OnBeforeDeliver();
            int count = _writeCount;
            if (count == 0) return;

            T[] deliver = _write;
            _write = ReferenceEquals(deliver, _bufferA) ? _bufferB : _bufferA;
            _writeCount = 0;

            if (_subscriberCount == 0) return;

            _flushing = true;
            try
            {
                var batch = new ReadOnlySpan<T>(deliver, 0, count);
                for (int i = 0; i < _subscriberCount; i++)
                {
                    _subscribers[i].OnEvents(batch);
                }
            }
            finally
            {
                _flushing = false;
            }
        }

        /// <summary>
        /// Grava o evento no lote em construção. Padrão: acrescenta ao fim se houver espaço.
        /// A story 004 sobrescreve para fundir por chave. Não pode alocar.
        /// </summary>
        /// <param name="evt">Evento.</param>
        /// <returns><c>true</c> se o evento foi gravado.</returns>
        protected virtual bool Append(in T evt)
        {
            if (_writeCount == _write.Length) return false;
            _write[_writeCount++] = evt;
            return true;
        }

        /// <summary>
        /// Chamado por <see cref="Flush"/> com lote não vazio, antes da troca de buffer e da entrega, mesmo sem
        /// assinantes. A subclasse pode reescrever ou reordenar <see cref="PendingEvents"/> no lugar (a story 004
        /// ordena por chave aqui). Padrão: nada. Não pode alocar nem publicar neste canal.
        /// </summary>
        protected virtual void OnBeforeDeliver()
        {
        }

        /// <summary>
        /// Chamado quando <see cref="Append"/> recusa o evento (lote cheio). Padrão: descarta o evento mais novo
        /// sem diagnóstico. A story 005 sobrescreve para o assert em desenvolvimento e o diagnóstico. Não pode alocar.
        /// </summary>
        /// <param name="evt">Evento descartado.</param>
        protected virtual void OnOverflow(in T evt)
        {
        }
    }
}
