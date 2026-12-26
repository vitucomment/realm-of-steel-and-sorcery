using Realm.Foundation.Catalog;
using UnityEngine;

namespace Realm.Core.FrameData.Authoring
{
    /// <summary>
    /// Definição <c>acao</c> (ADR-007 padrão Authoring). Por ora projeta só o <see cref="ActionFrameData"/> do 5;
    /// a projeção <c>ActionAnimationData</c> do 4 entra quando <c>Realm.Foundation.Animation</c> existir.
    /// </summary>
    [DefinitionType("acao", "FrameData")]
    [CreateAssetMenu(menuName = "Realm/Definições/Ação", fileName = "acao.nova")]
    public sealed class ActionDefinition : DataDefinition<ActionFrameData>
    {
    }
}
