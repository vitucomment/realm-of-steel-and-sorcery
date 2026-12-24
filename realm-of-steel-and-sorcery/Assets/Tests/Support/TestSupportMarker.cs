namespace Realm.Tests.Support
{
    /// <summary>
    /// Marca o assembly de apoio aos testes (ADR-007, seção 6). Relógio falso, SceneContext de teste,
    /// fábricas de dados e gravador de FrameEvent entram aqui quando Shared, Abstractions e Bootstrap existirem.
    /// </summary>
    public static class TestSupportMarker
    {
        /// <summary>Nome do assembly, usado pelo teste de infraestrutura para confirmar que ele compila.</summary>
        public const string AssemblyName = "Realm.Tests.Support";
    }
}
