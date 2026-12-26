using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;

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

        private readonly IDiagnosticSink _diagnostics;
        private readonly List<IDevPanel> _panels = new List<IDevPanel>();
        private readonly Dictionary<string, Command> _commands = new Dictionary<string, Command>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Painéis na ordem de registro.</summary>
        /// <summary>Cria o registro; diagnósticos opcionais (nulo = sem relato).</summary>
        public DevRegistry(IDiagnosticSink diagnostics = null) => _diagnostics = diagnostics;

        /// <summary>Recusas de comando por nome repetido.</summary>
        public int RejectedCommands { get; private set; }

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
            string key = name.Trim().ToLowerInvariant();
            if (_commands.ContainsKey(key))
            {
                // Recusa com diagnóstico; o primeiro registro continua valendo (GDD 56, regra 3).
                RejectedCommands++;
                _diagnostics?.Report(DiagnosticCode.DevCommandRejected, default, RejectedCommands);
                return;
            }
            _commands.Add(key, new Command(key, help ?? string.Empty, handler));
        }

        /// <summary>Procura um comando sem diferença de caixa.</summary>
        public bool TryGetCommand(string name, out Command command) => _commands.TryGetValue(name ?? string.Empty, out command);
    }
}
