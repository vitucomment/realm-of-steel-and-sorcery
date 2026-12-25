using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Fonte única de facção por ator; implementado pelo registro de atores (lote do TD, decisão 22).
    /// </summary>
    /// <example>
    /// <code>bool hostile = factions.GetFaction(a) != factions.GetFaction(b);</code>
    /// </example>
    public interface IFactionQuery
    {
        /// <summary>Facção do ator; o slot 0 (ambiente) é <c>FactionId.Neutral</c>.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>A facção.</returns>
        FactionId GetFaction(ActorId actor);
    }
}
