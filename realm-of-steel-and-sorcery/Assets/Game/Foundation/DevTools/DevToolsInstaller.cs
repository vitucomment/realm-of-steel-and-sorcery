using System;
using Realm.Foundation.Abstractions;
using UnityEngine.Scripting;

namespace Realm.Foundation.DevTools
{
    /// <summary>
    /// Instalador do núcleo (Order 0): cria o <see cref="DevRegistry"/>, registra o comando <c>ajuda</c> e o publica como <see cref="IDevRegistry"/> no
    /// escopo de dev, onde as extensões (Order ≥ 100) o resolvem. Publicar duas vezes é recusado pelo escopo.
    /// </summary>
    [Preserve]
    public sealed class DevToolsInstaller : IDevInstaller
    {
        /// <summary>Construtor vazio exigido pela descoberta.</summary>
        [Preserve] public DevToolsInstaller() { }

        /// <inheritdoc/>
        public void Install(IDevScope scope)
        {
            if (scope == null) throw new ArgumentNullException(nameof(scope));
            var registry = new DevRegistry(scope.Resolve<IDiagnosticSink>());
            HelpCommand.Register(registry);
            scope.Publish<IDevRegistry>(registry);
        }
    }
}
