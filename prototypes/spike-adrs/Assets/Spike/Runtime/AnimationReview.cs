// PROTOTYPE - NOT FOR PRODUCTION
using System.Diagnostics;
using System.Linq;
using UnityEngine;

namespace Spike
{
    /// <summary>
    /// Cena de revisão do ADR-002 (Assets/Scenes/AnimationReview.unity). Quatro manequins lado a lado, em laço:
    /// 1 mistura de 3 slots (ordem no meio da mistura congela A+B), 2 controle com troca seca (deve estalar),
    /// 3 tranco aditivo sobre a guarda a cada 1,5 s, 4 Pose() pulado de 1,0 a 2,0 s (fica parado) e retomado no tempo atual.
    /// Teclas: Espaço pausa, ←/→ meia/dupla velocidade, R reinicia, I liga/desliga IK de pés.
    /// </summary>
    public sealed class AnimationReview : MonoBehaviour
    {
        [SerializeField] GameObject _model;
        [SerializeField] AnimationClip _twoHand, _step, _combo, _comboAdditive;
        [SerializeField] float _fade = 0.12f, _tB = 0.8f, _tC = 0.86f, _loop = 3.2f;
        readonly ActionGraphRig[] _rigs = new ActionGraphRig[4];
        readonly string[] _labels = { "1 mistura 3 slots (ADR-002)", "2 controle: troca seca", "3 tranco aditivo na guarda", "4 Pose() pulado 1,0-2,0 s" };
        double _t; float _speed = 1f; bool _paused, _ik = true;

        void Start()
        {
            for (int i = 0; i < 4; i++)
            {
                var go = Instantiate(_model, new Vector3((i - 1.5f) * 1.6f, 0, 0), Quaternion.Euler(0, 180, 0));
                go.name = _labels[i];
                _rigs[i] = new ActionGraphRig(go.GetComponent<Animator>(), "Review" + i);
                _rigs[i].SetFootIk(1f);
            }
        }

        void Update()
        {
            if (Input_Pressed(KeyCode.Space)) _paused = !_paused;
            if (Input_Pressed(KeyCode.LeftArrow)) _speed = Mathf.Max(0.125f, _speed * 0.5f);
            if (Input_Pressed(KeyCode.RightArrow)) _speed = Mathf.Min(2f, _speed * 2f);
            if (Input_Pressed(KeyCode.R)) _t = 0;
            if (Input_Pressed(KeyCode.I)) { _ik = !_ik; foreach (var r in _rigs) r.SetFootIk(_ik ? 1f : 0f); }
            if (!_paused) _t += Time.deltaTime * _speed;
            double t = _t % _loop;
            ComboScript.Apply(_rigs[0], _twoHand, _step, _combo, t, _tB, _tC, _fade, false); _rigs[0].Pose();
            ComboScript.Apply(_rigs[1], _twoHand, _step, _combo, t, _tB, _tC, _fade, true); _rigs[1].Pose();
            double ta = t % 1.5;
            _rigs[2].SetSlot(ActionGraphRig.Entering, _combo, 0, 1f); _rigs[2].SetAdditive(_comboAdditive, ta, ta < _comboAdditive.length ? 1f : 0f); _rigs[2].Pose();
            ComboScript.Apply(_rigs[3], _twoHand, _step, _combo, t, _tB, _tC, _fade, false);
            if (t < 1.0 || t >= 2.0) _rigs[3].Pose();
        }

        static bool Input_Pressed(KeyCode k)
        {
            var kb = UnityEngine.InputSystem.Keyboard.current; if (kb == null) return false;
            switch (k)
            {
                case KeyCode.Space: return kb.spaceKey.wasPressedThisFrame;
                case KeyCode.LeftArrow: return kb.leftArrowKey.wasPressedThisFrame;
                case KeyCode.RightArrow: return kb.rightArrowKey.wasPressedThisFrame;
                case KeyCode.R: return kb.rKey.wasPressedThisFrame;
                case KeyCode.I: return kb.iKey.wasPressedThisFrame;
            }
            return false;
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 900, 22), $"t={_t % _loop:F2}s velocidade={_speed}x {(_paused ? "PAUSADO" : "")} IK={(_ik ? "on" : "off")}  |  ordem B em {_tB}s, ordem C em {_tC}s (no meio da mistura), fade {_fade}s");
            for (int i = 0; i < 4; i++) GUI.Label(new Rect(10, 34 + i * 20, 600, 20), _labels[i] + (i == 0 ? "  (esquerda)" : i == 3 ? "  (direita)" : ""));
        }

        void OnDestroy() { foreach (var r in _rigs) r?.Dispose(); }
    }

    /// <summary>Custo de Pose() por ator (ADR-002 3) no player: mistura em curso + aditiva + IK de pés ligado.</summary>
    public static class AnimationBench
    {
        public static string Run(GameObject model, AnimationClip a, AnimationClip b, AnimationClip c, AnimationClip add, int actors, int frames)
        {
            var rigs = new ActionGraphRig[actors]; var gos = new GameObject[actors];
            for (int i = 0; i < actors; i++)
            {
                gos[i] = Object.Instantiate(model, new Vector3(i * 2f, 0, 20), Quaternion.identity);
                rigs[i] = new ActionGraphRig(gos[i].GetComponent<Animator>(), "Bench" + i); rigs[i].SetFootIk(1f);
            }
            var times = new double[frames]; var sw = new Stopwatch();
            for (int f = 0; f < frames; f++)
            {
                double t = (f / 60.0) % 3.2;
                for (int i = 0; i < actors; i++)
                {
                    double ti = (t + i * 0.13) % 3.2;
                    ComboScript.Apply(rigs[i], a, b, c, ti, 0.8, 0.86, 0.12, false);
                    rigs[i].SetAdditive(add, ti % 1.5, (ti % 1.5) < add.length ? 1f : 0f);
                }
                sw.Restart();
                for (int i = 0; i < actors; i++) rigs[i].Pose();
                times[f] = sw.Elapsed.TotalMilliseconds / actors;
            }
            for (int i = 0; i < actors; i++) { rigs[i].Dispose(); Object.Destroy(gos[i]); }
            var w = times.Skip(60).OrderBy(x => x).ToArray();
            return $"anim actors={actors} frames={frames} perActorMeanMs={w.Average():F4} p50={w[w.Length / 2]:F4} p95={w[(int)(w.Length * 0.95)]:F4} max={w[^1]:F4}\n";
        }
    }
}
