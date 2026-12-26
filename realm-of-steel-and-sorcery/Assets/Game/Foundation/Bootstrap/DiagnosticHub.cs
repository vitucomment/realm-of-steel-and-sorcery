using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Distribuidor de diagnósticos do Bootstrap (ADR-007 §5): guarda os últimos 64 num anel e o reenvia a
    /// quem se anexa. Thread principal. Ex.: <c>hub.Attach(console);</c>
    /// </summary>
    public sealed class DiagnosticHub : IDiagnosticSink, IDiagnosticTap
    {
        /// <summary>Tamanho do anel.</summary>
        public const int Capacity = 64;

        private readonly (DiagnosticCode code, ActorId actor, int detail)[] _ring = new (DiagnosticCode, ActorId, int)[Capacity];
        private readonly List<IDiagnosticSink> _listeners = new List<IDiagnosticSink>();
        private int _next;
        private int _count;

        /// <summary>Diagnósticos guardados no anel, até 64.</summary>
        public int Count => _count;

        /// <inheritdoc/>
        public void Report(DiagnosticCode code, ActorId actor, int detail)
        {
            _ring[_next] = (code, actor, detail);
            _next = (_next + 1) % Capacity;
            if (_count < Capacity) _count++;
            for (int i = 0; i < _listeners.Count; i++) _listeners[i].Report(code, actor, detail);
        }

        /// <inheritdoc/>
        public void Attach(IDiagnosticSink listener)
        {
            if (listener == null) throw new ArgumentNullException(nameof(listener));
            if (_listeners.Contains(listener)) return;
            int start = (_next - _count + Capacity) % Capacity;
            for (int i = 0; i < _count; i++)
            {
                var entry = _ring[(start + i) % Capacity];
                listener.Report(entry.code, entry.actor, entry.detail);
            }
            _listeners.Add(listener);
        }

        /// <inheritdoc/>
        public void Detach(IDiagnosticSink listener) => _listeners.Remove(listener);
    }
}
