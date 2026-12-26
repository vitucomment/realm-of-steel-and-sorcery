namespace Realm.Core.Input
{
    /// <summary>
    /// Reconhecedor de gesto de um botão (GDD 1, F3; estados Solto → Apertado → Solto nesta story). Alimentado pelas
    /// bordas do <see cref="InputEdgeBuffer"/> em ordem de carimbo. Botão sem <c>segurar</c> mapeado emite
    /// <c>toque</c> no aperto, com <c>instante_do_pedido = t_apertado</c>; botão com <c>segurar</c> emite
    /// <c>toque</c> só na soltura antes de <c>t_segurar</c>. Segurar, soltar e aperto são da story 011.
    /// </summary>
    /// <example>
    /// <code>if (recognizer.OnEdge(edge, out double requestTime)) router.EmitTap(requestTime);</code>
    /// </example>
    public struct GestureRecognizer
    {
        private readonly bool _hasHold;
        private readonly double _holdTime;
        private bool _pressed;
        private double _pressedAt;

        /// <summary>Cria o reconhecedor.</summary>
        /// <param name="hasHold">O botão tem <c>segurar</c> mapeado na tabela de controles.</param>
        /// <param name="holdTime"><c>t_segurar</c>, em segundos de tempo real.</param>
        public GestureRecognizer(bool hasHold, double holdTime)
        {
            _hasHold = hasHold;
            _holdTime = holdTime;
            _pressed = false;
            _pressedAt = 0.0;
        }

        /// <summary>Botão apertado no momento.</summary>
        public bool IsPressed => _pressed;

        /// <summary>Processa uma borda do botão.</summary>
        /// <param name="edge">Borda, em ordem de carimbo.</param>
        /// <param name="tapTime">Instante do pedido do toque, se houve toque.</param>
        /// <returns>Verdadeiro se a borda gerou um <c>toque</c>.</returns>
        public bool OnEdge(in InputEdge edge, out double tapTime)
        {
            tapTime = 0.0;
            switch (edge.Phase)
            {
                case EdgePhase.Started:
                    if (_pressed) return false;
                    _pressed = true;
                    _pressedAt = edge.Time;
                    if (_hasHold) return false;
                    tapTime = edge.Time;
                    return true;

                case EdgePhase.Canceled:
                    if (!_pressed) return false;
                    _pressed = false;
                    if (!_hasHold || edge.Time - _pressedAt >= _holdTime) return false;
                    tapTime = edge.Time;
                    return true;

                default:
                    return false;
            }
        }
    }
}
