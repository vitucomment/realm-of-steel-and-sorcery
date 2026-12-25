namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Dados de um passo fixo de simulação (ADR-003, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>var tick = new SimTick(index: 42, dt: 1f / 60f);</code>
    /// </example>
    public readonly struct SimTick
    {
        /// <summary>Índice monotônico do passo.</summary>
        public readonly long Index;

        /// <summary>Duração do passo em segundos de jogo (1/60).</summary>
        public readonly float Dt;

        /// <summary>Cria os dados de um passo.</summary>
        /// <param name="index">Índice do passo.</param>
        /// <param name="dt">Duração do passo, em segundos.</param>
        public SimTick(long index, float dt)
        {
            Index = index;
            Dt = dt;
        }
    }
}
