using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Tests.EditMode.Core.FrameData.Fakes
{
    internal sealed class FakeLimits : IArenaLimits
    {
        public int MaxActors => 8;
        public int MaxActiveHitWindows => 16;
        public int MaxTargets => 8;
    }

    /// <summary>Registro falso com slots ativos em ordem crescente.</summary>
    internal sealed class FakeRegistry : IActorRegistry
    {
        private readonly SortedDictionary<int, int> _generationBySlot = new SortedDictionary<int, int>();
        private int[] _active = Array.Empty<int>();

        public void Occupy(ActorId actor)
        {
            _generationBySlot[actor.Slot] = actor.Generation;
            _active = new List<int>(_generationBySlot.Keys).ToArray();
        }

        public ReadOnlySpan<int> ActiveSlots => _active;
        public bool IsAlive(ActorId actor) => _generationBySlot.TryGetValue(actor.Slot, out int g) && g == actor.Generation;
        public ActorKind GetKind(ActorId actor) => ActorKind.Enemy;
        public ActorId FromSlot(int slot) => new ActorId(slot, _generationBySlot.TryGetValue(slot, out int g) ? g : 0);
        public SpawnTicket RequestSpawn(in SpawnRequest request) => default;
        public void RequestRelease(ActorId actor) { }
    }

    /// <summary>Relógio falso de um ator.</summary>
    internal sealed class FakeClock : IActionClock
    {
        public ActionId CurrentAction { get; set; }
        public double ActionTime { get; set; }
        public int ReferenceFrame { get; set; }
        public float EffectiveSpeed { get; set; } = 1f;
        public bool IsFrozen => EffectiveSpeed == 0f;
    }

    internal sealed class FakeActionClockProvider : IActionClockProvider
    {
        internal readonly Dictionary<ActorId, FakeClock> Clocks = new Dictionary<ActorId, FakeClock>();
        public IActionClock Get(ActorId actor) => Clocks.TryGetValue(actor, out FakeClock clock) ? clock : null;
    }

    /// <summary>Grava as chamadas de PlayAction e responde com o resultado configurado.</summary>
    internal sealed class FakeCommands : IActionCommandSink
    {
        internal readonly List<(ActorId actor, ActionId action, bool isCancel)> Calls = new List<(ActorId, ActionId, bool)>();
        internal PlayResult Result = PlayResult.Played;

        public PlayResult PlayAction(ActorId actor, ActionId action, bool isCancel)
        {
            Calls.Add((actor, action, isCancel));
            return Result;
        }
    }
}
