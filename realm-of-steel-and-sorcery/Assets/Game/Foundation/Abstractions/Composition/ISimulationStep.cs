namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Sistema que roda dentro do passo fixo, registrado numa etapa de 1 a 6 (ADR-003, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>
    /// public sealed class LocomotionStep : ISimulationStep
    /// {
    ///     public SimStage Stage =&gt; stage;          // etapa vinda dos dados da composição
    ///     public void Step(in SimTick tick) { /* usa tick.Dt */ }
    /// }
    /// </code>
    /// </example>
    public interface ISimulationStep
    {
        /// <summary>Etapa do passo em que o sistema roda.</summary>
        SimStage Stage { get; }

        /// <summary>Executa o sistema no passo <paramref name="tick"/>.</summary>
        /// <param name="tick">Índice e duração do passo.</param>
        void Step(in SimTick tick);
    }
}
