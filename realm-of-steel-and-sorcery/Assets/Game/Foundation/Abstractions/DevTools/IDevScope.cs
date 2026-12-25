namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Escopo de dev: <c>Resolve</c> procura primeiro no publicado, depois no runtime (lote do TD, decisão 13b).
    /// </summary>
    /// <example>
    /// <code>scope.Publish&lt;IDevRegistry&gt;(registry); // núcleo, Order 0</code>
    /// </example>
    public interface IDevScope : IServiceResolver
    {
        /// <summary>Publica uma instância no escopo; publicar um tipo que o runtime registra é erro.</summary>
        /// <typeparam name="T">Tipo publicado.</typeparam>
        /// <param name="instance">Instância.</param>
        void Publish<T>(T instance) where T : class;
    }
}
