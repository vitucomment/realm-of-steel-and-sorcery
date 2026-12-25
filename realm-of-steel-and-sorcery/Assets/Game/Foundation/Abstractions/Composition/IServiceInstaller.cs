namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Registra as fábricas de um módulo de runtime; um instalador por módulo (ADR-007, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>
    /// public sealed class AttributesInstaller : IServiceInstaller
    /// {
    ///     public void Install(IServiceRegistry registry) =&gt;
    ///         registry.Register&lt;IAttributeReader&gt;(r =&gt; new AttributeStore());
    /// }
    /// </code>
    /// </example>
    public interface IServiceInstaller
    {
        /// <summary>Chamado uma vez pelo GameRoot, na ordem do BootstrapConfig. Só registra; não resolve.</summary>
        /// <param name="registry">Registro do contexto em composição.</param>
        void Install(IServiceRegistry registry);
    }
}
