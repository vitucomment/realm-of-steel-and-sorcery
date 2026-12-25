using System;

namespace Realm.Foundation.Actors
{
    /// <summary>
    /// Contadores por slot do contexto persistente. Usar somente na thread da simulação.
    /// Crescem na criação da arena e nunca diminuem entre recargas do mesmo contexto.
    /// </summary>
    /// <example><code>var store = new ActorGenerationStore();
    /// var arena = new ActorRegistry(limits.MaxActors, diagnostics, store);</code></example>
    public sealed class ActorGenerationStore
    {
        private int[] _values = Array.Empty<int>();

        internal void EnsureCapacity(int capacity)
        {
            if (_values.Length < capacity) Array.Resize(ref _values, capacity);
        }

        internal bool TryAdvance(int slot, out int generation)
        {
            generation = _values[slot];
            if (generation == int.MaxValue) return false;
            generation = ++_values[slot];
            return true;
        }
    }
}
