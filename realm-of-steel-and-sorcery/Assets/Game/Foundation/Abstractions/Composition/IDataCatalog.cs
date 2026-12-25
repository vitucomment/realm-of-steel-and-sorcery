using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Lê os dados simples das definições de um tipo (padrão Authoring; ADR-007, Key Interfaces).
    /// </summary>
    /// <typeparam name="T">DTO de dados da definição.</typeparam>
    /// <example>
    /// <code>if (catalog.TryGet(handle, out ActionAnimationData data)) { /* usa data */ }</code>
    /// </example>
    public interface IDataCatalog<T>
    {
        /// <summary>Procura os dados da definição <paramref name="handle"/>.</summary>
        /// <param name="handle">Handle da definição.</param>
        /// <param name="data">Dados encontrados, ou o padrão de <typeparamref name="T"/>.</param>
        /// <returns><c>true</c> se a definição existe.</returns>
        bool TryGet(DefHandle handle, out T data);
    }
}
