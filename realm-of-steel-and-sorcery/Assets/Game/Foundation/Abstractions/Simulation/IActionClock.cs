using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Fonte única de tempo de ação por ator (ADR-002, Key Interfaces). O fim de ação sai por
    /// <see cref="IActionFinishedSink"/>, não por evento (lote do TD, decisão 7).
    /// </summary>
    /// <example>
    /// <code>int frame = clocks.Get(actor).ReferenceFrame;</code>
    /// </example>
    public interface IActionClock
    {
        /// <summary>Ação em execução.</summary>
        ActionId CurrentAction { get; }

        /// <summary>t_acao, em segundos de ação.</summary>
        double ActionTime { get; }

        /// <summary>quadro_ref (F2), a 60 Hz.</summary>
        int ReferenceFrame { get; }

        /// <summary>vel_local × vel_acao do último passo.</summary>
        float EffectiveSpeed { get; }

        /// <summary>Velocidade efetiva igual a 0.</summary>
        bool IsFrozen { get; }
    }
}
