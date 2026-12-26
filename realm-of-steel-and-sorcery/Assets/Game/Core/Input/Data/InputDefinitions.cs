using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.Input
{
    /// <summary>Ajustes do Input lidos da definição (imutável).</summary>
    public sealed class InputTuning
    {
        internal InputTuning(InputTuningDef d)
        {
            DeadZone = d.deadZone;
            OuterZone = d.outerZone;
            WalkIntensity = d.walkIntensity;
            HoldTime = d.holdTime;
            ActivityThreshold = d.activityThreshold;
            RumbleScale = d.rumbleScale;
            RumbleMax = d.rumbleMax;
            RumbleMaxDuration = d.rumbleMaxDuration;
            ToggleRun = d.toggleRun;
            EdgeCapacity = d.edgeCapacity;
        }

        /// <summary>zona_morta.</summary>
        public float DeadZone { get; }
        /// <summary>zona_externa.</summary>
        public float OuterZone { get; }
        /// <summary>intensidade_andar.</summary>
        public float WalkIntensity { get; }
        /// <summary>t_segurar (s).</summary>
        public float HoldTime { get; }
        /// <summary>limiar_atividade.</summary>
        public float ActivityThreshold { get; }
        /// <summary>escala_vibracao.</summary>
        public float RumbleScale { get; }
        /// <summary>vibracao_max.</summary>
        public float RumbleMax { get; }
        /// <summary>duracao_max_vibracao (s).</summary>
        public float RumbleMaxDuration { get; }
        /// <summary>alternar_correr.</summary>
        public bool ToggleRun { get; }
        /// <summary>capacidade_bordas.</summary>
        public int EdgeCapacity { get; }
    }

    /// <summary>Pedido de um par da tabela.</summary>
    public readonly struct ControlRequest
    {
        /// <summary>Cria o pedido.</summary>
        public ControlRequest(string name, ActionCategory category, string specificAction)
        {
            Name = name;
            Category = category;
            SpecificAction = specificAction;
        }

        /// <summary>Nome na tabela (ex.: <c>bloqueio</c>).</summary>
        public string Name { get; }
        /// <summary>Categoria.</summary>
        public ActionCategory Category { get; }
        /// <summary>Ação específica (vazio = só categoria).</summary>
        public string SpecificAction { get; }
    }

    /// <summary>Tabela ação de input → gesto → pedido (imutável).</summary>
    public sealed class ControlTable
    {
        private readonly Dictionary<(string, InputGesture), ControlRequest> _pairs;

        internal ControlTable(ControlTableDef d)
        {
            _pairs = new Dictionary<(string, InputGesture), ControlRequest>();
            foreach (ControlBindingDef b in d.bindings ?? Array.Empty<ControlBindingDef>())
            {
                if (b == null || string.IsNullOrEmpty(b.inputAction) || string.IsNullOrEmpty(b.request)) continue;
                _pairs[(b.inputAction, b.gesture)] = new ControlRequest(b.request, b.category, b.specificAction ?? string.Empty);
            }
        }

        /// <summary>Quantos pares.</summary>
        public int Count => _pairs.Count;

        /// <summary>Pedido de um par; falso quando o gesto não pede nada.</summary>
        public bool TryGet(string inputAction, InputGesture gesture, out ControlRequest request) =>
            _pairs.TryGetValue((inputAction, gesture), out request);

        /// <summary>A ação tem gesto segurar mapeado (consulta da validação e do F3).</summary>
        public bool HasHold(string inputAction) => _pairs.ContainsKey((inputAction, InputGesture.Hold));

        /// <summary>A ação pede alguma coisa em algum gesto.</summary>
        public bool HasAny(string inputAction)
        {
            foreach (var key in _pairs.Keys) if (key.Item1 == inputAction) return true;
            return false;
        }
    }

    /// <summary>
    /// Definições do Input compostas no boot: ajustes e tabela de controle, copiadas do catálogo. Definição ausente gera
    /// diagnóstico e deixa a parte nula; não há constante escondida de reserva.
    /// </summary>
    public sealed class InputDefinitions
    {
        private InputDefinitions(InputTuning tuning, ControlTable controls)
        {
            Tuning = tuning;
            Controls = controls;
        }

        /// <summary>Ajustes; nulo se a definição falta.</summary>
        public InputTuning Tuning { get; }
        /// <summary>Tabela; nula se a definição falta.</summary>
        public ControlTable Controls { get; }
        /// <summary>As duas definições foram lidas.</summary>
        public bool IsLoaded => Tuning != null && Controls != null;

        /// <summary>Lê as duas definições pelo catálogo.</summary>
        public static InputDefinitions Load(IDataCatalog<InputTuningDef> tuning, DefHandle tuningHandle,
            IDataCatalog<ControlTableDef> controls, DefHandle controlsHandle, IDiagnosticSink diagnostics)
        {
            if (tuning == null) throw new ArgumentNullException(nameof(tuning));
            if (controls == null) throw new ArgumentNullException(nameof(controls));
            InputTuning t = null;
            ControlTable c = null;
            if (tuning.TryGet(tuningHandle, out InputTuningDef td) && td != null) t = new InputTuning(td);
            else diagnostics?.Report(DiagnosticCode.InputDefinitionMissing, default, tuningHandle.Value);
            if (controls.TryGet(controlsHandle, out ControlTableDef cd) && cd != null) c = new ControlTable(cd);
            else diagnostics?.Report(DiagnosticCode.InputDefinitionMissing, default, controlsHandle.Value);
            return new InputDefinitions(t, c);
        }
    }
}
