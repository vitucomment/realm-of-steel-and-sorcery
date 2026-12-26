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
        internal const float DefaultShutdownTimeoutSeconds = 5f;
        internal const float DefaultDefeatFreezeSeconds = 0.5f;
        internal static bool Development => Debug.isDebugBuild;
        [SerializeField] private InstallerEntry[] _installers = System.Array.Empty<InstallerEntry>();
        [SerializeField] private SceneEntry[] _scenes = System.Array.Empty<SceneEntry>();
        [SerializeField] private string _initialScene = "Arena";
        [SerializeField, Range(0.1f, 1f)] private float _fadeOutSeconds = 0.35f;
        [SerializeField, Range(0.1f, 1.5f)] private float _fadeInSeconds = 0.5f;
        [SerializeField, Range(0.2f, 1f)] private float _screenThresholdSeconds = 0.5f;
        [SerializeField, Range(0.5f, 2f)] private float _minScreenSeconds = 1f;
        [SerializeField] private bool _pauseOnFocusLoss = true;
        [SerializeField, Range(DefaultMinimumSlowdown, 0.5f)] private float _minimumSlowdown = DefaultMinimumSlowdown;
        [SerializeField, Range(10f, 120f)] private float _loadTimeoutSeconds = DefaultLoadTimeoutSeconds;
        [SerializeField, Range(1f, 15f)] private float _shutdownTimeoutSeconds = DefaultShutdownTimeoutSeconds;
        [SerializeField, Range(0.5f, 3f)] private float _defeatMinSeconds = 1.5f;
        [SerializeField, Range(0.5f, 6f)] private float _defeatAutoSeconds = 2.5f;
        [SerializeField, Range(0f, 1f)] private float _defeatFreezeSeconds = DefaultDefeatFreezeSeconds;
        [SerializeField, Min(1)] private int _maxStepsRelease = 5;
        [SerializeField, Min(1)] private int _maxStepsDevelopment = 16;
        [SerializeField] private InputMapRule[] _inputMapRules = DefaultInputMapRules();

        /// <summary>Instaladores do jogo na ordem dos Install (ADR-007 §4). Somente leitura em runtime.</summary>
        public System.Collections.Generic.IReadOnlyList<InstallerEntry> Installers => _installers;

        /// <summary>Só para testes e para o gerador de assets do Editor, antes da composição.</summary>
        internal void SetInstallers(InstallerEntry[] installers) => _installers = installers ?? System.Array.Empty<InstallerEntry>();

        /// <summary>Cenas válidas (id → caminho no build). Somente leitura em runtime.</summary>
        public System.Collections.Generic.IReadOnlyList<SceneEntry> Scenes => _scenes;

        /// <summary>cena_inicial do GDD 59: id de uma entrada de <see cref="Scenes"/>.</summary>
        public string InitialScene => _initialScene;

        /// <summary>t_fade_saida, em segundos reais (0,1 a 1).</summary>
        public float FadeOutSeconds => Mathf.Clamp(_fadeOutSeconds, 0.1f, 1f);

        /// <summary>t_fade_entrada, em segundos reais (0,1 a 1,5).</summary>
        public float FadeInSeconds => Mathf.Clamp(_fadeInSeconds, 0.1f, 1.5f);

        /// <summary>limiar_tela, em segundos reais (0,2 a 1): até ele, inclusive, só o fade.</summary>
        public float ScreenThresholdSeconds => Mathf.Clamp(_screenThresholdSeconds, 0.2f, 1f);

        /// <summary>t_min_tela, em segundos reais (0,5 a 2): tempo mínimo da tela de carregamento quando ela aparece.</summary>
        public float MinScreenSeconds => Mathf.Clamp(_minScreenSeconds, 0.5f, 2f);

        /// <summary>Caminho da cena de id <paramref name="id"/>, ou nulo. Ex.: <c>config.PathOf("Arena")</c>.</summary>
        public string PathOf(string id)
        {
            foreach (var entry in _scenes) if (entry.Id == id) return entry.Path;
            return null;
        }

        /// <summary>Id da cena de caminho <paramref name="path"/>, ou nulo.</summary>
        public string IdOfPath(string path)
        {
            foreach (var entry in _scenes) if (entry.Path == path) return entry.Id;
            return null;
        }

        /// <summary>Só para testes: timeout_carregamento.</summary>
        internal void SetLoadTimeout(float seconds) => _loadTimeoutSeconds = seconds;

        /// <summary>Só para testes e para o gerador de assets do Editor.</summary>
        internal void SetScenes(SceneEntry[] scenes, string initialScene)
        {
            _scenes = scenes ?? System.Array.Empty<SceneEntry>();
            _initialScene = initialScene;
        }

        /// <summary>Permite que a perda de foco peça pausa em Jogando.</summary>
        public bool PauseOnFocusLoss => _pauseOnFocusLoss;

        /// <summary>Piso aplicado antes do multiplicador de debug (F1).</summary>
        public float MinimumSlowdown => Mathf.Clamp(_minimumSlowdown, DefaultMinimumSlowdown, 0.5f);

        /// <summary>timeout_carregamento do GDD 59, em segundos reais (10 a 120).</summary>
        public float LoadTimeoutSeconds => Mathf.Clamp(_loadTimeoutSeconds, 10f, 120f);

        /// <summary>timeout_encerramento do GDD 59, em segundos reais (1 a 15).</summary>
        public float ShutdownTimeoutSeconds => Mathf.Clamp(_shutdownTimeoutSeconds, 1f, 15f);

        /// <summary>Só para testes: timeout_encerramento.</summary>
        internal void SetShutdownTimeout(float seconds) => _shutdownTimeoutSeconds = seconds;

        /// <summary>t_derrota_min, em segundos reais (0,5 a 3): antes disso "continuar" é ignorado.</summary>
        public float DefeatMinSeconds => Mathf.Clamp(_defeatMinSeconds, 0.5f, 3f);

        /// <summary>t_derrota_auto, em segundos reais (até 6): a recarga começa sozinha.</summary>
        public float DefeatAutoSeconds => Mathf.Clamp(_defeatAutoSeconds, 0.5f, 6f);

        /// <summary>t_congelar_derrota, em segundos reais (0 a 1): o mundo corre a 1× antes de a escala zerar.</summary>
        public float DefeatFreezeSeconds => Mathf.Clamp(_defeatFreezeSeconds, 0f, 1f);

        /// <summary>Só para testes: tempos da Derrota.</summary>
        internal void SetDefeatTimes(float minSeconds, float autoSeconds)
        {
            _defeatMinSeconds = minSeconds;
            _defeatAutoSeconds = autoSeconds;
        }

        /// <summary>Restrição entre knobs violada, ou nulo. A composição recusa o config com erro (vai a Erro).</summary>
        public string ValidationError =>
            DefeatMinSeconds > DefeatAutoSeconds ? "t_derrota_min maior que t_derrota_auto" : null;

        /// <summary>Teto de passos do laço para o perfil da build (ADR-003 §4).</summary>
        /// <summary>Tabela estado × pausa → mapas de ação (ADR-003 §5).</summary>
        public System.Collections.Generic.IReadOnlyList<InputMapRule> InputMapRules => _inputMapRules;

        /// <summary>
        /// Padrão da regra 11 do GDD: Jogando sem pausa liga gameplay e sistema; com pausa, sistema e ui; Derrota liga só
        /// ui (a ação "continuar" é o Submit da tela de derrota); Carregando e os demais estados não ligam nada.
        /// </summary>
        internal static InputMapRule[] DefaultInputMapRules() => new[]
        {
            new InputMapRule(GameStateId.Playing, false, Realm.Foundation.Abstractions.InputMaps.Gameplay | Realm.Foundation.Abstractions.InputMaps.System),
            new InputMapRule(GameStateId.Playing, true, Realm.Foundation.Abstractions.InputMaps.System | Realm.Foundation.Abstractions.InputMaps.Ui),
            new InputMapRule(GameStateId.Defeat, false, Realm.Foundation.Abstractions.InputMaps.Ui),
            new InputMapRule(GameStateId.Defeat, true, Realm.Foundation.Abstractions.InputMaps.Ui),
        };

        /// <summary>Máximo de passos por quadro.</summary>
        public int MaxStepsPerFrame => Mathf.Max(1, Development ? _maxStepsDevelopment : _maxStepsRelease);
    }
}
