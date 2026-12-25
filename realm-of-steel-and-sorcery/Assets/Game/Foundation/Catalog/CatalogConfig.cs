using UnityEngine;

namespace Realm.Foundation.Catalog
{
    /// <summary>Configuração direta do Bootstrap na thread principal. Ex.: catalog.Build(manifest, config).</summary>
    public sealed class CatalogConfig : ScriptableObject
    {
        // GDD Banco de dados de conteúdo. O idioma efetivo vem de FallbackCode (ADR-013).
        [SerializeField] private int teto_mem_catalogo = 64;
        [SerializeField] private float meta_t_catalogo = 1f;
        [SerializeField] private float teto_consultas_quadro = 0.1f;
        [SerializeField] private int tamanho_max_id = 64;
        [SerializeField] private string idioma_base = "pt-BR";

        /// <summary>Limite fixo na resolução de apelidos, até oito saltos.</summary>
        public const int MaxAliasChain = 8;
        /// <summary>Orçamento de memória em MB, inicialmente 64.</summary>
        public int MemoryLimitMB => teto_mem_catalogo;
        /// <summary>Meta de montagem em segundos, inicialmente 1.</summary>
        public float BuildTargetSeconds => meta_t_catalogo;
        /// <summary>Orçamento de consultas em ms por quadro, inicialmente 0,1.</summary>
        public float QueryBudgetMs => teto_consultas_quadro;
        /// <summary>Comprimento máximo do ID, inicialmente 64.</summary>
        public int MaxIdLength => tamanho_max_id;
        /// <summary>Idioma documental, por exemplo pt-BR.</summary>
        public string BaseLanguage => idioma_base;
    }
}
