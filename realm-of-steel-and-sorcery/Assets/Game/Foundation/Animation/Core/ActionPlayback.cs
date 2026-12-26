using System;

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

        private ActionPlayback(int frameCount, float clipFps, bool loop, float baseSpeed)
        {
            FrameCount = frameCount;
            ClipFps = clipFps;
            Loop = loop;
            BaseSpeed = baseSpeed;
            Duration = ActionTimeMath.Duration(frameCount, clipFps);
        }

        /// <summary>Cria os dados de reprodução.</summary>
        /// <param name="frameCount">Quadros do clipe, maior que zero.</param>
        /// <param name="clipFps">fps_clipe, maior que zero.</param>
        /// <param name="loop">Se a ação repete.</param>
        /// <param name="baseSpeed">velocidade_base, maior ou igual a zero.</param>
        /// <returns>Dados imutáveis.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Valor fora da faixa.</exception>
        public static ActionPlayback Create(int frameCount, float clipFps, bool loop = false, float baseSpeed = 1f)
        {
            if (frameCount <= 0) throw new ArgumentOutOfRangeException(nameof(frameCount));
            if (!(clipFps > 0f)) throw new ArgumentOutOfRangeException(nameof(clipFps));
            if (!(baseSpeed >= 0f)) throw new ArgumentOutOfRangeException(nameof(baseSpeed));
            return new ActionPlayback(frameCount, clipFps, loop, baseSpeed);
        }
    }
}
