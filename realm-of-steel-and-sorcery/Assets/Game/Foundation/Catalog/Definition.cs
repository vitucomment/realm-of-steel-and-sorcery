using System;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Realm.Foundation.Catalog
{
    /// <summary>Contrato na thread principal. Ex.: [DefinitionType("item", "Inventario")] class Item : Definition { }.</summary>
    public abstract class Definition : ScriptableObject
    {
        [SerializeField] private string id = "";
        [SerializeField] private string tipo = "";
        [SerializeField] private string chave_nome = "";
        [SerializeField] private DefinitionRef[] tags = Array.Empty<DefinitionRef>();
        [SerializeField] private int versao_dados = 1;

        [NonSerialized] private ReadOnlyCollection<DefinitionRef> _tags;

        /// <summary>ID estável, como item.espada_longa_ferro.</summary>
        public string Id => id;
        /// <summary>Prefixo registrado, como item.</summary>
        public string Type => tipo;
        /// <summary>Chave de localização, como item.espada_longa_ferro.nome.</summary>
        public string NameKey => chave_nome;
        /// <summary>Versão para migração de saves, inicialmente 1.</summary>
        public int DataVersion => versao_dados;
        /// <summary>Referências somente leitura. Ex.: def.Tags[0].Id.</summary>
        public ReadOnlyCollection<DefinitionRef> Tags =>
            _tags ??= Array.AsReadOnly((DefinitionRef[])tags.Clone());

        /// <summary>Descarta as cópias somente leitura depois de uma restauração da verificação de integridade.</summary>
        internal void ResetCaches() => _tags = null;
    }
}
