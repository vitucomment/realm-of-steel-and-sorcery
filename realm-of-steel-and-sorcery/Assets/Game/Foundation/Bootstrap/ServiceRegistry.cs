using System;
using System.Collections.Generic;
using System.Text;
using Realm.Foundation.Abstractions;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Registro e resolvedor de um contexto (ADR-007 §4): fábricas preguiçosas, uma construção por contexto
    /// na primeira resolução; ciclo é erro com a cadeia na mensagem. Só na thread principal, na composição.
    /// </summary>
    /// <example><code>registry.Register&lt;IGameClock&gt;(r =&gt; new GameClock()); registry.Seal(); var clock = registry.Resolve&lt;IGameClock&gt;();</code></example>
    public sealed class ServiceRegistry : IServiceRegistry, IServiceResolver
    {
        private readonly Dictionary<Type, Func<IServiceResolver, object>> _factories = new Dictionary<Type, Func<IServiceResolver, object>>();
        private readonly Dictionary<Type, object> _instances = new Dictionary<Type, object>();
        private readonly List<Type> _resolving = new List<Type>();

        /// <summary>Depois do selo, Register é erro. Ex.: <c>registry.IsSealed</c>.</summary>
        public bool IsSealed { get; private set; }

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">Tipo já registrado ou registro selado.</exception>
        public void Register<T>(Func<IServiceResolver, T> factory) where T : class
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));
            if (IsSealed) throw new InvalidOperationException($"Registro selado: {typeof(T).Name} chegou depois da composição.");
            if (_factories.ContainsKey(typeof(T))) throw new InvalidOperationException($"Serviço registrado duas vezes: {typeof(T).Name}.");
            _factories.Add(typeof(T), r => factory(r));
        }

        /// <summary>O tipo tem fábrica neste contexto. Ex.: <c>registry.IsRegistered(typeof(IGameClock))</c>.</summary>
        public bool IsRegistered(Type type) => _factories.ContainsKey(type);

        /// <summary>Fecha o registro depois dos Install. Ex.: <c>registry.Seal();</c></summary>
        public void Seal() => IsSealed = true;

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">Serviço ausente ou dependência circular, com a cadeia.</exception>
        public T Resolve<T>() where T : class
        {
            Type type = typeof(T);
            if (_instances.TryGetValue(type, out object existing)) return (T)existing;
            if (!_factories.TryGetValue(type, out var factory))
                throw new InvalidOperationException($"Serviço ausente: {type.Name}{Chain(null)}.");
            if (_resolving.Contains(type))
                throw new InvalidOperationException($"Dependência circular: {Chain(type)}.");

            _resolving.Add(type);
            try
            {
                object instance = factory(this) ?? throw new InvalidOperationException($"A fábrica de {type.Name} devolveu nulo.");
                _instances.Add(type, instance);
                return (T)instance;
            }
            finally
            {
                _resolving.RemoveAt(_resolving.Count - 1);
            }
        }

        private string Chain(Type closing)
        {
            if (_resolving.Count == 0 && closing == null) return string.Empty;
            var text = new StringBuilder(closing == null ? " (pedido por " : string.Empty);
            for (int i = 0; i < _resolving.Count; i++)
            {
                if (i > 0) text.Append(" -> ");
                text.Append(_resolving[i].Name);
            }
            if (closing != null) text.Append(" -> ").Append(closing.Name);
            else text.Append(')');
            return text.ToString();
        }
    }
}
