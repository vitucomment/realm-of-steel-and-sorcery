using Realm.Shared;

namespace Realm.Foundation.Bootstrap.Arena
{
    /// <summary>Carga assíncrona do prefab de um arquétipo. Ex.: <c>if (load.IsDone) ...</c></summary>
    public interface IArchetypeLoad
    {
        /// <summary>O prefab está pronto.</summary>
        bool IsDone { get; }
    }

    /// <summary>
    /// O que o ArenaSpawner precisa de um arquétipo: a facção (vai no SpawnRequest, decisão 22) e a carga do
    /// prefab. Serviço da cena da arena; o catálogo o implementa quando existir.
    /// </summary>
    public interface IArchetypeSource
    {
        /// <summary>Facção do arquétipo.</summary>
        FactionId FactionOf(DefHandle archetype);

        /// <summary>Começa a carregar o prefab; nunca devolve nulo.</summary>
        IArchetypeLoad Load(DefHandle archetype);
    }
}
