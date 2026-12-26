using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Realm.Core.Input;
using Realm.Core.Input.Authoring;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEditor;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>input-002: ajustes e tabela controle.guerreiro vêm da definição, sem literal no código do módulo.</summary>
    public class InputDefinitionTests
    {
        private const string TuningPath = "Assets/Content/Definitions/input/input.ajustes.asset";
        private const string ControlsPath = "Assets/Content/Definitions/controle/controle.guerreiro.asset";
        private const string ModuleFolder = "Assets/Game/Core/Input";

        private sealed class FakeCatalog<T> : IDataCatalog<T>
        {
            private readonly Dictionary<int, T> _data = new Dictionary<int, T>();
            public FakeCatalog<T> With(int handle, T value) { _data[handle] = value; return this; }
            public bool TryGet(DefHandle handle, out T data) => _data.TryGetValue(handle.Value, out data);
        }

        private sealed class RecordingSink : IDiagnosticSink
        {
            public readonly List<(DiagnosticCode code, int detail)> Reports = new List<(DiagnosticCode, int)>();
            public void Report(DiagnosticCode code, ActorId actor, int detail) => Reports.Add((code, detail));
        }

        private static InputDefinitions LoadProjectDefinitions(RecordingSink sink = null)
        {
            var tuning = AssetDatabase.LoadAssetAtPath<InputTuningAsset>(TuningPath);
            var controls = AssetDatabase.LoadAssetAtPath<ControlTableAsset>(ControlsPath);
            Assert.IsNotNull(tuning, TuningPath);
            Assert.IsNotNull(controls, ControlsPath);
            return InputDefinitions.Load(new FakeCatalog<InputTuningDef>().With(1, tuning.Data), new DefHandle(1),
                new FakeCatalog<ControlTableDef>().With(2, controls.Data), new DefHandle(2), sink);
        }

        [Test]
        public void ProjectDefinitions_IdsAndPrefixesMatchManifestTypes()
        {
            var tuning = AssetDatabase.LoadAssetAtPath<InputTuningAsset>(TuningPath);
            var controls = AssetDatabase.LoadAssetAtPath<ControlTableAsset>(ControlsPath);

            Assert.AreEqual("input.ajustes", tuning.Id);
            Assert.AreEqual("input", tuning.Type);
            Assert.AreEqual("controle.guerreiro", controls.Id);
            Assert.AreEqual("controle", controls.Type);
        }

        [Test]
        public void ProjectTuning_HasGddDefaults()
        {
            InputTuning t = LoadProjectDefinitions().Tuning;

            Assert.AreEqual(0.15f, t.DeadZone, 1e-6f);
            Assert.AreEqual(0.05f, t.OuterZone, 1e-6f);
            Assert.AreEqual(0.5f, t.WalkIntensity, 1e-6f);
            Assert.AreEqual(0.25f, t.HoldTime, 1e-6f);
            Assert.AreEqual(0.3f, t.ActivityThreshold, 1e-6f);
            Assert.AreEqual(1f, t.RumbleScale, 1e-6f);
            Assert.AreEqual(0.8f, t.RumbleMax, 1e-6f);
            Assert.AreEqual(0.5f, t.RumbleMaxDuration, 1e-6f);
            Assert.IsFalse(t.ToggleRun);
            Assert.AreEqual(64, t.EdgeCapacity);
        }

        [Test]
        public void WarriorTable_MirrorsRule7()
        {
            ControlTable c = LoadProjectDefinitions().Controls;

            Assert.AreEqual(12, c.Count);
            AssertPair(c, "Fraco", InputGesture.Tap, "fraco", ActionCategory.LightAttack);
            AssertPair(c, "Forte", InputGesture.Tap, "forte", ActionCategory.HeavyAttack);
            AssertPair(c, "Esquiva", InputGesture.Tap, "esquiva", ActionCategory.Dodge);
            AssertPair(c, "Defesa", InputGesture.Press, "parry", ActionCategory.Defense);
            AssertPair(c, "Defesa", InputGesture.Hold, "bloqueio", ActionCategory.Defense);
            AssertPair(c, "Defesa", InputGesture.Release, "fim_bloqueio", ActionCategory.Defense);
            for (int i = 1; i <= 4; i++) AssertPair(c, "Slot" + i, InputGesture.Tap, "slot_" + i, ActionCategory.Skill);
            AssertPair(c, "Interagir", InputGesture.Tap, "interagir", ActionCategory.None);
            AssertPair(c, "Interagir", InputGesture.Hold, "pegar_e_equipar", ActionCategory.None);
            Assert.IsFalse(c.HasAny("Contramagica"), "Contramágica é reservada no MVP");
            Assert.IsTrue(c.HasHold("Defesa"));
            Assert.IsFalse(c.HasHold("Fraco"));
        }

        [Test]
        public void AlteredDefinition_ReaderUsesDefinitionValues()
        {
            var def = new InputTuningDef { deadZone = 0.2f, holdTime = 0.4f, toggleRun = true };
            var table = new ControlTableDef
            {
                bindings = new[] { new ControlBindingDef { inputAction = "Fraco", gesture = InputGesture.Hold, request = "carga", category = ActionCategory.HeavyAttack } },
            };

            InputDefinitions d = InputDefinitions.Load(new FakeCatalog<InputTuningDef>().With(3, def), new DefHandle(3),
                new FakeCatalog<ControlTableDef>().With(4, table), new DefHandle(4), null);

            Assert.AreEqual(0.2f, d.Tuning.DeadZone, 1e-6f);
            Assert.AreEqual(0.4f, d.Tuning.HoldTime, 1e-6f);
            Assert.IsTrue(d.Tuning.ToggleRun);
            Assert.IsTrue(d.Controls.HasHold("Fraco"));
            Assert.IsFalse(d.Controls.TryGet("Fraco", InputGesture.Tap, out _));
        }

        [Test]
        public void MissingDefinition_ReportsDiagnosticWithoutFallback()
        {
            var sink = new RecordingSink();

            InputDefinitions d = InputDefinitions.Load(new FakeCatalog<InputTuningDef>(), new DefHandle(7),
                new FakeCatalog<ControlTableDef>(), new DefHandle(8), sink);

            Assert.IsFalse(d.IsLoaded);
            Assert.IsNull(d.Tuning);
            Assert.IsNull(d.Controls);
            CollectionAssert.AreEqual(new[] { (DiagnosticCode.InputDefinitionMissing, 7), (DiagnosticCode.InputDefinitionMissing, 8) }, sink.Reports);
        }

        [Test]
        public void ModuleCode_HasNoTuningLiterals()
        {
            string[] literals = { "0.15", "0.05", "0.25", "0.3f", "0.8f", "0.5f", ".15f", ".25f" };
            var offenders = new List<string>();
            foreach (string file in Directory.GetFiles(ModuleFolder, "*.cs", SearchOption.AllDirectories))
            {
                if (Path.GetFileName(file) == "RealmInputActions.cs") continue;
                foreach (string line in File.ReadAllLines(file))
                {
                    if (line.Contains("Range(")) continue;
                    if (literals.Any(line.Contains)) offenders.Add(file + ": " + line.Trim());
                }
            }

            CollectionAssert.IsEmpty(offenders);
        }

        private static void AssertPair(ControlTable c, string action, InputGesture gesture, string request, ActionCategory category)
        {
            Assert.IsTrue(c.TryGet(action, gesture, out ControlRequest r), action + " " + gesture);
            Assert.AreEqual(request, r.Name);
            Assert.AreEqual(category, r.Category);
        }
    }
}
