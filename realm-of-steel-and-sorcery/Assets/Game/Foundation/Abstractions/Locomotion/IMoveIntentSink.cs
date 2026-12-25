using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Recebe a intenção de movimento na etapa 1; implementado pela Locomoção (lote do TD, decisão 19).
    /// </summary>
    /// <example>
    /// <code>moveSink.SetIntent(player, in intent);</code>
    /// </example>
    public interface IMoveIntentSink
    {
        /// <summary>Define a intenção do ator neste passo; sem chamada no passo, intenção zero.</summary>
        /// <param name="actor">Ator.</param>
        /// <param name="intent">Intenção do passo.</param>
        void SetIntent(ActorId actor, in MoveIntent intent);
    }
}
