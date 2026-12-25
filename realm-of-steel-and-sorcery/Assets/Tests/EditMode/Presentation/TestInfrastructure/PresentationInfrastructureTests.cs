using NUnit.Framework;
using Realm.Tests.Support;

namespace Realm.Tests.EditMode.Presentation
{
    /// <summary>
    /// Teste trivial que garante pelo menos um caso neste asmdef de Edit Mode (ADR-007, verificação 3):
    /// testcasecount="0" por asmdef significa asmdef mal formado. Substituir por testes reais nas stories da camada.
    /// </summary>
    public class PresentationInfrastructureTests
    {
        [Test]
        public void EditModeRunner_DiscoversThisAssembly_RunsTest()
        {
            // Arrange
            var expected = "Realm.Tests.EditMode.Presentation";

            // Act
            var actual = typeof(PresentationInfrastructureTests).Assembly.GetName().Name;

            // Assert
            Assert.That(actual, Is.EqualTo(expected));
            Assert.That(TestSupportMarker.AssemblyName, Is.EqualTo("Realm.Tests.Support"));
        }
    }
}
