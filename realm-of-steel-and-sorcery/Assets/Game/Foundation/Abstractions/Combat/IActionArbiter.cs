using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Leitura do Frame data, sem efeito colateral, igual para jogador e IA (ADR-009, Key Interfaces;
    /// lote do TD, decisões 20 e 23).
    /// </summary>
    /// <example>
    /// <code>if (arbiter.WouldAccept(actor, in request)) sink.Request(actor, in request);</code>
    /// </example>
    public interface IActionArbiter
    {
        /// <summary>Estado de combate do ator.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>O estado.</returns>
        CombatState GetState(ActorId actor);

        /// <summary>Ação em execução.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>A ação.</returns>
        ActionId GetCurrentAction(ActorId actor);

        /// <summary>Quadro de referência da ação atual.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>O quadro.</returns>
        int GetReferenceFrame(ActorId actor);

        /// <summary>Janela ativa neste passo.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <param name="kind">Tipo de janela.</param>
        /// <returns><c>true</c> se ativa.</returns>
        bool IsWindowActive(ActorId actor, WindowKind kind);

        /// <summary>Invulnerável no intervalo (prev, cur].</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns><c>true</c> se invulnerável.</returns>
        bool IsInvulnerable(ActorId actor);

        /// <summary>Nível de superarmadura no intervalo (prev, cur]; 0 se nenhuma.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>O nível.</returns>
        int GetSuperArmorLevel(ActorId actor);

        /// <summary>Limite de giro em °/s de ação; 0 fora da janela de giro.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>O limite.</returns>
        float GetTurnLimit(ActorId actor);

        /// <summary>Equivale a <see cref="GetMobilitySpeed"/> &gt; 0.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns><c>true</c> na janela de mobilidade.</returns>
        bool HasMobility(ActorId actor);

        /// <summary>Velocidade da mobilidade em m/s; 0 fora da janela (decisão 20).</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>A velocidade.</returns>
        float GetMobilitySpeed(ActorId actor);

        /// <summary>Fase da ação atual (decisão 23).</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <returns>A fase.</returns>
        ActionPhase GetPhase(ActorId actor);

        /// <summary>Se o pedido seria aceito agora.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <param name="request">Pedido avaliado.</param>
        /// <returns><c>true</c> se aceito.</returns>
        bool WouldAccept(ActorId actor, in ActionRequest request);

        /// <summary>Quadros até uma janela aceitar o pedido; -1 se nunca.</summary>
        /// <param name="actor">Ator consultado.</param>
        /// <param name="request">Pedido avaliado.</param>
        /// <returns>Quadros, ou -1.</returns>
        int FramesUntilWindowAccepting(ActorId actor, in ActionRequest request);
    }
}
