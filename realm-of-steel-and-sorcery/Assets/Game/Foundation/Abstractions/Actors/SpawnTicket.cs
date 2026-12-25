namespace Realm.Foundation.Abstractions
{
    /// <summary>
    /// Ticket de um pedido de nascimento, devolvido por <see cref="IActorRegistry.RequestSpawn"/> (ADR-009).
    /// </summary>
    /// <remarks>Uso: <c>SpawnTicket t = registry.RequestSpawn(in request);</c></remarks>
    public readonly struct SpawnTicket
    {
        // assinatura: story do épico atores
    }
}
