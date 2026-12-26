using System;
using System.Collections.Generic;
using System.Text;

namespace Realm.Foundation.Catalog.Editor
{
    /// <summary>Gravidade de uma entrada do relatório.</summary>
    public enum ValidationSeverity
    {
        /// <summary>Bloqueia o build.</summary>
        Error,
        /// <summary>Só informa.</summary>
        Warning
    }

    /// <summary>Códigos das regras do validador do catálogo. Os donos usam os seus próprios.</summary>
    public static class ValidationCodes
    {
        /// <summary>Duas ou mais definições com o mesmo ID (GDD 6, AC 1).</summary>
        public const string DuplicateId = "id_duplicado";

        /// <summary>ID fora do formato (GDD 6, regra 2).</summary>
        public const string IdFormat = "id_formato";

        /// <summary>Prefixo do ID não é um tipo registrado (GDD 6, regra 7).</summary>
        public const string UnregisteredType = "tipo_nao_registrado";

        /// <summary>DefinitionRef aponta para ID que não existe nem é apelido (GDD 6, AC 4).</summary>
        public const string MissingReference = "referencia_inexistente";

        /// <summary>DefinitionRef aponta para ID aposentado.</summary>
        public const string RetiredReference = "referencia_aposentada";

        /// <summary>Campo serializado do tipo Definition em vez de DefinitionRef (ADR-004).</summary>
        public const string DefinitionField = "campo_definition";

        /// <summary>Definição nova usa um ID da lista de aposentados (GDD 6, AC 3): um save antigo pode ter esse ID.</summary>
        public const string RetiredIdReused = "id_aposentado_reutilizado";
    }

    /// <summary>Uma entrada do relatório: gravidade, código, mensagem, ID e caminhos dos assets.</summary>
    public sealed class ValidationEntry
    {
        internal ValidationEntry(ValidationSeverity severity, string code, string message, string id, IReadOnlyList<string> paths)
        {
            Severity = severity;
            Code = code;
            Message = message;
            Id = id;
            Paths = paths;
        }

        /// <summary>Erro ou aviso.</summary>
        public ValidationSeverity Severity { get; }
        /// <summary>Código estável da regra.</summary>
        public string Code { get; }
        /// <summary>Mensagem para quem edita o conteúdo.</summary>
        public string Message { get; }
        /// <summary>ID da definição envolvida.</summary>
        public string Id { get; }
        /// <summary>Caminhos dos assets envolvidos.</summary>
        public IReadOnlyList<string> Paths { get; }

        /// <inheritdoc/>
        public override string ToString() =>
            $"[{(Severity == ValidationSeverity.Error ? "Erro" : "Aviso")}] {Code}: {Message} ({string.Join(", ", Paths)})";
    }

    /// <summary>Resultado de uma validação do conteúdo. Ex.: <c>if (report.HasErrors) ...</c></summary>
    public sealed class ValidationReport
    {
        private readonly List<ValidationEntry> _entries = new List<ValidationEntry>();

        /// <summary>Entradas na ordem em que as regras as acharam.</summary>
        public IReadOnlyList<ValidationEntry> Entries => _entries;

        /// <summary>Há ao menos um erro.</summary>
        public bool HasErrors => _entries.Exists(e => e.Severity == ValidationSeverity.Error);

        internal void Add(ValidationSeverity severity, string code, string message, string id, params string[] paths) =>
            _entries.Add(new ValidationEntry(severity, code, message, id, Array.AsReadOnly(paths)));

        /// <summary>Texto do relatório, uma linha por entrada.</summary>
        public override string ToString()
        {
            var text = new StringBuilder();
            foreach (ValidationEntry entry in _entries) text.AppendLine(entry.ToString());
            return text.ToString();
        }
    }
}
