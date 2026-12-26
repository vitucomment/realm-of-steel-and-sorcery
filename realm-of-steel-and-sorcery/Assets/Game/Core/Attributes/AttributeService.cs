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
            _sheets[actor.Slot] = new Sheet(actor, archetype, _catalog.Count);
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
            if (sheet.Count == sheet.Modifiers.Length) return false;
            sheet.Append(modifier);
            return true;
        }

        bool IModifierWriter.AddRange(ActorId actor, ReadOnlySpan<Modifier> modifiers)
        {
            if (!TryGetSheet(actor, out Sheet sheet)) return false;
            if (sheet.Modifiers.Length - sheet.Count < modifiers.Length) return false;
            foreach (Modifier m in modifiers) if (!sheet.Owns(m.Key)) return false;
            foreach (Modifier m in modifiers) sheet.Append(m);
            return true;
        }

        void IModifierWriter.RemoveSource(ActorId actor, SourceId source)
        {
            if (TryGetSheet(actor, out Sheet sheet)) sheet.RemoveSource(source);
        }

        AttributeFlags IAttributeReader.GetFlags(ActorId actor, AttributeKey key) => throw Pending("atributos-007");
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
            private readonly ulong[] _dirty;
            internal int Count;

            internal Sheet(ActorId owner, ArchetypeDefinition archetype, int keyCount)
            {
                Owner = owner;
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

            internal void Append(in Modifier modifier)
            {
                Modifiers[Count++] = modifier;
                MarkDirty(modifier.Key.Index);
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

            /// <summary>F1 sem o limite (atributos-007): (base + Σ planos) × (1 + Σ percentuais) × Π multiplicadores.</summary>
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
                Final[key.Index] = (Base[key.Index] + flat) * (1f + percent) * product;
                MarkClean(key.Index);
            }
        }
    }
}
