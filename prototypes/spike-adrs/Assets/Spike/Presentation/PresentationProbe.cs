// PROTOTYPE - NOT FOR PRODUCTION
using System;
using System.Collections;
using System.Linq;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;
using UnityEngine.VFX;

namespace Spike.Presentation
{
    /// <summary>
    /// Player com GPU (janela): ADR-006 (3) glifo sob o HUD e sem pós, (1) playRate congela/retoma, (2) Reinit/Play sem alocação,
    /// ADR-004 (2) manifesto com AssetReferenceT não carrega o clipe. Escreve em -spikeOut e sai.
    /// </summary>
    public sealed class PresentationProbe : MonoBehaviour
    {
        [SerializeField] PanelSettings _panel;
        [SerializeField] VisualEffectAsset _vfx;
        readonly StringBuilder _sb = new StringBuilder();

        IEnumerator Start()
        {
            _sb.AppendLine($"unity={Application.unityVersion} dev={Debug.isDebugBuild} gfx={SystemInfo.graphicsDeviceType} {SystemInfo.graphicsDeviceName} screen={Screen.width}x{Screen.height} pipeline={UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline?.GetType().Name}");
            // HUD UI Toolkit: metade esquerda azul
            var doc = GetComponent<UIDocument>(); if (doc == null) { doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = _panel; }
            yield return null;
            var hud = new VisualElement(); hud.style.position = Position.Absolute; hud.style.left = 0; hud.style.top = 0; hud.style.width = Length.Percent(50); hud.style.height = Length.Percent(100); hud.style.backgroundColor = new Color(0, 0, 1, 1);
            doc.rootVisualElement.Add(hud);
            for (int i = 0; i < 30; i++) yield return null;
            yield return new WaitForEndOfFrame();
            var tex = ScreenCapture.CaptureScreenshotAsTexture();
            Color Px(float x, float y) => tex.GetPixel((int)(x * tex.width), (int)(y * tex.height));
            Color hudOverGlyph = Px(0.35f, 0.5f), glyphOnly = Px(0.65f, 0.5f), geometryPost = Px(0.88f, 0.5f), hudOnly = Px(0.1f, 0.5f);
            bool blue(Color c) => c.b > 3f * Mathf.Max(c.r, c.g); bool red(Color c) => c.r > 3f * Mathf.Max(c.g, c.b); bool gray(Color c) => Mathf.Abs(c.r - c.g) < 0.05f && Mathf.Abs(c.g - c.b) < 0.05f && c.r > 0.02f;
            _sb.AppendLine($"hudPanel={(doc.rootVisualElement?.panel != null)} hudBound={hud.worldBound} docPanelSettings={(doc.panelSettings != null)}");
            ScreenCapture.CaptureScreenshot(Out() + ".file.png");
            _sb.AppendLine($"glyph capture={tex.width}x{tex.height} hudOverGlyph={hudOverGlyph} glyphOnly={glyphOnly} geometryPost={geometryPost} hudOnly={hudOnly} => HUDacima={blue(hudOverGlyph)} glifoSemPos={red(glyphOnly)} posNaGeometria={gray(geometryPost)}");
            System.IO.File.WriteAllBytes(Out() + ".png", tex.EncodeToPNG());
            hud.RemoveFromHierarchy();

            // ADR-006 (1): playRate congela e retoma
            var pos = Camera.main.transform.position + Camera.main.transform.forward * 4f;
            VisualEffect Make(Vector3 p) { var g = new GameObject("VFX"); g.transform.position = p; var v = g.AddComponent<VisualEffect>(); v.visualEffectAsset = _vfx; v.Play(); return v; }
            var vfx = Make(pos); var ctl = Make(pos + Vector3.right * 1.5f);
            yield return new WaitForSeconds(1.5f);
            int n0 = vfx.aliveParticleCount, c0 = ctl.aliveParticleCount;
            vfx.Stop(); vfx.playRate = 0f; ctl.Stop(); // os dois param de emitir; só o primeiro congela
            yield return new WaitForSeconds(1.8f); int nf = vfx.aliveParticleCount, cf = ctl.aliveParticleCount;
            vfx.playRate = 1f; yield return new WaitForSeconds(0.2f); int nr1 = vfx.aliveParticleCount;
            yield return new WaitForSeconds(3.0f); int nr2 = vfx.aliveParticleCount;
            _sb.AppendLine($"vfxFreeze asset={_vfx?.name} vivasAntes={n0} congelado+Stop(1,8s)={nf} retomado(+0,2s)={nr1} retomado(+3,2s)={nr2} | controle Stop sem congelar: antes={c0} apos1,8s={cf}");
            Destroy(ctl.gameObject); vfx.Play();
            // ADR-006 (2): Reinit/Play do pool sem alocação (ProfilerRecorder "GC Allocated In Frame")
            using (var rec = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame"))
            {
                vfx.Reinit(); vfx.Play(); yield return null; yield return null; // aquecimento
                yield return null; long baseline = rec.LastValue;
                for (int i = 0; i < 100; i++) { vfx.Reinit(); vfx.Play(); }
                yield return null; long withPool = rec.LastValue;
                yield return null; long after = rec.LastValue;
                _sb.AppendLine($"vfxPool recorderValid={rec.Valid} gcAllocQuadroBase={baseline} gcAllocQuadroCom100ReinitPlay={withPool} quadroSeguinte={after}");
            }

            // ADR-004 (2): manifesto não carrega o clipe
            bool Loaded() => Resources.FindObjectsOfTypeAll<AnimationClip>().Any(c => c.name == "Combo");
            bool before = Loaded();
            var init = Addressables.InitializeAsync(); init.WaitForCompletion();
            var h = Addressables.LoadAssetAsync<ClipManifest>("manifest"); var manifest = h.WaitForCompletion();
            bool afterManifest = Loaded();
            var ch = manifest.clip.LoadAssetAsync<AnimationClip>(); var clip = ch.WaitForCompletion();
            bool afterRef = Loaded();
            _sb.AppendLine($"addressables manifest={(manifest != null)} clipCarregadoAntes={before} aposManifesto={afterManifest} aposLoadDaReferencia={afterRef} clip={clip?.name} len={clip?.length:F3}");
            manifest.clip.ReleaseAsset(); Addressables.Release(h);

            System.IO.File.WriteAllText(Out(), _sb.ToString());
            Debug.Log("SPIKE_PRESENTATION\n" + _sb);
            Application.Quit(0);
        }

        static string Out() => Environment.GetCommandLineArgs().SkipWhile(x => x != "-spikeOut").Skip(1).FirstOrDefault() ?? (Application.persistentDataPath + "/spike-presentation.txt");
    }
}
