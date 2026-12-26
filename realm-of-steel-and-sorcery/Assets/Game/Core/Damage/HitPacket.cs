using System;
using Realm.Shared;

namespace Realm.Core.Damage
{
    /// <summary>Flags do pacote de acerto (regra 1 do GDD 15).</summary>
    [Flags]
    public enum HitPacketFlags : byte
    {
        /// <summary>Sem flags.</summary>
        None = 0,
        /// <summary>Pula o estágio de defesa.</summary>
        Unblockable = 1 << 0,
        /// <summary>Pode ser aparado.</summary>
        Parryable = 1 << 1,
        /// <summary>Pula invencibilidade e defesa (ambiente, efeito contínuo).</summary>
        NoDefense = 1 << 2,
    }

    /// <summary>Parte atingida do alvo.</summary>
    public enum HitPart : byte
    {
        /// <summary>Corpo comum.</summary>
        Normal = 0,
        /// <summary>Ponto fraco (multiplica pela F1).</summary>
        WeakPoint = 1,
    }

    /// <summary>
    /// Pacote de acerto (regra 1 do GDD 15; ADR-001 "Tipos do lote"). Unmanaged, só com tipos de
    /// <c>Realm.Shared</c>, para viajar no evento <c>HitResolved</c> sem alocação.
    /// </summary>
    public readonly struct HitPacket
    {
        /// <summary>Quem acertou; o slot 0 é o ambiente.</summary>
        public readonly ActorId Attacker;
        /// <summary>Quem foi acertado.</summary>
        public readonly ActorId Target;
        /// <summary>Ação de origem.</summary>
        public readonly ActionId Action;
        /// <summary>Índice da janela de golpe dentro da ação.</summary>
        public readonly int StrikeWindow;
        /// <summary>Único por ativação da janela, atribuído pelo Ataque (12) antes da varredura.</summary>
        public readonly uint HitId;
        /// <summary>Tipo de dano (físico ou elemento).</summary>
        public readonly DefHandle DamageType;
        /// <summary>Multiplicador do golpe, da ficha da ação.</summary>
        public readonly float HitMultiplier;
        /// <summary>Dano de postura do golpe, da ficha.</summary>
        public readonly float PostureDamage;
        /// <summary>Nível de impacto, 0 a 3.</summary>
        public readonly byte ImpactLevel;
        /// <summary>Flags do pacote.</summary>
        public readonly HitPacketFlags Flags;
        /// <summary>Ponto de contato no mundo.</summary>
        public readonly Float3 ContactPoint;
        /// <summary>Normal do contato.</summary>
        public readonly Float3 Normal;
        /// <summary>Material atingido.</summary>
        public readonly DefHandle Material;
        /// <summary>Parte atingida.</summary>
        public readonly HitPart Part;
        /// <summary>Quadro de simulação do contato.</summary>
        public readonly int Frame;
        /// <summary>Dano base, usado só sem atacante; não negativo.</summary>
        public readonly float BaseDamage;

        /// <summary>Monta um pacote. Só emissores de golpe e o ambiente chamam.</summary>
        public HitPacket(ActorId attacker, ActorId target, ActionId action, int strikeWindow, uint hitId,
            DefHandle damageType, float hitMultiplier, float postureDamage, byte impactLevel, HitPacketFlags flags,
            Float3 contactPoint, Float3 normal, DefHandle material, HitPart part, int frame, float baseDamage)
        {
            Attacker = attacker;
            Target = target;
            Action = action;
            StrikeWindow = strikeWindow;
            HitId = hitId;
            DamageType = damageType;
            HitMultiplier = hitMultiplier;
            PostureDamage = postureDamage;
            ImpactLevel = impactLevel;
            Flags = flags;
            ContactPoint = contactPoint;
            Normal = normal;
            Material = material;
            Part = part;
            Frame = frame;
            BaseDamage = baseDamage;
        }

        /// <summary>Verdadeiro quando o pacote tem a flag pedida.</summary>
        public bool Has(HitPacketFlags flag) => (Flags & flag) == flag;
    }
}
