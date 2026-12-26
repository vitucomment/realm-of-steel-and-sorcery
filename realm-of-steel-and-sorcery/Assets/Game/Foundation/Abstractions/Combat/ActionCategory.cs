namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Categoria de um <see cref="ActionRequest"/> (ADR-009, emenda C13).
    /// </summary>
    /// <remarks>Uso: <c>new ActionRequest(category, id, source)</c>.</remarks>
    public enum ActionCategory
    {
        /// <summary>Sem categoria (pedido de ação específica).</summary>
        None = 0,
        /// <summary>ataque_fraco.</summary>
        LightAttack,
        /// <summary>ataque_forte.</summary>
        HeavyAttack,
        /// <summary>skill.</summary>
        Skill,
        /// <summary>magia.</summary>
        Magic,
        /// <summary>esquiva.</summary>
        Dodge,
        /// <summary>defesa.</summary>
        Defense,
        /// <summary>reacao.</summary>
        Reaction,
        /// <summary>morte.</summary>
        Death,
        /// <summary>interacao.</summary>
        Interaction,
    }
}
