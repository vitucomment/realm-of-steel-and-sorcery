using System;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Declara um <see cref="IDevInstaller"/> num assembly *.DevTools (ADR-007, Key Interfaces).
    /// </summary>
    /// <example>
    /// <code>[assembly: DevInstaller(typeof(AttributesDevInstaller), Order = 100)]</code>
    /// </example>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class DevInstallerAttribute : Attribute
    {
        /// <summary>Cria o atributo.</summary>
        /// <param name="installerType">Tipo que implementa <see cref="IDevInstaller"/>.</param>
        public DevInstallerAttribute(Type installerType) { InstallerType = installerType; }

        /// <summary>Tipo do instalador.</summary>
        public Type InstallerType { get; }

        /// <summary>0 para o núcleo Realm.Foundation.DevTools; 100 ou mais para extensões.</summary>
        public int Order { get; set; }
    }
}
