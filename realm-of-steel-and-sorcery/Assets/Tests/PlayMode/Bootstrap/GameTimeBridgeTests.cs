using System;
using System.Collections;
using NUnit.Framework;
using Realm.Foundation.Abstractions;
using Realm.Foundation.Bootstrap;
using Realm.Shared;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Realm.Tests.PlayMode.Bootstrap
{
    /// <summary>
    /// bootstrap-024: o GameTimeBridge escreve a escala de jogo em efeitos, partículas, timeline e áudio de mundo,
    /// a cada quadro, no LateUpdate. Os objetos nascem no teste, num relógio falso.
    /// </summary>
    public sealed class GameTimeBridgeTests
    {
        private sealed class FakeClock : IGameClock
        {
            public float Scale = 1f;
            public double GameTime => 0;
            public double UiTime => 0;
            public float GameScale => Scale;
            public bool IsPaused => Scale == 0f;
            public IDisposable RequestPause(PauseReason reason) => throw new NotSupportedException();
            public IDisposable RequestSlowdown(float value, float gameSeconds) => throw new NotSupportedException();
        }

        private sealed class Owner : IActionClock
        {
            public float Speed = 0.5f;
            public ActionId CurrentAction => default;
            public double ActionTime => 0;
            public int ReferenceFrame => 0;
            public float EffectiveSpeed => Speed;
            public bool IsFrozen => Speed == 0f;
        }

        private sealed class Rate : IPlayRateTarget
        {
            public float PlayRate { get; set; } = 1f;
        }

        // Efeito que vive num GameObject, para o caso destruído sem descadastro.
        private sealed class RateBehaviour : MonoBehaviour, IPlayRateTarget
        {
            public float PlayRate { get; set; } = 1f;
        }

        // Linha do tempo mínima: um playable de 100 s, sem o pacote Timeline.
        private sealed class LongPlayable : PlayableAsset
        {
            public override double duration => 100;

            public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
            {
                Playable playable = Playable.Create(graph);
                playable.SetDuration(100);
                return playable;
            }
        }

        // Chama o bridge no LateUpdate, como o LateFrameOrchestrator faz.
        private sealed class Driver : MonoBehaviour
        {
            public GameTimeBridge Bridge;
            private void LateUpdate() => Bridge?.Apply();
        }

        private FakeClock _clock;
        private GameTimeBridge _bridge;
        private GameObject _root;
        private Owner _owner;
        private Rate _owned, _loose;
        private ParticleSystem _particles;
        private PlayableDirector _director;
        private LongPlayable _asset;
        private AudioSource _world, _ui;
        private AudioClip _clip;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _clock = new FakeClock();
            _bridge = new GameTimeBridge(_clock);
            _root = new GameObject("TimeBridgeTest");
            _root.AddComponent<Driver>().Bridge = _bridge;

            _owner = new Owner();
            _owned = new Rate();
            _loose = new Rate();
            _bridge.Register(_owned, _owner);
            _bridge.Register(_loose);

            _particles = new GameObject("Particles").AddComponent<ParticleSystem>();
            _particles.transform.SetParent(_root.transform);
            _particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = _particles.main;
            main.duration = 100f;
            main.loop = true;
            _particles.Play();
            _bridge.Register(_particles);

            _asset = ScriptableObject.CreateInstance<LongPlayable>();
            _director = new GameObject("Director").AddComponent<PlayableDirector>();
            _director.transform.SetParent(_root.transform);
            _director.playableAsset = _asset;
            _director.extrapolationMode = DirectorWrapMode.Hold;
            _director.Play();
            _bridge.Register(_director);

            _clip = AudioClip.Create("silence", 44100 * 10, 1, 44100, false);
            _world = _root.AddComponent<AudioSource>();
            _world.clip = _clip;
            _world.loop = true;
            _ui = new GameObject("UiAudio").AddComponent<AudioSource>();
            _ui.transform.SetParent(_root.transform);
            _ui.clip = _clip;
            _ui.loop = true;
            GameTimeBridge.MarkUiAudio(_ui);
            _world.Play();
            _ui.Play();

            for (int i = 0; i < 5; i++) yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            _bridge.Dispose();
            Object.Destroy(_root);
            Object.Destroy(_asset);
            Object.Destroy(_clip);
            yield return null;
        }

        [UnityTest]
        public IEnumerator HalfScale_WritesEveryTarget()
        {
            // Act
            _clock.Scale = 0.5f;
            yield return null;

            // Assert
            Assert.AreEqual(0.25f, _owned.PlayRate, 1e-6f, "Com dono: GameScale × EffectiveSpeed.");
            Assert.AreEqual(0.5f, _loose.PlayRate, 1e-6f, "Solto: só GameScale.");
            Assert.AreEqual(0.5f, _particles.main.simulationSpeed, 1e-6f);
            Assert.AreEqual(0.5, _director.playableGraph.GetRootPlayable(0).GetSpeed(), 1e-6);
            Assert.IsFalse(AudioListener.pause);
        }

        [UnityTest]
        public IEnumerator Pause_StopsAllInSameFrame_UiAudioKeepsPlaying()
        {
            // Act: a pausa entra antes do LateUpdate deste quadro.
            _clock.Scale = 0f;
            yield return null;

            // Assert
            Assert.AreEqual(0f, _owned.PlayRate);
            Assert.AreEqual(0f, _loose.PlayRate);
            Assert.AreEqual(0f, _particles.main.simulationSpeed);
            Assert.AreEqual(0.0, _director.playableGraph.GetRootPlayable(0).GetSpeed());
            Assert.IsTrue(AudioListener.pause);

            float particles = _particles.time;
            double director = _director.time;
            for (int i = 0; i < 10; i++) yield return null;
            Assert.AreEqual(particles, _particles.time, 1e-6f, "Partículas paradas.");
            Assert.AreEqual(director, _director.time, 1e-6, "Timeline parada.");
            Assert.IsTrue(_ui.ignoreListenerPause);
            Assert.IsTrue(_ui.isPlaying, "A fonte de UI segue tocando.");
        }

        // Sem dispositivo de áudio (batchmode), AudioSource.time não anda: o teste fica inconclusivo e vale a
        // execução no Editor. A pausa em si (AudioListener.pause) é afirmada acima em qualquer ambiente.
        [UnityTest]
        public IEnumerator Pause_WorldAudioTimeFrozen_UiAudioTimeAdvances()
        {
            double dsp = AudioSettings.dspTime;
            for (int i = 0; i < 10; i++) yield return null;
            Assume.That(AudioSettings.dspTime > dsp && _ui.time > 0f, "Sem áudio neste ambiente.");

            _clock.Scale = 0f;
            yield return null;
            float world = _world.time;
            float ui = _ui.time;
            for (int i = 0; i < 20; i++) yield return null;

            Assert.AreEqual(world, _world.time, 1e-3f, "Áudio de mundo parado.");
            Assert.Greater(_ui.time, ui, "A fonte de UI avança com o mundo pausado.");
        }

        [UnityTest]
        public IEnumerator Unpause_ResumesWithoutJump()
        {
            // Arrange
            _clock.Scale = 0f;
            for (int i = 0; i < 10; i++) yield return null;
            float particles = _particles.time;
            double director = _director.time;
            float world = _world.time;

            // Act
            _clock.Scale = 1f;
            yield return null;

            // Assert: no primeiro quadro, no máximo um quadro de avanço.
            float frame = Mathf.Max(Time.unscaledDeltaTime, Time.deltaTime) * 1.5f + 1e-3f;
            Assert.That(_particles.time - particles, Is.InRange(0f, frame), "Partículas sem salto.");
            Assert.That(_director.time - director, Is.InRange(0.0, (double)frame), "Timeline sem salto.");
            Assert.That(_world.time - world, Is.InRange(0f, frame + 0.05f), "Áudio de mundo sem salto (folga de um buffer).");
            Assert.IsFalse(AudioListener.pause);
        }

        [UnityTest]
        public IEnumerator OwnerSpeedChange_ReadEveryFrame()
        {
            _owner.Speed = 0.5f;
            yield return null;
            Assert.AreEqual(0.5f, _owned.PlayRate, 1e-6f);

            _owner.Speed = 2f;
            yield return null;

            Assert.AreEqual(2f, _owned.PlayRate, 1e-6f);
        }

        [UnityTest]
        public IEnumerator RegisterDuringPause_BornStopped()
        {
            _clock.Scale = 0f;
            yield return null;

            var late = new Rate();
            _bridge.Register(late);

            Assert.AreEqual(0f, late.PlayRate);
        }

        [UnityTest]
        public IEnumerator DestroyedWithoutUnregister_DoesNotThrow()
        {
            // Arrange
            var effect = new GameObject("Effect").AddComponent<RateBehaviour>();
            var extra = new GameObject("Extra").AddComponent<ParticleSystem>();
            _bridge.Register(effect);
            _bridge.Register(extra);

            // Act
            Object.Destroy(effect.gameObject);
            Object.Destroy(extra.gameObject);
            yield return null;
            _clock.Scale = 0.5f;

            // Assert
            Assert.DoesNotThrow(() => _bridge.Apply());
            Assert.AreEqual(0.5f, _loose.PlayRate, 1e-6f);
        }

        [Test]
        public void Dispose_ReleasesListenerPause()
        {
            _clock.Scale = 0f;
            _bridge.Apply();
            Assert.IsTrue(AudioListener.pause);

            _bridge.Dispose();

            Assert.IsFalse(AudioListener.pause, "O estado global da engine volta ao normal.");
        }
    }
}
