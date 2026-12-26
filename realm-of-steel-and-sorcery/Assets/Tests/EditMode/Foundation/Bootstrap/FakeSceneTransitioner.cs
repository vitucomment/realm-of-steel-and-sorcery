using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Shared;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>Transicionador controlado pelo teste: registra as cargas e nunca termina sozinho.</summary>
    internal sealed class FakeSceneTransitioner : ISceneTransitioner
    {
        internal readonly List<string> Loads = new List<string>();
        internal readonly HashSet<string> Unknown = new HashSet<string>();
        public void BeginLoad(string scene) => Loads.Add(scene);
        public bool CanLoad(string scene) => scene == null || !Unknown.Contains(scene);
    }

    internal sealed class FakeQuitter : IApplicationQuitter
    {
        internal int Calls;
        public void Quit() => Calls++;
    }

    internal sealed class DiagnosticLog : IDiagnosticSink
    {
        internal readonly List<(DiagnosticCode code, int detail)> Entries = new List<(DiagnosticCode, int)>();
        public void Report(DiagnosticCode code, ActorId actor, int detail) => Entries.Add((code, detail));

        internal int Count(DiagnosticCode code)
        {
            int n = 0;
            foreach (var entry in Entries) if (entry.code == code) n++;
            return n;
        }
    }
}
