using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Realm.Core.FrameData;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Tests.EditMode.Core.FrameData
{
    /// <summary>frame-data-001: DTO ActionFrameData vira ActionFrameSheet imutável.</summary>
    public sealed class FrameSheetBuilderTests
    {
        private const string Fraco2 = "acao.guerreiro.fraco_2";
        private static readonly ActionId Fraco2Id = new ActionId(7);
        private static readonly DefHandle Source = new DefHandle(3);

        private sealed class FakeResolver : IActionIdResolver
        {
            public bool TryResolve(string actionId, out ActionId id)
            {
                id = actionId == Fraco2 ? Fraco2Id : default;
                return actionId == Fraco2;
            }
        }

        private sealed class FakeDiagnostics : IDiagnosticSink
        {
            public readonly List<(DiagnosticCode code, int detail)> Reports = new List<(DiagnosticCode, int)>();
            public void Report(DiagnosticCode code, ActorId actor, int detail) => Reports.Add((code, detail));
        }

        private static ActionFrameData Fraco1() => new ActionFrameData
        {
            actionEnd = 30,
            activeStart = 10,
            activeEnd = 14,
            category = ActionCategory.LightAttack,
            forcedPriority = 2,
            unblockable = true,
            parryable = true,
            windows = new[]
            {
                new FrameWindowData { kind = WindowKind.ComboCancel, start = 16, end = 24,
                    categories = new[] { ActionCategory.LightAttack, ActionCategory.HeavyAttack },
                    links = new[] { new ComboLinkData { category = ActionCategory.LightAttack, targetActionId = Fraco2 } } },
                new FrameWindowData { kind = WindowKind.Strike, start = 12, end = 14, strikeShapeId = "forma.b" },
                new FrameWindowData { kind = WindowKind.Strike, start = 10, end = 11, strikeShapeId = "forma.a" },
                new FrameWindowData { kind = WindowKind.Signal, start = 2, end = 9, signal = SignalType.Unblockable },
                new FrameWindowData { kind = WindowKind.SuperArmor, start = 5, end = 12, superArmorLevel = 2 },
                new FrameWindowData { kind = WindowKind.Mobility, start = 20, end = 30, mobilitySpeed = 0.5f },
            },
        };

        private static ActionFrameSheet Build(ActionFrameData data, FakeDiagnostics diagnostics = null) =>
            new FrameSheetBuilder(new FakeResolver(), diagnostics ?? new FakeDiagnostics()).Build(data, Source);

        [Test]
        public void Build_SortsWindowsByStartAndKeepsPayload()
        {
            // Arrange / Act
            ActionFrameSheet sheet = Build(Fraco1());
            var strikes = sheet.Windows(WindowKind.Strike).ToArray();

            // Assert
            Assert.AreEqual(2, strikes.Length);
            Assert.AreEqual((10, 11, "forma.a"), (strikes[0].Start, strikes[0].End, strikes[0].StrikeShapeId));
            Assert.AreEqual((12, 14, "forma.b"), (strikes[1].Start, strikes[1].End, strikes[1].StrikeShapeId));
            Assert.AreEqual(2, sheet.Windows(WindowKind.SuperArmor)[0].SuperArmorLevel);
            Assert.AreEqual(SignalType.Unblockable, sheet.Windows(WindowKind.Signal)[0].Signal);
            Assert.AreEqual(0.5f, sheet.Windows(WindowKind.Mobility)[0].MobilitySpeed);
        }

        [Test]
        public void Build_ComboWindowHasExactCategoryMaskAndResolvedLink()
        {
            // Act
            ActionFrameSheet sheet = Build(Fraco1());
            FrameWindow combo = sheet.Windows(WindowKind.ComboCancel)[0];
            var links = sheet.Links(combo).ToArray();

            // Assert
            Assert.AreEqual(ActionFrameSheet.Bit(ActionCategory.LightAttack) | ActionFrameSheet.Bit(ActionCategory.HeavyAttack), combo.Categories);
            Assert.IsTrue(combo.Accepts(ActionCategory.HeavyAttack));
            Assert.IsFalse(combo.Accepts(ActionCategory.Dodge));
            Assert.AreEqual(1, links.Length);
            Assert.AreEqual(ActionCategory.LightAttack, links[0].Category);
            Assert.AreEqual(Fraco2Id, links[0].Target);
        }

        [Test]
        public void Build_CopiesActionAttributesAndPhases()
        {
            // Act
            ActionFrameSheet sheet = Build(Fraco1());

            // Assert
            Assert.AreEqual(ActionCategory.LightAttack, sheet.Category);
            Assert.AreEqual(2, sheet.ForcedPriority);
            Assert.IsTrue(sheet.Unblockable);
            Assert.IsTrue(sheet.Parryable);
            Assert.AreEqual(ActionPhase.Preparacao, sheet.PhaseAt(9));
            Assert.AreEqual(ActionPhase.Ativa, sheet.PhaseAt(10));
            Assert.AreEqual(ActionPhase.Ativa, sheet.PhaseAt(14));
            Assert.AreEqual(ActionPhase.Recuperacao, sheet.PhaseAt(15));
            Assert.AreEqual(ActionPhase.None, sheet.PhaseAt(31));
        }

        [Test]
        public void MutatingDtoAfterBuild_DoesNotChangeSheet()
        {
            // Arrange
            ActionFrameData dto = Fraco1();
            ActionFrameSheet sheet = Build(dto);

            // Act
            dto.windows[1].start = 0;
            dto.windows[0].categories[0] = ActionCategory.Death;
            dto.windows[0].links[0].category = ActionCategory.Magic;
            dto.category = ActionCategory.Skill;
            dto.unblockable = false;

            // Assert
            Assert.AreEqual(10, sheet.Windows(WindowKind.Strike)[0].Start);
            FrameWindow combo = sheet.Windows(WindowKind.ComboCancel)[0];
            Assert.IsTrue(combo.Accepts(ActionCategory.LightAttack));
            Assert.IsFalse(combo.Accepts(ActionCategory.Death));
            Assert.AreEqual(ActionCategory.LightAttack, sheet.Links(combo)[0].Category);
            Assert.AreEqual(ActionCategory.LightAttack, sheet.Category);
            Assert.IsTrue(sheet.Unblockable);
        }

        [Test]
        public void UnresolvedLink_IsOmittedAndReported()
        {
            // Arrange
            ActionFrameData dto = Fraco1();
            dto.windows[0].links = new[]
            {
                new ComboLinkData { category = ActionCategory.HeavyAttack, targetActionId = "acao.inexistente" },
                new ComboLinkData { category = ActionCategory.LightAttack, targetActionId = Fraco2 },
            };
            var diagnostics = new FakeDiagnostics();

            // Act
            ActionFrameSheet sheet = Build(dto, diagnostics);
            var links = sheet.Links(sheet.Windows(WindowKind.ComboCancel)[0]).ToArray();

            // Assert
            Assert.AreEqual(1, links.Length);
            Assert.AreEqual(Fraco2Id, links[0].Target);
            Assert.AreEqual(1, diagnostics.Reports.Count);
            Assert.AreEqual((DiagnosticCode.FrameDataLinkUnresolved, Source.Value), diagnostics.Reports[0]);
        }

        [Test]
        public void MissingKind_ReturnsEmptySpan()
        {
            // Act
            ActionFrameSheet sheet = Build(Fraco1());

            // Assert
            Assert.AreEqual(0, sheet.Windows(WindowKind.Invulnerability).Length);
            Assert.AreEqual(0, sheet.Windows(WindowKind.Turn).Length);
        }

        [Test]
        public void SameKindSameStart_KeepsDeclarationOrder()
        {
            // Arrange
            var dto = new ActionFrameData
            {
                actionEnd = 20,
                windows = new[]
                {
                    new FrameWindowData { kind = WindowKind.Strike, start = 5, end = 6, strikeShapeId = "primeira" },
                    new FrameWindowData { kind = WindowKind.Strike, start = 5, end = 8, strikeShapeId = "segunda" },
                    new FrameWindowData { kind = WindowKind.Strike, start = 2, end = 3, strikeShapeId = "antes" },
                },
            };

            // Act
            var names = Build(dto).Windows(WindowKind.Strike).ToArray().Select(w => w.StrikeShapeId).ToArray();

            // Assert
            CollectionAssert.AreEqual(new[] { "antes", "primeira", "segunda" }, names);
        }

        [Test]
        public void Sheet_ExposesNoSetterNorMutableArray()
        {
            // Arrange
            const BindingFlags pub = BindingFlags.Instance | BindingFlags.Public;

            // Act
            var setters = typeof(ActionFrameSheet).GetProperties(pub).Where(p => p.SetMethod != null && p.SetMethod.IsPublic).ToArray();
            var publicFields = typeof(ActionFrameSheet).GetFields(pub);
            var arrayReturns = typeof(ActionFrameSheet).GetMethods(pub).Where(m => m.ReturnType.IsArray).ToArray();

            // Assert
            CollectionAssert.IsEmpty(setters);
            CollectionAssert.IsEmpty(publicFields);
            CollectionAssert.IsEmpty(arrayReturns);
            Assert.IsTrue(typeof(FrameWindow).GetFields(pub).All(f => f.IsInitOnly));
        }
    }
}
