using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Realm.Foundation.Catalog.Editor
{
    /// <summary>
    /// Referências entre definições (GDD 6, AC 4; ADR-004 §6): todo <see cref="DefinitionRef"/> serializado, inclusive em
    /// listas e structs aninhadas, aponta para um ID vivo ou um apelido de um vivo; aposentado ou faltante é erro. Campo
    /// serializado do tipo <see cref="Definition"/> é proibido. As tags da base aceitam chave local (<c>arma.espada</c> →
    /// <c>tag.arma.espada</c>), a mesma expansão do catálogo.
    /// </summary>
    public static class ReferenceRule
    {
        private const int MaxDepth = 10;
        private const string TagsField = "tags";
        private const string TagPrefix = "tag.";

        /// <summary>Uma referência encontrada: caminho do campo e o ID.</summary>
        public readonly struct Found
        {
            /// <summary>Cria o achado.</summary>
            public Found(string field, string id, bool isTag)
            {
                Field = field;
                Id = id;
                IsTag = isTag;
            }

            /// <summary>Caminho do campo, como <c>drops[1].item</c>.</summary>
            public string Field { get; }
            /// <summary>ID referenciado.</summary>
            public string Id { get; }
            /// <summary>Veio do campo de tags da base.</summary>
            public bool IsTag { get; }
        }

        /// <summary>Confere as referências dos itens e anota os erros no relatório.</summary>
        public static void Check(IReadOnlyList<ValidationItem> items, ValidationOptions options, ValidationReport report)
        {
            var live = new HashSet<string>(StringComparer.Ordinal);
            foreach (ValidationItem item in items)
                if (item.Definition != null && !string.IsNullOrEmpty(item.Definition.Id)) live.Add(item.Definition.Id);
            var retired = new HashSet<string>(options.Retired ?? Array.Empty<string>(), StringComparer.Ordinal);

            foreach (ValidationItem item in items)
            {
                if (item.Definition == null) continue;
                var refs = new List<Found>();
                var definitionFields = new List<string>();
                Collect(item.Definition, refs, definitionFields);
                foreach (string field in definitionFields)
                {
                    report.Add(ValidationSeverity.Error, ValidationCodes.DefinitionField,
                        $"Campo '{field}' em {item.Path} é do tipo Definition; use DefinitionRef", item.Definition.Id, item.Path);
                }
                foreach (Found found in refs)
                {
                    if (string.IsNullOrEmpty(found.Id)) continue;
                    string id = found.IsTag && !found.Id.StartsWith(TagPrefix, StringComparison.Ordinal) ? TagPrefix + found.Id : found.Id;
                    if (retired.Contains(id))
                    {
                        report.Add(ValidationSeverity.Error, ValidationCodes.RetiredReference,
                            $"'{found.Field}' em {item.Path} aponta para o ID aposentado '{id}'", item.Definition.Id, item.Path);
                    }
                    else if (!Resolves(id, live, options.Aliases))
                    {
                        report.Add(ValidationSeverity.Error, ValidationCodes.MissingReference,
                            $"'{found.Field}' em {item.Path} aponta para '{id}', que não existe", item.Definition.Id, item.Path);
                    }
                }
            }
        }

        /// <summary>Referências e campos do tipo Definition de uma definição, pelas regras de serialização do Unity.</summary>
        public static void Collect(Definition definition, List<Found> refs, List<string> definitionFields)
        {
            Walk(definition, definition.GetType(), "", 0, refs, definitionFields, true);
        }

        private static bool Resolves(string id, HashSet<string> live, IReadOnlyDictionary<string, string> aliases)
        {
            for (int hops = 0; hops <= CatalogConfig.MaxAliasChain; hops++)
            {
                if (live.Contains(id)) return true;
                if (aliases == null || !aliases.TryGetValue(id, out id)) return false;
            }
            return false;
        }

        private static void Walk(object value, Type type, string prefix, int depth, List<Found> refs, List<string> definitionFields, bool root)
        {
            if (value == null || depth > MaxDepth) return;
            foreach (FieldInfo field in SerializedFields(type))
            {
                string path = prefix.Length == 0 ? field.Name : prefix + "." + field.Name;
                bool isTag = root && field.DeclaringType == typeof(Definition) && field.Name == TagsField;
                Visit(field.FieldType, field.GetValue(value), path, depth, refs, definitionFields, isTag);
            }
        }

        private static void Visit(Type type, object value, string path, int depth, List<Found> refs, List<string> definitionFields, bool isTag)
        {
            if (type == typeof(DefinitionRef))
            {
                refs.Add(new Found(path, ((DefinitionRef)value).Id, isTag));
                return;
            }
            if (typeof(Definition).IsAssignableFrom(type))
            {
                definitionFields.Add(path);
                return;
            }
            Type element = ElementType(type);
            if (element != null)
            {
                if (typeof(Definition).IsAssignableFrom(element)) { definitionFields.Add(path + "[]"); return; }
                if (value is IList list)
                    for (int i = 0; i < list.Count; i++) Visit(element, list[i], $"{path}[{i}]", depth + 1, refs, definitionFields, isTag);
                return;
            }
            if (IsSerializableComposite(type)) Walk(value, type, path, depth + 1, refs, definitionFields, false);
        }

        private static IEnumerable<FieldInfo> SerializedFields(Type type)
        {
            var chain = new Stack<Type>();
            for (Type t = type; t != null && t != typeof(ScriptableObject) && t != typeof(object) && t != typeof(ValueType); t = t.BaseType)
                chain.Push(t);
            while (chain.Count > 0)
            {
                foreach (FieldInfo field in chain.Pop().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    if (field.IsInitOnly || field.IsDefined(typeof(NonSerializedAttribute), false)) continue;
                    if (field.IsPublic || field.IsDefined(typeof(SerializeField), false)) yield return field;
                }
            }
        }

        private static Type ElementType(Type type)
        {
            if (type.IsArray) return type.GetElementType();
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>)) return type.GetGenericArguments()[0];
            return null;
        }

        private static bool IsSerializableComposite(Type type) =>
            !type.IsPrimitive && !type.IsEnum && type != typeof(string) && !typeof(UnityEngine.Object).IsAssignableFrom(type)
            && type.IsDefined(typeof(SerializableAttribute), false);
    }
}
