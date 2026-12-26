namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Executa a sequência de carga de cena na thread principal (GDD 59, regra 12). O fim da carga volta
    /// como pedido: <c>state.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));</c>.
    /// </summary>
    public interface ISceneTransitioner
    {
        /// <summary>Começa a carregar a cena. Ex.: <c>transitioner.BeginLoad("Arena");</c></summary>
        void BeginLoad(string scene);

        /// <summary>A cena existe nos dados (comparação exata, sensível a caixa). Ex.: <c>transitioner.CanLoad("Arena")</c>.</summary>
        bool CanLoad(string scene);
    }

    /// <summary>Fecha o processo. Ex.: <c>quitter.Quit();</c> chama <c>Application.Quit</c> no adaptador real.</summary>
    public interface IApplicationQuitter
    {
        /// <summary>Fecha a aplicação sem passar por ouvintes de encerramento.</summary>
        void Quit();
    }
}
