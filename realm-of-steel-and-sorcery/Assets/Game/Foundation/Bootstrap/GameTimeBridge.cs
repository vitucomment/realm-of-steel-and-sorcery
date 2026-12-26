using System;
using System.Collections.Generic;
using Realm.Foundation.Abstractions;
using UnityEngine;
using UnityEngine.Playables;

namespace Realm.Foundation.Bootstrap
{
    /// <summary>
    /// Alvo de velocidade de um efeito no relógio da engine. O épico de VFX (ADR-006) o implementa sobre
    /// <c>VisualEffect.playRate</c>; a Foundation não depende do pacote do VFX Graph.
    /// </summary>
    public interface IPlayRateTarget
    {
        /// <summary>Velocidade de reprodução; o <see cref="GameTimeBridge"/> é o único escritor.</summary>
        float PlayRate { get; set; }
    }

    /// <summary>
    /// Único escritor de velocidade e pausa no que roda no relógio da engine (ADR-003 §4, "Adaptadores de tempo"):
    /// <c>PlayRate = GameScale × EffectiveSpeed</c> do dono (ou só GameScale, se solto), <c>main.simulationSpeed</c>
    /// dos ParticleSystem, velocidade dos PlayableDirector de cena e <c>AudioListener.pause = (GameScale == 0)</c>.
    /// Roda no LateUpdate, entre a atualização sem passo (etapa 5) e o despachante de apresentação (etapa 6), pelo
    /// <see cref="LateFrameOrchestrator"/>. Registro aplica a escala atual na hora (registrar na pausa já nasce parado).
    /// Alvo destruído sem se descadastrar sai da lista sem lançar. Nada aloca por quadro. Thread principal.
    /// </summary>
    public sealed class GameTimeBridge : IDisposable
    {
        private struct RateEntry
        {
            internal IPlayRateTarget Target;
            internal IActionClock Owner;
        }

        private readonly IGameClock _clock;
        private readonly List<RateEntry> _rates = new List<RateEntry>(64);
        private readonly List<ParticleSystem> _particles = new List<ParticleSystem>(64);
        private readonly List<PlayableDirector> _directors = new List<PlayableDirector>(8);

        /// <summary>Cria o bridge da composição.</summary>
        public GameTimeBridge(IGameClock clock) => _clock = clock ?? throw new ArgumentNullException(nameof(clock));

        /// <summary>Escala aplicada no último <see cref="Apply"/>.</summary>
        public float LastScale { get; private set; } = 1f;

        /// <summary>Registra um efeito; <paramref name="owner"/> nulo é efeito solto (EffectiveSpeed 1).</summary>
        public void Register(IPlayRateTarget target, IActionClock owner = null)
        {
            if (target == null) throw new ArgumentNullException(nameof(target));
            var entry = new RateEntry { Target = target, Owner = owner };
            _rates.Add(entry);
            Write(entry, _clock.GameScale);
        }

        /// <summary>Descadastra um efeito. Ausente é ignorado.</summary>
        public void Unregister(IPlayRateTarget target)
        {
            for (int i = 0; i < _rates.Count; i++)
                if (ReferenceEquals(_rates[i].Target, target)) { RemoveAt(_rates, i); return; }
        }

        /// <summary>Registra um ParticleSystem.</summary>
        public void Register(ParticleSystem particles)
        {
            if (particles == null) throw new ArgumentNullException(nameof(particles));
            _particles.Add(particles);
            Write(particles, _clock.GameScale);
        }

        /// <summary>Descadastra um ParticleSystem. Ausente é ignorado.</summary>
        public void Unregister(ParticleSystem particles) => RemoveReference(_particles, particles);

        /// <summary>Registra um PlayableDirector de cena.</summary>
        public void Register(PlayableDirector director)
        {
            if (director == null) throw new ArgumentNullException(nameof(director));
            _directors.Add(director);
            Write(director, _clock.GameScale);
        }

        /// <summary>Descadastra um PlayableDirector. Ausente é ignorado.</summary>
        public void Unregister(PlayableDirector director) => RemoveReference(_directors, director);

        /// <summary>Marca uma fonte de UI: segue tocando com o áudio de mundo pausado.</summary>
        public static void MarkUiAudio(AudioSource source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            source.ignoreListenerPause = true;
        }

        /// <summary>Escreve a escala de jogo em todos os alvos. Ex.: <c>bridge.Apply();</c> uma vez por quadro.</summary>
        public void Apply()
        {
            float scale = _clock.GameScale;
            LastScale = scale;
            for (int i = _rates.Count - 1; i >= 0; i--)
            {
                if (_rates[i].Target is UnityEngine.Object dead && dead == null) RemoveAt(_rates, i);
                else Write(_rates[i], scale);
            }
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                if (_particles[i] == null) RemoveAt(_particles, i);
                else Write(_particles[i], scale);
            }
            for (int i = _directors.Count - 1; i >= 0; i--)
            {
                if (_directors[i] == null) RemoveAt(_directors, i);
                else Write(_directors[i], scale);
            }
            bool pause = scale == 0f;
            if (AudioListener.pause != pause) AudioListener.pause = pause;
        }

        /// <summary>Solta o estado global da engine: o áudio de mundo volta a tocar.</summary>
        public void Dispose()
        {
            AudioListener.pause = false;
            _rates.Clear();
            _particles.Clear();
            _directors.Clear();
        }

        private static void Write(RateEntry entry, float scale) =>
            entry.Target.PlayRate = scale * (entry.Owner != null ? entry.Owner.EffectiveSpeed : 1f);

        private static void Write(ParticleSystem particles, float scale)
        {
            ParticleSystem.MainModule main = particles.main;
            main.simulationSpeed = scale;
        }

        private static void Write(PlayableDirector director, float scale)
        {
            PlayableGraph graph = director.playableGraph;
            if (!graph.IsValid()) return;
            for (int i = 0; i < graph.GetRootPlayableCount(); i++) graph.GetRootPlayable(i).SetSpeed(scale);
        }

        private static void RemoveReference<T>(List<T> list, T item) where T : class
        {
            for (int i = 0; i < list.Count; i++)
                if (ReferenceEquals(list[i], item)) { RemoveAt(list, i); return; }
        }

        // Troca com o último: a ordem não importa e não desloca a lista.
        private static void RemoveAt<T>(List<T> list, int index)
        {
            int last = list.Count - 1;
            list[index] = list[last];
            list.RemoveAt(last);
        }
    }
}
