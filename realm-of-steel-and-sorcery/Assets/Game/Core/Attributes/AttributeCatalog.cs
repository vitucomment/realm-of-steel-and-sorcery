using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.Attributes
{
    /// <summary>
    /// Catálogo de atributos montado (ADR-008 §1): chaves densas 0..N−1 pela ordem ordinal dos IDs (determinística),
    /// recursos vida, mana e postura, e as definições de runtime imutáveis lidas por <see cref="IDataCatalog{T}"/>.
    /// </summary>
    public sealed class AttributeCatalog
    {
        /// <summary>Prefixo das chaves de atributo.</summary>
        public const string AttributePrefix = "atributo.";

        private readonly AttributeDefinition[] _byKey;
        private readonly Dictionary<string, AttributeKey> _byName;

        private AttributeCatalog(AttributeDefinition[] byKey, Dictionary<string, AttributeKey> byName,
            HandleTable<AttributeDefinition> attributes, HandleTable<ArchetypeDefinition> archetypes)
        {
            _byKey = byKey;
            _byName = byName;
            Attributes = attributes;
            Archetypes = archetypes;
        }

        /// <summary>Número de chaves (N).</summary>
        public int Count => _byKey.Length;

        /// <summary>Definições de atributo por handle.</summary>
        public IDataCatalog<AttributeDefinition> Attributes { get; }

        /// <summary>Arquétipos e classes por handle.</summary>
        public IDataCatalog<ArchetypeDefinition> Archetypes { get; }

        /// <summary>Definição de uma chave.</summary>
        public AttributeDefinition this[AttributeKey key] => _byKey[key.Index];

        /// <summary>Chave pelo nome. Só na composição; o jogo usa <see cref="AttributeKeys"/>.</summary>
        public bool TryGetKey(string name, out AttributeKey key) => _byName.TryGetValue(name, out key);

        /// <summary>
        /// Monta o catálogo e resolve <paramref name="keys"/> uma única vez. Falha nomeando a chave de código ausente.
        /// </summary>
        public static AttributeCatalog Build(IAttributeContent content, AttributeKeys keys)
        {
            if (content == null) throw new ArgumentNullException(nameof(content));
            if (keys == null) throw new ArgumentNullException(nameof(keys));

            var attributeEntries = new List<ContentEntry<AttributeDefinitionData>>(content.Attributes);
            attributeEntries.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

            var byKey = new AttributeDefinition[attributeEntries.Count];
            var byName = new Dictionary<string, AttributeKey>(attributeEntries.Count, StringComparer.Ordinal);
            var attributes = new HandleTable<AttributeDefinition>(attributeEntries.Count);
            for (int i = 0; i < attributeEntries.Count; i++)
            {
                ContentEntry<AttributeDefinitionData> entry = attributeEntries[i];
                string name = NameOf(entry.Id);
                if (byName.ContainsKey(name)) throw new InvalidOperationException($"Atributo repetido: '{entry.Id}'.");
                var key = new AttributeKey(i);
                byKey[i] = new AttributeDefinition(key, name, entry.Data ?? new AttributeDefinitionData());
                byName.Add(name, key);
                attributes.Set(entry.Handle, byKey[i]);
            }

            keys.Resolve(name =>
            {
                if (byName.TryGetValue(name, out AttributeKey key)) return key;
                throw new InvalidOperationException($"Chave de atributo exigida pelo código ausente do catálogo: '{name}'.");
            });

            var archetypes = new HandleTable<ArchetypeDefinition>(content.Archetypes.Count);
            foreach (ContentEntry<ArchetypeData> entry in content.Archetypes)
                archetypes.Set(entry.Handle, BuildArchetype(entry, byKey, byName));

            return new AttributeCatalog(byKey, byName, attributes, archetypes);
        }

        private static string NameOf(string id)
        {
            if (id == null || !id.StartsWith(AttributePrefix, StringComparison.Ordinal) || id.Length == AttributePrefix.Length)
                throw new InvalidOperationException($"ID de atributo fora do formato '{AttributePrefix}<nome>': '{id}'.");
            return id.Substring(AttributePrefix.Length);
        }

        private static ArchetypeDefinition BuildArchetype(ContentEntry<ArchetypeData> entry, AttributeDefinition[] byKey,
            Dictionary<string, AttributeKey> byName)
        {
            ArchetypeData data = entry.Data ?? new ArchetypeData();
            var bases = new float[byKey.Length];
            for (int i = 0; i < bases.Length; i++) bases[i] = byKey[i].Default;
            foreach (AttributeBaseData b in data.bases ?? Array.Empty<AttributeBaseData>())
            {
                if (b == null) continue;
                if (!byName.TryGetValue(b.attribute ?? string.Empty, out AttributeKey key))
                    throw new InvalidOperationException($"Arquétipo '{entry.Id}' usa a chave inexistente '{b.attribute}'.");
                bases[key.Index] = b.value;
            }
            PlayerClassDefinition playerClass = data.actorKind == ActorKind.Player
                ? new PlayerClassDefinition(data.playerClass ?? new PlayerClassData())
                : null;
            return new ArchetypeDefinition(entry.Id, data.actorKind, data.modifierCapacity, bases, playerClass);
        }
    }

    /// <summary>Tabela por valor de handle, montada uma vez; leitura sem alocação.</summary>
    internal sealed class HandleTable<T> : IDataCatalog<T> where T : class
    {
        private T[] _items;

        internal HandleTable(int capacity) => _items = new T[Math.Max(1, capacity + 1)];

        internal void Set(DefHandle handle, T item)
        {
            if (!handle.IsValid) throw new ArgumentException("Handle inválido na montagem.", nameof(handle));
            if (handle.Value >= _items.Length) Array.Resize(ref _items, handle.Value + 1);
            if (_items[handle.Value] != null) throw new InvalidOperationException($"Handle {handle.Value} repetido.");
            _items[handle.Value] = item;
        }

        public bool TryGet(DefHandle handle, out T data)
        {
            int index = handle.Value;
            data = index > 0 && index < _items.Length ? _items[index] : null;
            return data != null;
        }
    }
}
