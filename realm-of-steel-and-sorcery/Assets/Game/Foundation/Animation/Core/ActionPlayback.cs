using System;
using System.Collections.Generic;

namespace Realm.Foundation.Animation
{
    /// <summary>
    /// Dados de reprodução de uma ação, imutáveis em runtime (ADR-002). Montados a partir do DTO
    /// <c>ActionAnimationData</c> numa story posterior (animacao-007); por enquanto, pela fábrica <see cref="Create"/>.
    /// </summary>
    /// <example>
    /// <code>var playback = ActionPlayback.Create(frameCount: 24, clipFps: 30f, loop: false, baseSpeed: 1f);</code>
    /// </example>
    public sealed class ActionPlayback
    {
        /// <summary>fps_clipe.</summary>
        public float ClipFps { get; }

        /// <summary>Número de quadros do clipe.</summary>
        public int FrameCount { get; }

        /// <summary>A ação repete ao chegar ao fim.</summary>
        public bool Loop { get; }

        /// <summary>velocidade_base da definição (vel_acao, F1 completa na animacao-003).</summary>
        public float BaseSpeed { get; }

        /// <summary>duracao_clipe, em segundos de ação.</summary>
        public double Duration { get; }

        /// <summary>Quadros de referência da ação inteira (F2 da duração): 48 para 24 quadros a 30 fps.</summary>
        public int ReferenceFrameCount { get; }

        /// <summary>N do loop em quadros de referência, ou 0 se a ação não repete (F4).</summary>
        public int LoopFrames => Loop ? ReferenceFrameCount : 0;

        /// <summary>Eventos de quadro, ordenados por quadro; no mesmo quadro, na ordem dos dados.</summary>
        public IReadOnlyList<ActionFrameEvent> Events { get; }

        private ActionPlayback(int frameCount, float clipFps, bool loop, float baseSpeed, ActionFrameEvent[] events)
        {
            FrameCount = frameCount;
            ClipFps = clipFps;
            Loop = loop;
            BaseSpeed = baseSpeed;
            Duration = ActionTimeMath.Duration(frameCount, clipFps);
            ReferenceFrameCount = ActionTimeMath.ReferenceFrame(Duration);
            Events = events;
        }

        /// <summary>Cria os dados de reprodução.</summary>
        /// <param name="frameCount">Quadros do clipe, maior que zero.</param>
        /// <param name="clipFps">fps_clipe, maior que zero.</param>
        /// <param name="loop">Se a ação repete.</param>
        /// <param name="baseSpeed">velocidade_base, maior ou igual a zero.</param>
        /// <param name="events">
        /// Eventos de quadro em qualquer ordem; copiados e ordenados de forma estável. Em loop, o quadro fica em
        /// [0, N); sem loop, em [0, quadros de referência da ação].
        /// </param>
        /// <returns>Dados imutáveis.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Valor fora da faixa.</exception>
        public static ActionPlayback Create(int frameCount, float clipFps, bool loop = false, float baseSpeed = 1f,
            IReadOnlyList<ActionFrameEvent> events = null)
        {
            if (frameCount <= 0) throw new ArgumentOutOfRangeException(nameof(frameCount));
            if (!(clipFps > 0f)) throw new ArgumentOutOfRangeException(nameof(clipFps));
            if (!(baseSpeed >= 0f)) throw new ArgumentOutOfRangeException(nameof(baseSpeed));

            int refFrames = ActionTimeMath.ReferenceFrame(ActionTimeMath.Duration(frameCount, clipFps));
            if (loop && refFrames < 1) throw new ArgumentOutOfRangeException(nameof(frameCount), "Loop mais curto que um quadro de referência.");
            int count = events?.Count ?? 0;
            var sorted = new ActionFrameEvent[count];
            for (int i = 0; i < count; i++)
            {
                ActionFrameEvent e = events[i];
                bool inRange = e.ReferenceFrame >= 0 &&
                               (loop ? e.ReferenceFrame < refFrames : e.ReferenceFrame <= refFrames);
                if (!inRange) throw new ArgumentOutOfRangeException(nameof(events), "Quadro de evento fora da ação: " + e.ReferenceFrame);

                int j = i - 1;
                while (j >= 0 && sorted[j].ReferenceFrame > e.ReferenceFrame)
                {
                    sorted[j + 1] = sorted[j];
                    j--;
                }

                sorted[j + 1] = e;
            }

            return new ActionPlayback(frameCount, clipFps, loop, baseSpeed, sorted);
        }
    }
}
