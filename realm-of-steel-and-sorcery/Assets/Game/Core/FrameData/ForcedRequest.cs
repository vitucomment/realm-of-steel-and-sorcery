using Realm.Shared;

namespace Realm.Core.FrameData
{
    /// <summary>Tipo de pedido forçado, da menor para a maior prioridade (GDD 5, regra 8).</summary>
    public enum ForcedKind : byte
    {
        /// <summary>Nenhum.</summary>
        None = 0,
        /// <summary>Reação a golpe (Impacto 18).</summary>
        HitReaction = 1,
        /// <summary>Quebra de postura (Postura 16).</summary>
        PostureBreak = 2,
        /// <summary>Morte (Dano 15).</summary>
        Death = 3,
    }

    /// <summary>Pedido forçado (ADR-009 §4): não passa pelo buffer nem precisa de janela; vale no passo seguinte.</summary>
    public readonly struct ForcedRequest
    {
        /// <summary>Tipo.</summary>
        public readonly ForcedKind Kind;
        /// <summary>Ação a tocar.</summary>
        public readonly ActionId Action;
        /// <summary>Nível de impacto (reações).</summary>
        public readonly int ImpactLevel;

        /// <summary>Cria o pedido.</summary>
        public ForcedRequest(ForcedKind kind, ActionId action, int impactLevel)
        {
            Kind = kind;
            Action = action;
            ImpactLevel = impactLevel;
        }
    }

    /// <summary>Escrita forçada (15, 16, 18 e DevTools, pela matriz).</summary>
    public interface IForcedRequestSink
    {
        /// <summary>Guarda o melhor forçado do passo para o próximo; ID velho é ignorado.</summary>
        void RequestForced(ActorId actor, in ForcedRequest request);
    }
}
