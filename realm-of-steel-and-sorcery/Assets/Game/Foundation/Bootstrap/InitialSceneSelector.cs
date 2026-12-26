using System;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Escolhe a primeira cena: a do provedor (Editor ou Debug) se estiver na lista, senão cena_inicial.</summary>
    public static class InitialSceneSelector
    {
        /// <summary>Ex.: <c>InitialSceneSelector.Select(config, "Assets/Arena.unity", Debug.LogWarning)</c> devolve "Arena".</summary>
        public static string Select(BootstrapConfig config, string providedPath, Action<string> warn)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (string.IsNullOrEmpty(providedPath)) return config.InitialScene;
            string id = config.IdOfPath(providedPath);
            if (id != null) return id;
            warn?.Invoke($"[Bootstrap] Cena aberta fora da lista do BootstrapConfig ({providedPath}); usando cena_inicial {config.InitialScene}.");
            return config.InitialScene;
        }
    }
}
