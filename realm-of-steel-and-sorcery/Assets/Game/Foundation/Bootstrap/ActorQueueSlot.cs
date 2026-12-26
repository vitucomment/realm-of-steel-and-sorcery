using System;
using Realm.Foundation.Abstractions;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Vaga persistente do pré-passo de atores (ADR-009 §1): o SimulationLoop chama ApplyPending na etapa 0 de
    /// cada Tick e no LateUpdate sem passo; a arena carregada prende aqui o seu registro. Thread principal.
    /// </summary>
    /// <example><code>slot.Bind(registry); /* ... */ slot.Unbind(registry);</code></example>
    public sealed class ActorQueueSlot : IActorQueue
    {
        private IActorQueue _bound;

        /// <summary>Registro preso agora, ou nulo sem arena.</summary>
        public IActorQueue Bound => _bound;

        /// <summary>Chamadas de ApplyPending encaminhadas desde a criação (os dois caminhos somam aqui).</summary>
        public int AppliedCount { get; private set; }

        /// <summary>Prende o registro da arena.</summary>
        /// <exception cref="InvalidOperationException">Já há outro registro preso.</exception>
        public void Bind(IActorQueue queue)
        {
            if (queue == null) throw new ArgumentNullException(nameof(queue));
            if (_bound != null && !ReferenceEquals(_bound, queue))
                throw new InvalidOperationException("Já existe um registro de atores preso ao pré-passo.");
            _bound = queue;
        }

        /// <summary>Solta o registro, se for o preso.</summary>
        public void Unbind(IActorQueue queue)
        {
            if (ReferenceEquals(_bound, queue)) _bound = null;
        }

        /// <inheritdoc/>
        public void ApplyPending()
        {
            if (_bound == null) return;
            AppliedCount++;
            _bound.ApplyPending();
        }
    }
}
