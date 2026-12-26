using Realm.Foundation.Catalog;
using UnityEngine;

namespace Realm.Core.Attributes.Authoring
{
    /// <summary>
    /// Definição <c>atributos.&lt;arquetipo&gt;</c> ou <c>atributos.jogador.&lt;classe&gt;</c> (GDD 58, regra 1),
    /// embrulhando <see cref="ArchetypeData"/>; a classe do jogador vai em <c>playerClass</c>.
    /// </summary>
    [DefinitionType("atributos", "GDD 58")]
    [CreateAssetMenu(menuName = "Realm/Definições/Atributos de ator", fileName = "atributos.novo")]
    public sealed class AttributesDefinition : DataDefinition<ArchetypeData>
    {
    }
}
