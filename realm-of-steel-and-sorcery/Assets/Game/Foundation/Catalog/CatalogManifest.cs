using System;
using UnityEngine;

namespace Realm.Foundation.Catalog
{
    /// <summary>Entrada gerada no Editor para catalog.Build(manifest, config) na thread principal.</summary>
    public sealed class CatalogManifest : ScriptableObject
    {
        [Serializable]
        internal struct TypeEntry
        {
            [SerializeField] private string prefix;
            [SerializeField] private string assemblyQualifiedName;

            internal string Prefix => prefix;
            internal string AssemblyQualifiedName => assemblyQualifiedName;
        }

        [Serializable]
        internal struct Alias
        {
            [SerializeField] private string source;
            [SerializeField] private string target;

            internal string Source => source;
            internal string Target => target;
        }

        [SerializeField] private Definition[] definitions = Array.Empty<Definition>();
        [SerializeField] private TypeEntry[] types = Array.Empty<TypeEntry>();
        [SerializeField] private Alias[] aliases = Array.Empty<Alias>();
        [SerializeField] private string[] retired = Array.Empty<string>();

        internal ReadOnlySpan<Definition> Definitions => definitions;
        internal ReadOnlySpan<TypeEntry> Types => types;
        internal ReadOnlySpan<Alias> Aliases => aliases;
        internal ReadOnlySpan<string> Retired => retired;
    }
}
