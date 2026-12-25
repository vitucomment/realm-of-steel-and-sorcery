// PROTOTYPE - NOT FOR PRODUCTION
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Spike.Presentation
{
    /// <summary>
    /// ADR-016 spike, player com GPU. Cena A (Adr016): V1, V4, V6, V8, V9, V12. Cena B (Adr016Apv): V2s.
    /// Escreve em -spikeOut (texto) e PNGs ao lado. Níveis de qualidade: 0 Alto (GRD, APV), 1 SemGRD, 2 SemAPV, 3 SCGI.
    /// </summary>
    public sealed class Adr016Probe : MonoBehaviour
    {
        public const uint Engaged = 1u << 1, Protected = 1u << 2, ReturnShrine = 1u << 3, Other = 1u << 5;
        public bool apvScene;
        public Renderer[] cubes;
        public Renderer[] glyphs;
        public Color[] glyphColors;
        public string[] glyphNames;
        public Renderer glyphRot, ctlRot, ctlAmber, protA, protB, protC, occluder;
        public SkinnedMeshRenderer smrA, smrB;
        public Renderer capsule;
        public Color amber;

        static readonly StringBuilder Sb = new StringBuilder();
        readonly List<(string n, ProfilerRecorder r)> _recs = new List<(string, ProfilerRecorder)>();
        Camera _cam;

        static string OutPath => Environment.GetCommandLineArgs().SkipWhile(x => x != "-spikeOut").Skip(1).FirstOrDefault() ?? (Application.persistentDataPath + "/adr016.txt");
        static void L(string s) { Sb.AppendLine(s); File.WriteAllText(OutPath, Sb.ToString()); }

        IEnumerator Start()
        {
            _cam = Camera.main;
            if (!apvScene) QualitySettings.SetQualityLevel(0, true);
            for (int i = 0; i < 60; i++) yield return null;
            if (apvScene) { yield return Apv(); Finish(); yield break; }
            L($"unity={Application.unityVersion} dev={Debug.isDebugBuild} gfx={SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName} screen={Screen.width}x{Screen.height} colorSpace={QualitySettings.activeColorSpace} quality={QualitySettings.GetQualityLevel()}:{QualitySettings.names[QualitySettings.GetQualityLevel()]} pipeline={GraphicsSettings.currentRenderPipeline?.name} hdr={_cam.allowHDR}");
            StartRecorders();
            var acd = _cam.GetUniversalAdditionalCameraData();

            // S0: rampa de brilho no início do player (diagnóstico)
            acd.antialiasing = AntialiasingMode.None;
            for (int k = 0; k < 4; k++)
            {
                yield return Capture($"a0_ramp{k}", tex => L($"RAMP t={Time.realtimeSinceStartup:F2}s frame={Time.frameCount} glifoVermelho={Rgb(Px(tex, glyphs[0]))} {Hsv(Px(tex, glyphs[0]))} parede={Rgb(Px(tex, occluder, 0.85f))}"));
                for (int i = 0; i < 60; i++) yield return null;
            }
            // S1: Alto, sem AA
            for (int i = 0; i < 30; i++) yield return null;
            Counters("S1_Q0_GRD");
            yield return Capture("a1_q0_noaa", tex =>
            {
                for (int i = 0; i < glyphs.Length; i++) L($"V9 glyph {glyphNames[i]} alvo={Hsv(glyphColors[i])} medido={Hsv(Px(tex, glyphs[i]))} rgb={Rgb(Px(tex, glyphs[i]))}");
                L($"V9 controleOpacoAmbar (passa pelo pos) alvo={Hsv(amber)} medido={Hsv(Px(tex, ctlAmber))}");
                L($"V8 protA(frente) medido={Hsv(Px(tex, protA))} | protB(frente) medido={Hsv(Px(tex, protB))} | protC(atras do oclusor) medido={Hsv(Px(tex, protC))} oclusor={Hsv(Px(tex, occluder, 0.85f))}");
                L($"V8 zfight protA {Uniform(tex, protA, amber)} | protB {Uniform(tex, protB, amber)}");
                L($"V12 rim smrA={Hsv(Px(tex, smrA, 0.62f))} smrB={Hsv(Px(tex, smrB, 0.62f))} (magenta = desenhado pela lista filtrada)");
                L($"V6 semAA glifoPosPos {Edges(tex, glyphRot)} | controleOpaco {Edges(tex, ctlRot)}");
            });
            foreach (var f in LayerRedrawFeature.Instances.Values) L($"feature {f.name} records={f.recordCount} {f.lastInfo}");

            // S2: SMAA alto
            acd.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing; acd.antialiasingQuality = AntialiasingQuality.High;
            for (int i = 0; i < 30; i++) yield return null;
            yield return Capture("a2_q0_smaa", tex =>
            {
                L($"V6 SMAA glifoPosPos {Edges(tex, glyphRot)} | controleOpaco {Edges(tex, ctlRot)}");
                L($"V6 SMAA cor do glifo vermelho alvo={Hsv(glyphColors[0])} medido={Hsv(Px(tex, glyphs[0]))} glifoGirado={Hsv(Px(tex, glyphRot))}");
                L($"V8/V9 SMAA protA={Hsv(Px(tex, protA))}");
            });
            acd.antialiasing = AntialiasingMode.None;

            // S3: filtro do passe protegido troca para ReturnShrine
            if (LayerRedrawFeature.Instances.TryGetValue("Protected", out var prot))
            {
                prot.renderingLayerMask = ReturnShrine;
                for (int i = 0; i < 10; i++) yield return null;
                yield return Capture("a3_q0_returnshrine", tex => L($"V8 filtro=ReturnShrine protA(so Protected)={Hsv(Px(tex, protA))} protB(Protected+ReturnShrine)={Hsv(Px(tex, protB))}"));
                prot.renderingLayerMask = Protected;
            }
            else L("V8 ERRO: feature Protected não registrada");

            // V12: Volume com peso 0, para o recorte magenta (antes do pós) não ser dessaturado
            var vol = FindAnyObjectByType<Volume>(); vol.weight = 0f;
            for (int i = 0; i < 10; i++) yield return null;
            yield return Capture("a3b_q0_rim_semvolume", tex => L($"V12 antes da troca (Volume peso 0) rim smrA={Rgb(Px(tex, smrA, 0.62f))} {Hsv(Px(tex, smrA, 0.62f))} smrB={Rgb(Px(tex, smrB, 0.62f))} {Hsv(Px(tex, smrB, 0.62f))}"));
            // S4: V12 troca de renderingLayerMask em tempo de jogo
            smrA.renderingLayerMask &= ~Engaged; smrB.renderingLayerMask |= Engaged;
            for (int i = 0; i < cubes.Length / 2; i++) cubes[i].renderingLayerMask |= Other;
            for (int i = 0; i < 10; i++) yield return null;
            Counters("S4_Q0_layerSwap");
            yield return Capture("a4_q0_layerswap", tex => L($"V12 apos troca rim smrA={Rgb(Px(tex, smrA, 0.62f))} {Hsv(Px(tex, smrA, 0.62f))} smrB={Rgb(Px(tex, smrB, 0.62f))} {Hsv(Px(tex, smrB, 0.62f))}"));

            // S5: MaterialPropertyBlock
            var mpb = new MaterialPropertyBlock(); mpb.SetColor("_BaseColor", new Color(0.9f, 0.9f, 0.9f, 1));
            for (int i = 0; i < cubes.Length / 2; i++) cubes[i].SetPropertyBlock(mpb);
            smrA.SetPropertyBlock(mpb); smrB.SetPropertyBlock(mpb);
            for (int i = 0; i < 10; i++) yield return null;
            Counters("S5_Q0_mpb250+smr");
            yield return Capture("a5_q0_mpb", tex => L($"V12 com MPB rim smrB={Hsv(Px(tex, smrB, 0.62f))}"));
            for (int i = 0; i < cubes.Length / 2; i++) cubes[i].SetPropertyBlock(null);
            smrA.SetPropertyBlock(null); smrB.SetPropertyBlock(null);
            for (int i = 0; i < 10; i++) yield return null;
            Counters("S5b_Q0_mpbRemovido");
            // SMR só com MPB (cubos limpos) para isolar
            smrA.SetPropertyBlock(mpb); smrB.SetPropertyBlock(mpb);
            for (int i = 0; i < 10; i++) yield return null;
            Counters("S5c_Q0_mpbSoSmr");
            yield return Capture("a5c_q0_mpbsosmr", tex => L($"V12 MPB so nos SMR rim smrB={Rgb(Px(tex, smrB, 0.62f))} {Hsv(Px(tex, smrB, 0.62f))}"));
            smrA.SetPropertyBlock(null); smrB.SetPropertyBlock(null);
            vol.weight = 1f;
            Samplers("Q0");

            // S6: sem GRD
            QualitySettings.SetQualityLevel(1, true);
            for (int i = 0; i < 40; i++) yield return null;
            L($"quality={QualitySettings.GetQualityLevel()} pipeline={GraphicsSettings.currentRenderPipeline?.name}");
            Counters("S6_Q1_semGRD");
            yield return Capture("a6_q1_semgrd", tex => L($"V8 semGRD protA={Hsv(Px(tex, protA))} protC={Hsv(Px(tex, protC))}"));

            // S7: controle positivo do Surface Cache GI
            QualitySettings.SetQualityLevel(3, true);
            for (int i = 0; i < 60; i++) yield return null;
            L($"quality={QualitySettings.GetQualityLevel()} pipeline={GraphicsSettings.currentRenderPipeline?.name}");
            Samplers("Q3_SCGI");
            yield return Capture("a7_q3_scgi", tex => L($"V4 SCGI parede={Hsv(Px(tex, occluder, 0.85f))}"));
            QualitySettings.SetQualityLevel(0, true);
            for (int i = 0; i < 40; i++) yield return null;
            Samplers("Q0_volta");
            for (int i = 0; i < 5; i++) yield return null;

            L("--- cena APV ---");
            SceneManager.LoadScene("Adr016Apv");
        }

        IEnumerator Apv()
        {
            for (int q = 0; q <= 2; q += 2)
            {
                QualitySettings.SetQualityLevel(q, true);
                for (int i = 0; i < 60; i++) yield return null;
                var prv = ProbeReferenceVolume.instance;
                L($"V2s quality={q}:{QualitySettings.names[q]} pipeline={GraphicsSettings.currentRenderPipeline?.name} apvInit={prv.isInitialized} bakingSet={prv.currentBakingSet?.name} vram={prv.GetVideoMemoryCost()}");
                yield return Capture($"b_q{q}", tex => L($"V2s q={q} capsula={Rgb(Px(tex, capsule, 0.5f))} {Hsv(Px(tex, capsule, 0.5f))} smr={Rgb(Px(tex, smrA, 0.62f))} {Hsv(Px(tex, smrA, 0.62f))}"));
            }
        }

        void Finish() { L("DONE"); Application.Quit(0); }

        // ---------- medição ----------
        IEnumerator Capture(string tag, Action<Texture2D> measure)
        {
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(OutPath), tag + ".png"), tex.EncodeToPNG());
            try { measure(tex); } catch (Exception e) { L("ERRO medida " + tag + ": " + e); }
            L($"png {tag}.png {tex.width}x{tex.height}");
            Destroy(tex);
        }

        Vector2 Screen01(Renderer r, float heightFrac = 0.5f)
        {
            var b = r.bounds; var p = new Vector3(b.center.x, b.min.y + b.size.y * heightFrac, b.min.z);
            var v = _cam.WorldToViewportPoint(p); return new Vector2(v.x, v.y);
        }
        Color Px(Texture2D t, Renderer r, float h = 0.5f)
        {
            var v = Screen01(r, h); int cx = (int)(v.x * t.width), cy = (int)(v.y * t.height); Color s = default; int n = 0;
            for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { s += t.GetPixel(cx + x, cy + y); n++; }
            return s / n;
        }
        RectInt ScreenRect(Texture2D t, Renderer r)
        {
            var b = r.bounds; float x0 = 1, y0 = 1, x1 = 0, y1 = 0;
            for (int i = 0; i < 8; i++)
            {
                var c = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
                var v = _cam.WorldToViewportPoint(c); x0 = Mathf.Min(x0, v.x); y0 = Mathf.Min(y0, v.y); x1 = Mathf.Max(x1, v.x); y1 = Mathf.Max(y1, v.y);
            }
            return new RectInt((int)(x0 * t.width), (int)(y0 * t.height), (int)((x1 - x0) * t.width), (int)((y1 - y0) * t.height));
        }
        // Fração dos pixels do centro da face (60%) dentro de 0,06 da cor validada: z-fighting aparece como manchas.
        string Uniform(Texture2D t, Renderer r, Color target)
        {
            var rc = ScreenRect(t, r); int n = 0, ok = 0; float minV = 9, maxV = 0;
            for (int y = rc.y + rc.height / 5; y < rc.yMax - rc.height / 5; y++)
                for (int x = rc.x + rc.width / 5; x < rc.xMax - rc.width / 5; x++)
                {
                    var c = t.GetPixel(x, y); n++; if (Dist(c, target) < 0.06f) ok++;
                    Color.RGBToHSV(c, out _, out _, out var v); minV = Mathf.Min(minV, v); maxV = Mathf.Max(maxV, v);
                }
            return $"pixels={n} naCor={ok} ({(n > 0 ? 100f * ok / n : 0):F1}%) Vmin={minV:F3} Vmax={maxV:F3}";
        }
        // Na caixa do quad girado: pixels cuja cor não é nem a do quad nem a do fundo (borda suavizada).
        string Edges(Texture2D t, Renderer r)
        {
            var rc = ScreenRect(t, r); rc.x -= 4; rc.y -= 4; rc.width += 8; rc.height += 8;
            var bg = t.GetPixel(rc.x, rc.y); var fg = Px(t, r);
            int inter = 0, f = 0, g = 0;
            for (int y = rc.y; y < rc.yMax; y++) for (int x = rc.x; x < rc.xMax; x++)
                {
                    var c = t.GetPixel(x, y);
                    if (Dist(c, fg) < 0.03f) f++; else if (Dist(c, bg) < 0.03f) g++; else inter++;
                }
            return $"caixa={rc.width}x{rc.height} frente={f} fundo={g} intermediarios={inter} fg={Rgb(fg)} bg={Rgb(bg)}";
        }
        static float Dist(Color a, Color b) => Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Max(Mathf.Abs(a.g - b.g), Mathf.Abs(a.b - b.b)));
        static string Hsv(Color c) { Color.RGBToHSV(c, out var h, out var s, out var v); return $"H{h * 360:F1} S{s * 100:F1} V{v * 100:F1}"; }
        static string Rgb(Color c) => $"({c.r:F3},{c.g:F3},{c.b:F3})";

        // ---------- contadores ----------
        void StartRecorders()
        {
            var hs = new List<ProfilerRecorderHandle>(); ProfilerRecorderHandle.GetAvailable(hs);
            foreach (var h in hs)
            {
                var d = ProfilerRecorderHandle.GetDescription(h);
                bool render = d.Category == ProfilerCategory.Render && (d.Name.Contains("Count") || d.Name.Contains("Batch") || d.Name.Contains("SRP"));
                bool grd = d.Category.Name == "GPU Resident Drawer";
                if (render || grd) _recs.Add(($"{d.Category.Name}/{d.Name}", ProfilerRecorder.StartNew(d.Category, d.Name)));
            }
            L($"recorders={_recs.Count}");
        }
        void Counters(string tag)
        {
            var sb = new StringBuilder($"COUNTERS {tag}:");
            foreach (var (n, r) in _recs.OrderBy(x => x.n)) if (r.Valid && r.LastValue != 0) sb.Append($" [{n}={r.LastValue}]");
            L(sb.ToString());
        }
        void Samplers(string tag)
        {
            var names = new List<string>(); Sampler.GetNames(names);
            string[] keys = { "Surface Cache", "SurfaceCache", "SMAA", "Smaa", "Spike_", "Uber", "FinalPost", "Final Blit", "GTAO", "SSAO", "Bloom" };
            var hit = names.Where(n => keys.Any(k => n.Contains(k))).Distinct().OrderBy(n => n).ToList();
            var sb = new StringBuilder($"SAMPLERS {tag} (total={names.Count}):");
            foreach (var n in hit)
            {
                var rec = Recorder.Get(n); rec.enabled = true;
                sb.Append($" [{n}]");
            }
            L(sb.ToString());
            StartCoroutine(SamplerCounts(tag, hit));
        }
        IEnumerator SamplerCounts(string tag, List<string> hit)
        {
            yield return null; yield return null;
            var sb = new StringBuilder($"SAMPLERCOUNTS {tag}:");
            foreach (var n in hit) { var rec = Recorder.Get(n); sb.Append($" [{n}: blocks={rec.sampleBlockCount} gpuNs={rec.gpuElapsedNanoseconds}]"); }
            L(sb.ToString());
        }
    }
}
