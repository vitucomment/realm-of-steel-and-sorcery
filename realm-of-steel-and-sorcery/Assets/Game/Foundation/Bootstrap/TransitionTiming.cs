namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// F2 do GDD 59: quanto a transição espera entre os dois fades e se a tela de carregamento aparece.
    /// Funções puras, em segundos reais (UiTime). Ex.: <c>TransitionTiming.Wait(0.6, 0.5, 0.5, 1.0)</c> dá 1,5.
    /// </summary>
    public static class TransitionTiming
    {
        /// <summary>A tela aparece só quando a carga passa do limiar; o limite é inclusivo (0,5 s com limiar 0,5 não mostra).</summary>
        public static bool ShowsScreen(double loadSeconds, double thresholdSeconds) => loadSeconds > thresholdSeconds;

        /// <summary>
        /// t_espera = (t_carga ≤ limiar_tela) ? t_carga : max(t_carga, t_exibicao + t_min_tela).
        /// <paramref name="displaySeconds"/> é medido desde o início da carga até o primeiro quadro visível da tela.
        /// </summary>
        public static double Wait(double loadSeconds, double displaySeconds, double thresholdSeconds, double minScreenSeconds)
        {
            if (!ShowsScreen(loadSeconds, thresholdSeconds)) return loadSeconds;
            double screenEnd = displaySeconds + minScreenSeconds;
            return loadSeconds > screenEnd ? loadSeconds : screenEnd;
        }

        /// <summary>t_transicao = t_fade_saida + t_espera + t_fade_entrada.</summary>
        public static double Total(double fadeOutSeconds, double waitSeconds, double fadeInSeconds) =>
            fadeOutSeconds + waitSeconds + fadeInSeconds;
    }
}
