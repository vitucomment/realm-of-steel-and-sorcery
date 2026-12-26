using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Instalador de dev descoberto, com a chave de ordem (Order, nome do assembly).</summary>
    public readonly struct DevInstallerEntry
    {
        /// <summary>Ex.: <c>new DevInstallerEntry(typeof(DevToolsInstaller), 0, "Realm.Foundation.DevTools")</c>.</summary>
        public DevInstallerEntry(Type type, int order, string assemblyName)
        {
            Type = type;
            Order = order;
            AssemblyName = assemblyName ?? string.Empty;
        }

        /// <summary>Tipo que implementa IDevInstaller.</summary>
        public Type Type { get; }
        /// <summary>0 para o núcleo DevTools; 100 ou mais para extensões.</summary>
        public int Order { get; }
        /// <summary>Desempate da ordem.</summary>
        public string AssemblyName { get; }
    }

    /// <summary>
    /// Composição do contexto global (ADR-003 §1, ADR-007 §4 e §5), sem Unity: cria os instaladores pelo tipo,
    /// roda os Install na ordem da lista, sela e roda os instaladores de dev. Ex.:
    /// <code>var c = new Composition(Debug.Log); c.InstallGame(config.Installers); c.Seal(); c.InstallDev(found, hub);</code>
    /// </summary>
    public sealed class Composition
    {
        /// <summary>Prefixo das linhas de log da ordem de inicialização.</summary>
        public const string LogPrefix = "[Bootstrap] ";

        private readonly Action<string> _log;

        /// <summary>Destino dos avisos (nível Warning). Padrão: o mesmo do log.</summary>
        public Action<string> Warn { get; set; }

        /// <summary>Cria a composição com o destino do log de ordem.</summary>
        public Composition(Action<string> log) : this(log, new ServiceRegistry()) { }

        /// <summary>Composição de um contexto de cena sobre o registro dado.</summary>
        public Composition(Action<string> log, ServiceRegistry registry)
        {
            _log = log ?? throw new ArgumentNullException(nameof(log));
            Registry = registry ?? throw new ArgumentNullException(nameof(registry));
        }

        /// <summary>Registro do contexto em composição.</summary>
        public ServiceRegistry Registry { get; }

        /// <summary>Roda os Install na ordem da lista, com uma linha de log por instalador.</summary>
        /// <exception cref="InvalidOperationException">Tipo inexistente, duplicado, sem construtor vazio ou sem IServiceInstaller.</exception>
        public void InstallGame(IReadOnlyList<InstallerEntry> entries)
        {
            var installers = CreateInstallers(entries);
            for (int i = 0; i < installers.Length; i++)
            {
                _log(LogPrefix + "Install " + installers[i].GetType().Name);
                installers[i].Install(Registry);
            }
        }

        /// <summary>Valida a lista e cria os instaladores, sem rodar Install.</summary>
        /// <exception cref="InvalidOperationException">Tipo inexistente, duplicado, sem construtor vazio ou sem IServiceInstaller.</exception>
        public IServiceInstaller[] CreateInstallers(IReadOnlyList<InstallerEntry> entries)
        {
            if (entries == null) throw new ArgumentNullException(nameof(entries));
            var seen = new HashSet<Type>();
            var installers = new IServiceInstaller[entries.Count];
            for (int i = 0; i < entries.Count; i++)
            {
                Type type = entries[i].Type?.Resolve()
                    ?? throw new InvalidOperationException($"Instalador inexistente no BootstrapConfig (posição {i}): '{entries[i].Type?.Name}'.");
                if (!seen.Add(type)) throw new InvalidOperationException($"Instalador duplicado no BootstrapConfig: {type.Name}.");
                installers[i] = Create<IServiceInstaller>(type);
            }
            return installers;
        }

        /// <summary>Fecha o registro do jogo.</summary>
        public void Seal() => Registry.Seal();

        /// <summary>
        /// Roda os instaladores de dev na ordem (Order, nome do assembly) num escopo que fecha depois do último.
        /// A falha de um deles vira diagnóstico e o jogo segue (o Debug é opcional).
        /// </summary>
        public void InstallDev(IReadOnlyList<DevInstallerEntry> entries, IDiagnosticSink diagnostics)
        {
            if (!Registry.IsSealed) throw new InvalidOperationException("Instaladores de dev só depois do selo.");
            var ordered = new List<DevInstallerEntry>(entries ?? Array.Empty<DevInstallerEntry>());
            ordered.Sort((a, b) => a.Order != b.Order ? a.Order.CompareTo(b.Order) : string.CompareOrdinal(a.AssemblyName, b.AssemblyName));
            var scope = new DevScope(Registry, diagnostics);
            foreach (var entry in ordered)
            {
                try
                {
                    var installer = Create<IDevInstaller>(entry.Type);
                    _log(LogPrefix + "DevInstall " + entry.Type.Name);
                    installer.Install(scope);
                }
                catch (Exception error)
                {
                    diagnostics.Report(DiagnosticCode.DevInstallerFailed, ActorId.None, entry.Order);
                    (Warn ?? _log)(LogPrefix + "DevInstall falhou " + entry.Type?.Name + ": " + error.Message);
                }
            }
            scope.Close();
            LastDevScope = scope;
        }

        /// <summary>Escopo de dev usado no último InstallDev, já fechado.</summary>
        public DevScope LastDevScope { get; private set; }

        private static T Create<T>(Type type) where T : class
        {
            if (!typeof(T).IsAssignableFrom(type))
                throw new InvalidOperationException($"{type.Name} não implementa {typeof(T).Name}.");
            if (type.GetConstructor(Type.EmptyTypes) == null)
                throw new InvalidOperationException($"{type.Name} precisa de construtor sem parâmetros.");
            return (T)Activator.CreateInstance(type);
        }
    }
}
