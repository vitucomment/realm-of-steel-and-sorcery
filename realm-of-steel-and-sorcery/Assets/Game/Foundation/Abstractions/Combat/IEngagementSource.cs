namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Quantos inimigos estão engajados com o jogador; implementado pela IA, lido pela câmera (lote do TD, decisão 26a).
    /// </summary>
    /// <example>
    /// <code>int n = engagement.EngagedWithPlayerCount;</code>
    /// </example>
    public interface IEngagementSource
    {
        /// <summary>Número de atores engajados com o jogador.</summary>
        int EngagedWithPlayerCount { get; }
    }
}
