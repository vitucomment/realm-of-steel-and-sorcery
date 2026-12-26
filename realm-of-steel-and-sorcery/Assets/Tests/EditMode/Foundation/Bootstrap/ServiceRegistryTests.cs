using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Shared;
using Realm.Tests.Support.Bootstrap;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-010: registro preguiçoso, ordem dos Install por dados e escopo de dev (critério 1 do GDD 59).</summary>
    public sealed class ServiceRegistryTests
    {
        private sealed class A { internal B Dep; }
        private sealed class B { }
        private sealed class Loop1 { }
        private sealed class Loop2 { }

        // Dev 56: núcleo publica o registro; extensão o resolve; o terceiro publica um tipo do runtime.
        internal interface IDevRegistry { }
        private sealed class DevRegistry : IDevRegistry { }

        internal sealed class DebugCoreDevInstaller : IDevInstaller
        {
            public void Install(IDevScope scope) => scope.Publish<IDevRegistry>(new DevRegistry());
        }

        internal sealed class ExtensionDevInstaller : IDevInstaller
        {
            internal static IDevRegistry Seen;
            public void Install(IDevScope scope) => Seen = scope.Resolve<IDevRegistry>();
        }

        internal sealed class ConflictingDevInstaller : IDevInstaller
        {
            public void Install(IDevScope scope) => scope.Publish(new FakeService<FakeAudioInstaller>());
        }

        private sealed class NoDefaultCtorInstaller : IServiceInstaller
        {
            public NoDefaultCtorInstaller(int unused) { }
            public void Install(IServiceRegistry registry) { }
        }

        private static InstallerEntry Entry(Type type) => new InstallerEntry(type, required: true);

        private static readonly InstallerEntry[] Mvp =
        {
            Entry(typeof(FakeCatalogInstaller)), Entry(typeof(FakeInputInstaller)), Entry(typeof(FakeAudioInstaller))
        };

        [Test]
        public void Resolve_BuildsLazilyAndOncePerContext()
        {
            var registry = new ServiceRegistry();
            int built = 0;
            registry.Register(r => new A { Dep = r.Resolve<B>() });
            registry.Register(_ => { built++; return new B(); });
            Assert.AreEqual(0, built);

            A a = registry.Resolve<A>();

            Assert.AreEqual(1, built);
            Assert.AreSame(a.Dep, registry.Resolve<B>());
            Assert.AreEqual(1, built);
        }

        [Test]
        public void Cycle_FailsWithChain()
        {
            var registry = new ServiceRegistry();
            registry.Register(r => { r.Resolve<Loop2>(); return new Loop1(); });
            registry.Register(r => { r.Resolve<Loop1>(); return new Loop2(); });

            var error = Assert.Throws<InvalidOperationException>(() => registry.Resolve<Loop1>());

            StringAssert.Contains("Loop1 -> Loop2 -> Loop1", error.Message);
        }

        [Test]
        public void DuplicateMissingAndSealed_FailWithTypeName()
        {
            var registry = new ServiceRegistry();
            registry.Register(_ => new B());

            StringAssert.Contains("B", Assert.Throws<InvalidOperationException>(() => registry.Register(_ => new B())).Message);
            StringAssert.Contains("A", Assert.Throws<InvalidOperationException>(() => registry.Resolve<A>()).Message);
            registry.Seal();
            Assert.Throws<InvalidOperationException>(() => registry.Register(_ => new A()));
        }

        [Test]
        public void InstallOrder_FollowsConfigAndDevComesLast()
        {
            var log = new List<string>();
            var composition = new Composition(log.Add);

            composition.InstallGame(Mvp);
            composition.Seal();
            composition.InstallDev(new[] { new DevInstallerEntry(typeof(DebugCoreDevInstaller), 0, "Realm.Foundation.DevTools") },
                new DiagnosticLog());

            CollectionAssert.AreEqual(new[]
            {
                "[Bootstrap] Install FakeCatalogInstaller", "[Bootstrap] Install FakeInputInstaller",
                "[Bootstrap] Install FakeAudioInstaller", "[Bootstrap] DevInstall DebugCoreDevInstaller"
            }, log);
        }

        [Test]
        public void SwappedConfig_SwapsInstallOrder()
        {
            var log = new List<string>();
            var composition = new Composition(log.Add);

            composition.InstallGame(new[] { Mvp[2], Mvp[0], Mvp[1] });

            CollectionAssert.AreEqual(new[]
            {
                "[Bootstrap] Install FakeAudioInstaller", "[Bootstrap] Install FakeCatalogInstaller",
                "[Bootstrap] Install FakeInputInstaller"
            }, log);
        }

        [Test]
        public void DevScope_PublishedIsResolvedRuntimeConflictFailsAndClosedScopeRefuses()
        {
            var diagnostics = new DiagnosticLog();
            var composition = new Composition(_ => { });
            composition.InstallGame(Mvp);
            composition.Seal();
            ExtensionDevInstaller.Seen = null;

            composition.InstallDev(new[]
            {
                new DevInstallerEntry(typeof(ConflictingDevInstaller), 200, "Realm.Audio.DevTools"),
                new DevInstallerEntry(typeof(ExtensionDevInstaller), 100, "Realm.Core.DevTools"),
                new DevInstallerEntry(typeof(DebugCoreDevInstaller), 0, "Realm.Foundation.DevTools")
            }, diagnostics);

            Assert.IsNotNull(ExtensionDevInstaller.Seen, "A extensão recebe o registro publicado pelo núcleo.");
            Assert.AreEqual(1, diagnostics.Count(DiagnosticCode.DevPublishRejected));
            Assert.AreEqual(1, diagnostics.Count(DiagnosticCode.DevInstallerFailed));
            Assert.Throws<InvalidOperationException>(() => composition.LastDevScope.Publish(new B()));
            ExtensionDevInstaller.Seen = null;
        }

        [Test]
        public void MissingInstallerType_FailsWithClearName()
        {
            var config = new[] { Mvp[0], new InstallerEntry { Type = new SerializableTypeStub("Realm.Gone.AudioInstaller, Realm.Gone").Value, Required = true } };

            var error = Assert.Throws<InvalidOperationException>(() => new Composition(_ => { }).InstallGame(config));

            StringAssert.Contains("Realm.Gone.AudioInstaller", error.Message);
        }

        [Test]
        public void DuplicateOrInvalidInstaller_IsRefused()
        {
            Assert.Throws<InvalidOperationException>(() => new Composition(_ => { }).InstallGame(new[] { Mvp[0], Mvp[0] }));
            Assert.Throws<InvalidOperationException>(() => new Composition(_ => { }).InstallGame(new[] { Entry(typeof(NoDefaultCtorInstaller)) }));
            Assert.Throws<InvalidOperationException>(() => new Composition(_ => { }).InstallGame(new[] { Entry(typeof(B)) }));
        }

        [Test]
        public void WithoutDevInstallers_GameOrderIsKept()
        {
            var log = new List<string>();
            var composition = new Composition(log.Add);
            composition.InstallGame(Mvp);
            composition.Seal();

            composition.InstallDev(Array.Empty<DevInstallerEntry>(), new DiagnosticLog());

            Assert.AreEqual(3, log.Count);
            Assert.IsNotNull(composition.Registry.Resolve<FakeService<FakeAudioInstaller>>());
        }

        [Test]
        public void DiagnosticHub_ReplaysRingOnAttach()
        {
            var hub = new DiagnosticHub();
            for (int i = 0; i < DiagnosticHub.Capacity + 6; i++) hub.Report(DiagnosticCode.StepsClipped, ActorId.None, i);
            var listener = new DiagnosticLog();

            hub.Attach(listener);
            hub.Report(DiagnosticCode.PauseRejected, ActorId.None, -1);

            Assert.AreEqual(DiagnosticHub.Capacity + 1, listener.Entries.Count);
            Assert.AreEqual(6, listener.Entries[0].detail, "O anel guarda só os últimos 64.");
            Assert.AreEqual(DiagnosticCode.PauseRejected, listener.Entries[DiagnosticHub.Capacity].code);
        }

        // Monta um SerializableType com nome de tipo que não existe, como um asset antigo faria.
        private sealed class SerializableTypeStub
        {
            internal readonly SerializableType Value;
            internal SerializableTypeStub(string name)
            {
                Value = new SerializableType(null);
                typeof(SerializableType).GetField("_assemblyQualifiedName",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(Value, name);
            }
        }
    }
}
