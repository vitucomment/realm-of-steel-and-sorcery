namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Âncora de apresentação: Bone(ActorId, CombatBoneId) | World(Float3) | Surface(Float3, Float3) | Ui
    /// (ADR-006, emenda C11; usa Float3 de Realm.Shared).
    /// </summary>
    /// <remarks>Uso: <c>queue.RequestSound(som, in anchor);</c></remarks>
    public readonly struct Anchor
    {
        // assinatura: story do épico apresentação (ADR-006 só dá os casos)
    }
}
