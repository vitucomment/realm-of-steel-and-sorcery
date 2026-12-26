using System.Collections.Generic;
using System.Text;

namespace Realm.Foundation.DevTools
{
    /// <summary>
    /// Separa uma linha do console (GDD 56, regra 3): espaços separam, aspas agrupam um argumento. A primeira palavra é o
    /// nome do comando; o núcleo nunca interpreta os argumentos de uma extensão.
    /// </summary>
    public static class CommandLineParser
    {
        /// <summary>Preenche <paramref name="tokens"/> com as palavras da linha; devolve quantas.</summary>
        public static int Split(string line, List<string> tokens)
        {
            tokens.Clear();
            if (string.IsNullOrEmpty(line)) return 0;
            var current = new StringBuilder();
            bool quoted = false;
            bool hasToken = false;
            foreach (char c in line)
            {
                if (c == '"') { quoted = !quoted; hasToken = true; continue; }
                if (!quoted && char.IsWhiteSpace(c))
                {
                    if (hasToken) { tokens.Add(current.ToString()); current.Clear(); hasToken = false; }
                    continue;
                }
                current.Append(c);
                hasToken = true;
            }
            if (hasToken) tokens.Add(current.ToString());
            return tokens.Count;
        }
    }
}
