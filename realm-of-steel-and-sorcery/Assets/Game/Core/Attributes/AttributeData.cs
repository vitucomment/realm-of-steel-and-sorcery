using System;
using Realm.Foundation.Abstractions;

namespace Realm.Core.Attributes
{
    /// <summary>Tipo do valor de uma chave (GDD 58, regra 2): inteiro arredonda a F4.</summary>
    public enum AttributeValueKind
    {
        /// <summary>Número inteiro.</summary>
        Integer,
        /// <summary>Fração.</summary>
        Fraction,
    }

    /// <summary>Limite opcional de uma chave para um tipo de ator.</summary>
    [Serializable]
    public sealed class AttributeLimitData
    {
        /// <summary>Tem piso.</summary>
        public bool hasMin;
        /// <summary>Piso.</summary>
        public float min;
        /// <summary>Tem teto.</summary>
        public bool hasMax;
        /// <summary>Teto.</summary>
        public float max;
    }

    /// <summary>
    /// DTO de <c>atributo.&lt;nome&gt;</c> (ADR-008 §1, padrão Authoring). O nome da chave é o segundo nível do ID.
    /// Campos públicos e congelados; o runtime lê a cópia imutável <see cref="AttributeDefinition"/>.
    /// </summary>
    [Serializable]
    public sealed class AttributeDefinitionData
    {
        /// <summary>Inteiro ou fração.</summary>
        public AttributeValueKind kind = AttributeValueKind.Fraction;
        /// <summary>Valor padrão.</summary>
        public float defaultValue;
        /// <summary>Limites do jogador.</summary>
        public AttributeLimitData playerLimit = new AttributeLimitData();
        /// <summary>Limites dos demais atores (inimigo, chefe).</summary>
        public AttributeLimitData enemyLimit = new AttributeLimitData();
        /// <summary>Exibida ao jogador (publica AttributeChanged).</summary>
        public bool displayed;
    }

    /// <summary>Valor de base de uma chave num arquétipo, pelo nome.</summary>
    [Serializable]
    public sealed class AttributeBaseData
    {
        /// <summary>Nome da chave (ex.: <c>vida_max</c>).</summary>
        public string attribute = string.Empty;
        /// <summary>Valor de base.</summary>
        public float value;
    }

    /// <summary>Coeficientes da F2 (Tuning Knobs do GDD 58; padrões do GDD).</summary>
    [Serializable]
    public sealed class PrimaryFormulaData
    {
        /// <summary>Vitalidade → vida_max_base.</summary>
        public float vitalityToLife = 10f;
        /// <summary>Vitalidade → postura_max_base.</summary>
        public float vitalityToPosture = 3f;
        /// <summary>Força → postura_max_base.</summary>
        public float strengthToPosture = 2f;
        /// <summary>Intelecto → mana_max_base.</summary>
        public float intellectToMana = 8f;
        /// <summary>Força → percentual de mult_dano_fisico.</summary>
        public float strengthToPhysicalPct = 0.03f;
        /// <summary>Intelecto → percentual de mult_dano_magico.</summary>
        public float intellectToMagicPct = 0.03f;
        /// <summary>Força → percentual de mult_dano_postura.</summary>
        public float strengthToPostureDamagePct = 0.02f;
        /// <summary>Destreza → percentual de mult_vel_acao.</summary>
        public float dexterityToActionSpeedPct = 0.01f;
        /// <summary>Destreza → percentual de mult_regen_postura.</summary>
        public float dexterityToPostureRegenPct = 0.02f;
        /// <summary>Valor neutro dos primários nos percentuais (10).</summary>
        public int neutralPrimary = 10;
    }

    /// <summary>DTO da classe do jogador (<c>atributos.jogador.&lt;classe&gt;</c>): primários iniciais, bases e F2.</summary>
    [Serializable]
    public sealed class PlayerClassData
    {
        /// <summary>Força inicial.</summary>
        public int strength = 1;
        /// <summary>Vitalidade inicial.</summary>
        public int vitality = 1;
        /// <summary>Destreza inicial.</summary>
        public int dexterity = 1;
        /// <summary>Intelecto inicial.</summary>
        public int intellect = 1;
        /// <summary>vida_classe.</summary>
        public float lifeBase;
        /// <summary>postura_classe.</summary>
        public float postureBase;
        /// <summary>mana_classe.</summary>
        public float manaBase;
        /// <summary>Coeficientes da F2.</summary>
        public PrimaryFormulaData formula = new PrimaryFormulaData();
    }

    /// <summary>
    /// DTO de <c>atributos.&lt;arquetipo&gt;</c> e <c>atributos.jogador.&lt;classe&gt;</c>: tipo de ator (seleciona os
    /// limites), capacidade da lista de modificadores e bases por nome. <see cref="playerClass"/> só vale para o jogador.
    /// </summary>
    [Serializable]
    public sealed class ArchetypeData
    {
        /// <summary>Tipo de ator.</summary>
        public ActorKind actorKind = ActorKind.Enemy;
        /// <summary>Capacidade fixa da lista de modificadores da ficha.</summary>
        public int modifierCapacity = 48;
        /// <summary>Bases escritas direto (inimigos) ou além da F2 (jogador).</summary>
        public AttributeBaseData[] bases = Array.Empty<AttributeBaseData>();
        /// <summary>Classe do jogador; ignorada para outros tipos de ator.</summary>
        public PlayerClassData playerClass = new PlayerClassData();
    }
}
