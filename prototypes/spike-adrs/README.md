<!-- PROTOTYPE - NOT FOR PRODUCTION -->
# Spike de verificação dos ADRs 001–010

**Hipótese:** as premissas de engine dos ADRs 001–010 valem no Unity 6.7 (passo fixo, CharacterController, assemblies, testes, entrada, custo).
**Como rodar:** Unity.exe -batchmode -projectPath prototypes/spike-adrs -runTests -testPlatform EditMode|PlayMode -testResults <xml>.
**Status:** concluído em 2026-12-25 (blocos 1 a 6). Pendentes: ADR-006 (3) parte do HUD, ADR-009 (1) e ADR-006 (4), além da revisão visual da animação.
**Achados:** física, entrada, testes e assemblies confirmados; curinga em `<assembly>` no link.xml não preserva assemblies (ADR-007 §4 emendado para listar por nome); consultas de física não veem a cápsula do CharacterController sem Physics.Simulate; PlayableGraph manual Humanoid funciona (SetTime+Evaluate(0) exato, aditiva sem deriva, mistura de 3 slots sem salto acima do natural; custo de 0,04–0,05 ms por ator); `AnimationClipPlayable` liga applyFootIK por padrão; os clipes do laboratório têm giros de torção de 180° nos braços; VFX congela/retoma e reinicia sem alocar; o glifo do Render Graph fica fora do pós; Addressables não carrega o clipe referenciado; o buffer DSP padrão sozinho estoura a latência de áudio (85 ms), o de melhor latência dá 21 ms.

**Achados do ADR-016 (2026-12-25, projeto agora em Linear):** V1, V2s, V4, V6, V8, V9 e V12 passaram (relatório `production/qa/evidence/spike-adr016-2026-12-25.md`). GPU Resident Drawer: 1031 → 30 draw calls com 500 props URP Lit (exige "BatchRendererGroup Variants = Keep All", só gravável pelo `GraphicsSettings.asset` no 6.7); bake de APV em 35 s, 3,5 MB, ≈ 99 MB de VRAM, cápsula e SkinnedMeshRenderer recebem luz só do APV; o override de Surface Cache GI é inerte sem a Renderer Feature; os passes em `AfterRenderingPostProcessing` rodam depois do SMAA (sem AA); profundidade da cena usável com ZTest LEqual depois do pós, sem z-fighting, com GRD ligado; cores da art bible 4.2 saem dentro da faixa em Linear (desvio ≤ 0,5 em V); `renderingLayerMask` mantém SRP Batcher e GRD, MPB tira dos dois e contamina o material de substituição; SkinnedMeshRenderer não entra no GRD; a SSAO do 17.7 é dirigida só pelo Volume; o player tem uma rampa de brilho de ≈ 3 s no início que falseia capturas de cor.
- **ADR-016:** `Assets/Spike/Presentation/Adr016Features.cs`, `Adr016Probe.cs`, `Editor/Adr016Setup.cs`; cenas `Assets/Scenes/Adr016.unity` e `Adr016Apv.unity`. Rodar: `Unity.exe -batchmode -projectPath prototypes/spike-adrs -executeMethod Spike.Presentation.EditorTools.Adr016Setup.Run -spikeBuildOut <exe>` e depois `<exe> -spikeOut <txt>` (grava o texto e os PNGs ao lado).

Projeto Unity 6000.7.1f1 descartável. Ele testa as premissas de engine dos ADRs antes da aceitação. Não é código de jogo e nada daqui vai para `realm-of-steel-and-sorcery/`.

- **Plano:** `production/spike-verificacao-adrs.md`
- **Resultado:** `production/qa/evidence/spike-adrs-2026-12-25.md` (logs e XMLs na pasta de mesmo nome)
- **Testes:** `Assets/Tests/EditMode` (assemblies, alocação, entrada) e `Assets/Tests/PlayMode` (passo fixo, física, CharacterController)
- **Sondas de player:** `Assets/Spike/Runtime` (`PlayerProbe`, `LeakProbe`). Builds em `Builds/`, fora do Git.

- **Animação:** `Assets/Spike/Art` (FBX copiados de `.animation-lab`), `Assets/Spike/Runtime/ActionGraphRig.cs`, testes em `Assets/Tests/EditMode/AnimationSpikeTests.cs`. Cena de revisão: `Assets/Scenes/AnimationReview.unity` (abrir e dar Play; teclas e o que julgar no relatório).
- **Apresentação:** `Assets/Spike/Presentation` (URP 17.7.0, GlyphFeature, VFX, Addressables), cena `Assets/Scenes/PresentationProbe.unity`, gerada por `PresentationSetup.Run`.
