using System;

namespace Realm.Core.Damage
{
    /// <summary>Termos de entrada da F1, já lidos no momento da resolução (regra 12).</summary>
    public struct DamageInputs
    {
        /// <summary>dano_atk: <c>dano_fisico</c> ou <c>dano_magico</c> do atacante; do pacote para o ambiente.</summary>
        public float AttackDamage;

        /// <summary>mult_golpe, da ficha da ação.</summary>
        public float HitMultiplier;

        /// <summary>mult_tipo_atk: <c>mult_dano_fisico</c> ou <c>mult_dano_magico</c> do atacante.</summary>
        public float AttackTypeMultiplier;

        /// <summary>mult_situacao: ponto fraco × contra × quebra.</summary>
        public float SituationMultiplier;

        /// <summary>O tipo do golpe é físico (só ele passa pela defesa física).</summary>
        public bool IsPhysical;

        /// <summary>defesa_fisica_alvo.</summary>
        public float TargetDefense;

        /// <summary>Multiplicador de resistência do alvo, <c>1 − resist_alvo(tipo)</c> (F3 dos Atributos, já limitado).</summary>
        public float ResistanceMultiplier;

        /// <summary>fator_bloqueio do estágio 2 (1 sem bloqueio).</summary>
        public float BlockFactor;
    }

    /// <summary>
    /// F1 do dano (GDD 15), pura e sem estado. <c>arred</c> é ao inteiro mais próximo com meio para longe do zero
    /// (<see cref="MidpointRounding.AwayFromZero"/>, igual ao ADR-008).
    /// </summary>
    /// <example>
    /// <code>int dano = DamageFormula.Compute(in inputs, tuning.DefenseFloor, out DamageTerms terms); // 36 no exemplo do GDD</code>
    /// </example>
    public static class DamageFormula
    {
        /// <summary>Calcula o dano final e os termos intermediários (para o log do Debug).</summary>
        /// <param name="inputs">Termos lidos na resolução.</param>
        /// <param name="defenseFloor">piso_defesa.</param>
        /// <param name="terms">bruto, mult_situacao, apos_def, apos_res e apos_bloq.</param>
        /// <returns>dano_final: 0 se nada passou ou o alvo é imune; senão no mínimo 1.</returns>
        public static int Compute(in DamageInputs inputs, float defenseFloor, out DamageTerms terms)
        {
            float raw = inputs.AttackDamage * inputs.HitMultiplier * inputs.AttackTypeMultiplier * inputs.SituationMultiplier;
            float afterDefense = inputs.IsPhysical ? Math.Max(raw * defenseFloor, raw - inputs.TargetDefense) : raw;
            float afterResistance = afterDefense * inputs.ResistanceMultiplier;
            float afterBlock = afterResistance * inputs.BlockFactor;
            terms = new DamageTerms(raw, inputs.SituationMultiplier, afterDefense, afterResistance, afterBlock);

            if (!(afterBlock > 0f) || !(inputs.ResistanceMultiplier > 0f)) return 0;
            return Math.Max(1, (int)Math.Round(afterBlock, MidpointRounding.AwayFromZero));
        }
    }
}
