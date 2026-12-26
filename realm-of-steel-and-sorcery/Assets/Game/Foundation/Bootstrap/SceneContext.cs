using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Contexto de uma cena de conteúdo (ADR-003 §1): recebe o contexto global do transicionador, roda os
    /// instaladores da cena num registro próprio (o que faltar vem do global) e expõe os participantes de
    /// prontidão da cena. Nada de busca global; descartado com a cena.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SceneContext : MonoBehaviour
    {
        [SerializeField] private InstallerEntry[] _installers = Array.Empty<InstallerEntry>();

        private ServiceRegistry _services;

        /// <summary>Resolvedor da cena, depois do Bind.</summary>
        public IServiceResolver Services => _services;

        /// <summary>Instaladores da cena, para o gerador de assets e testes.</summary>
        internal void SetInstallers(InstallerEntry[] installers) => _installers = installers ?? Array.Empty<InstallerEntry>();

        /// <summary>Liga a cena ao contexto global e coleta os participantes de prontidão da própria cena.</summary>
        /// <exception cref="InvalidOperationException">Bind repetido.</exception>
        public IReadOnlyList<IReadinessParticipant> Bind(ServiceRegistry global, List<IReadinessParticipant> participants)
        {
            if (_services != null) throw new InvalidOperationException("SceneContext ligado duas vezes.");
            _services = new ServiceRegistry(global);
            var composition = new Composition(message => Debug.Log(message, this), _services);
            composition.InstallGame(_installers);
            composition.Seal();
            _services.InitializeAll();

            var listeners = new List<ISceneContextListener>();
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
                foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (behaviour is IReadinessParticipant participant) participants.Add(participant);
                    if (behaviour is ISceneContextListener listener) listeners.Add(listener);
                }
            foreach (var listener in listeners) listener.OnContextBound(_services);
            return participants;
        }

        private void OnDestroy()
        {
            _services?.Dispose();
            _services = null;
        }
    }
}
