using System;

namespace Realm.Core.Damage
{
    /// <summary>Marcas finais do acerto.</summary>
    [Flags]
    public enum HitResultFlags : byte
    {
        /// <summary>Nenhuma.</summary>
        None = 0,
        /// <summary>A vida do alvo zerou neste acerto.</summary>
        Killed = 1 << 0,
        /// <summary>Resistência total ao tipo de dano.</summary>
        Immune = 1 << 1,
        /// <summary>Estágio 1 respondeu invencível.</summary>
        Invulnerable = 1 << 2,
    }

    /// <summary>Termos da F1 para o log de acertos do Debug.</summary>
    public readonly struct DamageTerms
    {
        /// <summary>bruto.</summary>
        public readonly float Raw;
        /// <summary>mult_situacao.</summary>
        public readonly float SituationMultiplier;
        /// <summary>apos_def.</summary>
        public readonly float AfterDefense;
        /// <summary>apos_res.</summary>
        public readonly float AfterResistance;
        /// <summary>apos_bloq.</summary>
        public readonly float AfterBlock;

        /// <summary>Cria os termos.</summary>
        public DamageTerms(float raw, float situationMultiplier, float afterDefense, float afterResistance, float afterBlock)
        {
            Raw = raw;
            SituationMultiplier = situationMultiplier;
            AfterDefense = afterDefense;
            AfterResistance = afterResistance;
            AfterBlock = afterBlock;
        }
    }

    /// <summary>
    /// Resultado de um acerto (ADR-001). Só o resolvedor do 15 monta, copiando a parte de cada estágio;
    /// os estágios leem como <c>in</c> e escrevem só a própria parte por <c>out</c>.
    /// </summary>
    public readonly struct HitResult
    {
        /// <summary>Parte do estágio de defesa.</summary>
        public readonly DefenseOutcome Defense;
        /// <summary>Parte do estágio de postura.</summary>
        public readonly PostureOutcome Posture;
        /// <summary>Parte do estágio de efeitos.</summary>
        public readonly StatusOutcome Status;
        /// <summary>Parte do estágio de impacto.</summary>
        public readonly ImpactOutcome Impact;
        /// <summary>Dano final aplicado à vida.</summary>
        public readonly int FinalDamage;
        /// <summary>Termos da F1.</summary>
        public readonly DamageTerms Terms;
        /// <summary>Marcas finais.</summary>
        public readonly HitResultFlags Flags;

        /// <summary>Monta o resultado. Uso esperado: só o resolvedor e os testes.</summary>
        public HitResult(in DefenseOutcome defense, in PostureOutcome posture, in StatusOutcome status,
            in ImpactOutcome impact, int finalDamage, in DamageTerms terms, HitResultFlags flags)
        {
            Defense = defense;
            Posture = posture;
            Status = status;
            Impact = impact;
            FinalDamage = finalDamage;
            Terms = terms;
            Flags = flags;
        }

        /// <summary>Verdadeiro quando o resultado tem a marca pedida.</summary>
        public bool Has(HitResultFlags flag) => (Flags & flag) == flag;
    }
}
