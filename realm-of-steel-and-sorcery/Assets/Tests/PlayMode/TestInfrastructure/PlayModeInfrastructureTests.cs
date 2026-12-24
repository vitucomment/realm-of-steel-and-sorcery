using NUnit.Framework;
using Realm.Tests.Support;

namespace Realm.Tests.PlayMode
{
    /// <summary>
    /// Semente de Play Mode (/test-setup, 2026-12-24). Confirma que o runner de Play Mode acha testes
    /// e que o assembly de apoio compila. Substituir por testes reais (desempenho com Unity.PerformanceTesting).
    /// </summary>
    public class PlayModeInfrastructureTests
    {
        [Test]
        public void PlayModeRunner_SeesSupportAssembly_RunsTest()
        {
            Assert.That(TestSupportMarker.AssemblyName, Is.EqualTo("Realm.Tests.Support"));
        }
    }
}
