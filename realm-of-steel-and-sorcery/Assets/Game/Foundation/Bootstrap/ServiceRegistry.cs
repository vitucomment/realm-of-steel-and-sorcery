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
    public sealed class ServiceRegistry : IServiceRegistry, IServiceResolver, IDisposable
    {
        private readonly Dictionary<Type, Func<IServiceResolver, object>> _factories = new Dictionary<Type, Func<IServiceResolver, object>>();
        private readonly Dictionary<Type, object> _instances = new Dictionary<Type, object>();
        private readonly List<Type> _resolving = new List<Type>();
        private readonly List<object> _created = new List<object>();
        private readonly List<Type> _order = new List<Type>();
        private readonly HashSet<Type> _absent = new HashSet<Type>();

        /// <summary>Recebe falhas de Dispose; sem ele, a primeira falha é relançada depois de descartar todos.</summary>
        public Action<object, Exception> DisposeFailed { get; set; }
        private bool _disposed;
        private readonly ServiceRegistry _parent;

        /// <summary>Contexto global. Ex.: <c>new ServiceRegistry()</c>.</summary>
        public ServiceRegistry() { }

        /// <summary>Contexto de cena: o que não for registrado aqui é pedido ao pai (o GameRoot).</summary>
        public ServiceRegistry(ServiceRegistry parent) => _parent = parent ?? throw new ArgumentNullException(nameof(parent));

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
            _order.Add(typeof(T));
        }

        /// <summary>O tipo tem fábrica neste contexto. Ex.: <c>registry.IsRegistered(typeof(IGameClock))</c>.</summary>
        public bool IsRegistered(Type type) => _factories.ContainsKey(type);

        /// <summary>Constrói, na ordem de registro, todos os serviços registrados neste contexto (não os do pai).</summary>
        internal void InitializeAll()
        {
            for (int i = 0; i < _order.Count; i++) Resolve(_order[i]);
        }

        /// <summary>Fecha o registro depois dos Install. Ex.: <c>registry.Seal();</c></summary>
        public void Seal() => IsSealed = true;

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">Serviço ausente ou dependência circular, com a cadeia.</exception>
        public T Resolve<T>() where T : class => (T)Resolve(typeof(T));

        /// <summary>Instâncias distintas criadas até agora, na ordem de criação.</summary>
        public int CreatedCount => _created.Count;

        /// <summary>Resolução não genérica, usada pela composição para inicializar cada serviço registrado.</summary>
        internal object Resolve(Type type)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(ServiceRegistry));
            if (_instances.TryGetValue(type, out object existing)) return existing;
            if (_absent.Contains(type)) return null;
            if (!_factories.TryGetValue(type, out var factory))
            {
                if (_parent != null) return _parent.Resolve(type);
            }
            if (factory == null)
                throw new InvalidOperationException($"Serviço ausente: {type.Name}{Chain(null)}.");
            if (_resolving.Contains(type))
                throw new InvalidOperationException($"Dependência circular: {Chain(type)}.");

            _resolving.Add(type);
            try
            {
                object instance = factory(this) ?? throw new InvalidOperationException($"A fábrica de {type.Name} devolveu nulo.");
                _instances.Add(type, instance);
                if (!ContainsReference(instance)) _created.Add(instance);
                return instance;
            }
            finally
            {
                _resolving.RemoveAt(_resolving.Count - 1);
            }
        }

        /// <summary>Descarta, em ordem inversa, as instâncias criadas a partir de <paramref name="mark"/> e as esquece.</summary>
        internal void DisposeCreatedSince(int mark)
        {
            Exception first = null;
            for (int i = _created.Count - 1; i >= mark; i--)
            {
                object instance = _created[i];
                _created.RemoveAt(i);
                var keys = new List<Type>();
                foreach (var pair in _instances) if (ReferenceEquals(pair.Value, instance)) keys.Add(pair.Key);
                foreach (Type key in keys) _instances.Remove(key);
                try { (instance as IDisposable)?.Dispose(); }
                catch (Exception error)
                {
                    if (DisposeFailed != null) DisposeFailed(instance, error);
                    else first ??= error;
                }
            }
            if (first != null) throw first;
        }

        /// <summary>Marca tipos de um opcional que falhou como ausentes: Resolve passa a devolver nulo.</summary>
        internal void MarkAbsent(IEnumerable<Type> types)
        {
            foreach (Type type in types)
            {
                _factories.Remove(type);
                _instances.Remove(type);
                _absent.Add(type);
            }
        }

        /// <summary>Descarta todos os serviços em ordem inversa de criação. Ex.: GameRoot.OnDestroy.</summary>
        public void Dispose()
        {
            if (_disposed) return;
            DisposeCreatedSince(0);
            _disposed = true;
        }

        private bool ContainsReference(object instance)
        {
            for (int i = 0; i < _created.Count; i++) if (ReferenceEquals(_created[i], instance)) return true;
            return false;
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
