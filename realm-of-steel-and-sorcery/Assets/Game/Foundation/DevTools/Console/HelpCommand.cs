using System;
using System.Collections.Generic;
using System.Text;

namespace Realm.Foundation.DevTools
{
    /// <summary>
    /// Comando <c>ajuda</c> do núcleo (GDD debug, regra 3). Sem argumento lista os comandos registrados em ordem
    /// alfabética com a primeira linha da ajuda; com argumento mostra a ajuda completa. Lê o registro na hora da chamada,
    /// então extensões registradas depois aparecem sem passo extra. Não depende do estado de jogo.
    /// </summary>
    public static class HelpCommand
    {
        /// <summary>Nome do comando.</summary>
        public const string Name = "ajuda";

        /// <summary>Ajuda do próprio comando: resumo na primeira linha, uso na segunda.</summary>
        public const string Help = "lista os comandos ou mostra a ajuda de um\nuso: ajuda [comando]";

        /// <summary>Registra <c>ajuda</c> no registro dado.</summary>
        public static void Register(DevRegistry registry)
        {
            if (registry == null) throw new ArgumentNullException(nameof(registry));
            registry.AddCommand(Name, Help, args => Run(registry, args));
        }

        /// <summary>Executa <c>ajuda</c> contra o registro.</summary>
        public static DevCommandResult Run(DevRegistry registry, IReadOnlyList<string> args)
        {
            if (args != null && args.Count > 0)
            {
                return registry.TryGetCommand(args[0], out DevRegistry.Command command)
                    ? new DevCommandResult(command.Name + ": " + command.Help)
                    : new DevCommandResult("comando desconhecido: " + args[0], DevCommandSeverity.Error);
            }

            var names = new List<string>(registry.Commands.Keys);
            names.Sort(StringComparer.Ordinal);
            var text = new StringBuilder();
            foreach (string name in names)
            {
                if (text.Length > 0) text.Append('\n');
                text.Append(name).Append(" — ").Append(FirstLine(registry.Commands[name].Help));
            }
            return new DevCommandResult(text.ToString());
        }

        /// <summary>Primeira linha de uma ajuda (o resumo).</summary>
        public static string FirstLine(string help)
        {
            if (string.IsNullOrEmpty(help)) return string.Empty;
            int end = help.IndexOfAny(new[] { '\r', '\n' });
            return end < 0 ? help : help.Substring(0, end);
        }
    }
}
