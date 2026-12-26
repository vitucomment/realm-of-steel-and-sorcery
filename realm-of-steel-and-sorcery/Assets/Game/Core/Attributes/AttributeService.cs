using System;
using Realm.Core.Attributes.Writing;
using Realm.Shared;

namespace Realm.Core.Attributes
{
    /// <summary>
    /// Serviço das fichas (ADR-008 §1 e §3). Interno e com implementação explícita: quem referencia só
    /// <c>Realm.Core.Attributes</c> não alcança a escrita. Uma ficha por <see cref="ActorId.Slot"/>, de capacidade fixa:
    /// <c>base[N]</c>, <c>final[N]</c>, bitset de chaves sujas e lista plana de modificadores. Só recálculo, na ordem da
    /// F1, percorrendo a lista inteira filtrada pela chave; leitura numa chave limpa é O(1) e não aloca.
    /// </summary>
    internal sealed class AttributeService : IAttributeReader, IResourceReader, IResourceWriter, IModifierWriter, IPrimaryStatsWriter
    {
        private readonly AttributeCatalog _catalog;
        private readonly Sheet[] _sheets;

        /// <summary>Cria o serviço com uma vaga de ficha por slot de ator.</summary>
        internal AttributeService(AttributeCatalog catalog, int slotCapacity)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            if (slotCapacity < 1) throw new ArgumentOutOfRangeException(nameof(slotCapacity));
            _sheets = new Sheet[slotCapacity];
        }

        /// <summary>
        /// Cria a ficha do ator a partir do arquétipo: bases copiadas, todas as chaves sujas, lista de modificadores com a
        /// capacidade do arquétipo. É a única alocação da ficha.
        /// </summary>
        internal void CreateSheet(ActorId actor, ArchetypeDefinition archetype)
        {
            if (archetype == null) throw new ArgumentNullException(nameof(archetype));
            if ((uint)actor.Slot >= (uint)_sheets.Length) throw new ArgumentOutOfRangeException(nameof(actor));
            var limits = new AttributeLimit[_catalog.Count];
            for (int i = 0; i < limits.Length; i++) limits[i] = _catalog[new AttributeKey(i)].LimitFor(archetype.ActorKind);
            _sheets[actor.Slot] = new Sheet(actor, archetype, limits);
        }

        /// <summary>Libera a ficha do ator; um ID de geração antiga não libera a do ocupante novo.</summary>
        internal void ReleaseSheet(ActorId actor)
        {
            if (TryGetSheet(actor, out _)) _sheets[actor.Slot] = null;
        }

        /// <summary>O ator tem ficha viva desta geração.</summary>
        internal bool HasSheet(ActorId actor) => TryGetSheet(actor, out _);

        float IAttributeReader.Get(ActorId actor, AttributeKey key)
        {
            if (!TryGetSheet(actor, out Sheet sheet) || !sheet.Owns(key)) return 0f;
            if (sheet.IsDirty(key)) sheet.Recalculate(key);
            return sheet.Final[key.Index];
        }

        bool IModifierWriter.Add(ActorId actor, in Modifier modifier)
        {
            if (!TryGetSheet(actor, out Sheet sheet) || !sheet.Owns(modifier.Key)) return false;
            return sheet.AddOrReplace(modifier);
        }

        bool IModifierWriter.AddRange(ActorId actor, ReadOnlySpan<Modifier> modifiers)
        {
            if (!TryGetSheet(actor, out Sheet sheet)) return false;
            foreach (Modifier m in modifiers) if (!sheet.Owns(m.Key)) return false;
            if (sheet.Modifiers.Length - sheet.Count < sheet.CountNewTuples(modifiers)) return false;
            foreach (Modifier m in modifiers) sheet.AddOrReplace(m);
            return true;
        }

        void IModifierWriter.RemoveSource(ActorId actor, SourceId source)
        {
            if (TryGetSheet(actor, out Sheet sheet)) sheet.RemoveSource(source);
        }

        AttributeFlags IAttributeReader.GetFlags(ActorId actor, AttributeKey key)
        {
            if (!TryGetSheet(actor, out Sheet sheet) || !sheet.Owns(key)) return AttributeFlags.None;
            if (sheet.IsDirty(key)) sheet.Recalculate(key);
            return sheet.Flags[key.Index];
        }
        int IAttributeReader.GetBreakdown(ActorId actor, AttributeKey key, Span<ModifierView> destination) => throw Pending("atributos-011");
        float IAttributeReader.GetDamageTakenMultiplier(ActorId actor, ElementKey element) => throw Pending("atributos-010");
        ResourceValue IResourceReader.Get(ActorId actor, ResourceKey resource) => throw Pending("atributos-013");
        ResourceChange IResourceWriter.Alter(ActorId actor, ResourceKey resource, float delta, SourceId source, ResourceWriteReason reason) => throw Pending("atributos-013");
        void IResourceWriter.SetFloor(ActorId actor, ResourceKey resource, float floor, SourceId source) => throw Pending("atributos-013");
        void IPrimaryStatsWriter.SetPrimaries(ActorId actor, in PrimaryStats primaries) => throw Pending("atributos-008");

        private bool TryGetSheet(ActorId actor, out Sheet sheet)
        {
            sheet = (uint)actor.Slot < (uint)_sheets.Length ? _sheets[actor.Slot] : null;
            return sheet != null && sheet.Owner == actor;
        }

        private static NotImplementedException Pending(string story) => new NotImplementedException("Comportamento da ficha: " + story + ".");

        /// <summary>Estado de uma ficha. Arrays alocados uma vez, na criação.</summary>
        private sealed class Sheet
        {
            internal readonly ActorId Owner;
            internal readonly float[] Base;
            internal readonly float[] Final;
            internal readonly Modifier[] Modifiers;
            internal readonly AttributeFlags[] Flags;
            private readonly AttributeLimit[] _limits;
            private readonly ulong[] _dirty;
            internal int Count;

            internal Sheet(ActorId owner, ArchetypeDefinition archetype, AttributeLimit[] limits)
            {
                int keyCount = limits.Length;
                Owner = owner;
                _limits = limits;
                Flags = new AttributeFlags[keyCount];
                Base = archetype.Bases.ToArray();
                Final = new float[keyCount];
                Modifiers = new Modifier[Math.Max(0, archetype.ModifierCapacity)];
                _dirty = new ulong[(keyCount + 63) / 64];
                for (int i = 0; i < keyCount; i++) MarkDirty(i);
            }

            internal bool Owns(AttributeKey key) => (uint)key.Index < (uint)Final.Length;
            internal bool IsDirty(AttributeKey key) => (_dirty[key.Index >> 6] & (1UL << (key.Index & 63))) != 0;
            private void MarkDirty(int index) => _dirty[index >> 6] |= 1UL << (index & 63);
            private void MarkClean(int index) => _dirty[index >> 6] &= ~(1UL << (index & 63));

            /// <summary>
            /// Mesma <c>(chave, fonte, operação)</c> substitui no lugar, sem consumir capacidade (decisão 16 do lote do
            /// TD); tupla nova vai ao fim. Lista cheia recusa só tupla nova.
            /// </summary>
            internal bool AddOrReplace(in Modifier modifier)
            {
                int existing = Find(modifier.Key, modifier.Source, modifier.Op, Count);
                if (existing >= 0) Modifiers[existing] = modifier;
                else if (Count == Modifiers.Length) return false;
                else Modifiers[Count++] = modifier;
                MarkDirty(modifier.Key.Index);
                return true;
            }

            /// <summary>Quantas tuplas do lote ainda não estão na ficha nem se repetem antes no próprio lote.</summary>
            internal int CountNewTuples(ReadOnlySpan<Modifier> batch)
            {
                int fresh = 0;
                for (int i = 0; i < batch.Length; i++)
                {
                    ref readonly Modifier m = ref batch[i];
                    if (Find(m.Key, m.Source, m.Op, Count) >= 0) continue;
                    bool repeated = false;
                    for (int j = 0; j < i && !repeated; j++)
                        repeated = batch[j].Key == m.Key && batch[j].Op == m.Op && batch[j].Source.Equals(m.Source);
                    if (!repeated) fresh++;
                }
                return fresh;
            }

            private int Find(AttributeKey key, SourceId source, ModifierOp op, int count)
            {
                for (int i = 0; i < count; i++)
                {
                    ref readonly Modifier m = ref Modifiers[i];
                    if (m.Key == key && m.Op == op && m.Source.Equals(source)) return i;
                }
                return -1;
            }

            /// <summary>
            /// Tira todas as entradas da fonte, compactando a lista sem mudar a ordem das restantes, e suja as chaves
            /// afetadas. Fonte ausente não faz nada.
            /// </summary>
            internal void RemoveSource(SourceId source)
            {
                int write = 0;
                for (int read = 0; read < Count; read++)
                {
                    if (Modifiers[read].Source.Equals(source))
                    {
                        MarkDirty(Modifiers[read].Key.Index);
                        continue;
                    }
                    if (write != read) Modifiers[write] = Modifiers[read];
                    write++;
                }
                for (int i = write; i < Count; i++) Modifiers[i] = default;
                Count = write;
            }

            /// <summary>
            /// F1: limitar((base + Σ planos) × (1 + Σ percentuais) × Π multiplicadores, mín, máx), com os limites do tipo
            /// de ator. <see cref="AttributeFlags.AtLimit"/> liga quando o valor antes do limite sai da faixa.
            /// </summary>
            internal void Recalculate(AttributeKey key)
            {
                float flat = 0f, percent = 0f, product = 1f;
                for (int i = 0; i < Count; i++)
                {
                    ref readonly Modifier m = ref Modifiers[i];
                    if (m.Key != key) continue;
                    switch (m.Op)
                    {
                        case ModifierOp.Flat: flat += m.Value; break;
                        case ModifierOp.Percent: percent += m.Value; break;
                        case ModifierOp.Multiplier: product *= m.Value; break;
                    }
                }
                float raw = (Base[key.Index] + flat) * (1f + percent) * product;
                AttributeLimit limit = _limits[key.Index];
                float clamped = raw < limit.Min ? limit.Min : raw > limit.Max ? limit.Max : raw;
                Final[key.Index] = clamped;
                Flags[key.Index] = clamped != raw ? AttributeFlags.AtLimit : AttributeFlags.None;
                MarkClean(key.Index);
            }
        }
    }
}
