namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Limites da arena para módulos sem engine; serviço do SceneContext da arena (lote do TD, decisão 15).
    /// </summary>
    /// <example>
    /// <code>var registry = new ActorRegistry(limits.MaxActors, diagnostics);</code>
    /// </example>
    public interface IArenaLimits
    {
        /// <summary>Máximo de atores vivos.</summary>
        int MaxActors { get; }

        /// <summary>Máximo de janelas de acerto ativas.</summary>
        int MaxActiveHitWindows { get; }

        /// <summary>Máximo de alvos.</summary>
        int MaxTargets { get; }
    }
}
