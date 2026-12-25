namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Tipo de ator (ADR-009, <c>IActorRegistry.GetKind</c>).
    /// </summary>
    /// <remarks>Uso: <c>if (registry.GetKind(a) == ActorKind.Boss) { }</c></remarks>
    public enum ActorKind
    {
        /// <summary>Identidade inválida. Não representa um ator que possa nascer.</summary>
        None = -1,

        /// <summary>Ambiente (slot 0).</summary>
        Environment,

        /// <summary>Jogador.</summary>
        Player,

        /// <summary>Inimigo comum.</summary>
        Enemy,

        /// <summary>Chefe.</summary>
        Boss,
    }
}
