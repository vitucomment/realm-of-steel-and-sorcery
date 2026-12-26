using System;
using Realm.Core.FrameData;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.Input
{
    /// <summary>
    /// Etapa 1 (ADR-003 §5): consome as bordas do passo, passa cada uma ao <see cref="GestureRecognizer"/> do
    /// botão e traduz o gesto em <see cref="ActionRequest"/> pela tabela de controles, entregue por
    /// <see cref="IActionRequestSink.Request"/> no mesmo passo, antes da arbitragem (ADR-009). O Input entrega e
    /// não espera resposta; o buffer, a idade e a aceitação são do Frame data. O pedido segue o formato do ADR-009
    /// (categoria, ação específica, origem); a direção vem do instantâneo do passo, não do pedido. Não aloca no passo.
    /// </summary>
    /// <example>
    /// <code>router.Consume(tick.RealEndTime, edges, playerActor);   // etapa 1, antes da arbitragem</code>
    /// </example>
    public sealed class GestureRequestRouter
    {
        private readonly IActionRequestSink _sink;
        private readonly GestureRecognizer[] _recognizers;
        private readonly bool[] _hasTap;
        private readonly ActionRequest[] _tapRequests;
        private readonly InputEdge[] _scratch;

        /// <summary>Cria o roteador. Resolve a tabela uma vez, aqui; o passo só indexa.</summary>
        /// <param name="actionNames">Nomes das ações do mapa, pelo índice usado nas bordas.</param>
        /// <param name="controls">Tabela de controles do personagem (ex.: <c>controle.guerreiro</c>).</param>
        /// <param name="holdTime"><c>t_segurar</c>, de <c>InputTuning.HoldTime</c>.</param>
        /// <param name="resolver">Resolve <c>specificAction</c> para <see cref="ActionId"/>; nulo se nenhuma linha usa.</param>
        /// <param name="sink">Buffer de pedidos do Frame data.</param>
        /// <param name="edgesPerStep">Máximo de bordas consumidas por passo (as restantes ficam para o passo seguinte).</param>
        public GestureRequestRouter(string[] actionNames, ControlTable controls, float holdTime,
            IActionIdResolver resolver, IActionRequestSink sink, int edgesPerStep)
        {
            if (actionNames == null) throw new ArgumentNullException(nameof(actionNames));
            if (controls == null) throw new ArgumentNullException(nameof(controls));
            if (edgesPerStep < 1) throw new ArgumentOutOfRangeException(nameof(edgesPerStep));
            _sink = sink ?? throw new ArgumentNullException(nameof(sink));

            int n = actionNames.Length;
            _recognizers = new GestureRecognizer[n];
            _hasTap = new bool[n];
            _tapRequests = new ActionRequest[n];
            _scratch = new InputEdge[edgesPerStep];
            for (int i = 0; i < n; i++)
            {
                string name = actionNames[i];
                if (string.IsNullOrEmpty(name)) continue;
                _recognizers[i] = new GestureRecognizer(controls.HasHold(name), holdTime);
                if (!controls.TryGet(name, InputGesture.Tap, out ControlRequest row)) continue;

                ActionId specific = ActionId.None;
                if (!string.IsNullOrEmpty(row.SpecificAction) && resolver != null)
                    resolver.TryResolve(row.SpecificAction, out specific);
                _hasTap[i] = true;
                _tapRequests[i] = new ActionRequest(row.Category, specific, RequestSource.Input);
            }
        }

        /// <summary>
        /// Consome as bordas com carimbo até o fim do passo e entrega os pedidos de toque ao ator, em ordem de
        /// carimbo.
        /// </summary>
        /// <param name="stepEndRealTime">Fim do passo em tempo real de interface (inclusivo).</param>
        /// <param name="edges">Buffer de bordas do Input.</param>
        /// <param name="player">Ator jogador; com <c>None</c> as bordas são consumidas sem pedido.</param>
        /// <returns>Pedidos entregues.</returns>
        public int Consume(double stepEndRealTime, InputEdgeBuffer edges, ActorId player)
        {
            int delivered = 0;
            int count = edges.Consume(stepEndRealTime, _scratch);
            for (int e = 0; e < count; e++)
            {
                int i = _scratch[e].ActionIndex;
                if ((uint)i >= (uint)_recognizers.Length) continue;
                if (!_recognizers[i].OnEdge(_scratch[e], out _) || !_hasTap[i] || player == ActorId.None) continue;
                _sink.Request(player, in _tapRequests[i]);
                delivered++;
            }

            return delivered;
        }
    }
}
