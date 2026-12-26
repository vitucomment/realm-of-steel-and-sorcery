using System;

namespace Realm.Foundation.Animation
{
    /// <summary>
    /// Contas de tempo da ação (GDD 4, F1 e F2). Funções puras, sem estado.
    /// </summary>
    /// <example>
    /// <code>int frame = ActionTimeMath.ReferenceFrame(0.25); // 15</code>
    /// </example>
    public static class ActionTimeMath
    {
        /// <summary>taxa_referencia (F2): quadros de referência por segundo de ação. Constante do design.</summary>
        public const int ReferenceRate = 60;

        /// <summary>epsilon de F2: absorve o erro de soma de passos em ponto flutuante.</summary>
        public const double FrameEpsilon = 1e-4;

        /// <summary>
        /// Folga para considerar que o tempo chegou ao fim da ação. Bem menor que um passo de 1/60 s; só evita
        /// que 16 passos de 0,05 s somados em double (0,7999…) esperem um passo a mais para terminar.
        /// </summary>
        public const double EndEpsilon = 1e-9;

        /// <summary>quadro_ref = floor(t_acao × 60 + epsilon) (F2).</summary>
        /// <param name="actionTime">t_acao, em segundos.</param>
        /// <returns>Quadro de referência a 60 Hz.</returns>
        public static int ReferenceFrame(double actionTime) =>
            (int)Math.Floor(actionTime * ReferenceRate + FrameEpsilon);

        /// <summary>quadro_clipe = floor(t_acao × fps_clipe + epsilon) (F2).</summary>
        /// <param name="actionTime">t_acao, em segundos.</param>
        /// <param name="clipFps">fps_clipe.</param>
        /// <returns>Quadro do clipe.</returns>
        public static int ClipFrame(double actionTime, float clipFps) =>
            (int)Math.Floor(actionTime * clipFps + FrameEpsilon);

        /// <summary>duracao_clipe = quadros / fps_clipe, em segundos de ação.</summary>
        /// <param name="frameCount">Número de quadros do clipe.</param>
        /// <param name="clipFps">fps_clipe.</param>
        /// <returns>Duração em segundos.</returns>
        public static double Duration(int frameCount, float clipFps) => frameCount / (double)clipFps;

        /// <summary>Avanço de F1: gameDelta × vel_local × vel_acao.</summary>
        /// <param name="gameDelta">Delta de jogo do passo, em segundos.</param>
        /// <param name="localSpeed">vel_local.</param>
        /// <param name="actionSpeed">vel_acao.</param>
        /// <returns>Segundos de ação a somar a t_acao.</returns>
        public static double Advance(double gameDelta, float localSpeed, float actionSpeed) =>
            gameDelta * localSpeed * actionSpeed;
    }
}
