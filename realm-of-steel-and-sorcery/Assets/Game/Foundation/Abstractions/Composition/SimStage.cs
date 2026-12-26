namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Etapa do passo de simulação (ADR-003: valores 1–6 da regra 15 do GDD 5, mais 3b
    /// <c>PhysicsSync</c> e 6b <c>EventFlush</c>, emenda do ADR-008).
    /// </summary>
    /// <remarks>Uso: <c>public SimStage Stage =&gt; SimStage.EventFlush;</c>. A ordem é a do ADR, não a numérica.</remarks>
    public enum SimStage
    {
        /// <summary>Pré-passo do registro de atores.</summary>
        PreStep = 0,
        /// <summary>Entrada e IA.</summary>
        Input = 1,
        /// <summary>Arbitragem.</summary>
        Arbitration = 2,
        /// <summary>ActionPlayer e locomoção.</summary>
        Movement = 3,
        /// <summary>Sincronização de transforms em 3b.</summary>
        PhysicsSync = 7,
        /// <summary>Varredura de golpes.</summary>
        HitScan = 4,
        /// <summary>Resolução de dano.</summary>
        Damage = 5,
        /// <summary>Soltura de guarda e forçados.</summary>
        ForcedActions = 6,
        /// <summary>Entrega dos eventos em 6b.</summary>
        EventFlush = 8
    }
}
