namespace Realm.Core.Input
{
    /// <summary>
    /// Fonte dos valores de entrada do jogador no passo. A implementação com engine lê as ações do Input System
    /// dentro do <c>Step</c> (ADR-003 §5); os testes usam uma fonte falsa.
    /// </summary>
    /// <example>
    /// <code>source.Read(out PlayerInputFrame frame);</code>
    /// </example>
    public interface IPlayerInputSource
    {
        /// <summary>Lê os valores deste passo.</summary>
        /// <param name="frame">Valores lidos.</param>
        void Read(out PlayerInputFrame frame);
    }
}
