using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.FrameData
{
    /// <summary>Pedido voluntário no buffer do ator (ADR-009 §2): um por ator, o mais recente substitui.</summary>
    public struct VoluntaryRequest
    {
        /// <summary>Pedido (categoria ou ação específica, origem).</summary>
        public ActionRequest Request;
        /// <summary>Idade em quadros de ação.</summary>
        public int AgeFrames;
        /// <summary>Há pedido válido.</summary>
        public bool Valid;
        /// <summary>Nasceu neste passo (recebe só o avanço do próprio Tick).</summary>
        public bool BornThisStep;
    }

    /// <summary>Escrita voluntária (Input 1, IA 20): vai ao buffer.</summary>
    public interface IActionRequestSink
    {
        /// <summary>Pedido voluntário; ID velho é ignorado.</summary>
        void Request(ActorId actor, in ActionRequest request);
    }
}
