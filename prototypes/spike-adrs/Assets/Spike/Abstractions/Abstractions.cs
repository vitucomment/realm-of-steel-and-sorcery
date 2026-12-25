using System;
namespace Realm.Foundation.Abstractions
{
    /// <summary>Instalador de serviços.</summary>
    public interface IServiceInstaller { void Install(); }
    /// <summary>Instalador de desenvolvimento.</summary>
    public interface IDevInstaller { void Install(); }
    /// <summary>Marca o instalador de dev de um assembly.</summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class DevInstallerAttribute : Attribute { public Type InstallerType { get; } public int Order { get; set; } public DevInstallerAttribute(Type t) { InstallerType = t; } }
}
