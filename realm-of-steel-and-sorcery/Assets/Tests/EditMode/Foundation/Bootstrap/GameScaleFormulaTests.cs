using NUnit.Framework;
using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>F1 usa o menor pedido ativo e só então aplica o fator de depuração.</summary>
    public sealed class GameScaleFormulaTests
    {
        [TestCase(0.1f, 0.5f, 0.1f)]
        [TestCase(0.5f, 0.1f, 0.1f)]
        [TestCase(0.1f, 0.1f, 0.1f)]
        [TestCase(0f, 0.5f, 0.05f)]
        [TestCase(1.5f, 1.5f, 1f)]
        public void Slowdowns_UseMinimumWithinBounds(float first, float second, float expected)
        {
            var clock = new GameClock();
            Assert.AreEqual(1f, clock.GameScale);

            using var a = clock.RequestSlowdown(first, 1f);
            using var b = clock.RequestSlowdown(second, 1f);

            Assert.AreEqual(expected, clock.GameScale, 1e-6f);
        }

        [TestCase(4f, 1f, 4f, 4f)]
        [TestCase(4f, 0.5f, 4f, 2f)]
        [TestCase(8f, 0f, 4f, 0.2f)]
        [TestCase(-1f, 1f, 0.1f, 0.1f)]
        public void DebugMultiplier_ClampsAndAppliesAfterFloor(float factor, float slow, float debug, float expected)
        {
            var clock = new GameClock();
            using var request = clock.RequestSlowdown(slow, 1f);

            clock.SetDebugTimeScale(factor);

            Assert.AreEqual(debug, clock.DebugTimeScale);
            Assert.AreEqual(expected, clock.GameScale, 1e-6f);
        }

        [Test]
        public void ConfiguredMinimum_IsReadAtConstruction()
        {
            var config = ScriptableObject.CreateInstance<BootstrapConfig>();
            try
            {
                using var data = new UnityEditor.SerializedObject(config);
                data.FindProperty("_minimumSlowdown").floatValue = 0.3f;
                data.ApplyModifiedPropertiesWithoutUndo();

                var clock = new GameClock(config);
                using var request = clock.RequestSlowdown(0f, 1f);

                Assert.AreEqual(0.3f, clock.GameScale);
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }
    }
}
