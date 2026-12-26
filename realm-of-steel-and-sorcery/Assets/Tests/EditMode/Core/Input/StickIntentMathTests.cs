using System.Collections.Generic;
using NUnit.Framework;
using Realm.Core.Input;
using Realm.Foundation.Abstractions;
using Realm.Shared;
using UnityEngine;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>input-005: zona morta radial F1 com os padrões do GDD (critério 1).</summary>
    public sealed class StickIntentMathTests
    {
        private const float Tolerance = 0.001f;

        private sealed class RecordingSink : IDiagnosticSink
        {
            public readonly List<DiagnosticCode> Codes = new List<DiagnosticCode>();
            public void Report(DiagnosticCode code, ActorId actor, int detail) => Codes.Add(code);
        }

        [Test]
        public void HalfStick_WithDefaults_Gives04375()
        {
            InputTuning tuning = ProjectInputTuning.Load();

            ScreenMoveIntent intent = StickIntentMath.Compute(new Vector2(0.5f, 0f), tuning);

            Assert.AreEqual(0.4375f, intent.Intensity, Tolerance);
            Assert.AreEqual(1f, intent.Direction.x, Tolerance);
        }

        [Test]
        public void InsideDeadZone_GivesZeroAndNullDirection()
        {
            ScreenMoveIntent intent = StickIntentMath.Compute(new Vector2(0f, 0.1f), ProjectInputTuning.Load());

            Assert.AreEqual(0f, intent.Intensity);
            Assert.AreEqual(Vector2.zero, intent.Direction);
        }

        [Test]
        public void SameMagnitudeAnyAngle_SameIntensity()
        {
            InputTuning tuning = ProjectInputTuning.Load();
            float axis = StickIntentMath.Compute(new Vector2(0f, 0.6f), tuning).Intensity;
            Vector2 diagonal = new Vector2(1f, 1f).normalized * 0.6f;

            ScreenMoveIntent intent = StickIntentMath.Compute(diagonal, tuning);

            Assert.AreEqual(axis, intent.Intensity, Tolerance);
            Assert.AreEqual(1f, intent.Direction.magnitude, Tolerance);
        }

        [Test]
        public void InsideOuterZone_ClampsToOne()
        {
            Assert.AreEqual(1f, StickIntentMath.Compute(new Vector2(0.97f, 0f), ProjectInputTuning.Load()).Intensity, Tolerance);
        }

        [Test]
        public void AlteredDeadZone_ChangesIntensity()
        {
            InputTuning tuning = ProjectInputTuning.Load(d => d.deadZone = 0.3f);

            // (0.5 − 0.3) / (1 − 0.3 − 0.05) = 0.3077
            Assert.AreEqual(0.3077f, StickIntentMath.Compute(new Vector2(0.5f, 0f), tuning).Intensity, Tolerance);
        }

        [Test]
        public void DegenerateZones_ReportDiagnosticAndNullIntent()
        {
            var sink = new RecordingSink();

            ScreenMoveIntent intent = StickIntentMath.Compute(new Vector2(1f, 0f), 0.6f, 0.4f, sink);

            Assert.IsFalse(intent.IsMoving);
            CollectionAssert.AreEqual(new[] { DiagnosticCode.InputTuningInvalid }, sink.Codes);
        }
    }
}
