using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Foundation.DevTools;
using Realm.Tests.EditMode.Foundation.Bootstrap;
using UnityEngine.Scripting;

namespace Realm.Tests.EditMode.Foundation.DevTools
{
    /// <summary>debug-001: assembly condicional sempre linkado, com o instalador Order 0 publicando o IDevRegistry.</summary>
    public sealed class DevToolsInstallerTests
    {
        private static readonly Assembly DevAssembly = typeof(DevToolsInstaller).Assembly;

        // Em produção o BootstrapInstaller registra o IDiagnosticSink, que o DevToolsInstaller resolve (debug-002).
        private static ServiceRegistry RuntimeWith(IDiagnosticSink diagnostics)
        {
            var registry = new ServiceRegistry();
            registry.Register<IDiagnosticSink>(_ => diagnostics);
            return registry;
        }

        [Test]
        public void Assembly_AlwaysLinkedWithOrderZeroInstaller()
        {
            // Act
            var link = DevAssembly.GetCustomAttribute<AlwaysLinkAssemblyAttribute>();
            var installers = DevAssembly.GetCustomAttributes<DevInstallerAttribute>().ToArray();

            // Assert
            Assert.IsNotNull(link);
            Assert.AreEqual(1, installers.Length);
            Assert.AreEqual(typeof(DevToolsInstaller), installers[0].InstallerType);
            Assert.AreEqual(0, installers[0].Order);
        }

        [Test]
        public void Install_PublishesRegistryInScope()
        {
            // Arrange
            var diagnostics = new DiagnosticLog();
            var scope = new DevScope(RuntimeWith(diagnostics), diagnostics);
            var installer = (IDevInstaller)Activator.CreateInstance(typeof(DevToolsInstaller));

            // Act
            installer.Install(scope);

            // Assert
            Assert.IsNotNull(scope.Resolve<IDevRegistry>());
            Assert.IsTrue(((DevRegistry)scope.Resolve<IDevRegistry>()).TryGetCommand(HelpCommand.Name, out _), "debug-003: ajuda é do núcleo");
            Assert.IsNotNull(typeof(DevToolsInstaller).GetCustomAttribute<PreserveAttribute>());
        }

        [Test]
        public void InstallTwice_RejectedWithDiagnosticNeverDuplicated()
        {
            var log = new DiagnosticLog();
            var scope = new DevScope(RuntimeWith(log), log);
            var installer = new DevToolsInstaller();
            installer.Install(scope);
            IDevRegistry first = scope.Resolve<IDevRegistry>();

            Assert.Throws<InvalidOperationException>(() => installer.Install(scope));

            Assert.AreSame(first, scope.Resolve<IDevRegistry>());
            Assert.AreEqual(1, log.Count(DiagnosticCode.DevPublishRejected));
        }

        [Test]
        public void Registry_RejectsRepeatedPanelAndCommand()
        {
            var registry = new DevRegistry();
            registry.AddCommand("tempo", "muda o tempo", _ => new DevCommandResult("ok"));

            // debug-002: repetido é recusado com diagnóstico, sem exceção; o primeiro continua valendo.
            registry.AddCommand("TEMPO", "", _ => default);
            Assert.AreEqual(1, registry.Commands.Count);
            Assert.AreEqual(1, registry.RejectedCommands);
        }

        [Test]
        public void Assembly_HasNoMutableStaticStateNorDebugNamespace()
        {
            const BindingFlags all = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            var mutable = DevAssembly.GetTypes()
                .SelectMany(t => t.GetFields(all).Where(f => !f.IsLiteral && !f.IsInitOnly).Select(f => t.Name + "." + f.Name))
                .ToArray();
            var debugNamespaces = DevAssembly.GetTypes().Select(t => t.Namespace ?? "").Where(n => n.EndsWith(".Debug")).ToArray();

            CollectionAssert.IsEmpty(mutable);
            CollectionAssert.IsEmpty(debugNamespaces);
        }
    }
}
