using System.Collections.Generic;
using Realm.Core.Damage;

namespace Realm.Tests.EditMode.Core.Damage.Fakes
{
    /// <summary>Estágios falsos que gravam a ordem de chamada (pelo golpe_id) e seguem sempre.</summary>
    internal sealed class FakeStages : IDefenseStage, IPostureStage, IStatusEffectStage, IImpactStage
    {
        internal readonly List<uint> DefenseOrder = new List<uint>();
        internal readonly List<string> Calls = new List<string>();
        internal StageVerdict DefenseVerdict = StageVerdict.Continue;
        internal DefenseOutcome DefenseResult = DefenseOutcome.NoDefense;

        public StageVerdict Resolve(in HitPacket p, in HitResult soFar, out DefenseOutcome o)
        {
            DefenseOrder.Add(p.HitId);
            Calls.Add("defesa");
            o = DefenseResult;
            return DefenseVerdict;
        }

        public StageVerdict Resolve(in HitPacket p, in HitResult soFar, out PostureOutcome o)
        {
            Calls.Add("postura");
            o = default;
            return StageVerdict.Continue;
        }

        public StageVerdict Resolve(in HitPacket p, in HitResult soFar, out StatusOutcome o)
        {
            Calls.Add("efeitos");
            o = default;
            return StageVerdict.Continue;
        }

        public StageVerdict Resolve(in HitPacket p, in HitResult soFar, out ImpactOutcome o)
        {
            Calls.Add("impacto");
            o = default;
            return StageVerdict.Continue;
        }

        internal void Clear()
        {
            DefenseOrder.Clear();
            Calls.Clear();
        }
    }
}
