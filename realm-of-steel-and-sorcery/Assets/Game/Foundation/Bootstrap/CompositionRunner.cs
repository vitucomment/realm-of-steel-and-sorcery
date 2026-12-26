using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Rotina completa de composição do GameRoot, sem Unity (ADR-003 §1; GDD 59, regras 2 e 3). Registra o
    /// config e os serviços do Bootstrap, roda os Install na ordem, sela, inicializa os serviços de cada
    /// instalador na mesma ordem e só então pede ServicesReady. Falha de obrigatório leva a Erro.
    /// </summary>
    /// <example><code>var runner = new CompositionRunner(config, Debug.Log); runner.Run(devInstallers);</code></example>
    public sealed class CompositionRunner
    {
        private sealed class RecordingRegistry : IServiceRegistry
        {
            private readonly ServiceRegistry _inner;
            internal readonly List<Type> Types = new List<Type>();
            internal RecordingRegistry(ServiceRegistry inner) => _inner = inner;

            public void Register<T>(Func<IServiceResolver, T> factory) where T : class
            {
                _inner.Register(factory);
                Types.Add(typeof(T));
            }
        }

        private readonly BootstrapConfig _config;
        private readonly Action<string> _log;
        private readonly Func<CompositionRunner, ISceneTransitioner> _transitioner;
        private readonly Composition _composition;

        /// <summary>Prepara a composição. O transicionador é nulo até existir o real (bootstrap-014).</summary>
        public CompositionRunner(BootstrapConfig config, Action<string> log, ISceneTransitioner transitioner = null)
            : this(config, log, transitioner == null ? null : new Func<CompositionRunner, ISceneTransitioner>(_ => transitioner)) { }

        /// <summary>Variante em que o transicionador é criado depois da máquina, com acesso ao runner.</summary>
        public CompositionRunner(BootstrapConfig config, Action<string> log, Func<CompositionRunner, ISceneTransitioner> transitioner)
        {
            _config = config ? config : throw new ArgumentNullException(nameof(config));
            _log = log ?? throw new ArgumentNullException(nameof(log));
            _transitioner = transitioner;
            _composition = new Composition(log);
            Warn = log;
            _composition.Registry.DisposeFailed = (instance, error) =>
                Warn(Composition.LogPrefix + "Aviso: Dispose de " + instance.GetType().Name + " falhou: " + error.Message);
        }

        /// <summary>Destino dos avisos (nível Warning), como a falha de opcional. Padrão: o log.</summary>
        public Action<string> Warn { get; set; }

        /// <summary>Registro do contexto global; descartar no fim da sessão.</summary>
        public ServiceRegistry Services => _composition.Registry;

        /// <summary>Máquina de estados resolvida na composição.</summary>
        public GameStateMachine Machine { get; private set; }

        /// <summary>Provedor que pode substituir cena_inicial; definir antes de Run.</summary>
        public IInitialSceneProvider InitialScene { get; set; }

        /// <summary>Cena escolhida para a primeira carga, depois de Run.</summary>
        public string FirstScene { get; private set; }

        /// <summary>Nome do serviço obrigatório que falhou, ou nulo.</summary>
        public string FailedService { get; private set; }

        /// <summary>Roda a composição. Devolve falso se um obrigatório falhou (o estado irá para Erro).</summary>
        /// <param name="devInstallers">Instaladores de dev descobertos; nulo em build final.</param>
        public bool Run(IReadOnlyList<DevInstallerEntry> devInstallers = null)
        {
            ServiceRegistry registry = _composition.Registry;
            BootstrapConfig config = _config;
            registry.Register(_ => config);
            new BootstrapInstaller().Install(registry);
            if (config.ValidationError != null)
            {
                FailedService = "BootstrapConfig (" + config.ValidationError + ")";
                _log(Composition.LogPrefix + "Falha ao iniciar: " + FailedService);
                return Abort();
            }

            var installers = _composition.CreateInstallers(config.Installers);
            var groups = new List<Type>[installers.Length];
            for (int i = 0; i < installers.Length; i++)
            {
                var recording = new RecordingRegistry(registry);
                groups[i] = recording.Types;
                _log(Composition.LogPrefix + "Install " + installers[i].GetType().Name);
                try { installers[i].Install(recording); }
                catch (Exception error)
                {
                    if (!Failed(config.Installers[i], installers[i], error)) return Abort();
                    registry.MarkAbsent(recording.Types);
                    groups[i] = null;
                }
            }
            _composition.Seal();

            Machine = registry.Resolve<GameStateMachine>();
            if (_transitioner != null) Machine.AttachTransitioner(_transitioner(this));
            int mark = registry.CreatedCount;
            for (int i = 0; i < installers.Length; i++)
            {
                if (groups[i] == null) continue;
                int groupMark = registry.CreatedCount;
                try { foreach (Type type in groups[i]) registry.Resolve(type); }
                catch (Exception error)
                {
                    if (Failed(config.Installers[i], installers[i], error))
                    {
                        registry.DisposeCreatedSince(groupMark);
                        registry.MarkAbsent(groups[i]);
                        continue;
                    }
                    registry.DisposeCreatedSince(mark);
                    return Abort();
                }
            }

            _composition.Warn = Warn;
            if (devInstallers != null) _composition.InstallDev(devInstallers, registry.Resolve<IDiagnosticSink>());
            FirstScene = InitialSceneSelector.Select(config, InitialScene?.ScenePath, _log);
            Machine.RequestTransition(new TransitionRequest(TransitionReason.ServicesReady, FirstScene));
            return true;
        }

        // Devolve verdadeiro se a falha é de opcional e a composição segue (aviso no log).
        private bool Failed(InstallerEntry entry, IServiceInstaller installer, Exception error)
        {
            string name = ServiceName(installer.GetType());
            if (!entry.Required)
            {
                Warn(Composition.LogPrefix + "Aviso: serviço opcional " + name + " falhou: " + error.Message);
                return true;
            }
            FailedService = name;
            _log(Composition.LogPrefix + "Falha ao iniciar: " + name + ": " + error.Message);
            return false;
        }

        private bool Abort()
        {
            Machine ??= _composition.Registry.Resolve<GameStateMachine>();
            Machine.RequestTransition(TransitionRequest.Fail("Falha ao iniciar: " + FailedService));
            return false;
        }

        private static string ServiceName(Type installerType)
        {
            const string suffix = "Installer";
            string name = installerType.Name;
            return name.EndsWith(suffix, StringComparison.Ordinal) && name.Length > suffix.Length
                ? name.Substring(0, name.Length - suffix.Length)
                : name;
        }
    }
}
