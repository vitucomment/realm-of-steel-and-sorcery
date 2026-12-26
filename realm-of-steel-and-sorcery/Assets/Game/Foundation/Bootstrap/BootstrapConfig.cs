using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Dados de inicialização, lidos na thread principal e imutáveis durante a partida.</summary>
    /// <example><code>var clock = new GameClock(config);</code></example>
    [CreateAssetMenu(menuName = "Realm/Bootstrap/Config")]
    public sealed class BootstrapConfig : ScriptableObject
    {
        internal const float DefaultMinimumSlowdown = 0.05f;
        internal static bool Development => Debug.isDebugBuild;
        [SerializeField] private bool _pauseOnFocusLoss = true;
        [SerializeField, Range(DefaultMinimumSlowdown, 0.5f)] private float _minimumSlowdown = DefaultMinimumSlowdown;
        [SerializeField, Min(1)] private int _maxStepsRelease = 5;
        [SerializeField, Min(1)] private int _maxStepsDevelopment = 16;

        /// <summary>Permite que a perda de foco peça pausa em Jogando.</summary>
        public bool PauseOnFocusLoss => _pauseOnFocusLoss;

        /// <summary>Piso aplicado antes do multiplicador de debug (F1).</summary>
        public float MinimumSlowdown => Mathf.Clamp(_minimumSlowdown, DefaultMinimumSlowdown, 0.5f);

        /// <summary>Teto de passos do laço para o perfil da build (ADR-003 §4).</summary>
        public int MaxStepsPerFrame => Mathf.Max(1, Development ? _maxStepsDevelopment : _maxStepsRelease);
    }
}
