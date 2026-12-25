using System;
using System.Collections.Generic;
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

        /// <summary>Estado da montagem, inicialmente NotStarted.</summary>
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
            _handles = new Dictionary<string, DefHandle>(entries.Length, StringComparer.Ordinal);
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
                    // Materializa a cópia somente leitura no boot, fora do combate.
                    _ = _definitions[handle.Value].Tags;
                }
                State = CatalogState.Ready;
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        /// <inheritdoc/>
        public DefHandle Resolve(string id, string requester) =>
            State == CatalogState.Ready && id != null && _handles.TryGetValue(id, out var handle)
                ? handle : default;

        /// <inheritdoc/>
        public T Get<T>(DefHandle handle) where T : Definition =>
            handle.IsValid && handle.Value < _definitions.Length ? _definitions[handle.Value] as T : null;

        /// <inheritdoc/>
        public bool TryGet<T>(string id, out T def, string requester) where T : Definition
        {
            def = Get<T>(Resolve(id, requester));
            return def != null;
        }

        /// <inheritdoc/>
        public IReadOnlyList<DefHandle> OfType(string type) =>
            throw new NotSupportedException("Índice por tipo previsto em catalogo-002.");

        /// <inheritdoc/>
        public IReadOnlyList<DefHandle> WithTag(DefHandle tag) =>
            throw new NotSupportedException("Índice por tag previsto em catalogo-002.");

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
            State = CatalogState.NotStarted;
        }
    }
}
