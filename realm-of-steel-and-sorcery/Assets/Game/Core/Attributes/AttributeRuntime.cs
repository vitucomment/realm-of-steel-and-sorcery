using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.Attributes
{
    /// <summary>Limite de runtime; ausente vira infinito.</summary>
    public readonly struct AttributeLimit
    {
        /// <summary>Piso.</summary>
        public readonly float Min;
        /// <summary>Teto.</summary>
        public readonly float Max;

        /// <summary>Cria o limite.</summary>
        public AttributeLimit(float min, float max)
        {
            Min = min;
            Max = max;
        }

        internal static AttributeLimit From(AttributeLimitData data) => data == null
            ? new AttributeLimit(float.NegativeInfinity, float.PositiveInfinity)
            : new AttributeLimit(data.hasMin ? data.min : float.NegativeInfinity, data.hasMax ? data.max : float.PositiveInfinity);
    }

    /// <summary>Chave de atributo montada (imutável).</summary>
    public sealed class AttributeDefinition
    {
        internal AttributeDefinition(AttributeKey key, string name, AttributeDefinitionData data)
        {
            Key = key;
            Name = name;
            Kind = data.kind;
            Default = data.defaultValue;
            PlayerLimit = AttributeLimit.From(data.playerLimit);
            EnemyLimit = AttributeLimit.From(data.enemyLimit);
            Displayed = data.displayed;
        }

        /// <summary>Índice denso.</summary>
        public AttributeKey Key { get; }
        /// <summary>Nome (ex.: <c>vida_max</c>).</summary>
        public string Name { get; }
        /// <summary>Inteiro ou fração.</summary>
        public AttributeValueKind Kind { get; }
        /// <summary>Padrão.</summary>
        public float Default { get; }
        /// <summary>Limites do jogador.</summary>
        public AttributeLimit PlayerLimit { get; }
        /// <summary>Limites dos demais atores.</summary>
        public AttributeLimit EnemyLimit { get; }
        /// <summary>Exibida ao jogador.</summary>
        public bool Displayed { get; }

        /// <summary>Limite para o tipo de ator: jogador usa o seu, os demais o de inimigo.</summary>
        public AttributeLimit LimitFor(ActorKind kind) => kind == ActorKind.Player ? PlayerLimit : EnemyLimit;
    }

    /// <summary>Coeficientes da F2 de runtime.</summary>
    public readonly struct PrimaryFormula
    {
        /// <summary>Vitalidade → vida.</summary>
        public readonly float VitalityToLife;
        /// <summary>Vitalidade → postura.</summary>
        public readonly float VitalityToPosture;
        /// <summary>Força → postura.</summary>
        public readonly float StrengthToPosture;
        /// <summary>Intelecto → mana.</summary>
        public readonly float IntellectToMana;
        /// <summary>Força → % dano físico.</summary>
        public readonly float StrengthToPhysicalPct;
        /// <summary>Intelecto → % dano mágico.</summary>
        public readonly float IntellectToMagicPct;
        /// <summary>Força → % dano de postura.</summary>
        public readonly float StrengthToPostureDamagePct;
        /// <summary>Destreza → % velocidade de ação.</summary>
        public readonly float DexterityToActionSpeedPct;
        /// <summary>Destreza → % regeneração de postura.</summary>
        public readonly float DexterityToPostureRegenPct;
        /// <summary>Primário neutro nos percentuais.</summary>
        public readonly int NeutralPrimary;

        internal PrimaryFormula(PrimaryFormulaData d)
        {
            d ??= new PrimaryFormulaData();
            VitalityToLife = d.vitalityToLife;
            VitalityToPosture = d.vitalityToPosture;
            StrengthToPosture = d.strengthToPosture;
            IntellectToMana = d.intellectToMana;
            StrengthToPhysicalPct = d.strengthToPhysicalPct;
            IntellectToMagicPct = d.intellectToMagicPct;
            StrengthToPostureDamagePct = d.strengthToPostureDamagePct;
            DexterityToActionSpeedPct = d.dexterityToActionSpeedPct;
            DexterityToPostureRegenPct = d.dexterityToPostureRegenPct;
            NeutralPrimary = d.neutralPrimary;
        }
    }

    /// <summary>Classe do jogador montada (imutável).</summary>
    public sealed class PlayerClassDefinition
    {
        internal PlayerClassDefinition(PlayerClassData d)
        {
            Primaries = new PrimaryStats(d.strength, d.vitality, d.dexterity, d.intellect);
            LifeBase = d.lifeBase;
            PostureBase = d.postureBase;
            ManaBase = d.manaBase;
            Formula = new PrimaryFormula(d.formula);
        }

        /// <summary>Primários iniciais.</summary>
        public PrimaryStats Primaries { get; }
        /// <summary>vida_classe.</summary>
        public float LifeBase { get; }
        /// <summary>postura_classe.</summary>
        public float PostureBase { get; }
        /// <summary>mana_classe.</summary>
        public float ManaBase { get; }
        /// <summary>Coeficientes da F2.</summary>
        public PrimaryFormula Formula { get; }
    }

    /// <summary>Arquétipo montado (imutável): bases resolvidas para um array por chave, com o padrão onde faltar.</summary>
    public sealed class ArchetypeDefinition
    {
        private readonly float[] _bases;

        internal ArchetypeDefinition(string id, ActorKind kind, int modifierCapacity, float[] bases, PlayerClassDefinition playerClass)
        {
            Id = id;
            ActorKind = kind;
            ModifierCapacity = modifierCapacity;
            _bases = bases;
            PlayerClass = playerClass;
        }

        /// <summary>ID da definição.</summary>
        public string Id { get; }
        /// <summary>Tipo de ator.</summary>
        public ActorKind ActorKind { get; }
        /// <summary>Capacidade da lista de modificadores.</summary>
        public int ModifierCapacity { get; }
        /// <summary>Classe do jogador; nula para outros tipos.</summary>
        public PlayerClassDefinition PlayerClass { get; }
        /// <summary>Bases por chave (somente leitura).</summary>
        public ReadOnlySpan<float> Bases => _bases;

        /// <summary>Base de uma chave.</summary>
        public float BaseOf(AttributeKey key) => _bases[key.Index];
    }
}
