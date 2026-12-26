using System;
using System.Collections.Generic;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Ouvinte de encerramento (GDD 59, regra 15): o save, a partir do Vertical Slice. Recebe <see cref="Begin"/>
    /// uma vez ao entrar em Encerrando e responde <see cref="IsDone"/> a cada quadro. Thread principal.
    /// </summary>
    public interface IShutdownListener
    {
        /// <summary>Nome que vai ao log quando o ouvinte estoura o timeout. Ex.: "Save".</summary>
        string Name { get; }

        /// <summary>Terminou o trabalho de encerramento.</summary>
        bool IsDone { get; }

        /// <summary>Começa o trabalho de encerramento; chamado uma vez.</summary>
        void Begin();
    }

    /// <summary>
    /// Lista de ouvintes de encerramento da composição. Um módulo a resolve no Initialize e se inscreve.
    /// Ex.: <c>registry.Resolve&lt;ShutdownListenerSet&gt;().Add(save);</c>
    /// </summary>
    public sealed class ShutdownListenerSet
    {
        private readonly List<IShutdownListener> _listeners = new List<IShutdownListener>();

        /// <summary>Ouvintes na ordem de inscrição.</summary>
        public IReadOnlyList<IShutdownListener> Listeners => _listeners;

        /// <summary>Inscreve um ouvinte. Repetido é ignorado.</summary>
        public void Add(IShutdownListener listener)
        {
            if (listener == null) throw new ArgumentNullException(nameof(listener));
            if (!_listeners.Contains(listener)) _listeners.Add(listener);
        }
    }
}
