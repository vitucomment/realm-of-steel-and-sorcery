using System;
using System.Collections.Generic;

namespace Realm.Foundation.DevTools
{
    /// <summary>
    /// Executa linhas contra o <see cref="DevRegistry"/> e grava linha e resposta no <see cref="ConsoleHistory"/>.
    /// Nome desconhecido responde sem chamar handler; exceção do handler vira resposta de erro e o console segue vivo.
    /// </summary>
    public sealed class DevConsole
    {
        private readonly DevRegistry _registry;
        private readonly List<string> _tokens = new List<string>();
        private readonly List<string> _args = new List<string>();

        /// <summary>Cria o console.</summary>
        public DevConsole(DevRegistry registry, ConsoleHistory history)
        {
            _registry = registry ?? throw new ArgumentNullException(nameof(registry));
            History = history ?? throw new ArgumentNullException(nameof(history));
        }

        /// <summary>Histórico.</summary>
        public ConsoleHistory History { get; }

        /// <summary>Executa uma linha. Linha vazia não faz nada e devolve falso.</summary>
        public bool Execute(string line)
        {
            if (CommandLineParser.Split(line, _tokens) == 0) return false;
            History.Add(new ConsoleEntry(line, true, DevCommandSeverity.Ok));

            string name = _tokens[0].ToLowerInvariant();
            if (!_registry.TryGetCommand(name, out DevRegistry.Command command))
            {
                History.Add(new ConsoleEntry("comando desconhecido: " + _tokens[0], false, DevCommandSeverity.Error));
                return true;
            }

            _args.Clear();
            for (int i = 1; i < _tokens.Count; i++) _args.Add(_tokens[i]);
            DevCommandResult result;
            try
            {
                result = command.Handler(_args.ToArray());
            }
            catch (Exception error)
            {
                result = new DevCommandResult($"{command.Name}: erro: {error.Message}", DevCommandSeverity.Error);
            }
            History.Add(new ConsoleEntry(result.Text, false, result.Severity));
            return true;
        }
    }
}
