using System.Collections.Generic;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Operação assíncrona de cena. Ex.: <c>while (!load.IsDone) yield return null;</c></summary>
    public interface ISceneOperation
    {
        /// <summary>A operação terminou.</summary>
        bool IsDone { get; }
    }

    /// <summary>
    /// Operações de cena usadas pelo <see cref="SceneTransitioner"/>; o adaptador real usa SceneManager com
    /// carga aditiva, e os testes trocam por um falso.
    /// </summary>
    public interface ISceneOps
    {
        /// <summary>Começa a carga aditiva. Devolve nulo se a cena não existe no build.</summary>
        ISceneOperation LoadAdditive(string path);

        /// <summary>Começa a descarga da cena de conteúdo.</summary>
        ISceneOperation Unload(string path);

        /// <summary>Torna a cena ativa, liga os SceneContext dela ao contexto global e devolve os participantes de prontidão.</summary>
        IReadOnlyList<IReadinessParticipant> Activate(string path, ServiceRegistry services);
    }
}
