using Realm.Shared;

namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Alvo travado: ator e índice do ponto de trava, sem Transform (ADR-005, emenda C3).
    /// </summary>
    /// <example>
    /// <code>var target = new LockTarget(enemy, lockPointIndex: 0);</code>
    /// </example>
    public readonly struct LockTarget
    {
        /// <summary>Ator travado.</summary>
        public readonly ActorId Actor;

        /// <summary>Índice do ponto de trava.</summary>
        public readonly int LockPointIndex;

        /// <summary>Cria um alvo.</summary>
        /// <param name="actor">Ator.</param>
        /// <param name="lockPointIndex">Índice do ponto de trava.</param>
        public LockTarget(ActorId actor, int lockPointIndex)
        {
            Actor = actor;
            LockPointIndex = lockPointIndex;
        }
    }
}
