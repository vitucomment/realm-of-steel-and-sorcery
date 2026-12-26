using System;
using System.Collections.Generic;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>bootstrap-015: serviço opcional que falha só avisa e o jogo chega a Jogando (critério 3 do GDD 59).</summary>
    public sealed class OptionalServiceFailureTests
    {
        internal sealed class Telemetry { }
        internal sealed class Consumer { internal Telemetry Optional; internal bool Built; }
        internal sealed class Later { }
        internal sealed class BadDispose : IDisposable { public void Dispose() => throw new InvalidOperationException("disco cheio"); }

        internal sealed class TelemetriaInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) =>
                registry.Register<Telemetry>(_ => throw new InvalidOperationException("sem rede"));
        }

        internal sealed class ConsumerInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) =>
                registry.Register(r => new Consumer { Optional = r.Resolve<Telemetry>(), Built = true });
        }

        internal sealed class LaterInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) => registry.Register(_ => new Later());
        }

        internal sealed class BrokenRegistrationInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry)
            {
                registry.Register(_ => new Telemetry());
                throw new InvalidOperationException("instalador quebrado");
            }
        }

        internal sealed class BadDisposeInstaller : IServiceInstaller
        {
            public void Install(IServiceRegistry registry) => registry.Register(_ => new BadDispose());
        }

        private BootstrapConfig _config;
        private readonly List<string> _log = new List<string>();
        private readonly List<string> _warnings = new List<string>();

        [SetUp]
        public void SetUp()
        {
            _log.Clear();
            _warnings.Clear();
            _config = ScriptableObject.CreateInstance<BootstrapConfig>();
            _config.SetScenes(new[] { new SceneEntry("Arena", "A.unity") }, "Arena");
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_config);

        private CompositionRunner Run(params InstallerEntry[] entries)
        {
            _config.SetInstallers(entries);
            var runner = new CompositionRunner(_config, _log.Add, new FakeSceneTransitioner()) { Warn = _warnings.Add };
            Assert.IsTrue(runner.Run(), "Falha de opcional não aborta a composição.");
            runner.Machine.ResolvePending();
            runner.Machine.RequestTransition(new TransitionRequest(TransitionReason.LoadComplete));
            runner.Machine.ResolvePending();
            return runner;
        }

        private static InstallerEntry Optional(Type type) => new InstallerEntry(type, required: false);
        private static InstallerEntry Required(Type type) => new InstallerEntry(type, required: true);

        [Test]
        public void OptionalFailure_WarnsWithNameAndReachesPlaying()
        {
            CompositionRunner runner = Run(Optional(typeof(TelemetriaInstaller)), Required(typeof(LaterInstaller)));

            Assert.AreEqual(GameStateId.Playing, runner.Machine.Current);
            Assert.AreEqual(1, _warnings.Count);
            StringAssert.Contains("Telemetria", _warnings[0]);
            Assert.That(_log, Has.None.Contains("Aviso"), "O aviso sai no nível Warning, não no log comum.");
            Assert.IsNotNull(runner.Services.Resolve<Later>(), "Os serviços depois do opcional iniciam normalmente.");
        }

        [Test]
        public void DependentOfFailedOptional_ReceivesNullWithoutException()
        {
            CompositionRunner runner = Run(Optional(typeof(TelemetriaInstaller)), Required(typeof(ConsumerInstaller)));

            var consumer = runner.Services.Resolve<Consumer>();
            Assert.IsTrue(consumer.Built);
            Assert.IsNull(consumer.Optional);
            Assert.IsNull(runner.Services.Resolve<Telemetry>());
        }

        [Test]
        public void OptionalFailingInsideInstall_IsAbsentToo()
        {
            CompositionRunner runner = Run(Optional(typeof(BrokenRegistrationInstaller)), Required(typeof(LaterInstaller)));

            Assert.AreEqual(GameStateId.Playing, runner.Machine.Current);
            Assert.IsNull(runner.Services.Resolve<Telemetry>(), "O que o instalador registrou antes de falhar fica ausente.");
            StringAssert.Contains("BrokenRegistration", _warnings[0]);
        }

        [Test]
        public void DisposeFailure_OnlyWarns()
        {
            CompositionRunner runner = Run(Optional(typeof(BadDisposeInstaller)), Required(typeof(LaterInstaller)));

            Assert.DoesNotThrow(() => runner.Services.Dispose());
            Assert.That(_warnings, Has.Some.Contains("BadDispose"));
        }

        [Test]
        public void NeverRegisteredService_IsStillAnError()
        {
            CompositionRunner runner = Run(Optional(typeof(TelemetriaInstaller)));

            Assert.Throws<InvalidOperationException>(() => runner.Services.Resolve<Later>());
        }
    }
}
