namespace Realm.Shared
{
    /// <summary>
    /// Índices das camadas de física (ADR-010 §1). O TagManager passa a espelhá-los, com validador no Editor,
    /// na story locomocao/002; até lá as camadas 6–10 não têm nome no projeto. As máscaras
    /// (<c>LayerMask</c>) são montadas do lado com engine.
    /// </summary>
    /// <example>
    /// <code>
    /// int cameraOccluderMask = 1 &lt;&lt; PhysicsLayers.Environment;   // ADR-005 emenda C6
    /// </code>
    /// </example>
    public static class PhysicsLayers
    {
        /// <summary>Chão, paredes e colunas estáticas; ocluem a câmera.</summary>
        public const int Environment = 6;

        /// <summary>Cenário estático que bloqueia atores mas não a câmera.</summary>
        public const int EnvironmentNoCamera = 7;

        /// <summary><c>CharacterController</c> de cada ator, na raiz de simulação.</summary>
        public const int ActorBody = 8;

        /// <summary>Colliders só de consulta para interação (drops, alavancas, portas).</summary>
        public const int Interactable = 9;

        /// <summary>Volumes de dano de ambiente (reservado, VS).</summary>
        public const int Hazard = 10;
    }
}
