using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Ordens do Frame data (5) ao ActionPlayer, por ator; único caminho do 5 até o 4 (ADR-002, emenda C2).
    /// </summary>
    /// <example>
    /// <code>PlayResult r = commands.PlayAction(actor, action, isCancel: false);</code>
    /// </example>
    public interface IActionCommandSink
    {
        /// <summary>Toca a ação; ator morto devolve <c>IgnoredDead</c>, ID inexistente <c>UnknownAction</c>.</summary>
        /// <param name="actor">Ator.</param>
        /// <param name="action">Ação.</param>
        /// <param name="isCancel">Se a ordem cancela a atual.</param>
        /// <returns>O resultado.</returns>
        PlayResult PlayAction(ActorId actor, ActionId action, bool isCancel);
    }
}
