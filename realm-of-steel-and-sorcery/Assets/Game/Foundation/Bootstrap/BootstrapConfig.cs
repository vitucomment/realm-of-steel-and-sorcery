using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Dados de inicialização, lidos na thread principal e imutáveis durante a partida.</summary>
    /// <example><code>var clock = new GameClock(config);</code></example>
    [CreateAssetMenu(menuName = "Realm/Bootstrap/Config")]
    public sealed class BootstrapConfig : ScriptableObject
    {
        internal const float DefaultMinimumSlowdown = 0.05f;
        internal const float DefaultLoadTimeoutSeconds = 30f;
        internal static bool Development => Debug.isDebugBuild;
        [SerializeField] private InstallerEntry[] _installers = System.Array.Empty<InstallerEntry>();
        [SerializeField] private bool _pauseOnFocusLoss = true;
        [SerializeField, Range(DefaultMinimumSlowdown, 0.5f)] private float _minimumSlowdown = DefaultMinimumSlowdown;
        [SerializeField, Range(10f, 120f)] private float _loadTimeoutSeconds = DefaultLoadTimeoutSeconds;
        [SerializeField, Min(1)] private int _maxStepsRelease = 5;
        [SerializeField, Min(1)] private int _maxStepsDevelopment = 16;

        /// <summary>Instaladores do jogo na ordem dos Install (ADR-007 §4). Somente leitura em runtime.</summary>
        public System.Collections.Generic.IReadOnlyList<InstallerEntry> Installers => _installers;

        /// <summary>Só para testes e para o gerador de assets do Editor, antes da composição.</summary>
        internal void SetInstallers(InstallerEntry[] installers) => _installers = installers ?? System.Array.Empty<InstallerEntry>();

        /// <summary>Permite que a perda de foco peça pausa em Jogando.</summary>
        public bool PauseOnFocusLoss => _pauseOnFocusLoss;

        /// <summary>Piso aplicado antes do multiplicador de debug (F1).</summary>
        public float MinimumSlowdown => Mathf.Clamp(_minimumSlowdown, DefaultMinimumSlowdown, 0.5f);

        /// <summary>timeout_carregamento do GDD 59, em segundos reais (10 a 120).</summary>
        public float LoadTimeoutSeconds => Mathf.Clamp(_loadTimeoutSeconds, 10f, 120f);

        /// <summary>Teto de passos do laço para o perfil da build (ADR-003 §4).</summary>
        public int MaxStepsPerFrame => Mathf.Max(1, Development ? _maxStepsDevelopment : _maxStepsRelease);
    }
}
