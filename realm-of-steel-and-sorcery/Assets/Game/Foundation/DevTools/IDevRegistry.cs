namespace Realm.Foundation.DevTools
{
    /// <summary>
    /// Registro do núcleo onde as extensões põem painéis e comandos (ADR-007 Key Interfaces). Publicado no escopo de
    /// dev pelo <see cref="DevToolsInstaller"/>. Ex.: <c>scope.Resolve&lt;IDevRegistry&gt;().AddPanel(panel);</c>
    /// </summary>
    public interface IDevRegistry
    {
        /// <summary>Acrescenta um painel. Id repetido é recusado.</summary>
        void AddPanel(IDevPanel panel);

        /// <summary>Acrescenta um comando de console. Nome repetido é recusado.</summary>
        void AddCommand(string name, string help, DevCommandHandler handler);
    }
}
