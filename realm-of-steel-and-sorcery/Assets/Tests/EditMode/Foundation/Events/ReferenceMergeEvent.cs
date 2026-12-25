namespace Realm.Tests.EditMode.Foundation.Events
{
    /// <summary>
    /// Evento falso no formato de <c>ResourceChanged</c> e a fusão de referência do ADR-008 §5 (estrutura-004):
    /// <c>Before</c> do primeiro evento do lote; <c>After</c>, <c>Max</c> e <c>LastSource</c> do último;
    /// <c>Zeroed</c> verdadeiro se algum zerou (cura posterior não retira). A fusão real é do épico <c>atributos</c>.
    /// </summary>
    /// <remarks>
    /// Fica no assembly de teste de Foundation de propósito: usa <c>EventKey</c> de <c>Realm.Foundation.Events</c>,
    /// e <c>Realm.Tests.Support</c> referencia só <c>Realm.Shared</c> e <c>Realm.Foundation.Abstractions</c>
    /// (tools/ci/assembly-matrix.json). Movê-lo faria o Support, usado por todas as camadas de teste, depender
    /// de uma implementação de produção. Decisão registrada na estrutura-004.
    /// </remarks>
    /// <example>
    /// <code>
    /// var channel = new MergingStepEventChannel&lt;ReferenceMergeEvent&gt;(4, 3, ReferenceMergeEvent.KeyOf, ReferenceMergeEvent.Merge, sink);
    /// </code>
    /// </example>
    public struct ReferenceMergeEvent
    {
        /// <summary>Slot do ator.</summary>
        public int Slot;

        /// <summary>Índice da chave (recurso).</summary>
        public int Index;

        /// <summary>Valor antes da mudança.</summary>
        public int Before;

        /// <summary>Valor depois da mudança.</summary>
        public int After;

        /// <summary>Máximo depois da mudança.</summary>
        public int Max;

        /// <summary>Verdadeiro se a mudança zerou o recurso.</summary>
        public bool Zeroed;

        /// <summary>Fonte da mudança.</summary>
        public int LastSource;

        /// <summary>Cria um evento com todos os campos.</summary>
        /// <example><code>var hit = new ReferenceMergeEvent(2, 1, before: 50, after: 0, max: 100, zeroed: true, lastSource: 7);</code></example>
        public ReferenceMergeEvent(int slot, int index, int before, int after, int max, bool zeroed, int lastSource)
        {
            Slot = slot;
            Index = index;
            Before = before;
            After = after;
            Max = max;
            Zeroed = zeroed;
            LastSource = lastSource;
        }

        /// <summary>Chave (slot, índice) do evento.</summary>
        /// <example><code>EventKey k = ReferenceMergeEvent.KeyOf(in e);</code></example>
        public static Realm.Foundation.Events.EventKey KeyOf(in ReferenceMergeEvent evt) =>
            new Realm.Foundation.Events.EventKey(evt.Slot, evt.Index);

        /// <summary>Fusão de referência: <c>merge(acumulado, novo)</c>.</summary>
        /// <example><code>var m = ReferenceMergeEvent.Merge(in first, in second);</code></example>
        public static ReferenceMergeEvent Merge(in ReferenceMergeEvent accumulated, in ReferenceMergeEvent incoming) =>
            new ReferenceMergeEvent(
                accumulated.Slot,
                accumulated.Index,
                before: accumulated.Before,
                after: incoming.After,
                max: incoming.Max,
                zeroed: accumulated.Zeroed || incoming.Zeroed,
                lastSource: incoming.LastSource);
    }
}
