namespace Realm.Foundation.Bootstrap
{
    /// <summary>Controle da thread principal para DevTools (ADR-003 §4).</summary>
    public interface ISimulationDebugControl
    {
        /// <summary>Ex.: if (control.RequestSingleStep()) MostrarPedido().</summary>
        bool RequestSingleStep();

        /// <summary>Multiplicador F1, por exemplo 1 na velocidade normal.</summary>
        float DebugTimeScale { get; }

        /// <summary>Ex.: control.SetDebugTimeScale(0.5f).</summary>
        void SetDebugTimeScale(float multiplier);

        /// <summary>Passos descartados pelo teto, por exemplo 26 em 0,5 s com teto 4.</summary>
        int StepsClippedLastFrame { get; }
    }
}
