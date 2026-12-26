using UnityEngine;

namespace Realm.Core.Input
{
    /// <summary>Intenção de movimento no espaço da tela, antes da F2 (que a leva ao <see cref="Realm.Foundation.Abstractions.MoveIntent"/> no mundo): direção unitária (ou nula) e intensidade 0–1.</summary>
    public readonly struct ScreenMoveIntent
    {
        /// <summary>Intenção parada: direção nula, intensidade 0.</summary>
        public static ScreenMoveIntent None => default;

        /// <summary>Cria a intenção.</summary>
        public ScreenMoveIntent(Vector2 direction, float intensity)
        {
            Direction = direction;
            Intensity = intensity;
        }

        /// <summary>Direção unitária na tela; zero quando parado.</summary>
        public Vector2 Direction { get; }
        /// <summary>Intensidade 0–1.</summary>
        public float Intensity { get; }
        /// <summary>Há movimento.</summary>
        public bool IsMoving => Intensity > 0f;
    }
}
