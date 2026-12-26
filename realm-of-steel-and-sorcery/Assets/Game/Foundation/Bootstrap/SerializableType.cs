using System;
using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Tipo guardado pelo nome qualificado no asset. Ex.: <c>entry.Type.Resolve()</c> devolve nulo se o tipo sumiu.</summary>
    [Serializable]
    public sealed class SerializableType
    {
        [SerializeField] private string _assemblyQualifiedName;

        /// <summary>Cria a referência. Ex.: <c>new SerializableType(typeof(AudioInstaller))</c>.</summary>
        public SerializableType(Type type) => _assemblyQualifiedName = type?.AssemblyQualifiedName;

        /// <summary>Nome guardado, usado na mensagem de erro quando o tipo não existe mais.</summary>
        public string Name => _assemblyQualifiedName;

        /// <summary>Tipo resolvido, ou nulo quando ausente.</summary>
        public Type Resolve() => string.IsNullOrEmpty(_assemblyQualifiedName) ? null : Type.GetType(_assemblyQualifiedName, false);
    }

    /// <summary>Instalador listado no BootstrapConfig, com a marca obrigatório ou opcional (GDD 59, regra 2).</summary>
    [Serializable]
    public struct InstallerEntry
    {
        /// <summary>Tipo do IServiceInstaller.</summary>
        public SerializableType Type;

        /// <summary>Falha de obrigatório leva a Erro; de opcional, só aviso (bootstrap-011 e 015).</summary>
        public bool Required;

        /// <summary>Ex.: <c>new InstallerEntry(typeof(AudioInstaller), required: true)</c>.</summary>
        public InstallerEntry(Type type, bool required)
        {
            Type = new SerializableType(type);
            Required = required;
        }
    }

    /// <summary>Cena válida do BootstrapConfig. Ex.: <c>new SceneEntry("Arena", "Assets/Scenes/Arena.unity")</c>.</summary>
    [Serializable]
    public struct SceneEntry
    {
        /// <summary>Id usado nos pedidos de carga e em cena_inicial.</summary>
        public string Id;

        /// <summary>Caminho da cena no build.</summary>
        public string Path;

        /// <summary>Cria a entrada.</summary>
        public SceneEntry(string id, string path)
        {
            Id = id;
            Path = path;
        }
    }
}
