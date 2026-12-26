using Realm.Foundation.Bootstrap;
using UnityEngine;

namespace Realm.Tests.PlayMode.Bootstrap
{
    /// <summary>Participante de prontidão da TestArena que responde na hora.</summary>
    public sealed class ImmediateReadiness : MonoBehaviour, IReadinessParticipant
    {
        /// <inheritdoc/>
        public string ParticipantName => name;
        /// <inheritdoc/>
        public bool IsReady => true;
    }
}
