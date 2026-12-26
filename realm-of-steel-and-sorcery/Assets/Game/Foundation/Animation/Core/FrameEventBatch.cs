using System;
using Realm.Shared;

namespace Realm.Foundation.Animation
{
    /// <summary>
    /// Lote de eventos de quadro de um passo, com buffer pré-alocado de capacidade fixa (ADR-002). Não aloca
    /// depois de criado. Evento além da capacidade é descartado e contado em <see cref="Dropped"/>.
    /// </summary>
    /// <example>
    /// <code>
    /// var batch = new FrameEventBatch(16);
    /// batch.TryAdd(evt);
    /// sink.OnFrameEvents(batch.AsSpan());
    /// batch.Clear();
    /// </code>
    /// </example>
    public sealed class FrameEventBatch
    {
        private readonly FrameEvent[] _items;

        /// <summary>Cria o lote.</summary>
        /// <param name="capacity">Capacidade declarada, maior que zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">Capacidade menor ou igual a zero.</exception>
        public FrameEventBatch(int capacity)
        {
            if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
            _items = new FrameEvent[capacity];
        }

        /// <summary>Capacidade declarada.</summary>
        public int Capacity => _items.Length;

        /// <summary>Eventos no lote.</summary>
        public int Count { get; private set; }

        /// <summary>Eventos descartados por falta de espaço desde a criação (diagnóstico).</summary>
        public int Dropped { get; private set; }

        /// <summary>Acrescenta um evento ao fim do lote.</summary>
        /// <param name="frameEvent">Evento.</param>
        /// <returns>Falso se o lote estava cheio (evento descartado).</returns>
        public bool TryAdd(in FrameEvent frameEvent)
        {
            if (Count == _items.Length)
            {
                Dropped++;
                return false;
            }

            _items[Count++] = frameEvent;
            return true;
        }

        /// <summary>Eventos do lote, em ordem. Não guarde o span.</summary>
        /// <returns>Visão somente leitura.</returns>
        public ReadOnlySpan<FrameEvent> AsSpan() => new ReadOnlySpan<FrameEvent>(_items, 0, Count);

        /// <summary>Esvazia o lote.</summary>
        public void Clear() => Count = 0;
    }
}
