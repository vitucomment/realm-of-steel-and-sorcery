using System;
using System.Collections.Generic;
using Realm.Core.Attributes;
using Realm.Core.Attributes.Writing;
using Realm.Core.Damage;
using Realm.Shared;

namespace Realm.Tests.EditMode.Core.Damage.Fakes
{
    /// <summary>IAttributeReader falso: valores por (ator, chave) e multiplicador de resistência por (ator, elemento).</summary>
    internal sealed class FakeAttributes : IAttributeReader
    {
        private readonly Dictionary<(ActorId, int), float> _values = new Dictionary<(ActorId, int), float>();
        private readonly Dictionary<(ActorId, int), float> _taken = new Dictionary<(ActorId, int), float>();
        internal int Reads;

        internal FakeAttributes Set(ActorId actor, AttributeKey key, float value) { _values[(actor, key.Index)] = value; return this; }
        internal FakeAttributes SetResistance(ActorId actor, ElementKey element, float resist) { _taken[(actor, element.Index)] = 1f - resist; return this; }

        public float Get(ActorId actor, AttributeKey key)
        {
            Reads++;
            return _values.TryGetValue((actor, key.Index), out float v) ? v : 0f;
        }

        public float GetDamageTakenMultiplier(ActorId actor, ElementKey element) =>
            _taken.TryGetValue((actor, element.Index), out float v) ? v : 1f;

        public AttributeFlags GetFlags(ActorId actor, AttributeKey key) => AttributeFlags.None;
        public int GetBreakdown(ActorId actor, AttributeKey key, Span<ModifierView> destination) => 0;
    }

    /// <summary>IResourceWriter falso: grava cada Alter.</summary>
    internal sealed class FakeResourceWriter : IResourceWriter
    {
        internal readonly List<(ActorId Actor, ResourceKey Resource, float Delta, ResourceWriteReason Reason)> Alters =
            new List<(ActorId, ResourceKey, float, ResourceWriteReason)>();

        public ResourceChange Alter(ActorId actor, ResourceKey resource, float delta, SourceId source, ResourceWriteReason reason)
        {
            Alters.Add((actor, resource, delta, reason));
            return new ResourceChange(true, false, false, 100f, 100f + delta, 100f);
        }

        public void SetFloor(ActorId actor, ResourceKey resource, float floor, SourceId source) { }
    }

    /// <summary>Tabela de tipos de dano falsa.</summary>
    internal sealed class FakeDamageTypes : IDamageTypeTable
    {
        internal static readonly DefHandle Physical = new DefHandle(101);
        internal static readonly DefHandle Fire = new DefHandle(102);
        internal static readonly ElementKey PhysicalElement = new ElementKey(0);
        internal static readonly ElementKey FireElement = new ElementKey(1);

        public bool TryGet(DefHandle damageType, out DamageTypeInfo info)
        {
            if (damageType.Value == Physical.Value) { info = new DamageTypeInfo(true, PhysicalElement); return true; }
            if (damageType.Value == Fire.Value) { info = new DamageTypeInfo(false, FireElement); return true; }
            info = default;
            return false;
        }
    }

    /// <summary>DamageTuning com os padrões do GDD 15 (Tuning Knobs): piso 0,2, ponto fraco 1,5, contra 1,25, quebra 1,5.</summary>
    internal static class DamageTuningFactory
    {
        internal static DamageTuning GddDefaults() => new DamageTuning(0.2f, 1.5f, 1.25f, 1.5f);
    }
}
