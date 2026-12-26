#if DEVELOPMENT_BUILD || UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Realm.Foundation.Catalog
{
    /// <summary>
    /// Terceira camada contra alteração em jogo (ADR-004 §5c): guarda na montagem o conteúdo serializado de cada
    /// definição e, em <see cref="Verify"/>, restaura o que divergiu e registra erro com ID e campo. Só em Editor e
    /// build de desenvolvimento; o Debug agenda a verificação (catalogo-022). Thread principal.
    /// </summary>
    internal sealed class DefinitionIntegrity
    {
        private readonly Definition[] _definitions;
        private readonly string[] _reference;
        private readonly int[] _hash;

        internal DefinitionIntegrity(Definition[] definitions)
        {
            _definitions = definitions;
            _reference = new string[definitions.Length];
            _hash = new int[definitions.Length];
            for (int i = 0; i < definitions.Length; i++)
            {
                if (definitions[i] == null) continue;
                _reference[i] = JsonUtility.ToJson(definitions[i]);
                _hash[i] = _reference[i].GetHashCode();
            }
        }

        /// <summary>Restaura cada definição alterada e devolve quantas eram.</summary>
        internal int Verify()
        {
            int restored = 0;
            for (int i = 0; i < _definitions.Length; i++)
            {
                Definition definition = _definitions[i];
                if (definition == null) continue;
                string current = JsonUtility.ToJson(definition);
                if (current.GetHashCode() == _hash[i] && current == _reference[i]) continue;
                string fields = string.Join(", ", ChangedFields(_reference[i], current));
                JsonUtility.FromJsonOverwrite(_reference[i], definition);
                definition.ResetCaches();
                Debug.LogError($"Catálogo: definição '{definition.Id}' alterada em jogo ({fields}); valor restaurado.");
                restored++;
            }
            return restored;
        }

        // Campos de primeiro nível cujo texto serializado mudou.
        private static IEnumerable<string> ChangedFields(string reference, string current)
        {
            Dictionary<string, string> before = TopLevel(reference), after = TopLevel(current);
            foreach (var pair in before)
                if (!after.TryGetValue(pair.Key, out string value) || value != pair.Value) yield return pair.Key;
        }

        private static Dictionary<string, string> TopLevel(string json)
        {
            var fields = new Dictionary<string, string>();
            int depth = 0, start = -1;
            bool inString = false;
            string key = null;
            var token = new StringBuilder();
            for (int i = 0; i < json.Length; i++)
            {
                char c = json[i];
                if (inString)
                {
                    if (c == '\\') { i++; continue; }
                    if (c == '"') inString = false;
                    continue;
                }
                switch (c)
                {
                    case '"':
                        inString = true;
                        if (depth == 1 && key == null) start = i;
                        break;
                    case ':':
                        if (depth == 1 && key == null) { key = json.Substring(start + 1, i - start - 2); start = i + 1; }
                        break;
                    case '{': case '[': depth++; break;
                    case '}': case ']':
                        depth--;
                        if (depth == 0 && key != null) fields[key] = json.Substring(start, i - start);
                        break;
                    case ',':
                        if (depth == 1 && key != null) { fields[key] = json.Substring(start, i - start); key = null; }
                        break;
                }
            }
            return fields;
        }
    }
}
#endif
