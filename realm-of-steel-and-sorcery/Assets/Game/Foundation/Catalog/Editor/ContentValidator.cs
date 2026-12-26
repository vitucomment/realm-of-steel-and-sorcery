using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;

namespace Realm.Foundation.Catalog.Editor
{
    /// <summary>Uma definição a validar e o caminho do seu asset.</summary>
    public readonly struct ValidationItem
    {
        /// <summary>Cria o item.</summary>
        public ValidationItem(Definition definition, string path)
        {
            Definition = definition;
            Path = path;
        }

        /// <summary>Definição.</summary>
        public Definition Definition { get; }
        /// <summary>Caminho do asset, como Assets/Content/Definitions/item/a.asset.</summary>
        public string Path { get; }
    }

    /// <summary>
    /// Validação do conteúdo no Editor (ADR-004 §3): regras do catálogo e validadores dos donos, num
    /// <see cref="ValidationReport"/>. O núcleo não lê disco; <see cref="ValidateProject"/> varre os assets.
    /// Nunca "o último carregado vence": duplicados são erro.
    /// </summary>
    public static class ContentValidator
    {
        /// <summary>Pasta das definições do jogo.</summary>
        public const string DefinitionsFolder = "Assets/Content/Definitions";

        /// <summary>Valida os itens com os validadores e opções dados (nulo = descobertos no projeto).</summary>
        public static ValidationReport Validate(IReadOnlyList<ValidationItem> items, IReadOnlyList<object> ownerValidators = null,
            ValidationOptions options = null)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            options ??= ValidationOptions.ForProject();
            options.RegisteredPrefixes ??= ValidationOptions.DiscoverPrefixes();
            var report = new ValidationReport();
            CheckIdFormat(items, options, report);
            CheckDuplicateIds(items, report);
            CheckRetiredReuse(items, options, report);
            ReferenceRule.Check(items, options, report);
            RunOwnerValidators(items, ownerValidators ?? DiscoverValidators(), report);
            return report;
        }

        /// <summary>Valida todas as definições da pasta de conteúdo.</summary>
        public static ValidationReport ValidateProject() => Validate(FindDefinitions());

        /// <summary>Definições da pasta de conteúdo, com caminho.</summary>
        public static List<ValidationItem> FindDefinitions()
        {
            var items = new List<ValidationItem>();
            if (!AssetDatabase.IsValidFolder(DefinitionsFolder)) return items;
            foreach (string guid in AssetDatabase.FindAssets("t:" + nameof(Definition), new[] { DefinitionsFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var definition = AssetDatabase.LoadAssetAtPath<Definition>(path);
                if (definition != null) items.Add(new ValidationItem(definition, path));
            }
            return items;
        }

        [MenuItem("Realm/Catálogo/Validar conteúdo")]
        private static void ValidateFromMenu()
        {
            ValidationReport report = ValidateProject();
            if (report.Entries.Count == 0) UnityEngine.Debug.Log("[Catálogo] Validação sem erros nem avisos.");
            foreach (ValidationEntry entry in report.Entries)
            {
                if (entry.Severity == ValidationSeverity.Error) UnityEngine.Debug.LogError("[Catálogo] " + entry);
                else UnityEngine.Debug.LogWarning("[Catálogo] " + entry);
            }
        }

        // Um erro de formato por definição, com o ID e o caminho.
        private static void CheckIdFormat(IReadOnlyList<ValidationItem> items, ValidationOptions options, ValidationReport report)
        {
            foreach (ValidationItem item in items)
            {
                if (item.Definition == null) continue;
                string id = item.Definition.Id;
                if (IdFormatRule.Check(id, options.MaxIdLength, options.RegisteredPrefixes, out string code, out string reason)) continue;
                report.Add(ValidationSeverity.Error, code, $"ID '{id}' inválido em {item.Path}: {reason}", id, item.Path);
            }
        }

        // Um erro por ID repetido, com todos os caminhos em ordem estável (a ordem de entrada não decide nada).
        private static void CheckRetiredReuse(IReadOnlyList<ValidationItem> items, ValidationOptions options, ValidationReport report)
        {
            if (options.Retired == null || options.Retired.Count == 0) return;
            var retired = new HashSet<string>(options.Retired, StringComparer.Ordinal);
            foreach (ValidationItem item in items.OrderBy(i => i.Path, StringComparer.Ordinal))
            {
                string id = item.Definition != null ? item.Definition.Id : null;
                if (string.IsNullOrEmpty(id) || !retired.Contains(id)) continue;
                report.Add(ValidationSeverity.Error, ValidationCodes.RetiredIdReused,
                    $"ID aposentado reutilizado '{id}' em {item.Path}", id, new[] { item.Path });
            }
        }

        private static void CheckDuplicateIds(IReadOnlyList<ValidationItem> items, ValidationReport report)
        {
            var byId = new Dictionary<string, List<string>>(StringComparer.Ordinal);
            foreach (ValidationItem item in items)
            {
                string id = item.Definition != null ? item.Definition.Id : null;
                if (string.IsNullOrEmpty(id)) continue;
                if (!byId.TryGetValue(id, out var paths)) byId.Add(id, paths = new List<string>());
                paths.Add(item.Path);
            }
            foreach (var pair in byId.OrderBy(p => p.Key, StringComparer.Ordinal))
            {
                if (pair.Value.Count < 2) continue;
                string[] paths = pair.Value.OrderBy(p => p, StringComparer.Ordinal).ToArray();
                report.Add(ValidationSeverity.Error, ValidationCodes.DuplicateId,
                    $"ID duplicado '{pair.Key}' em {string.Join(" e ", paths)}", pair.Key, paths);
            }
        }

        private sealed class Context : IValidationContext
        {
            private readonly ValidationReport _report;
            internal ValidationItem Item;

            internal Context(ValidationReport report) => _report = report;

            public void Error(string code, string message) => Add(ValidationSeverity.Error, code, message);
            public void Warning(string code, string message) => Add(ValidationSeverity.Warning, code, message);

            private void Add(ValidationSeverity severity, string code, string message) =>
                _report.Add(severity, code, message, Item.Definition.Id, Item.Path);
        }

        // Reflexão só no Editor: cada validador declara os tipos que valida por IDefinitionValidator<T>.
        private static void RunOwnerValidators(IReadOnlyList<ValidationItem> items, IReadOnlyList<object> validators,
            ValidationReport report)
        {
            var context = new Context(report);
            foreach (object validator in validators)
            {
                foreach (Type contract in validator.GetType().GetInterfaces())
                {
                    if (!contract.IsGenericType || contract.GetGenericTypeDefinition() != typeof(IDefinitionValidator<>)) continue;
                    Type target = contract.GetGenericArguments()[0];
                    MethodInfo validate = contract.GetMethod(nameof(IDefinitionValidator<Definition>.Validate));
                    foreach (ValidationItem item in items)
                    {
                        if (item.Definition == null || !target.IsInstanceOfType(item.Definition)) continue;
                        context.Item = item;
                        validate.Invoke(validator, new object[] { item.Definition, context });
                    }
                }
            }
        }

        /// <summary>Validadores dos donos no projeto: classes concretas com construtor vazio.</summary>
        public static List<object> DiscoverValidators()
        {
            var found = new List<object>();
            foreach (Type type in TypeCache.GetTypesDerivedFrom(typeof(IDefinitionValidator<>)))
            {
                if (type.IsAbstract || type.IsGenericTypeDefinition || type.GetConstructor(Type.EmptyTypes) == null) continue;
                found.Add(Activator.CreateInstance(type));
            }
            return found;
        }
    }
}
