// PROTOTYPE - NOT FOR PRODUCTION
using System.Diagnostics;
using System.Linq;
using Realm.Core.Attributes;
using UnityEngine;

namespace Spike
{
    /// <summary>Medições de custo do bloco 6 que dá para fazer sem os sistemas reais (proxies).</summary>
    public static class CostBenches
    {
        static string Stats(string name, double[] t, string extra = "")
        {
            var w = t.Skip(60).OrderBy(x => x).ToArray();
            return $"{name} {extra}meanMs={w.Average():F4} p50={w[w.Length / 2]:F4} p95={w[(int)(w.Length * 0.95)]:F4} max={w[^1]:F4}\n";
        }

        /// <summary>ADR-008 (2): 20 fichas, 10 trocas de modificador no passo e leitura de todas as chaves por 5 consumidores.</summary>
        public static string Attributes(int sheets, int swaps, int steps)
        {
            var s = new AttributeSheet[sheets];
            for (int i = 0; i < sheets; i++) { s[i] = new AttributeSheet(); for (int k = 0; k < 8; k++) s[i].SetBase(k, 10 + k); for (int m = 0; m < 12; m++) s[i].Swap(m, m & 7, m * 0.25f); }
            var t = new double[steps]; var sw = new Stopwatch(); float sink = 0; long gc0 = System.GC.CollectionCount(0);
            long mono0 = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
            for (int st = 0; st < steps; st++)
            {
                sw.Restart();
                for (int x = 0; x < swaps; x++) s[(st + x) % sheets].Swap(x % 12, (x + st) & 7, (st % 7) * 0.5f);
                for (int i = 0; i < sheets; i++) for (int c = 0; c < 5; c++) for (int k = 0; k < 8; k++) sink += s[i].Read(k);
                t[st] = sw.Elapsed.TotalMilliseconds;
            }
            long monoDelta = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() - mono0;
            return Stats("attributes", t, $"sheets={sheets} swaps={swaps} reads={sheets * 40} gc0Collections={System.GC.CollectionCount(0) - gc0} monoUsedDeltaBytes={monoDelta} sink={sink:F0} ");
        }

        /// <summary>ADR-005 (2), proxy: 10 candidatos (projeção, filtro de cone, pontuação F1/F2 simplificada, linha de visão por raycast) + SphereCast de colisão.</summary>
        public static string Camera(int candidates, int frames)
        {
            var camGo = new GameObject("BenchCam"); var cam = camGo.AddComponent<UnityEngine.Camera>(); cam.fieldOfView = 60; cam.aspect = 16f / 9f;
            var targets = new Vector3[candidates];
            for (int i = 0; i < candidates; i++) targets[i] = new Vector3(Mathf.Cos(i * 0.6f) * (4 + i), 1.2f, Mathf.Sin(i * 0.6f) * (4 + i) + 6);
            var hits = new RaycastHit[4]; int mask = 1 << 6;
            var t = new double[frames]; var sw = new Stopwatch(); int locked = -1;
            Vector3 pivot = new Vector3(0, 1.6f, 0);
            for (int f = 0; f < frames; f++)
            {
                float yaw = f * 0.01f; var desired = pivot + Quaternion.Euler(15, yaw * Mathf.Rad2Deg, 0) * new Vector3(0, 0, -4.5f);
                sw.Restart();
                // colisão da câmera (ADR-005 1: SphereCast contra Environment)
                var dir = desired - pivot; float dist = dir.magnitude; dir /= dist;
                if (Physics.SphereCastNonAlloc(pivot, 0.25f, dir, hits, dist, mask, QueryTriggerInteraction.Ignore) > 0) desired = pivot + dir * Mathf.Max(0.5f, hits[0].distance);
                camGo.transform.SetPositionAndRotation(desired, Quaternion.LookRotation(pivot + Vector3.forward * 3 - desired));
                // trava: projeção e pontuação
                float best = float.MaxValue; int bestI = -1; var fwd = camGo.transform.forward;
                for (int i = 0; i < candidates; i++)
                {
                    var vp = cam.WorldToViewportPoint(targets[i]);
                    if (vp.z <= 0 || vp.x < 0 || vp.x > 1 || vp.y < 0 || vp.y > 1) continue;
                    var to = targets[i] - desired; float d = to.magnitude; float ang = Vector3.Angle(fwd, to);
                    if (Physics.Raycast(desired, to / d, d, mask, QueryTriggerInteraction.Ignore)) continue;
                    float score = ang * 1.0f + d * 0.5f + Mathf.Abs(vp.x - 0.5f) * 10f; if (score < best) { best = score; bestI = i; }
                }
                locked = bestI;
                t[f] = sw.Elapsed.TotalMilliseconds;
            }
            Object.Destroy(camGo);
            return Stats("camera", t, $"candidates={candidates} lastLocked={locked} ");
        }

        /// <summary>ADR-006 (4), proxy: só a parcela do buffer DSP na latência (o dispositivo e o driver ficam de fora).</summary>
        public static string Audio()
        {
            AudioSettings.GetDSPBufferSize(out int len0, out int num0); var c0 = AudioSettings.GetConfiguration();
            var cfg = c0; cfg.dspBufferSize = 256; bool ok = AudioSettings.Reset(cfg);
            AudioSettings.GetDSPBufferSize(out int len1, out int num1); var c1 = AudioSettings.GetConfiguration();
            double ms0 = 1000.0 * len0 * num0 / c0.sampleRate, ms1 = 1000.0 * len1 * num1 / c1.sampleRate;
            return $"audio default buffer={len0}x{num0} sampleRate={c0.sampleRate} dspLatencyMs={ms0:F2}; bestLatency(256) reset={ok} buffer={len1}x{num1} sampleRate={c1.sampleRate} dspLatencyMs={ms1:F2} outputSampleRate={AudioSettings.outputSampleRate}\n";
        }
    }
}
