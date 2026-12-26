using System.Collections.Generic;
using NUnit.Framework;
using Realm.Core.Input;
using Realm.Core.Input.Authoring;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEditor;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>Lê o <c>input.ajustes</c> do projeto pelo leitor real, para os testes das fórmulas usarem os padrões do GDD.</summary>
    internal static class ProjectInputTuning
    {
        internal const string TuningPath = "Assets/Content/Definitions/input/input.ajustes.asset";

        private sealed class OneEntry<T> : IDataCatalog<T>
        {
            private readonly T _value;
            public OneEntry(T value) => _value = value;
            public bool TryGet(DefHandle handle, out T data) { data = _value; return handle.Value == 1; }
        }

        internal static InputTuning Load() => Load(def => { });

        /// <summary>Carrega com uma alteração aplicada a uma cópia do DTO.</summary>
        internal static InputTuning Load(System.Action<InputTuningDef> change)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputTuningAsset>(TuningPath);
            Assert.IsNotNull(asset, TuningPath);
            InputTuningDef copy = UnityEngine.JsonUtility.FromJson<InputTuningDef>(UnityEngine.JsonUtility.ToJson(asset.Data));
            change(copy);
            return InputDefinitions.Load(new OneEntry<InputTuningDef>(copy), new DefHandle(1),
                new OneEntry<ControlTableDef>(new ControlTableDef()), new DefHandle(1), null).Tuning;
        }
    }
}
