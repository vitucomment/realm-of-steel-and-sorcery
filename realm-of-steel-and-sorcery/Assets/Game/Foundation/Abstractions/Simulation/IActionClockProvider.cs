using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Dá o relógio de ação de um ator (lote do TD, decisão 5). Não guarde a referência além da iteração.
    /// </summary>
    /// <example>
    /// <code>IActionClock clock = provider.Get(actor);</code>
    /// </example>
    public interface IActionClockProvider
    {
        /// <summary>Relógio pré-criado do slot; ator não vivo devolve um relógio nulo (congelado, quadro 0).</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>O relógio do ator.</returns>
        IActionClock Get(ActorId actor);
    }
}
