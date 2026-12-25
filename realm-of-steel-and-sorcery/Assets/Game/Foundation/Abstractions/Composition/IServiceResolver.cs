namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Resolve serviços registrados num contexto (ADR-007, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>var registry = resolver.Resolve&lt;IActorRegistry&gt;();</code>
    /// </example>
    public interface IServiceResolver
    {
        /// <summary>Devolve a instância única do serviço <typeparamref name="T"/> no contexto.</summary>
        /// <typeparam name="T">Tipo do serviço.</typeparam>
        /// <returns>A instância registrada.</returns>
        T Resolve<T>() where T : class;
    }
}
