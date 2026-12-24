using NUnit.Framework;

namespace Realm.Tests.EditMode.Foundation
{
    /// <summary>
    /// Semente da infraestrutura de testes (/test-setup, 2026-12-24). Garante que o runner de Edit Mode
    /// encontra pelo menos um teste: uma execução com testcasecount="0" significa asmdef mal formado ou
    /// testes fora de Assets/Tests, e não pode ser lida como aprovação (ADR-007, verificação 3).
    /// Substituir por testes reais na primeira story de Foundation.
    /// </summary>
    public class TestInfrastructureTests
    {
        [Test]
        public void EditModeRunner_DiscoversThisAssembly_RunsTest()
        {
            Assert.That(typeof(TestInfrastructureTests).Assembly.GetName().Name,
                Is.EqualTo("Realm.Tests.EditMode.Foundation"));
        }
    }
}
