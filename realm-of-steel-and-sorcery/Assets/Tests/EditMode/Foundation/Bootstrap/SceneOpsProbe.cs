using System.Collections.Generic;
using Realm.Foundation.Bootstrap;

namespace Realm.Tests.EditMode.Foundation.Bootstrap
{
    /// <summary>Operações de cena falsas: anotam as chamadas e terminam quando o teste manda.</summary>
    internal sealed class SceneOpsProbe : ISceneOps
    {
        internal sealed class Op : ISceneOperation { public bool IsDone { get; set; } }
        internal readonly List<string> Calls = new List<string>();
        internal readonly List<IReadinessParticipant> Participants = new List<IReadinessParticipant>();
        internal bool CompleteImmediately;
        internal Op Last;
        public ISceneOperation LoadAdditive(string path) { Calls.Add("load " + path); return Last = new Op { IsDone = CompleteImmediately }; }
        public ISceneOperation Unload(string path) { Calls.Add("unload " + path); return Last = new Op { IsDone = CompleteImmediately }; }
        public IReadOnlyList<IReadinessParticipant> Activate(string path, ServiceRegistry services) { Calls.Add("activate " + path); return Participants; }
    }

    /// <summary>Participante de prontidão controlado pelo teste.</summary>
    internal sealed class ReadinessProbe : IReadinessParticipant
    {
        internal ReadinessProbe(string name) => ParticipantName = name;
        public string ParticipantName { get; }
        public bool IsReady { get; set; }
    }
}
