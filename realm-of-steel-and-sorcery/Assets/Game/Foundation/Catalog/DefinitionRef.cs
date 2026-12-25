using System;
using UnityEngine;

namespace Realm.Foundation.Catalog
{
    /// <summary>Referência textual serializada, por exemplo tag.arma.espada.</summary>
    [Serializable]
    public struct DefinitionRef
    {
        [SerializeField] private string id;

        /// <summary>Cria uma referência, como new DefinitionRef("tag.arma.espada").</summary>
        public DefinitionRef(string id) => this.id = id;

        /// <summary>Identificador para catalog.Resolve(referencia.Id, solicitante).</summary>
        public string Id => id;
    }
}
