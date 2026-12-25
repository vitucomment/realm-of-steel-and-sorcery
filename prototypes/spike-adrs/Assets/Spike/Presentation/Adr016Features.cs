// PROTOTYPE - NOT FOR PRODUCTION
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Spike.Presentation
{
    /// <summary>
    /// ADR-016 spike: redesenha, pelo Render Graph, os renderizadores filtrados por camada de renderização
    /// (e camada de GameObject), com material de substituição opcional e teste de profundidade configurável.
    /// Serve como ProtectedEmissivePass (AfterRenderingPostProcessing, ZTest LEqual), SignalRenderer/glifo
    /// (AfterRenderingPostProcessing, ZTest Always) e EngagedRimPass (AfterRenderingOpaques).
    /// </summary>
    public sealed class LayerRedrawFeature : ScriptableRendererFeature
    {
        public static readonly Dictionary<string, LayerRedrawFeature> Instances = new Dictionary<string, LayerRedrawFeature>();

        public RenderPassEvent passEvent = RenderPassEvent.AfterRenderingPostProcessing;
        public uint renderingLayerMask = 1u << 2;
        public LayerMask layerMask = ~0;
        public Material overrideMaterial;
        public bool useDepth = true;
        public CompareFunction zTest = CompareFunction.LessEqual;

        // Diagnóstico do último quadro (lido pela sonda)
        public string lastInfo = "";
        public int recordCount;

        RedrawPass _pass;

        public override void Create()
        {
            _pass = new RedrawPass(this) { renderPassEvent = passEvent };
            Instances[name] = this;
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (renderingData.cameraData.cameraType != CameraType.Game) return;
            _pass.renderPassEvent = passEvent;
            renderer.EnqueuePass(_pass);
        }

        sealed class RedrawPass : ScriptableRenderPass
        {
            readonly LayerRedrawFeature _f;
            static readonly List<ShaderTagId> s_Tags = new List<ShaderTagId> { new ShaderTagId("UniversalForward"), new ShaderTagId("UniversalForwardOnly"), new ShaderTagId("SRPDefaultUnlit") };
            sealed class PassData { public RendererListHandle list; }
            public RedrawPass(LayerRedrawFeature f) { _f = f; }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                var res = frameData.Get<UniversalResourceData>();
                var rd = frameData.Get<UniversalRenderingData>();
                var cam = frameData.Get<UniversalCameraData>();
                var ld = frameData.Get<UniversalLightData>();
                var ds = RenderingUtils.CreateDrawingSettings(s_Tags, rd, cam, ld, SortingCriteria.CommonOpaque);
                if (_f.overrideMaterial != null) { ds.overrideMaterial = _f.overrideMaterial; ds.overrideMaterialPassIndex = 0; }
                var fs = new FilteringSettings(RenderQueueRange.all, _f.layerMask, _f.renderingLayerMask);
                var rsb = new RenderStateBlock(RenderStateMask.Depth) { depthState = new DepthState(false, _f.zTest) };
                var tagValues = new NativeArray<ShaderTagId>(new[] { ShaderTagId.none }, Allocator.Temp);
                var blocks = new NativeArray<RenderStateBlock>(new[] { rsb }, Allocator.Temp);
                var p = new RendererListParams(rd.cullResults, ds, fs) { tagValues = tagValues, stateBlocks = blocks, isPassTagName = false };

                using (var b = renderGraph.AddRasterRenderPass<PassData>("Spike_" + _f.name, out var pd))
                {
                    pd.list = renderGraph.CreateRendererList(p);
                    b.UseRendererList(pd.list);
                    b.SetRenderAttachment(res.activeColorTexture, 0);
                    var cdesc = renderGraph.GetTextureDesc(res.activeColorTexture);
                    string dinfo = "none";
                    if (_f.useDepth)
                    {
                        b.SetRenderAttachmentDepth(res.activeDepthTexture, AccessFlags.Read);
                        var dd = renderGraph.GetTextureDesc(res.activeDepthTexture);
                        dinfo = $"{dd.name} {dd.width}x{dd.height} fmt={dd.depthBufferBits}/{dd.format} msaa={dd.msaaSamples}";
                    }
                    b.AllowPassCulling(false);
                    b.SetRenderFunc((PassData d, RasterGraphContext c) => c.cmd.DrawRendererList(d.list));
                    _f.recordCount++;
                    _f.lastInfo = $"event={renderPassEvent} color={cdesc.name} {cdesc.width}x{cdesc.height} fmt={cdesc.format} msaa={cdesc.msaaSamples} depth={dinfo} isBackBuffer={res.isActiveTargetBackBuffer} camTarget={cam.cameraTargetDescriptor.width}x{cam.cameraTargetDescriptor.height} renderScale={cam.renderScale}";
                }
                // Temp: liberados no fim do quadro (o Render Graph cria a lista depois do Record, como RenderingUtils faz)
            }
        }
    }
}
