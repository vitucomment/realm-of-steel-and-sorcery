namespace Realm.Core.Damage
{
    /// <summary>
    /// Valores de ajuste da F1 do dano (GDD 15). Vêm da definição de dados (story 022); nenhum padrão mora no código.
    /// </summary>
    /// <example>
    /// <code>var tuning = new DamageTuning(defenseFloor: 0.2f, weakPointMultiplier: 1.5f, counterMultiplier: 1.25f, breakMultiplier: 1.5f);</code>
    /// </example>
    public readonly struct DamageTuning
    {
        /// <summary>piso_defesa: fração mínima do bruto que passa pela defesa física.</summary>
        public readonly float DefenseFloor;

        /// <summary>mult_ponto_fraco (story 009).</summary>
        public readonly float WeakPointMultiplier;

        /// <summary>mult_contra (story 013).</summary>
        public readonly float CounterMultiplier;

        /// <summary>mult_quebra: alvo em postura quebrada.</summary>
        public readonly float BreakMultiplier;

        /// <summary>Cria os valores.</summary>
        public DamageTuning(float defenseFloor, float weakPointMultiplier, float counterMultiplier, float breakMultiplier)
        {
            DefenseFloor = defenseFloor;
            WeakPointMultiplier = weakPointMultiplier;
            CounterMultiplier = counterMultiplier;
            BreakMultiplier = breakMultiplier;
        }
    }
}
