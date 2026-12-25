namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Instalador de desenvolvimento; só existe em assemblies *.DevTools (ADR-007; lote do TD, decisão 13b).
    /// </summary>
    /// <example>
    /// <code>
    /// [assembly: DevInstaller(typeof(MyDevInstaller), Order = 100)]
    /// sealed class MyDevInstaller : IDevInstaller { public void Install(IDevScope scope) =&gt; scope.Resolve&lt;IDevRegistry&gt;(); }
    /// </code>
    /// </example>
    public interface IDevInstaller
    {
        /// <summary>Chamado depois da composição, na ordem (Order, nome do assembly).</summary>
        /// <param name="scope">Escopo de dev sobre o resolvedor selado.</param>
        void Install(IDevScope scope);
    }
}
