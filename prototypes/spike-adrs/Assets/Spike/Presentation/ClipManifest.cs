// PROTOTYPE - NOT FOR PRODUCTION
using UnityEngine;
using UnityEngine.AddressableAssets;
namespace Spike.Presentation
{
    /// <summary>ADR-004 (2): definição com AssetReferenceT&lt;AnimationClip&gt; que não deve carregar o clipe junto.</summary>
    [CreateAssetMenu] public sealed class ClipManifest : ScriptableObject { public AssetReferenceT<AnimationClip> clip; }
}
