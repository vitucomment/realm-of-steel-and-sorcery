using System.Collections.Generic;
using Realm.Shared;

namespace Realm.Foundation.Catalog
{
    /// <summary>Consultas na thread principal. Resolva uma vez e use Get no combate.</summary>
    public interface IContentCatalog
    {
        /// <summary>Ex.: catalog.Resolve("item.espada_longa_ferro", "Inventario").</summary>
        DefHandle Resolve(string id, string requester);
        /// <summary>Consulta O(1). Ex.: catalog.Get&lt;Item&gt;(handle).</summary>
        T Get<T>(DefHandle handle) where T : Definition;
        /// <summary>Ex.: catalog.TryGet(id, out Item item, "Inventario").</summary>
        bool TryGet<T>(string id, out T def, string requester) where T : Definition;
        /// <summary>Lista por tipo na ordem do manifesto. Ex.: catalog.OfType("item").</summary>
        IReadOnlyList<DefHandle> OfType(string type);
        /// <summary>Lista por tag na ordem do manifesto. Ex.: catalog.WithTag(tagHandle).</summary>
        IReadOnlyList<DefHandle> WithTag(DefHandle tag);
        /// <summary>Versão publicada, por exemplo 1 após o boot.</summary>
        int Version { get; }
    }

    /// <summary>Estado do serviço. Ex.: catalog.State == CatalogState.Ready.</summary>
    public enum CatalogState
    {
        /// <summary>Antes de Build.</summary>
        NotInitialized,
        /// <summary>Após Build bem-sucedido.</summary>
        Ready,
        /// <summary>Falha de montagem, reservada para o tratamento em catalogo-018.</summary>
        Failed
    }
}
