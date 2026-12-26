using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-011: serviço obrigatório que falha leva a Erro com o nome (critério 2 do GDD 59).</summary>
    public sealed class RequiredServiceFailureTests
    {
        // Instaladores são criados por reflexão sem parâmetros: o gravador é estático e zerado em cada teste.
        internal static readonly List<string> Journal = new List<string>();

        internal sealed class Probe<TTag> : IDisposable
        {
            public Probe() => Journal.Add("init " + typeof(TTag).Name);
            public void Dispose() => Journal.Add("dispose " + typeof(TTag).Name);
        }

        internal sealed class AlphaInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) => registry.Register(_ => new Probe<AlphaInstaller>());
        }

        internal sealed class BetaInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) => registry.Register(_ => new Probe<BetaInstaller>());
        }

        internal sealed class GammaInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) => registry.Register(_ => new Probe<GammaInstaller>());
        }

        internal sealed class CatalogoInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) =>
                registry.Register<Probe<CatalogoInstaller>>(_ => throw new InvalidOperationException("banco corrompido"));
        }

        internal sealed class AudioInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) => registry.Register<Probe<AudioInstaller>>(_ => null);
        }

        internal sealed class BrokenInstallInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) => throw new InvalidOperationException("sem registro");
        }

        private BootstrapConfig _config;
        private FakeSceneTransitioner _transitioner;
        private readonly List<string> _log = new List<string>();

        [SetUp]
        public void SetUp()
        {
            Journal.Clear();
            _log.Clear();
            _config = ScriptableObject.CreateInstance<BootstrapConfig>();
            _transitioner = new FakeSceneTransitioner();
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_config);

        private CompositionRunner Run(out bool ok, params Type[] installers)
        {
            var entries = new InstallerEntry[installers.Length];
            for (int i = 0; i < installers.Length; i++) entries[i] = new InstallerEntry(installers[i], required: true);
            _config.SetInstallers(entries);
            var runner = new CompositionRunner(_config, _log.Add, _transitioner);
            ok = runner.Run();
            runner.Machine.ResolvePending();
            return runner;
        }

        [Test]
        public void RequiredFailure_GoesToErrorNamingServiceAndLoadsNothing()
        {
            CompositionRunner runner = Run(out bool ok, typeof(AlphaInstaller), typeof(CatalogoInstaller));

            Assert.IsFalse(ok);
            Assert.AreEqual(GameStateId.Error, runner.Machine.Current);
            Assert.AreEqual("Falha ao iniciar: Catalogo", runner.Machine.ErrorMessage);
            CollectionAssert.IsEmpty(_transitioner.Loads);
            runner.Machine.ResolvePending();
            CollectionAssert.IsEmpty(_transitioner.Loads, "Nenhuma carga depois da falha.");
            Assert.That(_log, Has.Some.Contains("Falha ao iniciar: Catalogo"));
        }

        [Test]
        public void RequiredFailure_DisposesEarlierInReverseAndSkipsLater()
        {
            Run(out _, typeof(AlphaInstaller), typeof(BetaInstaller), typeof(CatalogoInstaller), typeof(GammaInstaller));

            CollectionAssert.AreEqual(new[] { "init AlphaInstaller", "init BetaInstaller", "dispose BetaInstaller", "dispose AlphaInstaller" }, Journal);
        }

        [Test]
        public void FactoryReturningNull_FollowsSamePath()
        {
            CompositionRunner runner = Run(out bool ok, typeof(AudioInstaller));

            Assert.IsFalse(ok);
            Assert.AreEqual("Falha ao iniciar: Audio", runner.Machine.ErrorMessage);
        }

        [Test]
        public void TwoRequiredFailures_MessageNamesFirst()
        {
            CompositionRunner runner = Run(out _, typeof(AudioInstaller), typeof(CatalogoInstaller));

            Assert.AreEqual("Falha ao iniciar: Audio", runner.Machine.ErrorMessage);
        }

        [Test]
        public void FailureInsideInstall_GoesToErrorAndLaterInstallersDoNotRun()
        {
            CompositionRunner runner = Run(out bool ok, typeof(BrokenInstallInstaller), typeof(AlphaInstaller));

            Assert.IsFalse(ok);
            Assert.AreEqual("Falha ao iniciar: BrokenInstall", runner.Machine.ErrorMessage);
            Assert.That(_log, Has.None.Contains("Install AlphaInstaller"));
            CollectionAssert.IsEmpty(Journal);
        }

        [Test]
        public void AllHealthy_InitializesInOrderAndStartsLoading()
        {
            CompositionRunner runner = Run(out bool ok, typeof(BetaInstaller), typeof(AlphaInstaller));

            Assert.IsTrue(ok);
            Assert.AreEqual(GameStateId.Loading, runner.Machine.Current);
            CollectionAssert.AreEqual(new[] { "init BetaInstaller", "init AlphaInstaller" }, Journal);
            Assert.AreEqual(1, _transitioner.Loads.Count);
            runner.Services.Dispose();
            CollectionAssert.AreEqual(new[] { "init BetaInstaller", "init AlphaInstaller", "dispose AlphaInstaller", "dispose BetaInstaller" }, Journal);
        }
    }
}
