using System;
using UnityEngine;

namespace Realm.Core.Input
{
    /// <summary>
    /// DTO de <c>input.ajustes</c> (GDD 1, Tuning Knobs). Os <c>[Range]</c> são as faixas seguras do GDD; os valores
    /// vêm só da definição: nenhum padrão como literal no código do módulo.
    /// </summary>
    [Serializable]
    public sealed class InputTuningDef
    {
        /// <summary>zona_morta (F1).</summary>
        [Range(0.05f, 0.3f)] public float deadZone;
        /// <summary>zona_externa (F1).</summary>
        [Range(0f, 0.15f)] public float outerZone;
        /// <summary>intensidade_andar (F4).</summary>
        [Range(0.3f, 0.7f)] public float walkIntensity;
        /// <summary>t_segurar, segundos de interface (F3).</summary>
        [Range(0.15f, 0.5f)] public float holdTime;
        /// <summary>limiar_atividade (regra 3).</summary>
        [Range(0.1f, 0.5f)] public float activityThreshold;
        /// <summary>escala_vibracao (regra 13; 0 desliga).</summary>
        [Range(0f, 1f)] public float rumbleScale;
        /// <summary>vibracao_max (regra 13).</summary>
        [Range(0.3f, 1f)] public float rumbleMax;
        /// <summary>duracao_max_vibracao, segundos (regra 13).</summary>
        [Range(0.1f, 1f)] public float rumbleMaxDuration;
        /// <summary>capacidade_bordas: tamanho do anel de bordas por passo (ADR-003 §5).</summary>
        [Min(1)] public int edgeCapacity;
        /// <summary>alternar_correr (acessibilidade).</summary>
        public bool toggleRun;
    }
}
