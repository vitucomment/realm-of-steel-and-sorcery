namespace Realm.Shared
{
    /// <summary>
    /// Evento de quadro de uma ação, entregue em ordem no passo em que ocorre por
    /// <c>IFrameEventSink.OnFrameEvents</c> (ADR-002). Carrega a pose do osso de emissão, local à raiz
    /// (emenda C4); quem tem engine compõe com a raiz.
    /// </summary>
    /// <example>
    /// <code>
    /// foreach (FrameEvent e in orderedBatch)
    ///     if (e.Id == footstep) presenter.Play(e.Actor, e.BonePose);
    /// </code>
    /// </example>
    public readonly struct FrameEvent
    {
        /// <summary>Ator que emitiu o evento.</summary>
        public readonly ActorId Actor;

        /// <summary>Ação em que o evento está.</summary>
        public readonly ActionId Action;

        /// <summary>Quadro de referência do evento na ação.</summary>
        public readonly int ReferenceFrame;

        /// <summary>ID do evento.</summary>
        public readonly EventId Id;

        /// <summary>Pose do osso de emissão, local à raiz, lida da trilha de combate.</summary>
        public readonly PoseF BonePose;

        /// <summary>Cria o evento.</summary>
        /// <param name="actor">Ator.</param>
        /// <param name="action">Ação.</param>
        /// <param name="referenceFrame">Quadro de referência.</param>
        /// <param name="id">ID do evento.</param>
        /// <param name="bonePose">Pose do osso de emissão, local à raiz.</param>
        public FrameEvent(ActorId actor, ActionId action, int referenceFrame, EventId id, PoseF bonePose)
        {
            Actor = actor;
            Action = action;
            ReferenceFrame = referenceFrame;
            Id = id;
            BonePose = bonePose;
        }
    }
}
