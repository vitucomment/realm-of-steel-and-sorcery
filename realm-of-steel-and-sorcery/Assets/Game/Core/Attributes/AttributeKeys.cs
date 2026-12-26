using System;
using System.Collections.Generic;
using Realm.Shared;

namespace Realm.Core.Attributes
{
    /// <summary>
    /// Chaves usadas pelo código, resolvidas por nome uma única vez na composição (ADR-008 §1) e injetadas.
    /// Nenhuma busca por texto durante o jogo. Uma segunda resolução é recusada.
    /// </summary>
    public sealed class AttributeKeys
    {
        /// <summary>Nomes exigidos, na ordem dos campos.</summary>
        public static readonly IReadOnlyList<string> RequiredNames = Array.AsReadOnly(new[]
        {
            "vida_max", "mana_max", "postura_max", "dano_fisico", "dano_magico", "mult_dano_fisico", "mult_dano_magico",
            "mult_dano_postura", "defesa_fisica", "mult_vel_movimento", "mult_vel_acao", "mult_regen_postura",
            "nivel_super_armor_base",
        });

        /// <summary>Já resolvidas.</summary>
        public bool IsResolved { get; private set; }

        /// <summary>vida_max.</summary>
        public AttributeKey LifeMax { get; private set; }
        /// <summary>mana_max.</summary>
        public AttributeKey ManaMax { get; private set; }
        /// <summary>postura_max.</summary>
        public AttributeKey PostureMax { get; private set; }
        /// <summary>dano_fisico.</summary>
        public AttributeKey PhysicalDamage { get; private set; }
        /// <summary>dano_magico.</summary>
        public AttributeKey MagicDamage { get; private set; }
        /// <summary>mult_dano_fisico.</summary>
        public AttributeKey PhysicalDamageMult { get; private set; }
        /// <summary>mult_dano_magico.</summary>
        public AttributeKey MagicDamageMult { get; private set; }
        /// <summary>mult_dano_postura.</summary>
        public AttributeKey PostureDamageMult { get; private set; }
        /// <summary>defesa_fisica.</summary>
        public AttributeKey PhysicalDefense { get; private set; }
        /// <summary>mult_vel_movimento.</summary>
        public AttributeKey MoveSpeedMult { get; private set; }
        /// <summary>mult_vel_acao.</summary>
        public AttributeKey ActionSpeedMult { get; private set; }
        /// <summary>mult_regen_postura.</summary>
        public AttributeKey PostureRegenMult { get; private set; }
        /// <summary>nivel_super_armor_base.</summary>
        public AttributeKey SuperArmorBase { get; private set; }

        /// <summary>Recurso vida.</summary>
        public ResourceKey Life { get; private set; }
        /// <summary>Recurso mana.</summary>
        public ResourceKey Mana { get; private set; }
        /// <summary>Recurso postura.</summary>
        public ResourceKey Posture { get; private set; }

        internal void Resolve(Func<string, AttributeKey> byName)
        {
            if (IsResolved) throw new InvalidOperationException("AttributeKeys já foi resolvido; a resolução por nome acontece uma vez só.");
            LifeMax = byName("vida_max");
            ManaMax = byName("mana_max");
            PostureMax = byName("postura_max");
            PhysicalDamage = byName("dano_fisico");
            MagicDamage = byName("dano_magico");
            PhysicalDamageMult = byName("mult_dano_fisico");
            MagicDamageMult = byName("mult_dano_magico");
            PostureDamageMult = byName("mult_dano_postura");
            PhysicalDefense = byName("defesa_fisica");
            MoveSpeedMult = byName("mult_vel_movimento");
            ActionSpeedMult = byName("mult_vel_acao");
            PostureRegenMult = byName("mult_regen_postura");
            SuperArmorBase = byName("nivel_super_armor_base");
            Life = new ResourceKey(0);
            Mana = new ResourceKey(1);
            Posture = new ResourceKey(2);
            IsResolved = true;
        }
    }
}
