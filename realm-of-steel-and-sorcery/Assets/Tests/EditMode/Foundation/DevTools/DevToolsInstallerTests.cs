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
            var scope = new DevScope(new ServiceRegistry(), new DiagnosticLog());
            var installer = (IDevInstaller)Activator.CreateInstance(typeof(DevToolsInstaller));

            // Act
            installer.Install(scope);

            // Assert
            Assert.IsNotNull(scope.Resolve<IDevRegistry>());
            Assert.IsNotNull(typeof(DevToolsInstaller).GetCustomAttribute<PreserveAttribute>());
        }

        [Test]
        public void InstallTwice_RejectedWithDiagnosticNeverDuplicated()
        {
            var log = new DiagnosticLog();
            var scope = new DevScope(new ServiceRegistry(), log);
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

            Assert.Throws<InvalidOperationException>(() => registry.AddCommand("TEMPO", "", _ => default));
            Assert.AreEqual(1, registry.Commands.Count);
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
