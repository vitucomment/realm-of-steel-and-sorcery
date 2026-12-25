namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Etapa do passo de simulação (ADR-003: valores 1–6 da regra 15 do GDD 5, mais 3b
    /// <c>PhysicsSync</c> e 6b <c>EventFlush</c>, emenda do ADR-008).
    /// </summary>
    /// <remarks>Uso: <c>public SimStage Stage =&gt; SimStage.EventFlush;</c> depois que o dono acrescentar os valores.</remarks>
    public enum SimStage
    {
        // valores: story do épico bootstrap (ADR-003 não fixa os nomes das etapas 1–6)
    }
}
