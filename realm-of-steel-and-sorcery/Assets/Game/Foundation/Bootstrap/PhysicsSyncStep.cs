using Realm.Foundation.Abstractions;
using UnityEngine;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>Adaptador da thread principal. A composição registra new PhysicsSyncStep() em 3b.</summary>
    public sealed class PhysicsSyncStep : ISimulationStep
    {
        /// <summary>Configura a física na composição. Ex.: var sync = new PhysicsSyncStep().</summary>
        public PhysicsSyncStep()
        {
            Physics.simulationMode = SimulationMode.Script;
            // O projeto mantém m_AutoSyncTransforms = 0. A API de escrita está obsoleta no Unity 6.7.
        }

        /// <inheritdoc/>
        public SimStage Stage => SimStage.PhysicsSync;

        /// <inheritdoc/>
        public void Step(in SimTick tick) => Physics.SyncTransforms();
    }
}
