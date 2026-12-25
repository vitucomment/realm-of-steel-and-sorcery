// PROTOTYPE - NOT FOR PRODUCTION
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
namespace Spike.Presentation
{
    /// <summary>ADR-006 (3): "glifo" (retângulo sólido) desenhado em AfterRenderingPostProcessing pelo Render Graph.</summary>
    public sealed class GlyphFeature : ScriptableRendererFeature
    {
        public Color color = Color.red;
        public Rect normalizedRect = new Rect(0.25f, 0.25f, 0.5f, 0.5f);
        GlyphPass _pass;
        public override void Create() { _pass = new GlyphPass { renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing }; }
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (renderingData.cameraData.cameraType != CameraType.Game) return;
            _pass.Color = color; _pass.Rect = normalizedRect; renderer.EnqueuePass(_pass);
        }
        sealed class GlyphPass : ScriptableRenderPass
        {
            public Color Color; public Rect Rect;
            sealed class PassData { public Color c; public Rect px; }
            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                var res = frameData.Get<UniversalResourceData>(); var cam = frameData.Get<UniversalCameraData>();
                var d = cam.cameraTargetDescriptor;
                using (var b = renderGraph.AddRasterRenderPass<PassData>("SpikeGlyph", out var pd))
                {
                    pd.c = Color; pd.px = new Rect(Rect.x * d.width, Rect.y * d.height, Rect.width * d.width, Rect.height * d.height);
                    b.SetRenderAttachment(res.activeColorTexture, 0);
                    b.AllowPassCulling(false);
                    b.SetRenderFunc((PassData p, RasterGraphContext ctx) => { ctx.cmd.SetViewport(p.px); ctx.cmd.ClearRenderTarget(false, true, p.c); });
                }
            }
        }
    }
}
