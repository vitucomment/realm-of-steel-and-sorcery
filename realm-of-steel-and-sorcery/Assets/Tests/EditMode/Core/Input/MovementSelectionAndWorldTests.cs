using NUnit.Framework;
using Realm.Core.Input;
using Realm.Shared;
using UnityEngine;

namespace Realm.Tests.EditMode.Core.Input
{
    /// <summary>input-007 (critério 13, teclado vence sem soma) e input-008 (critério 2, F2).</summary>
    public sealed class MovementSelectionAndWorldTests
    {
        private const float Tolerance = 0.001f;

        [Test]
        public void KeyboardFullAndStick04_KeyboardWinsWithoutSum()
        {
            InputTuning tuning = ProjectInputTuning.Load();
            ScreenMoveIntent keyboard = new KeyboardIntentReader(tuning).Read(up: true, left: false, down: false, right: false);
            ScreenMoveIntent stick = StickIntentMath.Compute(new Vector2(0.4f, 0f), tuning);
            Assert.AreEqual(0.3125f, stick.Intensity, Tolerance);

            ScreenMoveIntent chosen = MovementIntentSelector.Select(in keyboard, in stick);

            Assert.AreEqual(1f, chosen.Intensity, Tolerance);
            Assert.AreEqual(new Vector2(0f, 1f), chosen.Direction);
        }

        [Test]
        public void EqualIntensities_KeyboardWins()
        {
            var keyboard = new ScreenMoveIntent(new Vector2(1f, 0f), 0.5f);
            var stick = new ScreenMoveIntent(new Vector2(0f, 1f), 0.5f);

            Assert.AreEqual(keyboard.Direction, MovementIntentSelector.Select(in keyboard, in stick).Direction);
        }

        [Test]
        public void StrongerStick_Wins()
        {
            var keyboard = new ScreenMoveIntent(new Vector2(1f, 0f), 0.5f);
            var stick = new ScreenMoveIntent(new Vector2(0f, 1f), 0.9f);

            Assert.AreEqual(stick.Direction, MovementIntentSelector.Select(in keyboard, in stick).Direction);
        }

        [Test]
        public void Yaw90_Forward_GivesPlusX()
        {
            Float2 world = WorldDirectionMath.ToWorld(new Float2(0f, 1f), 90f);

            Assert.AreEqual(1f, world.X, Tolerance);
            Assert.AreEqual(0f, world.Y, Tolerance);
        }

        [Test]
        public void Yaw0_IsIdentityOnXZ()
        {
            Float2 world = WorldDirectionMath.ToWorld(new Float2(0.707f, 0.707f), 0f);

            Assert.AreEqual(0.707f, world.X, Tolerance);
            Assert.AreEqual(0.707f, world.Y, Tolerance);
        }

        [Test]
        public void Yaw180_Right_GivesMinusX()
        {
            Float2 world = WorldDirectionMath.ToWorld(new Float2(1f, 0f), 180f);

            Assert.AreEqual(-1f, world.X, Tolerance);
            Assert.AreEqual(0f, world.Y, Tolerance);
        }

        [Test]
        public void NullDirection_StaysNull()
        {
            Float2 world = WorldDirectionMath.ToWorld(default, 45f);

            Assert.AreEqual(0f, world.X);
            Assert.AreEqual(0f, world.Y);
        }
    }
}
