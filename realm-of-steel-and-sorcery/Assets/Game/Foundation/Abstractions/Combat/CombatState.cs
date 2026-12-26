namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Estado de combate de um ator (ADR-009; colocado em Abstractions pela emenda C13).
    /// </summary>
    /// <remarks>Uso: <c>arbiter.GetState(a)</c>.</remarks>
    public enum CombatState
    {
        /// <summary>Livre: aceita qualquer pedido voluntário. Valor zero, estado de um slot recém-nascido.</summary>
        Free = 0,
        /// <summary>Em ação: só aceita por janela de cancelamento.</summary>
        InAction,
        /// <summary>Reagindo a um golpe (forçado).</summary>
        Reacting,
        /// <summary>Postura quebrada (forçado pela Postura 16).</summary>
        PostureBroken,
        /// <summary>Morto (forçado pelo Dano 15); terminal.</summary>
        Dead,
    }
}
