using System;
using Realm.Foundation.Abstractions;

namespace Realm.Foundation.Events
{
    /// <summary>
    /// Grava o <c>Sequence</c> no evento aceito pelo canal. Não pode alocar.
    /// </summary>
    /// <remarks>
    /// O tipo de evento mora no assembly do dono do domínio, que não referencia <c>Realm.Foundation.Events</c>;
    /// por isso o canal recebe quem grava o campo em vez de exigir uma interface. Passe um método estático
    /// (o delegate é criado uma vez, na composição).
    /// </remarks>
    /// <typeparam name="T">Evento.</typeparam>
    /// <param name="evt">Cópia do evento que vai entrar no lote.</param>
    /// <param name="sequence">Número atribuído pelo canal.</param>
    /// <example><code>static void WriteSequence(ref ItemChanged e, int sequence) =&gt; e.Sequence = sequence;</code></example>
    public delegate void SequenceWriter<T>(ref T evt, int sequence) where T : unmanaged;

    /// <summary>
    /// Canal de eventos de passo sem fusão (ADR-008 §5, "Demais canais": Inventário, Chefes, Câmera, Loot; e os
    /// canais do 15 do ADR-001): entrega na ordem de inserção, com um <c>int Sequence</c> gravado pelo canal no
    /// evento a cada <see cref="StepEventChannel{T}.Publish"/> aceito, capacidade por lote e
    /// <see cref="OverflowPolicy"/> injetados no construtor.
    /// </summary>
    /// <remarks>
    /// <para><c>Sequence</c> é monotônico por canal: começa em 0 na criação, não reinicia por lote e só avança
    /// quando o evento entra no lote. Evento recusado (<see cref="OverflowPolicy.Throw"/>) ou descartado
    /// (<see cref="OverflowPolicy.DropNewest"/>) não consome número. Depois de <see cref="int.MaxValue"/> o
    /// contador dá a volta para <see cref="int.MinValue"/> (sem verificação de overflow; mais de 2 bilhões de
    /// eventos num canal). Para ordenar, compare pela diferença com sinal (<c>a - b</c>), não com <c>&gt;</c>.</para>
    /// <para>A capacidade vale por lote: depois do flush cabem de novo <see cref="StepEventChannel{T}.Capacity"/>
    /// eventos. Herda o buffer duplo, os assinantes e o flush sem alocação da base.</para>
    /// <para>Thread-safety: não é thread-safe. Use só na thread principal.</para>
    /// </remarks>
    /// <typeparam name="T">Evento não gerenciado do dono do domínio, com um campo <c>int Sequence</c>.</typeparam>
    /// <example>
    /// <code>
    /// var channel = new SequencedStepEventChannel&lt;ItemChanged&gt;(
    ///     capacity: 32,
    ///     writeSequence: (ref ItemChanged e, int s) =&gt; e.Sequence = s,
    ///     overflow: OverflowPolicy.DropNewest,
    ///     diagnostics: diagnosticSink);
    /// channel.Subscribe(inventoryHud);               // composição
    /// channel.Publish(new ItemChanged(slot, item));  // passo: recebe Sequence 0, 1, 2...
    /// channel.Flush();                               // subetapa 6b
    /// </code>
    /// </example>
    public class SequencedStepEventChannel<T> : StepEventChannel<T> where T : unmanaged
    {
        private readonly SequenceWriter<T> _writeSequence;
        private int _nextSequence;

        /// <summary>Cria o canal com os buffers pré-alocados e o <c>Sequence</c> em 0.</summary>
        /// <param name="capacity">Eventos que cabem num lote (pior caso provado em teste). Maior que zero.</param>
        /// <param name="writeSequence">Grava o <c>Sequence</c> no evento.</param>
        /// <param name="overflow">Política de transbordo.</param>
        /// <param name="diagnostics">Destino do diagnóstico de transbordo (<see cref="OverflowPolicy.DropNewest"/>).</param>
        /// <param name="maxSubscribers">Assinantes que cabem na tabela. Maior que zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">Se <paramref name="capacity"/> ou
        /// <paramref name="maxSubscribers"/> for menor ou igual a zero, ou se <paramref name="overflow"/> não for um
        /// valor definido.</exception>
        /// <exception cref="ArgumentNullException">Se <paramref name="writeSequence"/> ou
        /// <paramref name="diagnostics"/> for nulo.</exception>
        /// <example><code>var ch = new SequencedStepEventChannel&lt;BossPhaseChanged&gt;(8, WriteSequence, OverflowPolicy.Throw, sink);</code></example>
        public SequencedStepEventChannel(
            int capacity,
            SequenceWriter<T> writeSequence,
            OverflowPolicy overflow,
            IDiagnosticSink diagnostics,
            int maxSubscribers = DefaultMaxSubscribers)
            : base(capacity, overflow, diagnostics, maxSubscribers)
        {
            _writeSequence = writeSequence ?? throw new ArgumentNullException(nameof(writeSequence));
        }

        /// <summary><c>Sequence</c> que o próximo evento aceito vai receber (0 num canal novo).</summary>
        /// <example><code>int expected = channel.NextSequence;</code></example>
        public int NextSequence => _nextSequence;

        /// <summary>
        /// Grava o <c>Sequence</c> numa cópia do evento e a acrescenta ao lote; o contador só avança se coube.
        /// Não aloca.
        /// </summary>
        /// <param name="evt">Evento publicado.</param>
        /// <returns><c>true</c> se o evento entrou no lote.</returns>
        protected override bool Append(in T evt)
        {
            if (PendingCount == Capacity) return false; // lote cheio: o writer não vê número que não entra
            T stamped = evt;
            _writeSequence(ref stamped, _nextSequence);
            if (!base.Append(in stamped)) return false;
            _nextSequence = unchecked(_nextSequence + 1);
            return true;
        }
    }
}
