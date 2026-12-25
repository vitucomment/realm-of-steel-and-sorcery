namespace Realm.Shared
{
    /// <summary>
    /// Facção de um ator, fonte única para o filtro do Ataque (12) e a defesa do Dano (15) (decisão 22 do
    /// lote do TD). Guardada por slot no registro de atores e lida por <c>IFactionQuery</c>.
    /// </summary>
    /// <example>
    /// <code>
    /// bool canHit = attacker == FactionId.Neutral || attacker != factions.GetFaction(target);
    /// </code>
    /// </example>
    public enum FactionId : byte
    {
        /// <summary>Facção do ambiente (slot 0); acerta todos.</summary>
        Neutral = 0,
        /// <summary>Jogador.</summary>
        Player = 1,
        /// <summary>Inimigos.</summary>
        Enemy = 2,
    }
}
