using Realm.Shared;

namespace Realm.Foundation.Animation
{
    /// <summary>
    /// Evento de quadro declarado nos dados da ação (eventos_quadro, GDD 4): quadro de referência local e ID.
    /// </summary>
    /// <example>
    /// <code>var hitSound = new ActionFrameEvent(12, new EventId(3));</code>
    /// </example>
    public readonly struct ActionFrameEvent
    {
        /// <summary>Quadro de referência local do evento, a 60 Hz.</summary>
        public readonly int ReferenceFrame;

        /// <summary>ID do evento.</summary>
        public readonly EventId Id;

        /// <summary>Cria o evento.</summary>
        /// <param name="referenceFrame">Quadro de referência local.</param>
        /// <param name="id">ID do evento.</param>
        public ActionFrameEvent(int referenceFrame, EventId id)
        {
            ReferenceFrame = referenceFrame;
            Id = id;
        }
    }
}
