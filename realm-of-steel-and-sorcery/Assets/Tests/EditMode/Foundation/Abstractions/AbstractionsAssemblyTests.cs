using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Abstractions
{
    /// <summary>
    /// Story estrutura/002: asmdef, conteúdo, pastas e membros do lote do TD de
    /// <c>Realm.Foundation.Abstractions</c> (ADR-007 §2 e emenda de 2026-12-25).
    /// </summary>
    public class AbstractionsAssemblyTests
    {
        private const string AbstractionsNamespace = "Realm.Foundation.Abstractions";

        /// <summary>Contratos do ADR-007 §2 mais os da emenda de 2026-12-25 (lote do TD).</summary>
        private static readonly string[] RequiredTypeNames =
        {
            // ADR-007 §2
            "IServiceInstaller", "IServiceRegistry", "IServiceResolver", "ISimulationStep", "IStepEventSink`1",
            "IStepEventSource`1", "IGameOutcomeSink", "IActionClock", "IGuardReleaseSource", "IDataCatalog`1",
            "IDiagnosticSink", "SubscriptionToken", "IDevInstaller", "DevInstallerAttribute", "IActorRegistry",
            "IActorLifecycleParticipant", "ISpawnResultSink", "SpawnRequest", "SpawnTicket", "ActorKind",
            "IActionArbiter", "IPresentationQueue", "IActionCommandSink", "ICameraInputSource", "ICameraState",
            "LockTarget", "Anchor", "SignalType", "ContinuousId", "CombatState", "WindowKind", "ActionRequest",
            "ActionCategory", "RequestSource", "IUiCommandSource", "UiGesture", "InputSchemeKind", "IRumbleOutput",
            "RumbleRequest",
            // emenda 2026-12-25 (lote do TD)
            "IActionClockProvider", "IFrameEventSink", "IActionFinishedSink", "IDiagnosticTap", "IDevScope",
            "IArenaLimits", "ILateFrameParticipant", "LateStage", "MoveIntent", "IMoveIntentSink",
            "InputStepSnapshot", "IInputSnapshotReader", "IFactionQuery", "ActionPhase", "IEngagementSource",
            "CameraOrbitInput",
        };

        private static readonly string[] DomainFolders =
        {
            "Composition", "Simulation", "Actors", "Combat", "Locomotion", "Camera", "Presentation", "Ui",
            "Diagnostics", "DevTools",
        };

        private static Assembly AbstractionsAssembly => typeof(IServiceResolver).Assembly;

        private static string AbstractionsRoot =>
            Path.Combine(Application.dataPath, "Game", "Foundation", "Abstractions");

        [Serializable]
        private class AsmdefFlags
        {
            public bool noEngineReferences;
            public bool autoReferenced;
            public string[] references;
        }

        // ---- fixtures das verificações (edge cases do QA) -----------------------------------------

        /// <summary>Delegate público: é classe, então a verificação de tipo precisa reprová-lo.</summary>
        public delegate void FixturePublicDelegate();

        /// <summary>Tipo público aninhado: precisa entrar na varredura.</summary>
        public struct FixtureNestedStruct
        {
        }

        // ---- predicados usados pelas verificações -------------------------------------------------

        private static Type[] CollectPublicTypes(Assembly assembly) => assembly.GetExportedTypes();

        private static bool IsAllowedKind(Type t) =>
            t.IsInterface || t.IsValueType || t.IsEnum || typeof(Attribute).IsAssignableFrom(t);

        private static bool HasExactNamespace(string ns) => string.Equals(ns, AbstractionsNamespace, StringComparison.Ordinal);

        private static bool IsInDomainFolder(string relativePath)
        {
            string[] parts = relativePath.Replace('\\', '/').Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length >= 2 && DomainFolders.Contains(parts[0]);
        }

        private static string[] RelativeSourceFiles() =>
            Directory.GetFiles(AbstractionsRoot, "*.cs", SearchOption.AllDirectories)
                .Select(f => f.Substring(AbstractionsRoot.Length).Replace('\\', '/').TrimStart('/'))
                .ToArray();

        private static string FileNameFor(Type t)
        {
            int tick = t.Name.IndexOf('`');
            return (tick < 0 ? t.Name : t.Name.Substring(0, tick)) + ".cs";
        }

        // ---- asmdef -------------------------------------------------------------------------------

        [Test]
        public void Asmdef_ReadAsJson_HasNoEngineNoAutoReferenceAndOnlyRealmShared()
        {
            // Arrange: valores iniciais opostos ao esperado; campo ausente reprova.
            string json = File.ReadAllText(Path.Combine(AbstractionsRoot, "Realm.Foundation.Abstractions.asmdef"));
            var flags = new AsmdefFlags { noEngineReferences = false, autoReferenced = true, references = null };

            // Act
            JsonUtility.FromJsonOverwrite(json, flags);

            // Assert
            Assert.That(flags.noEngineReferences, Is.True, "noEngineReferences");
            Assert.That(flags.autoReferenced, Is.False, "autoReferenced");
            Assert.That(flags.references, Is.EqualTo(new[] { "Realm.Shared" }), "references");
            Assert.That(Regex.IsMatch(json, "\"autoReferenced\"\\s*:\\s*false"), Is.True,
                "autoReferenced: false precisa estar explícito no asmdef");
        }

        // ---- conteúdo do assembly -----------------------------------------------------------------

        [Test]
        public void AbstractionsAssembly_PublicTypes_AreOnlyInterfacesStructsEnumsOrAttributes()
        {
            // Arrange
            var exported = CollectPublicTypes(AbstractionsAssembly);

            // Act
            var invalid = exported.Where(t => !IsAllowedKind(t)).Select(t => t.FullName).ToArray();

            // Assert
            Assert.That(exported, Is.Not.Empty);
            Assert.That(invalid, Is.Empty, "tipos públicos que não são interface, struct, enum ou atributo");
        }

        [Test]
        public void AbstractionsAssembly_ReferencedAssemblies_HaveNoUnityEngine()
        {
            // Act
            var unityRefs = AbstractionsAssembly.GetReferencedAssemblies()
                .Select(a => a.Name)
                .Where(n => n.StartsWith("UnityEngine", StringComparison.Ordinal)
                         || n.StartsWith("UnityEditor", StringComparison.Ordinal))
                .ToArray();

            // Assert
            Assert.That(unityRefs, Is.Empty);
        }

        [Test]
        public void AbstractionsAssembly_PublicTypes_ContainAllContractsOfSection2AndAmendment()
        {
            // Arrange
            var exported = CollectPublicTypes(AbstractionsAssembly)
                .Where(t => t.Namespace == AbstractionsNamespace)
                .Select(t => t.Name)
                .ToArray();

            // Act
            var missing = RequiredTypeNames.Where(n => !exported.Contains(n)).ToArray();

            // Assert
            Assert.That(RequiredTypeNames, Has.Length.EqualTo(55));
            Assert.That(RequiredTypeNames.Distinct().Count(), Is.EqualTo(55), "constante sem repetição");
            Assert.That(missing, Is.Empty, "contratos faltando em Abstractions");
        }

        [Test]
        public void AbstractionsAssembly_PublicTypes_HaveExactlyTheSingleNamespace()
        {
            // Act
            var wrong = CollectPublicTypes(AbstractionsAssembly)
                .Where(t => !HasExactNamespace(t.Namespace))
                .Select(t => t.FullName)
                .ToArray();

            // Assert
            Assert.That(wrong, Is.Empty, "tipos fora do namespace único");
        }

        [Test]
        public void SourceFiles_UnderAbstractionsRoot_AreAllInsideTheTenDomainFolders()
        {
            // Arrange
            var files = RelativeSourceFiles();

            // Act
            var outside = files.Where(f => !IsInDomainFolder(f)).ToArray();

            // Assert
            Assert.That(files, Is.Not.Empty);
            Assert.That(outside, Is.Empty, ".cs na raiz ou fora das 10 pastas de domínio");
        }

        [Test]
        public void PublicTopLevelTypes_EachOne_HasOwnFileInADomainFolder()
        {
            // Arrange
            var files = RelativeSourceFiles();

            // Act: um arquivo por tipo, com o nome do tipo, numa pasta de domínio.
            var withoutFile = CollectPublicTypes(AbstractionsAssembly)
                .Where(t => t.DeclaringType == null)
                .Where(t => files.Count(f => IsInDomainFolder(f) && Path.GetFileName(f) == FileNameFor(t)) != 1)
                .Select(t => t.FullName)
                .ToArray();

            // Assert
            Assert.That(withoutFile, Is.Empty, "tipos sem arquivo próprio numa pasta de domínio");
        }

        // ---- edge cases das próprias verificações ------------------------------------------------

        [Test]
        public void CollectPublicTypes_AssemblyWithPublicNestedType_IncludesTheNestedType()
        {
            // Act
            var types = CollectPublicTypes(typeof(AbstractionsAssemblyTests).Assembly);

            // Assert
            Assert.That(types, Does.Contain(typeof(FixtureNestedStruct)));
            Assert.That(types, Does.Contain(typeof(FixturePublicDelegate)));
        }

        [Test]
        public void IsAllowedKind_PublicDelegate_IsRejected()
        {
            // Act / Assert
            Assert.That(IsAllowedKind(typeof(FixturePublicDelegate)), Is.False, "delegate é classe");
            Assert.That(IsAllowedKind(typeof(FixtureNestedStruct)), Is.True);
            Assert.That(IsAllowedKind(typeof(DevInstallerAttribute)), Is.True);
        }

        [TestCase("Loose.cs", false)]
        [TestCase("Misc/Loose.cs", false)]
        [TestCase("combat/IActionArbiter.cs", false)]
        [TestCase("Combat/IActionArbiter.cs", true)]
        [TestCase("Simulation/IGuardReleaseSource.cs", true)]
        public void IsInDomainFolder_RelativePath_AcceptsOnlyTheTenFolders(string path, bool expected)
        {
            // Act / Assert
            Assert.That(IsInDomainFolder(path), Is.EqualTo(expected));
        }

        [TestCase("Realm.Foundation.Abstractions", true)]
        [TestCase("Realm.Foundation.Abstractions.Combat", false)]
        [TestCase("Realm.Foundation", false)]
        [TestCase(null, false)]
        public void HasExactNamespace_Namespace_RejectsSuffixAndPrefix(string ns, bool expected)
        {
            // Act / Assert
            Assert.That(HasExactNamespace(ns), Is.EqualTo(expected));
        }

        // ---- mudanças de assinatura ---------------------------------------------------------------

        [Test]
        public void IActionClock_Events_AreNone()
        {
            // Act
            var events = typeof(IActionClock).GetEvents();

            // Assert
            Assert.That(events, Is.Empty, "IActionClock perdeu o event ActionFinished (decisão 7)");
        }

        [Test]
        public void IDevInstallerInstall_Parameter_IsIDevScope()
        {
            // Act
            var install = typeof(IDevInstaller).GetMethod("Install");

            // Assert
            Assert.That(install, Is.Not.Null);
            Assert.That(install.GetParameters().Select(p => p.ParameterType), Is.EqualTo(new[] { typeof(IDevScope) }));
            Assert.That(install.ReturnType, Is.EqualTo(typeof(void)));
        }

        [Test]
        public void IGuardReleaseSource_SourceFile_IsInSimulationFolder()
        {
            // Act
            var files = RelativeSourceFiles();

            // Assert
            Assert.That(typeof(IGuardReleaseSource).IsInterface, Is.True);
            Assert.That(files, Does.Contain("Simulation/IGuardReleaseSource.cs"));
        }

        // ---- membros do lote do TD ----------------------------------------------------------------

        [Test]
        public void IActionArbiterGetMobilitySpeed_ActorId_ReturnsFloat()
        {
            AssertMethod(typeof(IActionArbiter), "GetMobilitySpeed", typeof(float), typeof(ActorId));
        }

        [Test]
        public void IActionArbiterGetPhase_ActorId_ReturnsActionPhase()
        {
            AssertMethod(typeof(IActionArbiter), "GetPhase", typeof(ActionPhase), typeof(ActorId));
        }

        [Test]
        public void ICameraInputSource_Members_AreOrbitLockEdgesAndHeldWithoutSwitchGesture()
        {
            // Arrange
            var t = typeof(ICameraInputSource);

            // Act
            var held = t.GetProperty("IsLockHeld");

            // Assert
            AssertMethod(t, "ConsumeOrbit", typeof(CameraOrbitInput));
            AssertMethod(t, "ConsumeLockPressed", typeof(bool));
            AssertMethod(t, "ConsumeLockReleased", typeof(bool));
            Assert.That(held, Is.Not.Null, "IsLockHeld");
            Assert.That(held.PropertyType, Is.EqualTo(typeof(bool)));
            Assert.That(t.GetMethod("ConsumeSwitchGesture"), Is.Null, "ConsumeSwitchGesture saiu (decisão 27)");
        }

        [Test]
        public void IActionFinishedSinkOnActionsFinished_SpanOfActionFinished_ReturnsVoid()
        {
            AssertMethod(typeof(IActionFinishedSink), "OnActionsFinished", typeof(void),
                typeof(ReadOnlySpan<ActionFinished>));
        }

        [Test]
        public void IActionClockProviderGet_ActorId_ReturnsIActionClock()
        {
            AssertMethod(typeof(IActionClockProvider), "Get", typeof(IActionClock), typeof(ActorId));
        }

        [TestCase("MaxActors")]
        [TestCase("MaxActiveHitWindows")]
        [TestCase("MaxTargets")]
        public void IArenaLimits_Property_IsInt(string name)
        {
            // Act
            var property = typeof(IArenaLimits).GetProperty(name);

            // Assert
            Assert.That(property, Is.Not.Null, name);
            Assert.That(property.PropertyType, Is.EqualTo(typeof(int)));
        }

        [Test]
        public void ActionPhase_Values_AreExactlyNonePreparacaoAtivaRecuperacaoInOrder()
        {
            // Act
            var names = Enum.GetNames(typeof(ActionPhase));

            // Assert
            Assert.That(names, Is.EqualTo(new[] { "None", "Preparacao", "Ativa", "Recuperacao" }));
        }

        [Test]
        public void IDiagnosticTap_AttachAndDetach_TakeIDiagnosticSinkAndReturnVoid()
        {
            AssertMethod(typeof(IDiagnosticTap), "Attach", typeof(void), typeof(IDiagnosticSink));
            AssertMethod(typeof(IDiagnosticTap), "Detach", typeof(void), typeof(IDiagnosticSink));
        }

        [Test]
        public void IDevScope_Contract_InheritsIServiceResolverAndHasClassConstrainedPublish()
        {
            // Act
            var publish = typeof(IDevScope).GetMethod("Publish");

            // Assert
            Assert.That(typeof(IServiceResolver).IsAssignableFrom(typeof(IDevScope)), Is.True);
            Assert.That(publish, Is.Not.Null);
            Assert.That(publish.IsGenericMethodDefinition, Is.True);
            Type arg = publish.GetGenericArguments().Single();
            Assert.That(arg.GenericParameterAttributes & GenericParameterAttributes.ReferenceTypeConstraint,
                Is.EqualTo(GenericParameterAttributes.ReferenceTypeConstraint), "where T : class");
            Assert.That(publish.GetParameters().Select(p => p.ParameterType), Is.EqualTo(new[] { arg }));
            Assert.That(publish.ReturnType, Is.EqualTo(typeof(void)));
        }

        [TestCase(typeof(IStepEventSink<>))]
        [TestCase(typeof(IStepEventSource<>))]
        public void StepEventChannel_GenericArgument_IsConstrainedToUnmanaged(Type openGeneric)
        {
            // Arrange: o compilador emite where T : unmanaged como restrição de tipo-valor não anulável
            // mais o modificador IsUnmanagedAttribute no parâmetro genérico.
            Type arg = openGeneric.GetGenericArguments().Single();

            // Act
            bool valueType = (arg.GenericParameterAttributes
                & GenericParameterAttributes.NotNullableValueTypeConstraint) != 0;
            bool unmanaged = arg.CustomAttributes.Any(a => a.AttributeType.Name == "IsUnmanagedAttribute");

            // Assert
            Assert.That(valueType, Is.True, "where T : struct");
            Assert.That(unmanaged, Is.True, "where T : unmanaged");
        }

        [Test]
        public void IActionArbiterHasMobility_ActorId_IsKeptAndReturnsBool()
        {
            AssertMethod(typeof(IActionArbiter), "HasMobility", typeof(bool), typeof(ActorId));
        }

        [Test]
        public void ISimulationStepStep_InSimTick_ReturnsVoid()
        {
            // Act
            MethodInfo step = typeof(ISimulationStep).GetMethod("Step");
            ParameterInfo param = step?.GetParameters().Single();

            // Assert
            Assert.That(step, Is.Not.Null);
            Assert.That(step.ReturnType, Is.EqualTo(typeof(void)));
            Assert.That(param.ParameterType, Is.EqualTo(typeof(SimTick).MakeByRefType()));
            Assert.That(param.IsIn, Is.True, "Step(in SimTick)");
        }

        private static void AssertMethod(Type owner, string name, Type returnType, params Type[] parameters)
        {
            MethodInfo method = owner.GetMethod(name, parameters);
            Assert.That(method, Is.Not.Null, $"{owner.Name}.{name}({string.Join(", ", parameters.Select(p => p.Name))})");
            Assert.That(method.ReturnType, Is.EqualTo(returnType), $"{owner.Name}.{name} retorno");
        }
    }
}
