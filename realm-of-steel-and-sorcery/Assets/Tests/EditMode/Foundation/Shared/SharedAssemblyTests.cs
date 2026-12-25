using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Realm.Shared;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace Realm.Tests.EditMode.Foundation.Shared
{
    /// <summary>
    /// Story estrutura/001: asmdef, conteúdo e igualdade de <c>Realm.Shared</c> (ADR-007 §2).
    /// </summary>
    public class SharedAssemblyTests
    {
        private static readonly string[] RequiredTypeNames =
        {
            "ActorId", "DefHandle", "ActionId", "FrameEvent", "SpeedSourceId", "SourceId", "AttributeKey",
            "ResourceKey", "Float2", "Float3", "QuatF", "PoseF", "CapsuleShape", "PhysicsLayers", "PlayResult",
            "ElementKey", "PrimaryStats", "EventId", "ActionFinished", "FactionId",
        };

        private static Assembly SharedAssembly => typeof(ActorId).Assembly;

        [Serializable]
        private class AsmdefFlags
        {
            public bool noEngineReferences;
            public bool autoReferenced;
            public string[] references;
        }

        // ---- asmdef -------------------------------------------------------------------------------

        [Test]
        public void Asmdef_ReadAsJson_HasNoEngineNoAutoReferenceAndNoReferences()
        {
            // Arrange: o único I/O do arquivo é o próprio asmdef, lido por caminho relativo ao projeto
            // (Application.dataPath = <projeto>/Assets), o que é determinístico e exigido pelo caso do QA.
            string path = Path.Combine(Application.dataPath, "Game", "Shared", "Realm.Shared.asmdef");
            string json = File.ReadAllText(path);
            // Valores iniciais opostos ao esperado: campo ausente no JSON reprova (Unity trata
            // autoReferenced ausente como true).
            var flags = new AsmdefFlags { noEngineReferences = false, autoReferenced = true, references = null };

            // Act
            JsonUtility.FromJsonOverwrite(json, flags);

            // Assert
            Assert.That(flags.noEngineReferences, Is.True, "noEngineReferences");
            Assert.That(flags.autoReferenced, Is.False, "autoReferenced");
            Assert.That(flags.references ?? Array.Empty<string>(), Is.Empty, "references");
            Assert.That(Regex.IsMatch(json, "\"autoReferenced\"\\s*:\\s*false"), Is.True,
                "autoReferenced: false precisa estar explícito no asmdef");
        }

        // ---- conteúdo do assembly -----------------------------------------------------------------

        [Test]
        public void SharedAssembly_PublicTypes_ContainsAllTwentyNamedTypes()
        {
            // Arrange
            var exported = SharedAssembly.GetExportedTypes()
                .Where(t => t.Namespace == "Realm.Shared")
                .Select(t => t.Name)
                .ToArray();

            // Act
            var missing = RequiredTypeNames.Where(n => !exported.Contains(n)).ToArray();

            // Assert
            Assert.That(RequiredTypeNames, Has.Length.EqualTo(20));
            Assert.That(missing, Is.Empty, "tipos faltando em Realm.Shared");
        }

        [Test]
        public void SharedAssembly_PublicTypes_AreOnlyStructsEnumsOrStaticClasses()
        {
            // Arrange
            var exported = SharedAssembly.GetExportedTypes();

            // Act: classe static em IL = abstract + sealed; qualquer outra classe é instanciável.
            var invalid = exported
                .Where(t => !(t.IsValueType || t.IsEnum || (t.IsClass && t.IsAbstract && t.IsSealed)))
                .Select(t => t.FullName)
                .ToArray();

            // Assert
            Assert.That(exported, Is.Not.Empty);
            Assert.That(invalid, Is.Empty, "tipos públicos que não são struct, enum ou classe static");
        }

        [Test]
        public void NamedMembers_ByReflection_ActionIdNoneFactionIdNeutralSourceIdDebugExist()
        {
            // Act / Assert
            Assert.That(HasStaticMember(typeof(ActionId), "None"), Is.True, "ActionId.None");
            Assert.That(HasStaticMember(typeof(FactionId), "Neutral"), Is.True, "FactionId.Neutral");
            Assert.That(HasStaticMember(typeof(SourceId), "Debug"), Is.True, "SourceId.Debug");
        }

        [Test]
        public void ActionFinished_PublicInstanceFields_AreExactlyActorIdAndActionId()
        {
            // Act
            var fields = typeof(ActionFinished).GetFields(BindingFlags.Public | BindingFlags.Instance)
                .OrderBy(f => f.Name)
                .Select(f => (f.Name, f.FieldType))
                .ToArray();

            // Assert
            Assert.That(fields, Is.EqualTo(new[]
            {
                ("ActionId", typeof(ActionId)),
                ("ActorId", typeof(ActorId)),
            }));
        }

        [Test]
        public void PrimaryStats_PublicInstanceFields_AreExactlyTheFourPrimariesAsInt()
        {
            // Act
            var fields = typeof(PrimaryStats).GetFields(BindingFlags.Public | BindingFlags.Instance)
                .OrderBy(f => f.Name)
                .Select(f => (f.Name, f.FieldType))
                .ToArray();

            // Assert
            Assert.That(fields, Is.EqualTo(new[]
            {
                ("Dexterity", typeof(int)),
                ("Intellect", typeof(int)),
                ("Strength", typeof(int)),
                ("Vitality", typeof(int)),
            }));
        }

        [Test]
        public void SharedAssembly_ReferencedAssemblies_HaveNoUnityEngineOrUnityEditor()
        {
            // Act
            var unityRefs = SharedAssembly.GetReferencedAssemblies()
                .Select(a => a.Name)
                .Where(n => n.StartsWith("UnityEngine", StringComparison.Ordinal)
                         || n.StartsWith("UnityEditor", StringComparison.Ordinal))
                .ToArray();

            // Assert
            Assert.That(unityRefs, Is.Empty);
        }

        // ---- ActorId ------------------------------------------------------------------------------

        [Test]
        public void ActorId_SameSlotAndGeneration_EqualsOperatorAndHashAgree()
        {
            // Arrange
            var a = new ActorId(3, 1);
            var b = new ActorId(3, 1);

            // Act / Assert
            Assert.That(a.Equals(b), Is.True);
            Assert.That(a.Equals((object)b), Is.True);
            Assert.That(a == b, Is.True);
            Assert.That(a != b, Is.False);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }

        [Test]
        public void ActorIdNone_Slot_IsMinusOne()
        {
            Assert.That(ActorId.None.Slot, Is.EqualTo(-1));
        }

        [Test]
        public void ActorId_StaleGeneration_IsNotEqual()
        {
            Assert.That(new ActorId(3, 1) == new ActorId(3, 2), Is.False);
            Assert.That(new ActorId(3, 1).Equals(new ActorId(3, 2)), Is.False);
        }

        [Test]
        public void ActorId_DifferentSlot_IsNotEqual()
        {
            Assert.That(new ActorId(3, 1) == new ActorId(4, 1), Is.False);
            Assert.That(new ActorId(3, 1).Equals(new ActorId(4, 1)), Is.False);
        }

        [Test]
        public void ActorIdDefault_ComparedToNoneAndFirstEnvironmentId_IsDifferentFromBoth()
        {
            // Arrange
            ActorId zero = default;
            var firstEnvironment = new ActorId(0, 1);

            // Act / Assert
            Assert.That(zero != ActorId.None, Is.True);
            Assert.That(zero != firstEnvironment, Is.True);
            Assert.That(ActorId.None != firstEnvironment, Is.True);
        }

        [Test]
        public void ActorId_Comparisons_DoNotAllocate()
        {
            // Arrange: medição pelo Is.Not.AllocatingGCMemory do Test Framework (regra global do
            // manifesto, ADR-008), com aquecimento antes para excluir JIT e inicialização estática.
            var a = new ActorId(3, 1);
            var b = new ActorId(3, 2);
            bool sink = false;
            int hash = 0;
            void Compare()
            {
                for (int i = 0; i < 1000; i++)
                {
                    sink ^= a == b;
                    sink ^= a != b;
                    sink ^= a.Equals(b);
                    sink ^= a == ActorId.None;
                    hash ^= a.GetHashCode();
                }
            }
            Compare();

            // Act / Assert
            Assert.That(new TestDelegate(Compare), Is.Not.AllocatingGCMemory());
        }

        private static bool HasStaticMember(Type type, string name)
        {
            if (type.IsEnum)
                return Enum.GetNames(type).Contains(name);
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;
            return type.GetField(name, flags) != null || type.GetProperty(name, flags) != null;
        }
    }
}
