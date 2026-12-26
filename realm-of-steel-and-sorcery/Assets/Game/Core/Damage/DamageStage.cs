using System;
using Realm.Core.Attributes;
using Realm.Core.Attributes.Writing;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.Damage
{
    /// <summary>Tipo de dano resolvido pelo handle do pacote: físico ou não, e o elemento da resistência.</summary>
    public readonly struct DamageTypeInfo
    {
        /// <summary>Passa pela defesa física.</summary>
        public readonly bool IsPhysical;

        /// <summary>Elemento lido em <c>IAttributeReader.GetDamageTakenMultiplier</c>.</summary>
        public readonly ElementKey Element;

        /// <summary>Cria o tipo.</summary>
        public DamageTypeInfo(bool isPhysical, ElementKey element)
        {
            IsPhysical = isPhysical;
            Element = element;
        }
    }

    /// <summary>Tabela dos tipos de dano do catálogo, montada na carga (sem alocação no passo).</summary>
    public interface IDamageTypeTable
    {
        /// <summary>Tipo do handle; falso se o handle não é um tipo de dano conhecido.</summary>
        bool TryGet(DefHandle damageType, out DamageTypeInfo info);
    }

    /// <summary>
    /// Estágio 3 do pipeline (ADR-001): lê os atributos no momento da resolução por <see cref="IAttributeReader"/>,
    /// aplica a F1 e escreve a vida por <see cref="IResourceWriter.Alter"/> com <see cref="ResourceWriteReason.Damage"/>,
    /// usando o <see cref="ResourceChange"/> devolvido. Nenhum valor de atributo é guardado entre passos.
    /// </summary>
    /// <example>
    /// <code>int dano = stage.Resolve(in packet, in defense, out DamageTerms terms, out ResourceChange change);</code>
    /// </example>
    public sealed class DamageStage
    {
        private readonly IAttributeReader _attributes;
        private readonly IResourceWriter _resources;
        private readonly AttributeKeys _keys;
        private readonly IDamageTypeTable _types;
        private readonly IActionArbiter _arbiter;
        private readonly DamageTuning _tuning;

        /// <summary>Cria o estágio.</summary>
        public DamageStage(IAttributeReader attributes, IResourceWriter resources, AttributeKeys keys,
            IDamageTypeTable types, IActionArbiter arbiter, in DamageTuning tuning)
        {
            _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
            _resources = resources ?? throw new ArgumentNullException(nameof(resources));
            _keys = keys ?? throw new ArgumentNullException(nameof(keys));
            _types = types ?? throw new ArgumentNullException(nameof(types));
            _arbiter = arbiter ?? throw new ArgumentNullException(nameof(arbiter));
            _tuning = tuning;
        }

        /// <summary>
        /// Resolve o dano de um acerto. Atacante sem slot de ator (ambiente, slot 0 ou <c>None</c>) usa
        /// <see cref="HitPacket.BaseDamage"/> com mult_tipo_atk 1. Tipo de dano desconhecido não causa dano.
        /// </summary>
        /// <param name="packet">Pacote do acerto.</param>
        /// <param name="defense">Resultado do estágio 2 (<c>BlockFactor</c>).</param>
        /// <param name="terms">Termos intermediários da F1.</param>
        /// <param name="change">Resultado síncrono da escrita de vida; inválido se não houve escrita.</param>
        /// <returns>dano_final.</returns>
        public int Resolve(in HitPacket packet, in DefenseOutcome defense, out DamageTerms terms, out ResourceChange change)
        {
            change = default;
            if (!_types.TryGet(packet.DamageType, out DamageTypeInfo type))
            {
                terms = default;
                return 0;
            }

            bool environment = packet.Attacker.Slot <= 0;
            var inputs = new DamageInputs
            {
                AttackDamage = environment ? packet.BaseDamage
                    : _attributes.Get(packet.Attacker, type.IsPhysical ? _keys.PhysicalDamage : _keys.MagicDamage),
                HitMultiplier = packet.HitMultiplier,
                AttackTypeMultiplier = environment ? 1f
                    : _attributes.Get(packet.Attacker, type.IsPhysical ? _keys.PhysicalDamageMult : _keys.MagicDamageMult),
                SituationMultiplier = _arbiter.GetState(packet.Target) == CombatState.PostureBroken ? _tuning.BreakMultiplier : 1f,
                IsPhysical = type.IsPhysical,
                TargetDefense = type.IsPhysical ? _attributes.Get(packet.Target, _keys.PhysicalDefense) : 0f,
                ResistanceMultiplier = _attributes.GetDamageTakenMultiplier(packet.Target, type.Element),
                BlockFactor = defense.BlockFactor,
            };

            int final = DamageFormula.Compute(in inputs, _tuning.DefenseFloor, out terms);
            if (final > 0) change = _resources.Alter(packet.Target, _keys.Life, -final, default, ResourceWriteReason.Damage);
            return final;
        }
    }
}
