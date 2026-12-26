using Realm.Foundation.Abstractions;

namespace Realm.Tests.Support.Bootstrap
{
    /// <summary>Serviço vazio registrado pelos instaladores falsos.</summary>
    public sealed class FakeService<TTag> where TTag : class { }

    /// <summary>Substitui o instalador do Banco de dados (6) nos testes de composição.</summary>
    public sealed class FakeCatalogInstaller : IServiceInstaller
    {
        /// <inheritdoc/>
        public void Install(IServiceRegistry registry) => registry.Register(_ => new FakeService<FakeCatalogInstaller>());
    }

    /// <summary>Substitui o instalador do Input (1).</summary>
    public sealed class FakeInputInstaller : IServiceInstaller
    {
        /// <inheritdoc/>
        public void Install(IServiceRegistry registry) => registry.Register(_ => new FakeService<FakeInputInstaller>());
    }

    /// <summary>Substitui o instalador do Áudio (52).</summary>
    public sealed class FakeAudioInstaller : IServiceInstaller
    {
        /// <inheritdoc/>
        public void Install(IServiceRegistry registry) => registry.Register(_ => new FakeService<FakeAudioInstaller>());
    }
}
