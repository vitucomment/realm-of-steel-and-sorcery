using System;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Registro de fábricas de serviço de um contexto (ADR-007, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>registry.Register&lt;IActorRegistry&gt;(r =&gt; new ActorRegistry(r.Resolve&lt;IArenaLimits&gt;().MaxActors, r.Resolve&lt;IDiagnosticSink&gt;()));</code>
    /// </example>
    public interface IServiceRegistry
    {
        /// <summary>Fábrica preguiçosa, construída uma vez por contexto na primeira resolução.</summary>
        /// <typeparam name="T">Tipo do serviço publicado.</typeparam>
        /// <param name="factory">Fábrica que recebe o resolvedor do contexto.</param>
        void Register<T>(Func<IServiceResolver, T> factory) where T : class;
    }
}
