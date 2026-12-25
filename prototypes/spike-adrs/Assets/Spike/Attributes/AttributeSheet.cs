using System;
using Realm.Shared;
using Realm.Foundation.Abstractions;
namespace Realm.Core.Attributes
{
    /// <summary>Ficha mínima de atributos com modificadores em buffer fixo (sem alocação).</summary>
    public sealed class AttributeSheet
    {
        const int Keys = 8, MaxMods = 16;
        readonly float[] _base = new float[Keys];
        readonly float[] _modValue = new float[MaxMods];
        readonly int[] _modKey = new int[MaxMods];
        readonly int[] _modSource = new int[MaxMods];
        int _modCount;
        /// <summary>Lê o valor final de uma chave.</summary>
        public float Read(int key)
        {
            float add = 0f; ReadOnlySpan<float> v = _modValue; ReadOnlySpan<int> k = _modKey;
            for (int i = 0; i < _modCount; i++) if (k[i] == key) add += v[i];
            return MathF.Round(_base[key] + add, 2, MidpointRounding.AwayFromZero);
        }
        /// <summary>Troca (remove e insere) o modificador de uma fonte.</summary>
        public void Swap(int source, int key, float value)
        {
            for (int i = 0; i < _modCount; i++) if (_modSource[i] == source) { _modKey[i] = key; _modValue[i] = value; return; }
            if (_modCount < MaxMods) { _modSource[_modCount] = source; _modKey[_modCount] = key; _modValue[_modCount] = value; _modCount++; }
        }
        /// <summary>Define o valor base.</summary>
        public void SetBase(int key, float v) => _base[key] = v;
    }
    /// <summary>Instalador de runtime do módulo.</summary>
    public sealed class AttributesInstaller : IServiceInstaller { public static int Installed; public void Install() => Installed++; }
}
