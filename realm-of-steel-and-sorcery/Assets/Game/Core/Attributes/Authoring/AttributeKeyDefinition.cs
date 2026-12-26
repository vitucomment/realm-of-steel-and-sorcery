using Realm.Foundation.Catalog;
using UnityEngine;

namespace Realm.Core.Attributes.Authoring
{
    /// <summary>Definição <c>atributo.&lt;nome&gt;</c> (GDD 58, regra 2), embrulhando <see cref="AttributeDefinitionData"/>.</summary>
    [DefinitionType("atributo", "GDD 58")]
    [CreateAssetMenu(menuName = "Realm/Definições/Atributo", fileName = "atributo.novo")]
    public sealed class AttributeKeyDefinition : DataDefinition<AttributeDefinitionData>
    {
    }
}
