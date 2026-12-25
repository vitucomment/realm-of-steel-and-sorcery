using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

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
    /// <para>Pontos de extensão: a fusão por chave (<see cref="MergingStepEventChannel{T}"/>) sobrescreve <see cref="Append"/> e
    /// <see cref="OnBeforeDeliver"/>;
    /// o <c>Sequence</c> (story 005, <see cref="SequencedStepEventChannel{T}"/>) sobrescreve <see cref="Append"/>.</para>
    /// <para>Transbordo (story 005): com o construtor que recebe <see cref="OverflowPolicy"/>, o lote cheio lança
    /// (<see cref="OverflowPolicy.Throw"/>) ou descarta o evento novo com diagnóstico
    /// (<see cref="OverflowPolicy.DropNewest"/>). O construtor só com a capacidade descarta o mais novo sem
    /// diagnóstico: serve às subclasses que diagnosticam sozinhas (a fusão nunca transborda e relata a chave
    /// fora da faixa) e aos testes da story 003.</para>
    /// <para>Inscrição (story 006): <see cref="Subscribe"/> só vale na composição. Quem compõe chama
    /// <see cref="Seal"/> ao fim; depois disso <see cref="Subscribe"/> devolve <c>default(SubscriptionToken)</c> e
    /// relata <see cref="DiagnosticCode.SubscribeAfterSeal"/>, sem exceção. Descartar o token remove só aquela
    /// inscrição (a mesma instância inscrita duas vezes tem dois tokens). Descarte durante o flush: o assinante
    /// removido não recebe o resto do lote corrente; quem já recebeu não é afetado. A tabela de assinantes tem
    /// índices estáveis (o token guarda índice e geração) e uma lista de ordem de entrega, compactada fora do
    /// flush, sem alocação.</para>
    /// </remarks>
    /// <typeparam name="T">Evento não gerenciado, definido no assembly do dono do domínio.</typeparam>
    /// <example>
    /// <code>
    /// var channel = new StepEventChannel&lt;ItemChanged&gt;(capacity: 32, OverflowPolicy.DropNewest, diagnosticSink);
    /// SubscriptionToken token = channel.Subscribe(inventoryHud);   // só na composição
    /// channel.Seal();                                              // fim da composição (GameRoot/SceneContext)
    /// channel.Publish(new ItemChanged(...));                       // durante o passo
    /// channel.Flush();                                             // subetapa 6b
    /// token.Dispose();                                             // descarga do contexto
    /// </code>
    /// </example>
    public class StepEventChannel<T> : IStepEventSource<T>, ISubscriptionOwner where T : unmanaged
    {
        /// <summary>Máximo de assinantes quando o construtor não informa outro valor.</summary>
        public const int DefaultMaxSubscribers = 8;

        private readonly T[] _bufferA;
        private readonly T[] _bufferB;
        // Tabela por índice estável (o token guarda índice e geração); null = índice livre ou descartado.
        private readonly IStepEventSink<T>[] _subscribers;
        private readonly int[] _generations;
        // Índices em ordem de inscrição (ordem de entrega). Compactada fora do flush.
        private readonly int[] _order;
        private readonly OverflowPolicy _overflow;
        private readonly IDiagnosticSink _diagnostics;
        private readonly bool _reportOverflow;
        private T[] _write;
        private int _writeCount;
        private int _subscriberCount;
        private int _orderCount;
        private bool _flushing;
        private bool _sealed;
        private bool _orderDirty;

        /// <summary>
        /// Cria o canal com os buffers pré-alocados e transbordo silencioso: lote cheio descarta o evento novo
        /// sem diagnóstico (<see cref="Publish"/> devolve <c>false</c>). Para canais de produção use o construtor
        /// com <see cref="OverflowPolicy"/>.
        /// </summary>
        /// <param name="capacity">Eventos que cabem num lote (capacidade declarada pelo dono). Maior que zero.</param>
        /// <param name="maxSubscribers">Assinantes que cabem na tabela. Maior que zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">Se algum valor for menor ou igual a zero.</exception>
        /// <example><code>var channel = new StepEventChannel&lt;BossPhaseChanged&gt;(capacity: 8, maxSubscribers: 4);</code></example>
        [Obsolete("Para usar Seal, passe capacity, OverflowPolicy e IDiagnosticSink ao construtor.")]
        public StepEventChannel(int capacity, int maxSubscribers = DefaultMaxSubscribers)
            : this(capacity, maxSubscribers, OverflowPolicy.DropNewest, null, false)
        {
        }

        /// <summary>Cria o canal com os buffers pré-alocados e a política de transbordo (ADR-008 §5).</summary>
        /// <param name="capacity">Eventos que cabem num lote (pior caso provado em teste). Maior que zero.</param>
        /// <param name="overflow">Política de transbordo.</param>
        /// <param name="diagnostics">Destino do diagnóstico de transbordo (<see cref="OverflowPolicy.DropNewest"/>).</param>
        /// <param name="maxSubscribers">Assinantes que cabem na tabela. Maior que zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">Se <paramref name="capacity"/> ou
        /// <paramref name="maxSubscribers"/> for menor ou igual a zero, ou se <paramref name="overflow"/> não for um
        /// valor definido.</exception>
        /// <exception cref="ArgumentNullException">Se <paramref name="diagnostics"/> for nulo.</exception>
        /// <example><code>var channel = new StepEventChannel&lt;CameraShake&gt;(4, OverflowPolicy.Throw, sink);</code></example>
        public StepEventChannel(int capacity, OverflowPolicy overflow, IDiagnosticSink diagnostics, int maxSubscribers = DefaultMaxSubscribers)
            : this(capacity, maxSubscribers, overflow, diagnostics ?? throw new ArgumentNullException(nameof(diagnostics)), true)
        {
        }

        /// <summary>
        /// Para subclasses que diagnosticam o próprio transbordo (por exemplo, <see cref="MergingStepEventChannel{T}"/>,
        /// que nunca transborda): lote cheio descarta o evento novo sem diagnóstico, mas
        /// <paramref name="diagnostics"/> recebe <see cref="DiagnosticCode.SubscribeAfterSeal"/>.
        /// </summary>
        /// <param name="capacity">Eventos que cabem num lote. Maior que zero.</param>
        /// <param name="diagnostics">Destino do diagnóstico de inscrição recusada; <c>null</c> = sem diagnóstico
        /// (a subclasse valida o argumento, se quiser).</param>
        /// <param name="maxSubscribers">Assinantes que cabem na tabela. Maior que zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">Se algum valor for menor ou igual a zero.</exception>
        /// <example><code>: base(capacity, diagnostics, maxSubscribers)</code></example>
        protected StepEventChannel(int capacity, IDiagnosticSink diagnostics, int maxSubscribers)
            : this(capacity, maxSubscribers, OverflowPolicy.DropNewest, diagnostics, false)
        {
        }

        private StepEventChannel(int capacity, int maxSubscribers, OverflowPolicy overflow, IDiagnosticSink diagnostics, bool reportOverflow)
        {
            if (overflow != OverflowPolicy.Throw && overflow != OverflowPolicy.DropNewest)
                throw new ArgumentOutOfRangeException(nameof(overflow), overflow, "Política de transbordo desconhecida.");
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "A capacidade deve ser maior que zero.");
            if (maxSubscribers <= 0) throw new ArgumentOutOfRangeException(nameof(maxSubscribers), maxSubscribers, "O máximo de assinantes deve ser maior que zero.");

            _bufferA = new T[capacity];
            _bufferB = new T[capacity];
            _subscribers = new IStepEventSink<T>[maxSubscribers];
            _generations = new int[maxSubscribers];
            _order = new int[maxSubscribers];
            _write = _bufferA;
            _overflow = overflow;
            _diagnostics = diagnostics;
            _reportOverflow = reportOverflow;
        }

        /// <summary>Política aplicada quando o lote está cheio.</summary>
        /// <example><code>bool strict = channel.Overflow == OverflowPolicy.Throw;</code></example>
        public OverflowPolicy Overflow => _overflow;

        /// <summary>Eventos que cabem num lote.</summary>
        /// <example><code>int room = channel.Capacity - channel.PendingCount;</code></example>
        public int Capacity => _bufferA.Length;

        /// <summary>Eventos já publicados que sairão no próximo <see cref="Flush"/>.</summary>
        /// <example><code>bool hasWork = channel.PendingCount &gt; 0;</code></example>
        public int PendingCount => _writeCount;

        /// <summary><c>true</c> depois de <see cref="Seal"/>: novas inscrições são recusadas.</summary>
        /// <example><code>if (!channel.IsSealed) channel.Seal();</code></example>
        public bool IsSealed => _sealed;

        /// <summary>Assinantes inscritos (descartados não contam, mesmo durante o flush).</summary>
        /// <example><code>int n = channel.SubscriberCount;</code></example>
        public int SubscriberCount => _subscriberCount;

        /// <summary>Máximo de assinantes da tabela.</summary>
        /// <example><code>bool full = channel.SubscriberCount == channel.MaxSubscribers;</code></example>
        public int MaxSubscribers => _subscribers.Length;

        /// <summary>
        /// Lote em construção, só para as subclasses (por exemplo, <see cref="MergingStepEventChannel{T}"/> funde por chave).
        /// </summary>
        protected Span<T> PendingEvents => new Span<T>(_write, 0, _writeCount);

        /// <summary>
        /// Fecha a composição: daqui em diante <see cref="Subscribe"/> recusa com diagnóstico. Chamado pelo
        /// <c>GameRoot</c>/<c>SceneContext</c> ao fim da composição (épico bootstrap). Idempotente. Descartar tokens
        /// continua valendo depois do selo.
        /// </summary>
        /// <example><code>foreach (var channel in arenaChannels) channel.Seal();</code></example>
        /// <exception cref="InvalidOperationException">Falta o destino de diagn?stico da composi??o.</exception>
        public void Seal()
        {
            if (_diagnostics == null)
                throw new InvalidOperationException("Seal exige um IDiagnosticSink na constru??o do canal.");
            _sealed = true;
        }

        /// <summary>
        /// Inscreve um assinante; a ordem de inscrição é a ordem de entrega. Só na composição (ADR-008 §5).
        /// </summary>
        /// <param name="sink">Assinante. A mesma instância inscrita duas vezes recebe o lote duas vezes, e cada
        /// inscrição tem seu token.</param>
        /// <returns>Token da inscrição; descarte-o com o contexto. Depois de <see cref="Seal"/>, <c>default</c>
        /// (inscrição recusada, com <see cref="DiagnosticCode.SubscribeAfterSeal"/> relatado se o canal tiver
        /// destino de diagnóstico; <c>detail</c> = <see cref="SubscriberCount"/>).</returns>
        /// <exception cref="ArgumentNullException">Se <paramref name="sink"/> for nulo (mesmo depois do selo).</exception>
        /// <exception cref="InvalidOperationException">Antes do selo: se a tabela de assinantes estiver cheia ou se
        /// chamado durante o flush.</exception>
        /// <example><code>SubscriptionToken token = channel.Subscribe(hud);</code></example>
        public SubscriptionToken Subscribe(IStepEventSink<T> sink)
        {
            if (sink == null) throw new ArgumentNullException(nameof(sink));
            if (_sealed)
            {
                _diagnostics.Report(DiagnosticCode.SubscribeAfterSeal, ActorId.None, _subscriberCount);
                return default;
            }
            if (_flushing) throw new InvalidOperationException("Subscribe não pode ser chamado durante o flush.");
            if (_subscriberCount == _subscribers.Length)
                throw new InvalidOperationException($"Tabela de assinantes cheia ({_subscribers.Length}) em StepEventChannel<{typeof(T).Name}>.");

            // Fora do flush a lista de ordem está compactada: _orderCount == _subscriberCount < tamanho.
            int slot = 0;
            while (_subscribers[slot] != null) slot++;

            int generation = unchecked(_generations[slot] + 1);
            if (generation == 0) generation = 1;   // 0 é a geração do token default
            _generations[slot] = generation;
            _subscribers[slot] = sink;
            _order[_orderCount++] = slot;
            _subscriberCount++;
            return new SubscriptionToken(this, slot, generation);
        }

        /// <summary>
        /// Remove a inscrição de <paramref name="token"/> (chamado por <see cref="SubscriptionToken.Dispose"/>).
        /// Token de outro dono, <c>default</c>, já descartado ou de geração velha: sem efeito e sem diagnóstico.
        /// Durante o flush, o assinante removido é pulado no resto do lote e a lista é compactada ao fim. Não aloca.
        /// </summary>
        void ISubscriptionOwner.Release(in SubscriptionToken token)
        {
            if (!ReferenceEquals(token.Owner, this)) return;
            int slot = token.Slot;
            if ((uint)slot >= (uint)_subscribers.Length) return;
            if (_subscribers[slot] == null || _generations[slot] != token.Generation) return;

            _subscribers[slot] = null;
            _subscriberCount--;
            if (_flushing) _orderDirty = true;
            else CompactOrder();
        }

        /// <summary>
        /// Publica um evento no lote em construção. Chamado pelo dono do domínio durante o passo, ou por um
        /// assinante dentro de <see cref="IStepEventSink{T}.OnEvents"/> (sai no lote seguinte). Não aloca.
        /// </summary>
        /// <param name="evt">Evento.</param>
        /// <returns><c>true</c> se o evento entrou no lote; <c>false</c> se o evento foi descartado
        /// (<see cref="OverflowPolicy.DropNewest"/> ou recusa da subclasse).</returns>
        /// <exception cref="InvalidOperationException">Lote cheio com <see cref="OverflowPolicy.Throw"/>; o lote
        /// já gravado fica intacto.</exception>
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
                // _orderCount fica fixo no flush (Subscribe lança aqui); descartados viram null e são pulados.
                for (int i = 0; i < _orderCount; i++)
                {
                    IStepEventSink<T> sink = _subscribers[_order[i]];
                    if (sink != null) sink.OnEvents(batch);
                }
            }
            finally
            {
                _flushing = false;
                if (_orderDirty) CompactOrder();
            }
        }

        // Tira da lista de ordem os índices descartados, mantendo a ordem de inscrição. Sem alocação.
        private void CompactOrder()
        {
            int kept = 0;
            for (int i = 0; i < _orderCount; i++)
            {
                int slot = _order[i];
                if (_subscribers[slot] != null) _order[kept++] = slot;
            }
            _orderCount = kept;
            _orderDirty = false;
        }

        /// <summary>
        /// Grava o evento no lote em construção. Padrão: acrescenta ao fim se houver espaço.
        /// <see cref="MergingStepEventChannel{T}"/> sobrescreve para fundir por chave. Não pode alocar.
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
        /// assinantes. A subclasse pode reescrever ou reordenar <see cref="PendingEvents"/> no lugar (<see cref="MergingStepEventChannel{T}"/>
        /// ordena por chave aqui). Padrão: nada. Não pode alocar nem publicar neste canal.
        /// </summary>
        protected virtual void OnBeforeDeliver()
        {
        }

        /// <summary>
        /// Chamado quando <see cref="Append"/> recusa o evento (lote cheio). Padrão: aplica <see cref="Overflow"/>:
        /// <see cref="OverflowPolicy.Throw"/> lança; <see cref="OverflowPolicy.DropNewest"/> relata
        /// <see cref="DiagnosticCode.EventChannelOverflow"/> (<c>detail</c> = capacidade) se houver sink. Só o
        /// caminho de <see cref="OverflowPolicy.Throw"/> aloca (a exceção).
        /// </summary>
        /// <param name="evt">Evento recusado.</param>
        /// <exception cref="InvalidOperationException">Com <see cref="OverflowPolicy.Throw"/>.</exception>
        protected virtual void OnOverflow(in T evt)
        {
            if (_overflow == OverflowPolicy.Throw)
                throw new InvalidOperationException(
                    "Lote cheio (capacidade " + Capacity + ") em StepEventChannel<" + typeof(T).Name + ">: aumente a capacidade declarada.");

            if (_reportOverflow) _diagnostics?.Report(DiagnosticCode.EventChannelOverflow, ActorId.None, Capacity);
        }
    }
}
