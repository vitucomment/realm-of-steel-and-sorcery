namespace Realm.Foundation.Catalog
{
    /// <summary>
    /// Onde um validador de dono registra o que achou na definição em validação (ADR-004 Key Interfaces). O contexto
    /// já sabe o ID e o caminho do asset. Ex.: <c>ctx.Error("janela_fora_da_acao", "Janela ativa termina depois da ação.");</c>
    /// </summary>
    public interface IValidationContext
    {
        /// <summary>Erro: bloqueia o build (catalogo-013).</summary>
        void Error(string code, string message);

        /// <summary>Aviso: vai ao console e ao relatório.</summary>
        void Warning(string code, string message);
    }
}
