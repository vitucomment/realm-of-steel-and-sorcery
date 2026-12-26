using System.Collections.Generic;

namespace Realm.Foundation.DevTools
{
    /// <summary>Gravidade do resultado de um comando.</summary>
    public enum DevCommandSeverity
    {
        /// <summary>Executado.</summary>
        Ok,
        /// <summary>Executado com ressalva.</summary>
        Warning,
        /// <summary>Recusado ou falhou.</summary>
        Error
    }

    /// <summary>Resultado de um comando: texto para o console e gravidade.</summary>
    public readonly struct DevCommandResult
    {
        /// <summary>Cria o resultado.</summary>
        public DevCommandResult(string text, DevCommandSeverity severity = DevCommandSeverity.Ok)
        {
            Text = text ?? string.Empty;
            Severity = severity;
        }

        /// <summary>Texto mostrado no console.</summary>
        public string Text { get; }

        /// <summary>Ok, aviso ou erro.</summary>
        public DevCommandSeverity Severity { get; }
    }

    /// <summary>
    /// Comando de console de uma extensão. Recebe os argumentos já separados (espaços; aspas agrupam); o núcleo nunca
    /// os interpreta. A execução das linhas é da debug-002.
    /// </summary>
    public delegate DevCommandResult DevCommandHandler(IReadOnlyList<string> args);
}
