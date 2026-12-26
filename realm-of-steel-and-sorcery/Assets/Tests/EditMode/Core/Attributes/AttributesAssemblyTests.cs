using System;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Realm.Core.Attributes;
using Realm.Core.Attributes.Writing;
using UnityEngine;

namespace Realm.Tests.EditMode.Core.Attributes
{
    /// <summary>atributos-001: leitura e escrita em assemblies separados, serviço interno inalcançável.</summary>
    public sealed class AttributesAssemblyTests
    {
        [Serializable]
        private sealed class AsmdefDto
        {
            public string name;
            public bool autoReferenced = true;
            public bool noEngineReferences;
            public string[] references;
        }

        private static AsmdefDto ReadAsmdef(string relative)
        {
            string path = Path.Combine(Application.dataPath, relative);
            return JsonUtility.FromJson<AsmdefDto>(File.ReadAllText(path));
        }

        [Test]
        public void Asmdefs_AreEngineFreeAndWritingIsNotAutoReferenced()
        {
            // Arrange / Act
            AsmdefDto reading = ReadAsmdef("Game/Core/Attributes/Realm.Core.Attributes.asmdef");
            AsmdefDto writing = ReadAsmdef("Game/Core/Attributes/Writing/Realm.Core.Attributes.Writing.asmdef");
            string matrix = File.ReadAllText(Path.Combine(Application.dataPath, "../../tools/ci/assembly-matrix.json"));

            // Assert
            Assert.AreEqual("Realm.Core.Attributes", reading.name);
            Assert.IsTrue(reading.noEngineReferences);
            Assert.AreEqual("Realm.Core.Attributes.Writing", writing.name);
            Assert.IsTrue(writing.noEngineReferences);
            Assert.IsFalse(writing.autoReferenced);
            CollectionAssert.AreEqual(new[] { "Realm.Shared" }, writing.references);
            StringAssert.Contains("\"Realm.Core.Attributes\": {", matrix);
            StringAssert.Contains("\"Realm.Core.Attributes.Writing\": {", matrix);
        }

        [Test]
        public void WritingAssembly_HoldsOnlyInterfacesStructsAndEnums()
        {
            // Act
            var classes = typeof(IResourceWriter).Assembly.GetTypes()
                .Where(t => t.IsClass && !IsCompilerGenerated(t)).Select(t => t.FullName).ToArray();

            // Assert
            CollectionAssert.IsEmpty(classes);
        }

        [Test]
        public void ReadingAssembly_ExportsNoWriter()
        {
            // Arrange
            Type[] writers = { typeof(IResourceWriter), typeof(IModifierWriter), typeof(IPrimaryStatsWriter) };

            // Act
            var leaking = typeof(IAttributeReader).Assembly.GetExportedTypes()
                .Where(t => writers.Any(w => w.IsAssignableFrom(t))).Select(t => t.FullName).ToArray();

            // Assert
            CollectionAssert.IsEmpty(leaking);
        }

        [Test]
        public void AttributeService_IsInternalSealedWithExplicitImplementation()
        {
            // Arrange
            Type service = typeof(AttributeService);

            // Act
            var publicInstanceMethods = service.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);

            // Assert
            Assert.IsFalse(service.IsPublic);
            Assert.IsTrue(service.IsSealed);
            Assert.IsTrue(typeof(IResourceWriter).IsAssignableFrom(service));
            Assert.IsTrue(typeof(IAttributeReader).IsAssignableFrom(service));
            CollectionAssert.IsEmpty(publicInstanceMethods, "implementação deve ser explícita");
        }

        [Test]
        public void AttributeAssemblies_HaveNoMutableStaticFields()
        {
            // Arrange
            const BindingFlags all = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            Assembly[] assemblies = { typeof(IAttributeReader).Assembly, typeof(IResourceWriter).Assembly };

            // Act
            // Caches de lambda do compilador (<>c) não são estado de jogo.
            var mutable = assemblies.SelectMany(a => a.GetTypes()).Where(t => !IsCompilerGenerated(t))
                .SelectMany(t => t.GetFields(all).Where(f => !f.IsLiteral && !f.IsInitOnly).Select(f => t.Name + "." + f.Name))
                .ToArray();

            // Assert
            CollectionAssert.IsEmpty(mutable);
        }

        private static bool IsCompilerGenerated(Type t) =>
            t.GetCustomAttribute<System.Runtime.CompilerServices.CompilerGeneratedAttribute>() != null
            || t.Name.StartsWith("<", StringComparison.Ordinal);
    }
}
