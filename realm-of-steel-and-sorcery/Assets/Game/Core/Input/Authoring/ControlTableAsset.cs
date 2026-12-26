using Realm.Foundation.Catalog;
using UnityEngine;

namespace Realm.Core.Input.Authoring
{
    /// <summary>Definição <c>controle.&lt;classe&gt;</c> com a tabela gesto → pedido (GDD 1, regra 7).</summary>
    [DefinitionType("controle", "GDD 1")]
    [CreateAssetMenu(menuName = "Realm/Definições/Tabela de controle", fileName = "controle.nova")]
    public sealed class ControlTableAsset : DataDefinition<ControlTableDef>
    {
    }
}
