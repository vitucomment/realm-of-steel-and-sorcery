namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Origem de um <see cref="ActionRequest"/> (ADR-009, emenda C13).
    /// </summary>
    /// <remarks>Uso: <c>request.Source</c>.</remarks>
    public enum RequestSource
    {
        /// <summary>Input do jogador (1).</summary>
        Input = 0,
        /// <summary>IA (20).</summary>
        Ai,
        /// <summary>Ferramenta de debug.</summary>
        Debug,
    }
}
