using System.Collections.Generic;
using Realm.Shared;

namespace Realm.Foundation.Animation
{
    /// <summary>
    /// Disparo de eventos de quadro (GDD 4, F4): <c>dispara(e) ⇔ quadro_anterior &lt; quadro(e) ≤ quadro_atual</c>,
    /// em ordem crescente de quadro e, no mesmo quadro, na ordem da lista. Os quadros anterior e atual são
    /// <b>absolutos</b> (contam os ciclos do loop); em loop de N quadros, cada ocorrência <c>k × N + e</c> dentro
    /// do intervalo é emitida, mesmo atravessando vários ciclos. O <see cref="FrameEvent.ReferenceFrame"/> emitido
    /// é o quadro <b>local</b> do evento (em [0, N)), não o absoluto.
    /// </summary>
    /// <example>
    /// <code>FrameEventCursor.Collect(events, loopFrames: 48, previous: 46, current: 50, actor, action, batch); // 47, 0, 2</code>
    /// </example>
    public static class FrameEventCursor
    {
        /// <summary>quadro_anterior no início da ação, para o evento do quadro 0 disparar no primeiro passo.</summary>
        public const int StartFrame = -1;

        /// <summary>Acrescenta ao lote os eventos do intervalo absoluto (previous, current].</summary>
        /// <param name="events">Eventos da ação, ordenados por quadro (ordem estável).</param>
        /// <param name="loopFrames">N, quadros de referência de um ciclo; 0 se a ação não repete.</param>
        /// <param name="previous">quadro_anterior absoluto.</param>
        /// <param name="current">quadro_atual absoluto.</param>
        /// <param name="actor">Ator.</param>
        /// <param name="action">Ação.</param>
        /// <param name="batch">Lote de destino.</param>
        /// <returns>Eventos acrescentados (sem contar descartes).</returns>
        public static int Collect(IReadOnlyList<ActionFrameEvent> events, int loopFrames, long previous, long current,
            ActorId actor, ActionId action, FrameEventBatch batch)
        {
            if (events.Count == 0 || current <= previous) return 0;

            int added = 0;
            if (loopFrames <= 0)
            {
                for (int i = 0; i < events.Count; i++)
                {
                    int f = events[i].ReferenceFrame;
                    if (previous < f && f <= current && Emit(events[i], actor, action, batch)) added++;
                }

                return added;
            }

            long firstCycle = (previous + 1) / loopFrames;
            long lastCycle = current / loopFrames;
            for (long k = firstCycle; k <= lastCycle; k++)
            {
                long cycleStart = k * loopFrames;
                for (int i = 0; i < events.Count; i++)
                {
                    long abs = cycleStart + events[i].ReferenceFrame;
                    if (previous < abs && abs <= current && Emit(events[i], actor, action, batch)) added++;
                }
            }

            return added;
        }

        private static bool Emit(in ActionFrameEvent e, ActorId actor, ActionId action, FrameEventBatch batch) =>
            batch.TryAdd(new FrameEvent(actor, action, e.ReferenceFrame, e.Id, default));
    }
}
