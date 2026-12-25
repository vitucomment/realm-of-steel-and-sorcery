using System;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Token de uma inscrição num <see cref="IStepEventSource{T}"/>; descarte ao sair do contexto (ADR-008 §5).
    /// </summary>
    /// <remarks>
    /// <para>Guarda o dono da inscrição, o índice do assinante na tabela do dono e a geração desse índice. A
    /// geração faz um token velho não remover um assinante novo que reaproveitou o mesmo índice.</para>
    /// <para><c>default</c> não aponta para nenhum assinante: é o que volta de uma inscrição recusada
    /// (<c>Subscribe</c> depois de <c>Seal()</c>), e descartá-lo não faz nada. Descartar duas vezes (ou descartar
    /// duas cópias do mesmo token) também não faz nada na segunda vez. <see cref="Dispose"/> não aloca.</para>
    /// <para>Thread-safety: segue o dono; os canais de passo são só da thread principal.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// SubscriptionToken token = source.Subscribe(hud);   // composição
    /// // ... arena descarregada:
    /// token.Dispose();                                  // remove a inscrição; repetir não faz nada
    /// </code>
    /// </example>
    public readonly struct SubscriptionToken : IDisposable
    {
        private readonly ISubscriptionOwner _owner;
        private readonly int _slot;
        private readonly int _generation;

        /// <summary>Cria o token. Só o dono da inscrição (o canal) chama.</summary>
        /// <param name="owner">Dono da inscrição; <c>null</c> equivale a <c>default</c>.</param>
        /// <param name="slot">Índice do assinante na tabela do dono.</param>
        /// <param name="generation">Geração do índice no momento da inscrição (diferente de zero).</param>
        /// <example><code>return new SubscriptionToken(this, slot, _generations[slot]);</code></example>
        public SubscriptionToken(ISubscriptionOwner owner, int slot, int generation)
        {
            _owner = owner;
            _slot = slot;
            _generation = generation;
        }

        /// <summary>Dono da inscrição, ou <c>null</c> no token <c>default</c>.</summary>
        /// <example><code>bool mine = ReferenceEquals(token.Owner, this);</code></example>
        public ISubscriptionOwner Owner => _owner;

        /// <summary>Índice do assinante na tabela do dono.</summary>
        /// <example><code>int slot = token.Slot;</code></example>
        public int Slot => _slot;

        /// <summary>Geração do índice no momento da inscrição; <c>0</c> no token <c>default</c>.</summary>
        /// <example><code>bool current = _generations[token.Slot] == token.Generation;</code></example>
        public int Generation => _generation;

        /// <summary><c>true</c> se o token veio de uma inscrição aceita (pode já ter sido descartado).</summary>
        /// <example><code>if (!token.IsValid) { /* inscrição recusada */ }</code></example>
        public bool IsValid => _owner != null;

        /// <summary>Remove a inscrição do dono. Sem efeito no token <c>default</c> ou já descartado. Não aloca.</summary>
        /// <example><code>token.Dispose();</code></example>
        public void Dispose()
        {
            _owner?.Release(in this);
        }
    }
}
