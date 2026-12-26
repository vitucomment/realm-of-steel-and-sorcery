using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>
    /// bootstrap-009: nenhum código de jogo escreve na escala de tempo da engine (critério 17 do GDD 59).
    /// Exceção declarada à regra de teste sem I/O: o objeto do teste é o próprio código-fonte.
    /// </summary>
    public sealed class TimeScaleWriteScanTests
    {
        private static readonly Regex Write = new Regex(
            @"\b(?:UnityEngine\s*\.\s*)?Time\s*\.\s*(timeScale|fixedDeltaTime)\s*(?:[+\-*/%&|^]|<<|>>|\?\?)?=(?!=)",
            RegexOptions.Compiled);

        private static string GameRoot => Path.Combine(Application.dataPath, "Game");
        private static string BootstrapRoot => Path.Combine(GameRoot, "Foundation", "Bootstrap");

        [Test]
        public void GameCode_NeverWritesEngineTimeScale()
        {
            var found = new List<string>();
            foreach (string file in Directory.GetFiles(GameRoot, "*.cs", SearchOption.AllDirectories))
            {
                bool bootstrap = Path.GetFullPath(file).StartsWith(Path.GetFullPath(BootstrapRoot));
                foreach (var (line, member) in Scan(File.ReadAllText(file)))
                {
                    // A lista de exceções do timeScale é vazia: nem o Bootstrap escreve (ADR-003 §4).
                    // Se um dia a composição escrever 1, ela entra aqui por caminho exato.
                    if (bootstrap && member == "timeScale" && IsAllowed(file)) continue;
                    found.Add($"{file}:{line} Time.{member}");
                }
            }
            Assert.IsEmpty(found, "Escrita proibida na escala da engine:\n" + string.Join("\n", found));
        }

        [Test]
        public void Scanner_FindsEveryKnownWriteInPositiveControl()
        {
            string path = Path.Combine(Application.dataPath, "Tests", "EditMode", "Foundation", "Bootstrap",
                "Fixtures", "TimeScaleWriteSample.txt");
            string text = File.ReadAllText(path);
            var expected = new List<int>();
            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
                if (lines[i].Contains("// WRITE")) expected.Add(i + 1);

            var actual = new List<int>();
            foreach (var (line, _) in Scan(text)) actual.Add(line);

            Assert.AreEqual(7, expected.Count, "O controle positivo perdeu linhas marcadas.");
            CollectionAssert.AreEqual(expected, actual);
        }

        private static bool IsAllowed(string file) => false;

        /// <summary>Devolve linha e membro de cada escrita, ignorando comentários, strings e chars.</summary>
        internal static IEnumerable<(int line, string member)> Scan(string source)
        {
            string code = StripCommentsAndStrings(source);
            foreach (Match match in Write.Matches(code))
            {
                int line = 1;
                for (int i = 0; i < match.Index; i++) if (code[i] == '\n') line++;
                yield return (line, match.Groups[1].Value);
            }
        }

        // Troca comentários e literais por espaços, preservando as quebras de linha para a contagem.
        private static string StripCommentsAndStrings(string s)
        {
            var sb = new StringBuilder(s.Length);
            int i = 0;
            while (i < s.Length)
            {
                char c = s[i];
                char next = i + 1 < s.Length ? s[i + 1] : '\0';
                if (c == '/' && next == '/')
                {
                    while (i < s.Length && s[i] != '\n') { sb.Append(' '); i++; }
                }
                else if (c == '/' && next == '*')
                {
                    sb.Append("  "); i += 2;
                    while (i < s.Length && !(s[i] == '*' && i + 1 < s.Length && s[i + 1] == '/'))
                    { sb.Append(s[i] == '\n' ? '\n' : ' '); i++; }
                    if (i < s.Length) { sb.Append("  "); i += 2; }
                }
                else if (c == '"' || ((c == '@' || c == '$') && next == '"') ||
                         ((c == '@' && next == '$') || (c == '$' && next == '@')) && i + 2 < s.Length && s[i + 2] == '"')
                {
                    bool verbatim = false;
                    while (s[i] != '"') { verbatim |= s[i] == '@'; sb.Append(' '); i++; }
                    sb.Append(' '); i++;
                    while (i < s.Length)
                    {
                        if (!verbatim && s[i] == '\\' && i + 1 < s.Length) { sb.Append("  "); i += 2; continue; }
                        if (s[i] == '"')
                        {
                            if (verbatim && i + 1 < s.Length && s[i + 1] == '"') { sb.Append("  "); i += 2; continue; }
                            sb.Append(' '); i++; break;
                        }
                        sb.Append(s[i] == '\n' ? '\n' : ' '); i++;
                    }
                }
                else if (c == '\'')
                {
                    sb.Append(' '); i++;
                    while (i < s.Length && s[i] != '\'')
                    {
                        if (s[i] == '\\' && i + 1 < s.Length) { sb.Append("  "); i += 2; continue; }
                        sb.Append(' '); i++;
                    }
                    if (i < s.Length) { sb.Append(' '); i++; }
                }
                else { sb.Append(c); i++; }
            }
            return sb.ToString();
        }
    }
}
