using System;
using System.Collections.Generic;

namespace Realm.Foundation.DevTools
{
    /// <summary>Serviço do núcleo: guarda painéis e comandos registrados pelas extensões. C# puro, sem estático.</summary>
    public sealed class DevRegistry : IDevRegistry
    {
        /// <summary>Um comando registrado.</summary>
        public readonly struct Command
        {
            internal Command(string name, string help, DevCommandHandler handler)
            {
                Name = name;
                Help = help;
                Handler = handler;
            }

            /// <summary>Nome digitado no console.</summary>
            public string Name { get; }
            /// <summary>Ajuda de uma linha.</summary>
            public string Help { get; }
            /// <summary>Executor.</summary>
            public DevCommandHandler Handler { get; }
        }

        private readonly List<IDevPanel> _panels = new List<IDevPanel>();
        private readonly Dictionary<string, Command> _commands = new Dictionary<string, Command>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Painéis na ordem de registro.</summary>
        public IReadOnlyList<IDevPanel> Panels => _panels;

        /// <summary>Comandos por nome (sem diferença de caixa).</summary>
        public IReadOnlyDictionary<string, Command> Commands => _commands;

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">Id de painel repetido.</exception>
        public void AddPanel(IDevPanel panel)
        {
            if (panel == null) throw new ArgumentNullException(nameof(panel));
            foreach (IDevPanel existing in _panels)
                if (string.Equals(existing.Id, panel.Id, StringComparison.Ordinal))
                    throw new InvalidOperationException("Painel de dev repetido: " + panel.Id);
            _panels.Add(panel);
        }

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">Nome de comando repetido.</exception>
        public void AddCommand(string name, string help, DevCommandHandler handler)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Comando sem nome.", nameof(name));
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            if (_commands.ContainsKey(name)) throw new InvalidOperationException("Comando de dev repetido: " + name);
            _commands.Add(name, new Command(name, help ?? string.Empty, handler));
        }
    }
}
