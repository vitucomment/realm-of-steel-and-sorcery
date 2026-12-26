using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Adaptador de SceneManager com carga aditiva; a cena Bootstrap nunca é descarregada.</summary>
    public class UnitySceneOps : ISceneOps
    {
        private sealed class Operation : ISceneOperation
        {
            private readonly AsyncOperation _operation;
            internal Operation(AsyncOperation operation) => _operation = operation;
            public bool IsDone => _operation == null || _operation.isDone;
        }

        /// <inheritdoc/>
        public ISceneOperation LoadAdditive(string path)
        {
            AsyncOperation operation = StartLoad(path);
            return operation == null ? null : new Operation(operation);
        }

        /// <summary>Carga aditiva; os testes do Editor carregam cenas fora do build por aqui.</summary>
        protected virtual AsyncOperation StartLoad(string path) =>
            SceneUtility.GetBuildIndexByScenePath(path) < 0 ? null : SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive);

        /// <inheritdoc/>
        public ISceneOperation Unload(string path) => new Operation(SceneManager.UnloadSceneAsync(path));

        /// <inheritdoc/>
        public IReadOnlyList<IReadinessParticipant> Activate(string path, ServiceRegistry services)
        {
            Scene scene = SceneManager.GetSceneByPath(path);
            SceneManager.SetActiveScene(scene);
            var participants = new List<IReadinessParticipant>();
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (var context in root.GetComponentsInChildren<SceneContext>(true))
                    context.Bind(services, participants);
            return participants;
        }
    }
}
