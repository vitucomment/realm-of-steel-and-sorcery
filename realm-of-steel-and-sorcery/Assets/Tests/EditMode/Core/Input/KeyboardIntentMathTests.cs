using NUnit.Framework;
using Realm.Core.Input;
using UnityEngine;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>input-006: movimento pelo teclado F4 (critério 3); com giro 0°, tela (x, y) = mundo (x, 0, y).</summary>
    public sealed class KeyboardIntentMathTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void WPlusD_GivesDiagonalWithIntensityOne()
        {
            var reader = new KeyboardIntentReader(ProjectInputTuning.Load());

            ScreenMoveIntent intent = reader.Read(up: true, left: false, down: false, right: true);
            var world = new Vector3(intent.Direction.x, 0f, intent.Direction.y);

            Assert.AreEqual(0.707f, world.x, Tolerance);
            Assert.AreEqual(0f, world.y, Tolerance);
            Assert.AreEqual(0.707f, world.z, Tolerance);
            Assert.AreEqual(1f, intent.Intensity, Tolerance);
        }

        [Test]
        public void WPlusS_GivesZeroAndNullDirection()
        {
            var reader = new KeyboardIntentReader(ProjectInputTuning.Load());

            ScreenMoveIntent intent = reader.Read(up: true, left: false, down: true, right: false);

            Assert.AreEqual(0f, intent.Intensity);
            Assert.AreEqual(Vector2.zero, intent.Direction);
        }

        [Test]
        public void WalkToggle_UsesWalkIntensityFromDefinition()
        {
            var reader = new KeyboardIntentReader(ProjectInputTuning.Load());

            reader.ToggleWalk();
            ScreenMoveIntent walking = reader.Read(up: true, left: false, down: false, right: false);
            reader.ToggleWalk();
            ScreenMoveIntent running = reader.Read(up: true, left: false, down: false, right: false);

            Assert.AreEqual(0.5f, walking.Intensity, Tolerance);
            Assert.AreEqual(1f, running.Intensity, Tolerance);
        }

        [Test]
        public void NewReader_StartsNotWalking()
        {
            Assert.IsFalse(new KeyboardIntentReader(ProjectInputTuning.Load()).Walking);
        }

        [Test]
        public void AlteredWalkIntensity_IsUsed()
        {
            var reader = new KeyboardIntentReader(ProjectInputTuning.Load(d => d.walkIntensity = 0.3f));

            reader.ToggleWalk();

            Assert.AreEqual(0.3f, reader.Read(false, true, false, false).Intensity, Tolerance);
        }
    }
}
