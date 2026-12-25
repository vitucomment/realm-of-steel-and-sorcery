using Realm.Foundation.Abstractions;
[assembly: UnityEngine.Scripting.AlwaysLinkAssembly]
[assembly: DevInstaller(typeof(Realm.Foundation.DevTools.CoreDevInstaller), Order = 0)]
namespace Realm.Foundation.DevTools
{
    /// <summary>Instalador de dev do núcleo.</summary>
    [UnityEngine.Scripting.Preserve] public sealed class CoreDevInstaller : IDevInstaller { [UnityEngine.Scripting.Preserve] public CoreDevInstaller() { } public static int Installed; public void Install() => Installed++; }
}
