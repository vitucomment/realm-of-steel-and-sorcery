using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Escopo de dev sobre o resolvedor selado (ADR-007 §5): Resolve procura no publicado e depois no runtime;
    /// publicar tipo do runtime é erro; depois de Close, Publish é erro.
    /// </summary>
    /// <example><code>scope.Publish&lt;IDevRegistry&gt;(registry); scope.Close();</code></example>
    public sealed class DevScope : IDevScope
    {
        private readonly ServiceRegistry _runtime;
        private readonly IDiagnosticSink _diagnostics;
        private readonly Dictionary<Type, object> _published = new Dictionary<Type, object>();
        private bool _closed;

        /// <summary>Cria o escopo. Ex.: <c>new DevScope(registry, diagnostics)</c>.</summary>
        public DevScope(ServiceRegistry runtime, IDiagnosticSink diagnostics)
        {
            _runtime = runtime ?? throw new ArgumentNullException(nameof(runtime));
            _diagnostics = diagnostics ?? throw new ArgumentNullException(nameof(diagnostics));
        }

        /// <inheritdoc/>
        public T Resolve<T>() where T : class =>
            _published.TryGetValue(typeof(T), out object instance) ? (T)instance : _runtime.Resolve<T>();

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">Escopo fechado, tipo do runtime ou publicado duas vezes.</exception>
        public void Publish<T>(T instance) where T : class
        {
            if (instance == null) throw new ArgumentNullException(nameof(instance));
            if (_closed) throw new InvalidOperationException($"Escopo de dev fechado: {typeof(T).Name} publicado tarde.");
            if (_runtime.IsRegistered(typeof(T)) || _published.ContainsKey(typeof(T)))
            {
                _diagnostics.Report(DiagnosticCode.DevPublishRejected, ActorId.None, 0);
                throw new InvalidOperationException($"Tipo já registrado: {typeof(T).Name}.");
            }
            _published.Add(typeof(T), instance);
        }

        /// <summary>Fecha o escopo depois do último instalador de dev.</summary>
        public void Close() => _closed = true;
    }
}
