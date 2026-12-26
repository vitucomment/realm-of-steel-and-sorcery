using System.Collections.Generic;

namespace Realm.Foundation.Catalog.Editor
{
    /// <summary>
    /// Formato de ID (GDD 6, regra 2; ADR-004 §6): minúsculas ASCII, dígitos, <c>_</c> entre palavras e <c>.</c> entre
    /// níveis, pelo menos <c>tipo.nome</c>, sem separador nas pontas de um nível nem repetido, até o tamanho máximo; e o
    /// prefixo precisa ser um tipo registrado (regra 7). No máximo um erro por ID. Verificação de caracteres, sem Regex.
    /// </summary>
    public static class IdFormatRule
    {
        /// <summary>Confere um ID. Devolve falso com o código e o motivo do erro.</summary>
        public static bool Check(string id, int maxLength, IReadOnlyCollection<string> registeredPrefixes, out string code, out string reason)
        {
            code = ValidationCodes.IdFormat;
            if (string.IsNullOrEmpty(id)) { reason = "ID vazio"; return false; }
            if (id.Length > maxLength) { reason = $"ID com {id.Length} caracteres, máximo {maxLength}"; return false; }

            int levels = 1;
            int segmentStart = 0;
            for (int i = 0; i <= id.Length; i++)
            {
                char c = i < id.Length ? id[i] : '.';
                if (c == '.')
                {
                    if (!SegmentOk(id, segmentStart, i, out reason)) return false;
                    if (i < id.Length) levels++;
                    segmentStart = i + 1;
                    continue;
                }
                bool allowed = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_';
                if (!allowed) { reason = $"caractere '{c}' fora de [a-z0-9_.]"; return false; }
            }
            if (levels < 2) { reason = "precisa de pelo menos dois níveis (tipo.nome)"; return false; }

            string prefix = id.Substring(0, id.IndexOf('.'));
            if (registeredPrefixes != null && !Contains(registeredPrefixes, prefix))
            {
                code = ValidationCodes.UnregisteredType;
                reason = $"tipo '{prefix}' não registrado";
                return false;
            }
            reason = null;
            return true;
        }

        private static bool SegmentOk(string id, int start, int end, out string reason)
        {
            if (end == start) { reason = "nível vazio (ponto na ponta ou repetido)"; return false; }
            if (id[start] == '_' || id[end - 1] == '_') { reason = "'_' na ponta de um nível"; return false; }
            for (int i = start + 1; i < end; i++)
            {
                if (id[i] == '_' && id[i - 1] == '_') { reason = "'_' repetido"; return false; }
            }
            reason = null;
            return true;
        }

        private static bool Contains(IReadOnlyCollection<string> set, string value)
        {
            if (set is ICollection<string> collection) return collection.Contains(value);
            foreach (string s in set) if (s == value) return true;
            return false;
        }
    }
}
