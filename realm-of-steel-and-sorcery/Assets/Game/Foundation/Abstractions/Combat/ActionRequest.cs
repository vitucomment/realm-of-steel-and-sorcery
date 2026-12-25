using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Pedido voluntário de ação (ADR-009, Key Interfaces; colocado em Abstractions pela emenda C13).
    /// </summary>
    /// <example>
    /// <code>var request = new ActionRequest(category, ActionId.None, source);</code>
    /// </example>
    public readonly struct ActionRequest
    {
        /// <summary>Categoria pedida.</summary>
        public readonly ActionCategory Category;

        /// <summary>Ação específica, ou <c>ActionId.None</c>.</summary>
        public readonly ActionId Specific;

        /// <summary>Origem do pedido.</summary>
        public readonly RequestSource Source;

        /// <summary>Cria um pedido.</summary>
        /// <param name="category">Categoria.</param>
        /// <param name="specific">Ação específica.</param>
        /// <param name="source">Origem.</param>
        public ActionRequest(ActionCategory category, ActionId specific, RequestSource source)
        {
            Category = category;
            Specific = specific;
            Source = source;
        }
    }
}
