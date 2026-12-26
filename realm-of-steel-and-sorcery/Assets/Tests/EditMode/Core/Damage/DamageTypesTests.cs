using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using Realm.Core.Damage;

namespace Realm.Tests.EditMode.Core.Damage
{
    /// <summary>dano-001: tipos do lote unmanaged e readonly em Realm.Core.Damage.</summary>
    public sealed class DamageTypesTests
    {
        private static readonly Type[] BatchTypes =
        {
            typeof(HitPacket), typeof(HitResult), typeof(DefenseOutcome),
            typeof(PostureOutcome), typeof(StatusOutcome), typeof(ImpactOutcome),
        };

        private static void AssertUnmanaged<T>() where T : unmanaged { }

        [Test]
        public void BatchTypes_CompileAsUnmanaged()
        {
            // Arrange / Act: só compila se todos forem unmanaged.
            AssertUnmanaged<HitPacket>();
            AssertUnmanaged<HitResult>();
            AssertUnmanaged<DefenseOutcome>();
            AssertUnmanaged<PostureOutcome>();
            AssertUnmanaged<StatusOutcome>();
            AssertUnmanaged<ImpactOutcome>();

            // Assert
            Assert.Pass();
        }

        [Test]
        public void BatchTypes_AreReadOnlyValueTypesWithoutReferenceFields()
        {
            foreach (Type t in BatchTypes)
            {
                // Act
                var refFields = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                    .Where(f => !f.FieldType.IsValueType).Select(f => f.Name).ToArray();

                // Assert
                Assert.IsTrue(t.IsValueType, t.Name);
                Assert.IsNotNull(t.GetCustomAttribute<IsReadOnlyAttribute>(), t.Name + " sem readonly");
                Assert.AreEqual("Realm.Core.Damage", t.Namespace, t.Name);
                Assert.AreEqual("Realm.Core.Damage", t.Assembly.GetName().Name, t.Name);
                CollectionAssert.IsEmpty(refFields, t.Name);
            }
        }

        [Test]
        public void HitPacket_HasRuleOneFields()
        {
            // Arrange
            string[] expected =
            {
                "Attacker", "Target", "Action", "HitId", "DamageType", "HitMultiplier", "PostureDamage",
                "ImpactLevel", "Flags", "ContactPoint", "Normal", "Material", "Part", "Frame", "BaseDamage",
            };

            // Act
            var names = typeof(HitPacket).GetFields(BindingFlags.Instance | BindingFlags.Public).Select(f => f.Name).ToArray();

            // Assert
            CollectionAssert.IsSubsetOf(expected, names);
        }

        [Test]
        public void HitPacketFlags_AreDistinctBitsMarkedFlags()
        {
            // Act
            int u = (int)HitPacketFlags.Unblockable, p = (int)HitPacketFlags.Parryable, n = (int)HitPacketFlags.NoDefense;

            // Assert
            Assert.IsNotNull(typeof(HitPacketFlags).GetCustomAttribute<FlagsAttribute>());
            foreach (int bit in new[] { u, p, n }) Assert.AreEqual(1, CountBits(bit));
            Assert.AreEqual(0, u & p);
            Assert.AreEqual(0, u & n);
            Assert.AreEqual(0, p & n);
        }

        [Test]
        public void DamageAssembly_HasNoMutableStaticFields()
        {
            // Arrange
            const BindingFlags all = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

            // Act
            var mutable = typeof(HitPacket).Assembly.GetTypes()
                .SelectMany(t => t.GetFields(all).Where(f => !f.IsLiteral && !f.IsInitOnly).Select(f => t.Name + "." + f.Name))
                .ToArray();

            // Assert
            CollectionAssert.IsEmpty(mutable);
        }

        [Test]
        public void StageInterfaces_UseInputsByInAndOwnPartByOut()
        {
            // Arrange
            Type[] stages = { typeof(IDefenseStage), typeof(IPostureStage), typeof(IStatusEffectStage), typeof(IImpactStage) };

            foreach (Type stage in stages)
            {
                // Act
                ParameterInfo[] ps = stage.GetMethod("Resolve").GetParameters();

                // Assert
                Assert.IsTrue(ps[0].IsIn && ps[1].IsIn, stage.Name + ": pacote e acumulado devem ser in");
                Assert.IsTrue(ps[2].IsOut, stage.Name + ": a parte do estágio deve ser out");
                Assert.AreEqual(typeof(StageVerdict), stage.GetMethod("Resolve").ReturnType);
            }
        }

        private static int CountBits(int v)
        {
            int c = 0;
            for (; v != 0; v &= v - 1) c++;
            return c;
        }
    }
}
