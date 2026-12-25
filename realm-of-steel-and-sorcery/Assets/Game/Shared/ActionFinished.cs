namespace Realm.Shared
{
    /// <summary>
    /// Fim natural de uma ação, entregue em lote por <c>IActionFinishedSink.OnActionsFinished</c> no fim da
    /// etapa 3, ordenado por ator (ADR-002, decisão 7 do lote do TD). Ação cancelada não gera este evento.
    /// </summary>
    /// <example>
    /// <code>
    /// foreach (ActionFinished f in orderedBatch)
    ///     if (f.ActionId == arbiter.GetCurrentAction(f.ActorId)) { /* vai para Livre */ }
    /// </code>
    /// </example>
    public readonly struct ActionFinished
    {
        /// <summary>Ator cuja ação terminou.</summary>
        public readonly ActorId ActorId;

        /// <summary>Ação que terminou.</summary>
        public readonly ActionId ActionId;

        /// <summary>Cria o evento.</summary>
        /// <param name="actorId">Ator.</param>
        /// <param name="actionId">Ação que terminou.</param>
        public ActionFinished(ActorId actorId, ActionId actionId)
        {
            ActorId = actorId;
            ActionId = actionId;
        }
    }
}
