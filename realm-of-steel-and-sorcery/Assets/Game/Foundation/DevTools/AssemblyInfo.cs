using Realm.Foundation.Abstractions;
using Realm.Foundation.DevTools;
using UnityEngine.Scripting;

// Núcleo das ferramentas de desenvolvimento (ADR-007 §5): sempre linkado em Editor e desenvolvimento, descoberto
// pelo GameRoot depois da composição. Em build final o assembly nem compila (defineConstraints).
[assembly: AlwaysLinkAssembly]
[assembly: DevInstaller(typeof(DevToolsInstaller), Order = 0)]
