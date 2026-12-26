namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Fornece a cena que substitui cena_inicial (Play pelo Editor com uma cena de conteúdo aberta, bootstrap-013;
    /// sobrescrita do Debug 56). Ex.: <c>provider.ScenePath</c> devolve "Assets/Arena/Arena.unity" ou nulo.
    /// </summary>
    public interface IInitialSceneProvider
    {
        /// <summary>Caminho da cena pedida, ou nulo/vazio para usar cena_inicial.</summary>
        string ScenePath { get; }
    }

    /// <summary>Chaves partilhadas entre o gancho de Editor e o runtime, sem estado vivo entre sessões.</summary>
    public static class PlayModeSceneKeys
    {
        /// <summary>Chave do SessionState com o caminho da cena aberta antes do Play.</summary>
        public const string OpenScene = "Realm.Bootstrap.OpenScene";

        /// <summary>Caminho da cena persistente.</summary>
        public const string BootstrapScene = "Assets/Scenes/Bootstrap.unity";
    }
}
