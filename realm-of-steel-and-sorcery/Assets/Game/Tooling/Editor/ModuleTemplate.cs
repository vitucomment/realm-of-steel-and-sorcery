using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

[assembly: InternalsVisibleTo("Realm.Tests.EditMode.Foundation")]

namespace Realm.Tooling.Editor
{
    /// <summary>
    /// Resultado de <see cref="ModuleTemplate.Create(string, string, bool, string, IReadOnlyList{string})"/>:
    /// sucesso com o caminho do asmdef criado, ou erro com o motivo.
    /// </summary>
    public readonly struct ModuleTemplateResult
    {
        private ModuleTemplateResult(bool succeeded, string asmdefPath, string error)
        {
            Succeeded = succeeded;
            AsmdefPath = asmdefPath;
            Error = error;
        }

        /// <summary>Verdadeiro quando o asmdef foi gravado.</summary>
        public bool Succeeded { get; }

        /// <summary>Caminho completo do asmdef gravado; <c>null</c> em caso de erro.</summary>
        public string AsmdefPath { get; }

        /// <summary>Motivo da recusa ou da falha, pronto para mostrar ao usuário; <c>null</c> em caso de sucesso.</summary>
        public string Error { get; }

        /// <summary>Cria um resultado de sucesso.</summary>
        /// <param name="asmdefPath">Caminho completo do asmdef gravado.</param>
        public static ModuleTemplateResult Ok(string asmdefPath) => new ModuleTemplateResult(true, asmdefPath, null);

        /// <summary>Cria um resultado de erro.</summary>
        /// <param name="error">Motivo, em uma frase.</param>
        public static ModuleTemplateResult Fail(string error) => new ModuleTemplateResult(false, null, error);
    }

    /// <summary>
    /// Template de módulo do ADR-007 §1: cria <c>Assets/Game/&lt;Camada&gt;/&lt;Módulo&gt;/Realm.&lt;Camada&gt;.&lt;Módulo&gt;.asmdef</c>
    /// com <c>name</c> e <c>rootNamespace</c> iguais, <c>autoReferenced: false</c> e referências por nome (nunca <c>GUID:</c>).
    /// </summary>
    /// <remarks>
    /// Não grava <c>.meta</c> (a Unity gera no próximo import) nem a linha da matriz
    /// (<c>tools/ci/assembly-matrix.json</c>), que continua manual e é conferida pelo <c>Check-Assemblies.ps1</c>.
    /// Uma recusa não cria pasta nem arquivo e não sobrescreve nada. Use pelo menu <c>Realm &gt; Novo módulo...</c>
    /// (<see cref="ModuleTemplateWindow"/>) ou direto em código:
    /// <code>
    /// var result = ModuleTemplate.Create("Core", "Damage", noEngineReferences: true, projectRoot,
    ///     new[] { "Realm.Shared", "Realm.Foundation.Abstractions" });
    /// if (!result.Succeeded) UnityEngine.Debug.LogError(result.Error);
    /// </code>
    /// </remarks>
    public static class ModuleTemplate
    {
        /// <summary>Camadas aceitas, com a grafia exata das pastas em <c>Assets/Game/</c>.</summary>
        public static readonly ReadOnlyCollection<string> Layers =
            Array.AsReadOnly(new[] { "Foundation", "Core", "Feature", "Presentation" });

        /// <summary>Referências sugeridas pelo menu: quase todo módulo usa Shared e Abstractions (ADR-007 §2).</summary>
        public static readonly ReadOnlyCollection<string> DefaultReferences =
            Array.AsReadOnly(new[] { "Realm.Shared", "Realm.Foundation.Abstractions" });

        // \z e não $: $ casa antes de um '\n' final e deixaria passar "Damage\n".
        // Começa por letra: um segmento de namespace C# não pode começar por dígito.
        private static readonly Regex ModulePattern = new Regex(@"^[A-Za-z][A-Za-z0-9]*\z", RegexOptions.CultureInvariant);

        // Nome de assembly com pontos; ':' e espaço ficam de fora, o que recusa "GUID:..." e "Realm Shared".
        private static readonly Regex ReferencePattern =
            new Regex(@"^[A-Za-z_][A-Za-z0-9_]*(\.[A-Za-z_][A-Za-z0-9_]*)*\z", RegexOptions.CultureInvariant);

        /// <summary>
        /// Valida a entrada e grava o asmdef do módulo. Nunca sobrescreve nem deixa arquivo pela metade.
        /// </summary>
        /// <param name="layer">Camada: uma de <see cref="Layers"/>, com a mesma grafia.</param>
        /// <param name="module">Módulo: só <c>[A-Za-z0-9]</c>, começando por letra, sem terminar em <c>Debug</c> (ADR-007, guideline 7).</param>
        /// <param name="noEngineReferences">Grava <c>noEngineReferences: true</c> (módulo sem engine, ADR-007 §3).</param>
        /// <param name="projectRoot">Raiz do projeto Unity, a pasta que contém <c>Assets/</c>. A pasta <c>Assets/</c> precisa existir.</param>
        /// <param name="references">Nomes de assemblies referenciados, sem <c>GUID:</c>; <c>null</c> ou vazio grava <c>[]</c>.</param>
        /// <returns>Sucesso com o caminho do asmdef, ou erro com o motivo.</returns>
        public static ModuleTemplateResult Create(
            string layer, string module, bool noEngineReferences, string projectRoot, IReadOnlyList<string> references = null)
            => Create(layer, module, noEngineReferences, projectRoot, references, WriteUtf8NoBom);

        /// <summary>
        /// Igual à sobrecarga pública, com o gravador de texto injetável (o teste força uma falha de I/O no meio).
        /// </summary>
        internal static ModuleTemplateResult Create(
            string layer, string module, bool noEngineReferences, string projectRoot,
            IReadOnlyList<string> references, Action<string, string> writeText)
        {
            string error = ValidateLayerAndModule(layer, module) ?? ValidateReferences($"Realm.{layer}.{module}", references);
            if (error != null) return ModuleTemplateResult.Fail(error);

            string assemblyName = $"Realm.{layer}.{module}";
            string assetsDir, moduleDir, asmdefPath;
            try
            {
                assetsDir = Path.GetFullPath(Path.Combine(projectRoot ?? string.Empty, "Assets"));
                moduleDir = Path.Combine(assetsDir, "Game", layer, module);
                asmdefPath = Path.Combine(moduleDir, assemblyName + ".asmdef");
            }
            catch (Exception e) when (e is ArgumentException || e is NotSupportedException || e is IOException)
            {
                return ModuleTemplateResult.Fail($"Raiz do projeto '{projectRoot}' inválida: {e.Message}");
            }

            error = ValidateDestination(projectRoot, assetsDir, moduleDir, asmdefPath);
            if (error != null) return ModuleTemplateResult.Fail(error);

            string json = BuildAsmdefJson(assemblyName, references ?? Array.Empty<string>(), noEngineReferences);
            return WriteAtomically(assetsDir, moduleDir, asmdefPath, json, writeText);
        }

        /// <summary>
        /// Monta o JSON do asmdef no formato dos asmdefs do projeto (4 espaços, LF, campos na ordem da Unity).
        /// </summary>
        /// <param name="assemblyName">Nome do assembly, usado também como <c>rootNamespace</c>.</param>
        /// <param name="references">Nomes de assemblies, já validados.</param>
        /// <param name="noEngineReferences">Valor do campo <c>noEngineReferences</c>.</param>
        /// <returns>Texto do asmdef, terminado em LF.</returns>
        public static string BuildAsmdefJson(string assemblyName, IReadOnlyList<string> references, bool noEngineReferences)
        {
            var sb = new StringBuilder();
            sb.Append("{\n");
            sb.Append("    \"name\": \"").Append(assemblyName).Append("\",\n");
            sb.Append("    \"rootNamespace\": \"").Append(assemblyName).Append("\",\n");
            if (references.Count == 0)
            {
                sb.Append("    \"references\": [],\n");
            }
            else
            {
                sb.Append("    \"references\": [\n");
                for (int i = 0; i < references.Count; i++)
                {
                    sb.Append("        \"").Append(references[i]).Append('"');
                    sb.Append(i < references.Count - 1 ? ",\n" : "\n");
                }
                sb.Append("    ],\n");
            }
            sb.Append("    \"includePlatforms\": [],\n");
            sb.Append("    \"excludePlatforms\": [],\n");
            sb.Append("    \"allowUnsafeCode\": false,\n");
            sb.Append("    \"overrideReferences\": false,\n");
            sb.Append("    \"precompiledReferences\": [],\n");
            sb.Append("    \"autoReferenced\": false,\n");
            sb.Append("    \"defineConstraints\": [],\n");
            sb.Append("    \"versionDefines\": [],\n");
            sb.Append("    \"noEngineReferences\": ").Append(noEngineReferences ? "true" : "false").Append('\n');
            sb.Append("}\n");
            return sb.ToString();
        }

        // ---- validação ------------------------------------------------------------------------------

        private static string ValidateLayerAndModule(string layer, string module)
        {
            if (string.IsNullOrEmpty(layer) || Layers.IndexOf(layer) < 0)
                return $"Camada '{layer}' inválida; use uma de: {string.Join(", ", Layers)}.";
            if (string.IsNullOrEmpty(module))
                return "O nome do módulo está vazio.";
            if (!ModulePattern.IsMatch(module))
                return $"Módulo '{module}' inválido; use só letras e dígitos [A-Za-z0-9], começando por letra.";
            if (module.EndsWith("Debug", StringComparison.Ordinal))
                return $"Módulo '{module}' termina em 'Debug', o que sombrearia UnityEngine.Debug (ADR-007, guideline 7); use '.DevTools'.";
            return null;
        }

        private static string ValidateReferences(string self, IReadOnlyList<string> references)
        {
            if (references == null) return null;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (string reference in references)
            {
                if (reference == null || !ReferencePattern.IsMatch(reference))
                    return $"Referência '{reference}' inválida; use o nome do assembly (por exemplo Realm.Shared), nunca 'GUID:'.";
                if (reference == self)
                    return $"O módulo '{self}' não pode referenciar a si mesmo.";
                if (!seen.Add(reference))
                    return $"Referência '{reference}' repetida.";
            }
            return null;
        }

        private static string ValidateDestination(string projectRoot, string assetsDir, string moduleDir, string asmdefPath)
        {
            if (string.IsNullOrEmpty(projectRoot) || !Directory.Exists(assetsDir))
                return $"A raiz do projeto '{projectRoot}' não tem pasta Assets/.";
            if (File.Exists(asmdefPath))
                return $"O asmdef '{asmdefPath}' já existe; nada foi alterado.";
            if (Directory.Exists(moduleDir) && Directory.GetFiles(moduleDir, "*.asmdef").Length > 0)
                return $"A pasta '{moduleDir}' já tem outro asmdef; a Unity aceita um asmdef por pasta. Nada foi alterado.";
            return null;
        }

        // ---- gravação -------------------------------------------------------------------------------

        // Grava num .tmp ao lado e move: o asmdef final nunca fica pela metade. Em falha, desfaz o que criou.
        private static ModuleTemplateResult WriteAtomically(
            string assetsDir, string moduleDir, string asmdefPath, string json, Action<string, string> writeText)
        {
            List<string> createdDirs = MissingDirectories(assetsDir, moduleDir);
            string tmpPath = asmdefPath + ".tmp";
            try
            {
                for (int i = createdDirs.Count - 1; i >= 0; i--) Directory.CreateDirectory(createdDirs[i]);
                writeText(tmpPath, json);
                File.Move(tmpPath, asmdefPath); // falha se o destino surgiu no meio: nunca sobrescreve
                return ModuleTemplateResult.Ok(asmdefPath);
            }
            catch (Exception e) when (IsFileSystemFailure(e))
            {
                Rollback(tmpPath, createdDirs);
                return ModuleTemplateResult.Fail($"Falha ao gravar '{asmdefPath}': {e.Message}");
            }
        }

        // Pastas de moduleDir até (sem incluir) assetsDir que ainda não existem, da mais funda para a mais rasa.
        private static List<string> MissingDirectories(string assetsDir, string moduleDir)
        {
            var missing = new List<string>();
            for (string dir = moduleDir;
                 !string.Equals(dir, assetsDir, StringComparison.OrdinalIgnoreCase) && !Directory.Exists(dir);
                 dir = Path.GetDirectoryName(dir))
            {
                missing.Add(dir);
            }
            return missing;
        }

        private static bool IsFileSystemFailure(Exception e) =>
            e is IOException || e is UnauthorizedAccessException || e is ArgumentException || e is NotSupportedException;

        // Só apaga o .tmp se for arquivo e só as pastas que esta chamada criou, se ficaram vazias.
        private static void Rollback(string tmpPath, List<string> createdDirs)
        {
            try
            {
                if (File.Exists(tmpPath)) File.Delete(tmpPath);
                foreach (string dir in createdDirs) // da mais funda para a mais rasa
                    if (Directory.Exists(dir) && Directory.GetFileSystemEntries(dir).Length == 0) Directory.Delete(dir);
            }
            catch (Exception e) when (IsFileSystemFailure(e))
            {
                // Melhor esforço: o erro original é o que vai para o usuário.
            }
        }

        private static void WriteUtf8NoBom(string path, string text) => File.WriteAllText(path, text, new UTF8Encoding(false));
    }
}
