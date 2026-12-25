namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Dono de inscrições que emite <see cref="SubscriptionToken"/> (por exemplo, o canal de eventos de passo,
    /// ADR-008 §5). <see cref="SubscriptionToken.Dispose"/> chama <see cref="Release"/>.
    /// </summary>
    /// <remarks>Quem assina não chama <see cref="Release"/> diretamente: descarta o token.</remarks>
    /// <example>
    /// <code>
    /// void ISubscriptionOwner.Release(in SubscriptionToken token)
    /// {
    ///     if (!ReferenceEquals(token.Owner, this)) return;   // token de outro dono: ignora
    ///     // confere índice e geração, remove o assinante
    /// }
    /// </code>
    /// </example>
    public interface ISubscriptionOwner
    {
        /// <summary>
        /// Remove a inscrição do token. Token de outro dono, já descartado ou de geração velha: sem efeito e sem
        /// diagnóstico. Não pode alocar nem lançar.
        /// </summary>
        /// <param name="token">Token emitido por este dono.</param>
        void Release(in SubscriptionToken token);
    }
}
