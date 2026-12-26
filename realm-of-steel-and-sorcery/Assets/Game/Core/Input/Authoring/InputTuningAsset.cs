using Realm.Foundation.Catalog;
using UnityEngine;

namespace Realm.Core.Input.Authoring
{
    /// <summary>Definição <c>input.&lt;nome&gt;</c> com os ajustes do Input (GDD 1, Tuning Knobs).</summary>
    [DefinitionType("input", "GDD 1")]
    [CreateAssetMenu(menuName = "Realm/Definições/Ajustes de input", fileName = "input.ajustes")]
    public sealed class InputTuningAsset : DataDefinition<InputTuningDef>
    {
    }
}
