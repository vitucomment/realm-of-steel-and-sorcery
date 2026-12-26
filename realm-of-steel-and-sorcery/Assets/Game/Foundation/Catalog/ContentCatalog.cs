using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Realm.Foundation.Catalog
{
    /// <summary>Serviço da thread principal. Ex.: using var catalog = new ContentCatalog(); catalog.Build(manifest, config);</summary>
    public sealed class ContentCatalog : IContentCatalog, IDisposable
    {
        private Dictionary<string, DefHandle> _handles;
        private Definition[] _definitions = Array.Empty<Definition>();
        private Dictionary<string, IReadOnlyList<DefHandle>> _byType;
        private Dictionary<DefHandle, IReadOnlyList<DefHandle>> _byTag;
        private Dictionary<Type, DataTable> _data;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        private DefinitionIntegrity _integrity;
#endif

        /// <summary>Estado da montagem, inicialmente NotInitialized.</summary>
        public CatalogState State { get; private set; }
        /// <inheritdoc/>
        public int Version => State == CatalogState.Ready ? 1 : 0;

        /// <summary>Monta uma vez na ordem do manifesto. Ex.: catalog.Build(manifest, config).</summary>
        public void Build(CatalogManifest manifest, CatalogConfig config)
        {
            if (State == CatalogState.Ready) throw new InvalidOperationException("Catálogo já montado.");
            if (manifest == null) throw new ArgumentNullException(nameof(manifest));
            if (config == null) throw new ArgumentNullException(nameof(config));

            var entries = manifest.Definitions;
            _handles = new Dictionary<string, DefHandle>(entries.Length + manifest.Aliases.Length, StringComparer.Ordinal);
            _definitions = new Definition[entries.Length + 1];
            try
            {
                for (int i = 0; i < entries.Length; i++)
                {
                    var handle = new DefHandle(i + 1);
                    _handles.Add(entries[i].Id, handle);
#if UNITY_EDITOR
                    _definitions[handle.Value] = Object.Instantiate(entries[i]);
#else
                    _definitions[handle.Value] = entries[i];
#endif
                }
                FlattenAliases(manifest.Aliases);
                BuildIndexes();
                BuildData();
#if DEVELOPMENT_BUILD || UNITY_EDITOR
                _integrity = new DefinitionIntegrity(_definitions);
#endif
                State = CatalogState.Ready;
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        /// <inheritdoc/>
        public DefHandle Resolve(string id, string requester)
        {
            if (State != CatalogState.Ready)
                Debug.LogError($"Catálogo: consulta antes do boot. ID '{id}', solicitante '{requester}'.");
            else if (!string.IsNullOrEmpty(id) && _handles.TryGetValue(id, out var handle))
                return handle;
            else
                Debug.LogError($"Catálogo: ID ausente '{id}', solicitante '{requester}'.");
            return default;
        }

        /// <inheritdoc/>
        public T Get<T>(DefHandle handle) where T : Definition =>
            State == CatalogState.Ready && handle.IsValid && handle.Value < _definitions.Length
                ? _definitions[handle.Value] as T : null;

        /// <inheritdoc/>
        public bool TryGet<T>(string id, out T def, string requester) where T : Definition
        {
            def = Get<T>(Resolve(id, requester));
            return def != null;
        }

        /// <inheritdoc/>
        public IReadOnlyList<DefHandle> OfType(string type)
        {
            if (State != CatalogState.Ready)
                Debug.LogError($"Catálogo: consulta antes do boot. Tipo '{type}'.");
            else if (type != null && _byType.TryGetValue(type, out var items))
                return items;
            return Array.Empty<DefHandle>();
        }

        /// <inheritdoc/>
        public IReadOnlyList<DefHandle> WithTag(DefHandle tag)
        {
            if (State != CatalogState.Ready)
                Debug.LogError($"Catálogo: consulta antes do boot. Tag {tag.Value}.");
            else if (_byTag.TryGetValue(tag, out var items))
                return items;
            return Array.Empty<DefHandle>();
        }

#if DEVELOPMENT_BUILD || UNITY_EDITOR
        /// <summary>
        /// Compara cada definição com o conteúdo gravado na montagem; o que divergiu é restaurado e vai ao log como
        /// erro com ID e campo (ADR-004 §5c). Só em Editor e desenvolvimento. Devolve quantas foram restauradas.
        /// Ex.: o Debug chama a cada intervalo_hash (catalogo-022).
        /// </summary>
        public int VerifyIntegrity() => State == CatalogState.Ready ? _integrity.Verify() : 0;
#endif

        /// <summary>
        /// Leitor dos dados de módulo do DTO <typeparamref name="T"/> (padrão Authoring). O instalador do módulo o
        /// registra: <c>registry.Register(r =&gt; r.Resolve&lt;ContentCatalog&gt;().Data&lt;ActionFrameData&gt;());</c>.
        /// </summary>
        /// <exception cref="InvalidOperationException">Catálogo não montado.</exception>
        public IDataCatalog<T> Data<T>()
        {
            if (State != CatalogState.Ready) throw new InvalidOperationException("Catálogo: dados antes do boot.");
            return _data.TryGetValue(typeof(T), out DataTable table) ? (IDataCatalog<T>)table : EmptyDataCatalog<T>.Instance;
        }

        // Cada definição de dados copia o próprio DTO para a tabela do seu tipo, indexada pelo handle.
        private void BuildData()
        {
            _data = new Dictionary<Type, DataTable>();
            for (int i = 1; i < _definitions.Length; i++)
            {
                if (!(_definitions[i] is IDataDefinition definition)) continue;
                if (!_data.TryGetValue(definition.DataType, out DataTable table))
                    _data.Add(definition.DataType, table = definition.CreateTable(_definitions.Length));
                definition.CopyInto(table, i);
            }
        }

        private void FlattenAliases(ReadOnlySpan<CatalogManifest.Alias> aliases)
        {
            if (aliases.IsEmpty) return;
            var links = new Dictionary<string, string>(aliases.Length, StringComparer.Ordinal);
            foreach (var alias in aliases)
            {
                if (!string.IsNullOrEmpty(alias.Source) && !string.IsNullOrEmpty(alias.Target)
                    && !_handles.ContainsKey(alias.Source))
                    links.Add(alias.Source, alias.Target);
            }

            // Percorre os elos originais mesmo se o sufixo já foi achatado para outra chave.
            foreach (string source in links.Keys)
            {
                string id = source;
                int hops = 0;
                while (hops < CatalogConfig.MaxAliasChain && links.TryGetValue(id, out string target))
                {
                    id = target;
                    hops++;
                }
                if (!links.ContainsKey(id) && _handles.TryGetValue(id, out var handle))
                    _handles.Add(source, handle);
            }
        }

        private void BuildIndexes()
        {
            var types = new Dictionary<string, List<DefHandle>>(StringComparer.Ordinal);
            var tags = new Dictionary<DefHandle, List<DefHandle>>();
            for (int i = 1; i < _definitions.Length; i++)
            {
                var definition = _definitions[i];
                var handle = new DefHandle(i);
                AddToIndex(types, definition.Type, handle);
                foreach (var reference in definition.Tags)
                {
                    string id = reference.Id;
                    if (string.IsNullOrEmpty(id)) continue;
                    if (!id.StartsWith("tag.", StringComparison.Ordinal)) id = "tag." + id;
                    if (_handles.TryGetValue(id, out var tag))
                        AddToIndex(tags, tag, handle);
                }
            }
            _byType = Freeze(types);
            _byTag = Freeze(tags);
        }

        private static void AddToIndex<TKey>(Dictionary<TKey, List<DefHandle>> index, TKey key, DefHandle handle)
        {
            if (!index.TryGetValue(key, out var list))
                index.Add(key, list = new List<DefHandle>());
            // Todas as tags de uma definição são processadas juntas. Evita duplicatas locais e canônicas.
            if (list.Count == 0 || list[list.Count - 1] != handle) list.Add(handle);
        }

        private static Dictionary<TKey, IReadOnlyList<DefHandle>> Freeze<TKey>(Dictionary<TKey, List<DefHandle>> source)
        {
            var result = new Dictionary<TKey, IReadOnlyList<DefHandle>>(source.Count, source.Comparer);
            foreach (var pair in source)
                result.Add(pair.Key, pair.Value.AsReadOnly());
            return result;
        }

        /// <summary>Libera cópias do Editor ao encerrar o contexto. Ex.: catalog.Dispose().</summary>
        public void Dispose()
        {
#if UNITY_EDITOR
            foreach (var copy in _definitions)
            {
                if (copy == null) continue;
                if (Application.isPlaying) Object.Destroy(copy);
                else Object.DestroyImmediate(copy);
            }
#endif
            _definitions = Array.Empty<Definition>();
            _handles = null;
            _byType = null;
            _byTag = null;
            _data = null;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            _integrity = null;
#endif
            State = CatalogState.NotInitialized;
        }
    }
}
