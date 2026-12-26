namespace Realm.Core.Locomotion
{
    /// <summary>
    /// Taxas de F2 da Locomoção (GDD 3), em m/s². Vêm da definição de locomoção do ator (DTO da locomocao-001);
    /// nenhum valor padrão mora no código.
    /// </summary>
    /// <example>
    /// <code>var rates = new AccelerationRates(definition.Acceleration, definition.Deceleration);</code>
    /// </example>
    public readonly struct AccelerationRates
    {
        /// <summary>aceleracao: quando |v_alvo| ≥ |v|.</summary>
        public readonly float Acceleration;

        /// <summary>desaceleracao: quando |v_alvo| &lt; |v| e na frenagem de inversão.</summary>
        public readonly float Deceleration;

        /// <summary>Cria as taxas.</summary>
        /// <param name="acceleration">aceleracao, m/s², maior que zero.</param>
        /// <param name="deceleration">desaceleracao, m/s², maior que zero.</param>
        public AccelerationRates(float acceleration, float deceleration)
        {
            Acceleration = acceleration;
            Deceleration = deceleration;
        }
    }
}
