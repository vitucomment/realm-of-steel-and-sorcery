namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Recebe o desfecho da partida; o Bootstrap implementa (ADR-008, emenda ao GDD 15 regra 8).
    /// </summary>
    /// <example>
    /// <code>outcome.ReportDefeat(); // enfileirado; aplicado quando o lote fecha</code>
    /// </example>
    public interface IGameOutcomeSink
    {
        /// <summary>Informa a derrota do jogador; a transição é adiada até fechar o lote.</summary>
        void ReportDefeat();
    }
}
