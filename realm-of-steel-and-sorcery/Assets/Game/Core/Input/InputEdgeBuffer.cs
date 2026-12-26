using System;
using Realm.Foundation.Abstractions;
using Realm.Shared;

namespace Realm.Core.Input
{
    /// <summary>Fase de uma borda de botão, espelho de started/performed/canceled sem depender do Input System.</summary>
    public enum EdgePhase
    {
        /// <summary>started.</summary>
        Started,
        /// <summary>performed.</summary>
        Performed,
        /// <summary>canceled.</summary>
        Canceled,
    }

    /// <summary>Borda gravada por callback: ação de gameplay (índice), fase e carimbo <c>ctx.time</c> em segundos reais.</summary>
    public readonly struct InputEdge
    {
        /// <summary>Cria a borda.</summary>
        public InputEdge(int actionIndex, EdgePhase phase, double time)
        {
            ActionIndex = actionIndex;
            Phase = phase;
            Time = time;
        }

        /// <summary>Índice da ação no mapa gameplay.</summary>
        public int ActionIndex { get; }
        /// <summary>Fase.</summary>
        public EdgePhase Phase { get; }
        /// <summary>Carimbo real (s).</summary>
        public double Time { get; }
    }

    /// <summary>
    /// Buffer de bordas por passo (ADR-003 §5, GDD 1 regra 8). Os callbacks gravam com o carimbo real; cada passo consome
    /// as bordas com carimbo ≤ ao seu fim real, em ordem de carimbo, uma única vez. Quadro sem passo não perde nada.
    /// Anel pré-alocado: transbordo descarta a mais velha e reporta <see cref="DiagnosticCode.InputEdgeOverflow"/>.
    /// </summary>
    public sealed class InputEdgeBuffer
    {
        private readonly InputEdge[] _ring;
        private readonly IDiagnosticSink _diagnostics;
        private int _head;
        private int _count;

        /// <summary>Cria o buffer com a capacidade da definição <c>input.ajustes</c>.</summary>
        public InputEdgeBuffer(int capacity, IDiagnosticSink diagnostics = null)
        {
            if (capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
            _ring = new InputEdge[capacity];
            _diagnostics = diagnostics;
        }

        /// <summary>Bordas pendentes.</summary>
        public int Count => _count;
        /// <summary>Capacidade do anel.</summary>
        public int Capacity => _ring.Length;
        /// <summary>Bordas descartadas por transbordo desde a criação.</summary>
        public int Overflowed { get; private set; }

        /// <summary>
        /// Grava uma borda. Mantém a ordem de carimbo (empate preserva a ordem de chegada). Anel cheio: descarta a mais
        /// velha e reporta o índice da ação descartada.
        /// </summary>
        public void Record(int actionIndex, EdgePhase phase, double time)
        {
            if (_count == _ring.Length)
            {
                InputEdge dropped = _ring[_head];
                _head = (_head + 1) % _ring.Length;
                _count--;
                Overflowed++;
                _diagnostics?.Report(DiagnosticCode.InputEdgeOverflow, default, dropped.ActionIndex);
            }

            int i = _count;
            while (i > 0 && At(i - 1).Time > time)
            {
                _ring[Slot(i)] = At(i - 1);
                i--;
            }

            _ring[Slot(i)] = new InputEdge(actionIndex, phase, time);
            _count++;
        }

        /// <summary>
        /// Entrega as bordas com carimbo ≤ <paramref name="stepEndRealTime"/> em ordem de carimbo e as remove. Se
        /// <paramref name="output"/> for menor que as bordas elegíveis, o resto fica para o passo seguinte.
        /// </summary>
        /// <returns>Quantas bordas foram escritas em <paramref name="output"/>.</returns>
        public int Consume(double stepEndRealTime, Span<InputEdge> output)
        {
            int n = 0;
            while (n < output.Length && _count > 0 && _ring[_head].Time <= stepEndRealTime)
            {
                output[n++] = _ring[_head];
                _head = (_head + 1) % _ring.Length;
                _count--;
            }

            return n;
        }

        /// <summary>Esvazia o buffer sem reportar nada.</summary>
        public void Clear()
        {
            _head = 0;
            _count = 0;
        }

        private int Slot(int i) => (_head + i) % _ring.Length;
        private InputEdge At(int i) => _ring[Slot(i)];
    }
}
