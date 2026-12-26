using Realm.Foundation.Abstractions;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Componente de cena que recebe os serviços da própria cena logo depois do Bind do <see cref="SceneContext"/>
    /// (instaladores rodados e serviços iniciados), sem busca global. Ex.: o ArenaSpawner pede a população inicial.
    /// </summary>
    public interface ISceneContextListener
    {
        /// <summary>Serviços da cena prontos. Chamado uma vez, na thread principal, durante a carga.</summary>
        void OnContextBound(IServiceResolver services);
    }
}
