using System;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>O prazo depende só do relógio simulado. O descarte antecipado é idempotente.</summary>
    internal sealed class SlowdownRequest : IDisposable
    {
        internal readonly float Scale;
        private readonly double _start;
        private readonly float _duration;
        private GameClock _owner;

        internal SlowdownRequest(GameClock owner, float scale, float duration)
        {
            _owner = owner;
            _start = owner.GameTime;
            _duration = duration;
            Scale = scale;
        }

        // O contrato recebe float. Compare na precisão da duração para que 12 passos de 1/60 satisfaçam 0,2f.
        internal bool HasExpired(double now) => (float)(now - _start) >= _duration;

        public void Dispose()
        {
            _owner?.Remove(this);
            _owner = null;
        }
    }
}
