using System;
using System.IO;
using NUnit.Framework;
using Realm.Tooling.Editor;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Tooling
{
    /// <summary>
    /// Story estrutura/009: nível de API .NET Standard 2.1 e template de módulo (ADR-007 §1).
    /// Usa uma pasta temporária real, apagada no TearDown (exceção aceita na story à regra de "sem I/O").
    /// </summary>
    public class ModuleTemplateTests
    {
        private string _root;
        private string _assets;

        [Serializable]
        private class AsmdefFields
        {
            public string name;
            public string rootNamespace;
            public string[] references;
            public bool autoReferenced;
            public bool noEngineReferences;
        }

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "RealmModuleTemplateTests_" + Guid.NewGuid().ToString("N"));
            _assets = Path.Combine(_root, "Assets");
            Directory.CreateDirectory(_assets);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root)) Directory.Delete(_root, true);
        }

        private string ExpectedPath(string layer, string module) =>
            Path.Combine(_assets, "Game", layer, module, $"Realm.{layer}.{module}.asmdef");

        private void AssertNothingCreated() =>
            Assert.That(Directory.GetFileSystemEntries(_assets), Is.Empty, "a recusa não pode criar pasta nem arquivo");

        // ---- nível de API ------------------------------------------------------------------------

        [Test]
        public void ApiCompatibilityLevel_Standalone_IsNetStandard21()
        {
            // Arrange / Act
            ApiCompatibilityLevel level = PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget.Standalone);

            // Assert: no 6.7, NET_Standard é o perfil ".NET Standard 2.1" (NET_Standard_2_0 é alias obsoleto do mesmo valor)
            Assert.That(level, Is.EqualTo(ApiCompatibilityLevel.NET_Standard));
        }

        // ---- criação -----------------------------------------------------------------------------

        [Test]
        public void Create_CoreDamage_WritesAsmdefAtModulePath()
        {
            // Arrange
            string expected = ExpectedPath("Core", "Damage");

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root);

            // Assert
            Assert.That(result.Succeeded, Is.True, result.Error);
            Assert.That(result.AsmdefPath, Is.EqualTo(expected));
            Assert.That(File.Exists(expected), Is.True);
        }

        [Test]
        public void Create_CoreDamage_NameEqualsRootNamespaceAndAutoReferencedFalse()
        {
            // Arrange / Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root);

            // Assert
            string text = File.ReadAllText(result.AsmdefPath);
            AsmdefFields fields = JsonUtility.FromJson<AsmdefFields>(text);
            Assert.That(fields.name, Is.EqualTo("Realm.Core.Damage"));
            Assert.That(fields.rootNamespace, Is.EqualTo(fields.name));
            Assert.That(text, Does.Contain("\"autoReferenced\": false"), "o campo precisa estar escrito, não só ausente");
            Assert.That(fields.autoReferenced, Is.False);
        }

        [Test]
        public void Create_WithReferences_WritesNamesWithoutGuidPrefix()
        {
            // Arrange
            var references = new[] { "Realm.Shared", "Realm.Foundation.Abstractions" };

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", true, _root, references);

            // Assert
            Assert.That(result.Succeeded, Is.True, result.Error);
            string text = File.ReadAllText(result.AsmdefPath);
            AsmdefFields fields = JsonUtility.FromJson<AsmdefFields>(text);
            Assert.That(fields.references, Is.EqualTo(references));
            Assert.That(text, Does.Not.Contain("GUID:"));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Create_NoEngineOption_WritesNoEngineReferencesFlag(bool noEngine)
        {
            // Arrange / Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", noEngine, _root);

            // Assert
            string text = File.ReadAllText(result.AsmdefPath);
            Assert.That(JsonUtility.FromJson<AsmdefFields>(text).noEngineReferences, Is.EqualTo(noEngine));
            Assert.That(text, Does.Contain($"\"noEngineReferences\": {(noEngine ? "true" : "false")}"));
        }

        // ---- recusas -----------------------------------------------------------------------------

        [TestCase("Shared")]
        [TestCase("core")]
        [TestCase("Editor")]
        [TestCase("")]
        [TestCase(null)]
        public void Create_LayerOutsideList_ReturnsErrorAndCreatesNothing(string layer)
        {
            // Arrange / Act
            ModuleTemplateResult result = ModuleTemplate.Create(layer, "Damage", false, _root);

            // Assert
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Is.Not.Empty);
            AssertNothingCreated();
        }

        [TestCase("")]
        [TestCase(null)]
        [TestCase("Da-mage")]
        [TestCase("Dam age")]
        [TestCase("Dano\u00e7")]
        [TestCase("2D")]
        [TestCase("DamageDebug")]
        [TestCase("Debug")]
        [TestCase("Damage\n")]
        public void Create_InvalidModule_ReturnsErrorAndCreatesNothing(string module)
        {
            // Arrange / Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", module, false, _root);

            // Assert
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Is.Not.Empty);
            AssertNothingCreated();
        }

        [TestCase("GUID:0962051b8ccb4108a9e4c370f552c060")]
        [TestCase("")]
        [TestCase("Realm.Core.Damage")]
        [TestCase("Realm.Shared\n")]
        [TestCase("Realm Shared")]
        [TestCase("Realm..Shared")]
        public void Create_InvalidReference_ReturnsErrorAndCreatesNothing(string reference)
        {
            // Arrange / Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root, new[] { reference });

            // Assert
            Assert.That(result.Succeeded, Is.False);
            AssertNothingCreated();
        }

        [Test]
        public void Create_RepeatedReference_ReturnsErrorAndCreatesNothing()
        {
            // Arrange
            var references = new[] { "Realm.Shared", "Realm.Shared" };

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root, references);

            // Assert
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Is.Not.Empty);
            AssertNothingCreated();
        }

        [Test]
        public void Create_AsmdefAlreadyExists_ReturnsErrorAndKeepsContent()
        {
            // Arrange
            string path = ExpectedPath("Core", "Damage");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            const string original = "{ \"name\": \"original\" }";
            File.WriteAllText(path, original);

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", true, _root);

            // Assert
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Is.Not.Empty);
            Assert.That(File.ReadAllText(path), Is.EqualTo(original));
        }

        [Test]
        public void Create_FolderHasOtherAsmdef_ReturnsErrorAndWritesNothing()
        {
            // Arrange
            string dir = Path.GetDirectoryName(ExpectedPath("Core", "Damage"));
            Directory.CreateDirectory(dir);
            File.WriteAllText(Path.Combine(dir, "Other.asmdef"), "{}");

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root);

            // Assert
            Assert.That(result.Succeeded, Is.False);
            Assert.That(Directory.GetFiles(dir), Has.Length.EqualTo(1));
        }

        [Test]
        public void Create_RootWithoutAssetsFolder_ReturnsErrorAndCreatesNothing()
        {
            // Arrange
            Directory.Delete(_assets);

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root);

            // Assert
            Assert.That(result.Succeeded, Is.False);
            Assert.That(Directory.GetFileSystemEntries(_root), Is.Empty);
        }

        // ---- pastas e rollback -------------------------------------------------------------------

        [Test]
        public void Create_LayerFolderAlreadyExists_CreatesOnlyModuleFolder()
        {
            // Arrange
            string layerDir = Path.Combine(_assets, "Game", "Core");
            Directory.CreateDirectory(layerDir);
            File.WriteAllText(Path.Combine(layerDir, "Keep.txt"), "keep");

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root);

            // Assert
            Assert.That(result.Succeeded, Is.True, result.Error);
            Assert.That(Directory.GetDirectories(layerDir), Is.EqualTo(new[] { Path.Combine(layerDir, "Damage") }));
            Assert.That(File.ReadAllText(Path.Combine(layerDir, "Keep.txt")), Is.EqualTo("keep"));
        }

        [Test]
        public void Create_WriteFailsAfterTmpWritten_RemovesTmpAndCreatedFolders()
        {
            // Arrange: o gravador grava o .tmp e então falha, como um disco cheio no meio
            string tmpSeen = null;
            Action<string, string> failingWriter = (path, text) =>
            {
                File.WriteAllText(path, text);
                tmpSeen = path;
                throw new IOException("falha simulada");
            };

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root, null, failingWriter);

            // Assert
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Does.Contain("falha simulada"));
            Assert.That(tmpSeen, Is.EqualTo(ExpectedPath("Core", "Damage") + ".tmp"), "o gravador precisa ter rodado");
            AssertNothingCreated();
        }

        [Test]
        public void Create_WriteFailsWithLayerFolderPresent_KeepsLayerFolderAndRemovesModuleFolder()
        {
            // Arrange
            string layerDir = Path.Combine(_assets, "Game", "Core");
            Directory.CreateDirectory(layerDir);
            Action<string, string> failingWriter = (path, text) => throw new UnauthorizedAccessException("negado");

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root, null, failingWriter);

            // Assert
            Assert.That(result.Succeeded, Is.False);
            Assert.That(Directory.Exists(layerDir), Is.True, "pasta que já existia não é apagada");
            Assert.That(Directory.GetFileSystemEntries(layerDir), Is.Empty);
        }

        [Test]
        public void Create_TmpPathIsDirectory_ReturnsErrorAndWritesNoAsmdef()
        {
            // Arrange: um diretório com o nome do .tmp faz a gravação real falhar
            string asmdef = ExpectedPath("Core", "Damage");
            string tmpDir = asmdef + ".tmp";
            Directory.CreateDirectory(tmpDir);

            // Act
            ModuleTemplateResult result = ModuleTemplate.Create("Core", "Damage", false, _root);

            // Assert
            Assert.That(result.Succeeded, Is.False);
            Assert.That(result.Error, Is.Not.Empty);
            Assert.That(File.Exists(asmdef), Is.False);
            Assert.That(Directory.GetFileSystemEntries(Path.GetDirectoryName(asmdef)), Is.EqualTo(new[] { tmpDir }),
                "o diretório alheio fica intacto e nada mais é criado");
        }
    }
}
