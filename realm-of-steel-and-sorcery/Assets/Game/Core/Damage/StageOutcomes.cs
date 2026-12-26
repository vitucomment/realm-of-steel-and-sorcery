using Realm.Shared;

namespace Realm.Core.Damage
{
    /// <summary>Resposta do estágio de defesa (regra 5.2 do GDD 15).</summary>
    public enum DefenseKind : byte
    {
        /// <summary>Sem defesa.</summary>
        None = 0,
        /// <summary>Bloqueio; o estágio 3 aplica <see cref="DefenseOutcome.BlockFactor"/>.</summary>
        Block = 1,
        /// <summary>Parry; o resolvedor pula os estágios 3 e 5.</summary>
        Parry = 2,
        /// <summary>Contramágica (VS); mesmo pulo do parry.</summary>
        Counterspell = 3,
    }

    /// <summary>Anotação do estágio de defesa (13/23).</summary>
    public readonly struct DefenseOutcome
    {
        /// <summary>Tipo de defesa.</summary>
        public readonly DefenseKind Kind;
        /// <summary>Fração do dano que passa (1 sem bloqueio, 0 em parry).</summary>
        public readonly float BlockFactor;

        /// <summary>Cria a anotação.</summary>
        public DefenseOutcome(DefenseKind kind, float blockFactor)
        {
            Kind = kind;
            BlockFactor = blockFactor;
        }

        /// <summary>Sem defesa: fator 1.</summary>
        public static DefenseOutcome NoDefense => new DefenseOutcome(DefenseKind.None, 1f);

        /// <summary>Parry ou contramágica: o dano ao alvo termina aqui.</summary>
        public bool EndsTargetDamage => Kind == DefenseKind.Parry || Kind == DefenseKind.Counterspell;
    }

    /// <summary>Quem recebe a postura.</summary>
    public enum PostureRecipient : byte
    {
        /// <summary>O alvo do pacote.</summary>
        Target = 0,
        /// <summary>O atacante (parry).</summary>
        Attacker = 1,
    }

    /// <summary>Anotação do estágio de postura (16).</summary>
    public readonly struct PostureOutcome
    {
        /// <summary>Quem recebeu a postura.</summary>
        public readonly PostureRecipient Recipient;
        /// <summary>Postura aplicada.</summary>
        public readonly float Applied;
        /// <summary>A postura quebrou neste acerto.</summary>
        public readonly bool Broken;

        /// <summary>Cria a anotação.</summary>
        public PostureOutcome(PostureRecipient recipient, float applied, bool broken)
        {
            Recipient = recipient;
            Applied = applied;
            Broken = broken;
        }
    }

    /// <summary>Anotação do estágio de efeitos de estado (17, VS, opcional).</summary>
    public readonly struct StatusOutcome
    {
        /// <summary>Efeito aplicado; inválido quando nenhum.</summary>
        public readonly DefHandle Effect;
        /// <summary>Quantos efeitos o golpe aplicou.</summary>
        public readonly byte AppliedCount;

        /// <summary>Cria a anotação.</summary>
        public StatusOutcome(DefHandle effect, byte appliedCount)
        {
            Effect = effect;
            AppliedCount = appliedCount;
        }
    }

    /// <summary>Anotação do estágio de impacto (18).</summary>
    public readonly struct ImpactOutcome
    {
        /// <summary>Quadros de hit-stop pedidos.</summary>
        public readonly int HitStopFrames;
        /// <summary>Nível de reação pedido ao Frame data, 0 a 3.</summary>
        public readonly byte ReactionLevel;
        /// <summary>Empurrão pedido à Locomoção.</summary>
        public readonly Float3 Knockback;

        /// <summary>Cria a anotação.</summary>
        public ImpactOutcome(int hitStopFrames, byte reactionLevel, Float3 knockback)
        {
            HitStopFrames = hitStopFrames;
            ReactionLevel = reactionLevel;
            Knockback = knockback;
        }
    }
}
