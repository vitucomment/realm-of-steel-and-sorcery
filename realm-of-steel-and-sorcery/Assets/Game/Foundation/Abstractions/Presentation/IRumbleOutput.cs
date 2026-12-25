namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Saída de vibração; implementada pelo Input, chamada só pelo despachante (ADR-015).
    /// </summary>
    /// <example>
    /// <code>rumble.SetFrameIntensity(envelopeMax); // uma vez por LateUpdate, mesmo com 0</code>
    /// </example>
    public interface IRumbleOutput
    {
        /// <summary>Intensidade bruta do quadro (máximo do envelope). Chamado uma vez por LateUpdate, mesmo com 0.</summary>
        /// <param name="raw01">Intensidade de 0 a 1.</param>
        void SetFrameIntensity(float raw01);
    }
}
