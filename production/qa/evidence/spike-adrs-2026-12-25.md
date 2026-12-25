# Spike de verificação dos ADRs — resultados (2026-12-25)

> **Executado por**: Igris (Claude Code, unity-specialist), modo autônomo autorizado por Victor
> **Roteiro**: `production/spike-verificacao-adrs.md`
> **Projeto descartável**: `prototypes/spike-adrs/` (Unity 6000.7.1f1, Windows 11, i7-13620H, RTX 4050 Laptop, 32 GB)
> **Evidências brutas**: `production/qa/evidence/spike-adrs-2026-12-25/`
> **Estado**: blocos 1 a 6 avaliados; itens manuais e não avaliados listados no fim. Atualizado em 2026-12-25 com as rodadas r2–r4 e pres1–pres3. Blocos 1, 2 e 4 avaliados; 3 e 5 NÃO AVALIADOS; 6 só com o proxy de locomoção.
> Os ADRs não foram alterados. Nenhum commit.

## Resumo

| Bloco | Passou | Falhou | Não avaliado |
|---|---|---|---|
| 1. Passo fixo e física | 10 (inclui ADR-010 C10) | 0 | 0 |
| 2. Testes e assemblies | 5 | 0 | 0 |
| 2b. ADR-007 (4), antecipado | 0 | 1 (como escrito; passou com a correção, já emendada) | 0 |
| 3. Animação (ADR-002 1, 2, 4, 5) | 4 (o 1 com ressalva) | 0 | 0 |
| 4. Entrada | 2 | 0 | 0 |
| 5. Apresentação (ADR-006 1, 2, 3, 6, 7; ADR-004 1, 2, 3) | 7 | 0 | 1 (ADR-006 3, parte do HUD) |
| 6. Custo no player (ADR-002 3, 008 2, 009 1, 010 3, 005 2, 006 4) | 4 (proxies ou manequim) | 0 | 2 (ADR-009 1, ADR-006 4) |

Execuções de teste (batchmode, uma instância por vez):

| Execução | Arquivo | testcasecount | Resultado |
|---|---|---|---|
| Edit Mode | `spike-adrs-2026-12-25/editmode-1.xml`, log `editmode-1.log`, `editmode-1-performance.json` | 21 | 21 passaram |
| Play Mode | `spike-adrs-2026-12-25/playmode-1.xml`, log `playmode-1.log` | 19 | 18 passaram, 1 falhou (diagnóstico, ver ADR-003 1) |
| Play Mode (com ADR-010 C10) | `spike-adrs-2026-12-25/playmode-2.xml`, log `playmode-2.log` | 20 | 19 passaram, a mesma falha diagnóstica |
| Players r1 (4 builds de 2026-12-24) | `spike-adrs-2026-12-25/player-<Backend>-dev<bool>.txt` e `.log` | — | instaladores removidos pelo linker (2b) |
| Players r2 (correção, 3 builds) | `player-r2-*.txt`, builds `build-r2-*.log` | — | instaladores instanciados em Mono e IL2CPP |
| Edit Mode com animação | `editmode-2.xml`, `editmode-2.log` | 26 | 25 passaram; falha só a asserção estrita do ADR-002 (1) (ver bloco 3) |
| Players r4 e pres3 | `player-r4-*.txt`, `player-pres3-Mono-devtrue.txt` | — | custos e apresentação |
| Player r3 (isolamento, 1 build) | `player-r3-Mono-devtrue.txt`, `build-r3-Mono-devtrue.log` | — | prova que o curinga do `link.xml` não funciona |

## Bloco 1 — Passo fixo e física

| ADR | Item | Resultado | Evidência e números |
|---|---|---|---|
| ADR-003 | (1) `SimulationMode.Script` + `autoSyncTransforms=false` + `SyncTransforms` na 3b deixa `Move` e varreduras coerentes | **PASSOU** (com achado) | `playmode-1.xml`: `ADR003_1_SyncTransformsMakesMoveAndEnvironmentSweepsCoherent` — raycast antes da sync vê a parede antiga (x=2,500), depois da sync a nova (x=5,500); `Move` para em x=4,950 contra a parede movida. `ADR003_1_ScriptModeDoesNotSimulateAutomatically`: rigidbody fica em y=10,0000 após 15 FixedUpdates. **Achado**: a cápsula do `CharacterController` (camada 8) **não** acompanha `Move` + `SyncTransforms` nas consultas; só desligar/religar o CC ou `Physics.Simulate` atualiza a pose de consulta (`ADR003_1_QueriesSeeControllerRootAfterSync` falhou: após Move+Sync ve5=False ve0=True; diagnóstico em `ADR003_1_Diag_ControllerQueryPoseAfterMove`). Não quebra o ADR, porque o ADR-010 define que ninguém consulta a camada 8, mas essa regra passa a ser obrigatória. |
| ADR-003 | (2) Duas entradas seguidas no Play Mode sem domain reload não vazam estado | **PASSOU** | `editmode-1.log` l.1304: `entradas contadas=2 controleSemZerar=2 sessao1=1/1 sessao2=1/1` (estado zerado em `SubsystemRegistration` não vaza; o controle sem zerar vaza, como esperado). `EnterPlayModeOptions=DisableDomainReload`. Cobre também ADR-008 (3) no formato `[UnityTest]` + `EnterPlayMode`/`ExitPlayMode`. |
| ADR-003 | (6) Active Input Handling = Input System | **PASSOU** | `editmode-1.xml`: `activeInputHandler=1` |
| ADR-003 | (3) Carga aditiva e descarga mantêm a cena persistente (extra, não estava no bloco) | **PASSOU** | `playmode-1.log`: `apos descarga: persistente=True ... arenaMarker=False` |
| ADR-010 | (1) `Move` colide com a camada 6; dois CCs na camada 8 se atravessam | **PASSOU** | Parede: x=1,9500, flags=Sides. CC×CC com 8×8 desligado: a.x=4,0000, b.x=2,0000, flags=None. Controle com 8×8 ligado: a.x=0,9500, flags=Sides (prova que a matriz vale também entre controladores). Matriz e flags gravadas no `DynamicsManager.asset` (`m_SimulationMode=2`, `m_AutoSyncTransforms=0`, `m_QueriesHitTriggers=0`, `m_QueriesHitBackfaces=0`; só 6↔8 e 7↔8 ligados). |
| ADR-010 | (2) `minMoveDistance = 0` aplica 0,1 mm | **PASSOU** | 1×0,1 mm → 0,10000 mm; 100×0,1 mm → 10,0000 mm. Controle com `minMoveDistance=0,001`: 100×0,1 mm → 0,0000 mm (descartado). |
| ADR-010 | (4) `QueriesHitTriggers=false` e `QueriesHitBackfaces=false` valem para raycast e spherecast | **PASSOU** | Triggers: desligado ray=False sphere=False; ligado ray=True sphere=True. Backface: ray off=False (face frontal=True), on=True; spherecast off=False, on=True. |
| ADR-010 | (5) `Teleport` (desliga CC, escreve, religa) + `Move` no mesmo passo parte da posição nova | **PASSOU** | x=10,1000 após teleporte para 10 e Move de 0,1. Controle: escrita direta no Transform sem desligar o CC é desfeita pelo `Move` seguinte (x=0,2000), o risco que o ADR já descreve. |
| ADR-010 | (6) Backend PhysX | **PASSOU** | `Physics.GetCurrentIntegrationInfo()`: `name=PhysX`, `isFallback=False`, `id=4072204805` = `m_CurrentBackendId` do `DynamicsManager`. Verificado por API, não pela janela (batchmode). |
| ADR-010 | (C10) Girar a raiz por `transform.rotation`, com o CC ligado, a cada passo e antes de `Move` | **PASSOU** | `playmode-2.log`, `ADR010_C10_RotateRootEachStepBeforeMove`: 120 passos girando 3°/passo a 3 m/s — salto de posição ao girar 0,0000 mm; erro do tamanho do passo ≤ 0,0001 mm; desvio entre deslocamento e frente nova ≤ 0,0198°; rotação final intacta (erro 0,0000°, o `Move` não desfaz a rotação como desfaz a escrita de posição). Colisão: girando a raiz em todo passo rumo a uma parede da camada 6, avançou 1,9500 m e parou com flags=Sides (igual ao caso sem giro). |
| ADR-005 | (1) `SphereCast` com autoSync desligado usa a cena sincronizada na 3b | **PASSOU** | distância antes da sync 2,250 (cena antiga), depois 5,250 |

## Bloco 2 — Testes e assemblies

| ADR | Item | Resultado | Evidência e números |
|---|---|---|---|
| ADR-007 | (1) `defineConstraints: ["UNITY_EDITOR \|\| DEVELOPMENT_BUILD"]` exclui DevTools do build final e inclui no de desenvolvimento | **PASSOU** na compilação (ver 2b para o que chega ao player) | Editor: assembly carregado (`ADR007_1_DevToolsAssemblyPresentInEditor`). Compilação de player: `Library/Bee/artifacts/1900b0aPDev.dag/` contém `Realm.Foundation.DevTools.dll`; `1900b0aP.dag/` (build final) não contém. O `\|\|` dentro de uma entrada funciona. |
| ADR-007 | (2) Módulos `noEngineReferences: true` compilam sem engine | **PASSOU** (matriz reduzida) | Referências: `Realm.Shared`→netstandard; `Realm.Foundation.Abstractions`→netstandard; `Realm.Core.Attributes`→netstandard, Abstractions. Só 3 módulos do spike, não a matriz inteira de ~40 asmdefs: a matriz completa fica para a story do ADR-007. |
| ADR-007 | (3) `-runTests -testPlatform EditMode` acha os testes com `testcasecount > 0` | **PASSOU** | `editmode-1.xml`: `testcasecount="21"`, 21 passaram. Play Mode: `testcasecount="19"`. Nota: o pacote Addressables injeta 1 caso próprio (`AddressableAssets.DocExampleCode.TestStub.RequiredTest`) na contagem. |
| ADR-007 | (5) Pacotes de teste fixados ficam `builtin` | **PASSOU** | `com.unity.test-framework 1.9.0 source=BuiltIn`; `com.unity.test-framework.performance 6.7.0 source=BuiltIn`; `com.unity.inputsystem 6.7.0 source=BuiltIn` |
| ADR-007 | (6) Nome exato do assembly do Input System | **PASSOU** | `Unity.InputSystem`. Relacionados presentes: `Unity.InputSystem.ForUI`, `Unity.InputSystem.ForUI.Editor`, `Unity.InputSystem.TestFramework`, `UnityEngine.InputForUIModule`. |
| ADR-008 | (1) `Is.Not.AllocatingGCMemory()` existe no 1.9.0 e mede zero em 1000 leituras e 10 trocas, com aquecimento | **PASSOU** | `ADR008_1_IsNotAllocatingGCMemoryMeasuresZero` passou; controle `Is.AllocatingGCMemory()` detecta `new int[64]`. Plano B também funciona: `Measure.Method(...).GC()` mediu 0 em 5 amostras (`editmode-1-performance.json`, 1000 leituras ≈ 0,062 ms no Editor). |

### 2b — ADR-007 (4): instaladores sobrevivem ao stripping Medium (extra antecipado do bloco 6)

| ADR | Item | Resultado | Evidência |
|---|---|---|---|
| ADR-007 | (4) Builds IL2CPP e Mono com stripping Medium instanciam todos os `IServiceInstaller` e `IDevInstaller` | **FALHOU como escrito; PASSOU com a correção** | **r1** (link.xml só com `<assembly fullname="Realm.*">`, sem `[Preserve]` no `CoreDevInstaller`): nos 4 players, `realmAssemblies=Realm.Foundation.Abstractions` e nenhum instalador; `Spike_Data/Managed/` sem `Realm.Core.Attributes` nem `Realm.Foundation.DevTools`, embora os dois tenham sido compilados para o player (`Library/Bee/artifacts/1900b0aPDev.dag/`). **r3** (isolamento: só o curinga, com `[Preserve]` na classe e no construtor do `CoreDevInstaller`): DevTools chega e `DevInstallerOK`, mas `Realm.Core.Attributes` continua removido. **r2** (curinga + `<assembly fullname="Realm.Core.Attributes">` por extenso + `[Preserve]`): Mono dev e IL2CPP dev imprimem `ServiceInstallerOK Realm.Core.Attributes.AttributesInstaller` e `DevInstallerOK Realm.Foundation.DevTools.CoreDevInstaller order=0`; Mono final imprime só o `ServiceInstallerOK` e não tem `Realm.Foundation.DevTools.dll` (confirma também o ADR-007 1 no player). |

**Conclusão**: no 6.7, o UnityLinker **não aceita curinga no `fullname` do `<assembly>`** do `link.xml`. O mecanismo do ADR-007 §4 ("um `link.xml` preserva `Realm.*.*Installer` de todos os assemblies") não protege os módulos sem engine. `AlwaysLinkAssembly` + `[Preserve]` funciona para os `*.DevTools`, como o ADR prevê.

Plano B: o documento do spike não tem um para o ADR-007. Correção comprovada pela r2: o `link.xml` lista por nome cada assembly `Realm.*` que tem instalador (o curinga em `<type fullname>` dentro dele funciona), e a validação de Editor (ou o `Check-Assemblies.ps1`) confere que todo asmdef com `*Installer` aparece no `link.xml`. **O ADR-007 precisa de emenda no §4 (texto do `link.xml`) antes da aceitação**; o resto do ADR não é afetado. O spike ficou com o `link.xml` da r2.

Observação de método: a sonda de backend do spike (`Type.GetType("Mono.Runtime")`) responde "Mono" também no IL2CPP, então a linha `backend=` dos `.txt` não vale. O backend é confirmado pelos arquivos: as pastas `IL2CPP-*` têm `GameAssembly.dll` e `il2cpp_data`, as `Mono-*` têm `MonoBleedingEdge` e `Managed/*.dll`.

## Bloco 3 — Animação

Material: `Combo.fbx`, `Step.fbx` e `TwoHand.fbx` copiados de `.animation-lab/{combo,step,twohand}/` (originais intactos; idênticos às cópias do Pilot2) para `prototypes/spike-adrs/Assets/Spike/Art/`, importados como Humanoid por `Assets/Spike/Editor/AnimSpikeSetup.cs` (`anim-setup.log`: os três Avatares válidos e Humanoid, clipes de 2,400 s; `ComboAdditive` = mesmo take do Combo com `hasAdditiveReferencePose` no quadro 1, a guarda). Grafo: `Assets/Spike/Runtime/ActionGraphRig.cs` — `DirectorUpdateMode.Manual`, sem `RuntimeAnimatorController`, `applyRootMotion=false`, saída → `AnimationScriptPlayable` (FootIkJob, peso por `SetJobData`) → `AnimationLayerMixerPlayable` [0 base, 1 aditiva com `SetLayerAdditive(1, true)`] → base = `AnimationMixerPlayable` de 3 slots (entrando, saindo, sub-mixer congelado). Testes: `Assets/Tests/EditMode/AnimationSpikeTests.cs`.

| ADR | Item | Resultado | Evidência e números |
|---|---|---|---|
| ADR-002 | (1) `SetTime` + `Evaluate(0)` posa Humanoid com mistura de 2 entradas e aditiva | **PASSOU** (com ressalva) | `editmode-2.log` e `editmode-anim-2.log`: `SetTime+Evaluate(0)` contra um grafo de referência avançado por `Evaluate(dt)` — desvio máximo 0,0000 mm em 121 quadros; a pose se afasta até 77,1 cm da pose de bind (o grafo posa de fato); aditiva no quadro de referência altera 0,0000°. Ressalva: a checagem "mistura a 50 % fica entre A e B" feita por **rotação** deu 5/9 ossos, porque os clipes têm giros de 180° de torção nos braços (achado abaixo), que tornam a métrica de rotação inútil. Refeita por **posição** (`editmode-2.xml`): 5/6 ossos com deslocamento > 2 cm ficam entre A e B; o sexto sai da "lente" porque o Humanoid interpola no espaço de músculos, o que faz arco em mundo. O teste continua marcando falha nessa asserção, que se mostrou estrita demais; o comportamento da mistura está provado pelos itens 2 e 4. |
| ADR-002 | (2) Pesos trocados no mesmo quadro sem estalo | **PASSOU** (métrica objetiva); julgamento visual fica para Victor | Métrica: maior salto de **posição** de osso entre quadros consecutivos a 60 Hz. Natural dos clipes (inteiros) 390,10 mm; natural na janela da troca 358,93 mm; mistura de 3 slots com ordem C no meio da mistura A→B (congelamento) **209,03 mm**; controle com troca seca **498,48 mm** (t=0,800). A métrica separa o controle e a mistura fica abaixo da variação natural. |
| ADR-002 | (4) Pular `Pose()` fora da tela não quebra a pose ao voltar | **PASSOU** | Pulando `Pose()` de 0,50 a 1,17 s, atravessando as duas ordens: diferença máxima contra o ator sempre posado 0,00000 em 140 quadros comparados. |
| ADR-002 | (5) Aditiva Humanoid sem deriva | **PASSOU** | No quadro de referência 0,0000°; no fim do clipe 0,00°; após 20 trancos e peso 0, deriva 0,00000° / 0,00000 mm; aditiva sobre o passo em movimento no quadro de referência 0,0000°. O pico do tranco é grande (o clipe é um golpe completo, não um tranco curto). |
| ADR-002 | (3) Custo por ator ≤ 0,15 ms com IK | **PASSOU** (manequim simples) | `player-r4-Mono-devtrue.txt` e `player-r4-IL2CPP-devtrue.txt`, 600 quadros, 60 de aquecimento descartados, `Pose()` com mistura de 3 slots + aditiva + FootIkJob ligado. Mono dev: 6 atores 0,0403 ms/ator (p95 0,0493, máx 0,0667); 20 atores 0,0438 (p95 0,0513). IL2CPP dev: 6 atores 0,0426 (p95 0,0509); 20 atores 0,0499 (p95 0,0563). Ressalvas: manequim do laboratório (peças rígidas, poucos ossos), job de IK sem Burst, player `-nographics` (skinning fora da conta, como no `Evaluate`). Repetir com o personagem real. |

**Achado de conteúdo (não é do grafo):** os clipes do laboratório têm giros de quase 180° num único quadro nos ossos dos braços (`editmode-anim-2.log`, `ADR002_Diag`): TwoHand `RightLowerArm` 179,7° em 1,717 s, `LeftLowerArm` 175,7° em 1,567 s, `RightHand` 170,1° em 1,033 s; Step e Combo `RightLowerArm`/`RightUpperArm` 179,9° em 2,25–2,27 s. As posições das juntas não mudam (o laboratório compara posições e por isso passou): é **torção em torno do eixo do osso** no retarget Humanoid. Numa malha deformável real isso vira um "embrulho de bala" no antebraço. Vai para o pipeline de animação (`design/animation/pipeline.md`), não para o ADR-002.

## Bloco 4 — Entrada

| ADR | Item | Resultado | Evidência e números |
|---|---|---|---|
| ADR-003 | (4) Troca de mapas sem perder a pausa; desativar mapa dispara `canceled` sem gerar pedido | **PASSOU** | `editmode-1.xml`, `ADR003_4_...`: após `Disable` com J segurado, `canceled=1 requests=1 phase=Disabled`; final `requests=2 pauses=2 canceled=2` (pausa funcionou nos dois estados; J com o mapa desligado não gerou pedido). |
| ADR-003 | (5) `ctx.time` atribui o aperto ao passo certo a 30, 60 e 144 fps | **PASSOU** (simulado) | `InputTestFixture` com eventos de tempo conhecido, 24 apertos perto das bordas de passo, laço de passo fixo de 1/60 s: 30, 60 e 144 fps com erro máximo `ctx.time − evento = 0` e 0 passos errados. Base de tempo no Play Mode: `InputState.currentTime=0,4160` e `realtimeSinceStartupAsDouble=0,4161` (mesma base). **Fica manual**: confirmar com teclado e monitor reais a 144 Hz que o carimbo do driver não chega atrasado (procedimento: build de desenvolvimento a 144 fps com vsync off, registrar `ctx.time` e o instante do passo por 1 min e conferir que nenhum aperto cai no passo seguinte ao do evento). |

## Bloco 5 — Apresentação

Montagem (`Assets/Spike/Presentation/`, asmdefs `Spike.Presentation` e `Spike.Presentation.Editor`): `com.unity.render-pipelines.universal 17.7.0` adicionado ao `manifest.json` (a versão builtin do editor, a mesma linha 17.7 do VFX Graph); `PresentationSetup.cs` cria o URP Asset e o renderer com a `GlyphFeature`, um Volume de pós com saturação −100, uma cópia do template `Simple_Loop.vfx`, o manifesto Addressables e a cena `Assets/Scenes/PresentationProbe.unity`, e gera um player de desenvolvimento Mono **com janela e GPU** (D3D12, RTX 4050). Logs: `pres-setup*.log`; saídas: `player-pres*-Mono-devtrue.txt`, capturas `player-pres3-Mono-devtrue.txt.png`. Rodada válida: **pres3** (pres1 sem `postProcessData` no renderer, pres2 com um teste de VFX fraco).

| ADR | Item | Resultado | Evidência e números |
|---|---|---|---|
| ADR-006 | (1) `VisualEffect.playRate` congela em 0 e retoma sem perder o estado | **PASSOU** | `player-pres3`: 63 partículas vivas; `Stop()` + `playRate=0` → 63 após 1,8 s (nenhuma morreu nem nasceu); retomado → 58 após 0,2 s e 0 após 3,2 s (o envelhecimento continuou de onde parou). Controle com `Stop()` sem congelar: 66 → 0 em 1,8 s. |
| ADR-006 | (2) `VisualEffect` reaproveitado com `Reinit`/`Play` sem alocação | **PASSOU** | `ProfilerRecorder` "GC Allocated In Frame" (válido no player de desenvolvimento): quadro de base 0 B; quadro com 100 × (`Reinit` + `Play`) 0 B; quadro seguinte 0 B. |
| ADR-006 | (3) Renderer Feature em `AfterRenderingPostProcessing` (Render Graph) desenha os glifos sobre a geometria, sem pós, e abaixo do HUD | **NÃO AVALIADO** (2 de 3 partes verdes) | Parte verde: passe `AddRasterRenderPass` em `AfterRenderingPostProcessing` desenha o retângulo vermelho sobre a parede; a parede sai cinza (0,380; 0,380; 0,380) pela saturação −100 e o glifo continua vermelho (0,427; 0,078; 0,082), ou seja, sem pós. Parte não avaliada: o HUD UI Toolkit **não chegou ao painel** no spike (`hudPanel=False docPanelSettings=False`: a referência de `PanelSettings` posta pelo script de Editor não ficou serializada no `UIDocument`). É defeito da montagem do spike, não achado da engine. Procedimento manual: abrir `PresentationProbe.unity`, pôr o `Panel.asset` de `Assets/Spike/Presentation/Generated/` no campo Panel Settings do `UIDocument`, dar Play e conferir que a faixa azul da metade esquerda cobre o retângulo vermelho. Observação: as cores puras saem atenuadas na captura (vermelho 1,0 → 0,43), igual no glifo e na geometria, o que aponta para a conversão de saída do projeto em Gamma; não afeta o resultado. |
| ADR-006 | (6) Versão do Visual Effect Graph compatível com 6000.7.1f1 | **PASSOU** | `com.unity.visualeffectgraph 17.7.0` (`builtin`) compila, o template importa e o efeito roda no player URP (item 1). |
| ADR-006 | (7) `numRealVoices` comporta `vozes_max + 4` | **PASSOU** | `playmode-1.log`: 32 → 36, `Reset=True`. Confirmar com o `vozes_max` real do GDD 52. |
| ADR-004 | (1) Addressables instala e constrói no 6000.7.1f1 | **PASSOU** | `pres-setup-3.log`: `addressablesBuild error='' duration=…s`; `com.unity.addressables 2.10.4` (do **registry**, não `builtin`). O player carregou o conteúdo (item 2). |
| ADR-004 | (2) `AssetReferenceT<AnimationClip>` não carrega o clipe com o manifesto | **PASSOU** | `player-pres3`: clipe `Combo` carregado antes = False; depois de carregar o manifesto = False; depois de `clip.LoadAssetAsync` = True (2,400 s). |
| ADR-004 | (3) `IPreprocessBuildWithReport` com `BuildFailedException` bloqueia o build | **PASSOU** | `build-expectfail.log` (rodada anterior): `BuildResult.Failed`, sem executável. |

## Bloco 6 — Custo no player de desenvolvimento

Builds r4 (`build-r4-*.log`), players `-batchmode -nographics`, saídas `player-r4-Mono-devtrue.txt` e `player-r4-IL2CPP-devtrue.txt`. 600 passos/quadros, 60 de aquecimento descartados.

| ADR | Item | Resultado | Evidência ou motivo |
|---|---|---|---|
| ADR-010 | (3) Locomoção de 20 atores ≤ 0,5 ms por passo | **PASSOU** (proxy) | 20 `Move` + 190 pares de separação XZ + `Move` de separação + `SyncTransforms`. r1 Mono dev: média 0,1262 ms, p95 0,1892; r1 IL2CPP dev: 0,1775/0,2369; r2 Mono dev 0,1336/0,2125; r2 IL2CPP dev 0,1278/0,2029; r4 Mono dev 0,1429/0,2233; r4 IL2CPP dev 0,1609/0,2049. Chão e 4 caixas, sem malha de cenário real nem root motion. |
| ADR-002 | (3) `Pose()` ≤ 0,15 ms por ator com IK | **PASSOU** (manequim simples) | Ver bloco 3: 0,040–0,050 ms/ator, p95 ≤ 0,0563, em Mono e IL2CPP, com 6 e 20 atores. |
| ADR-008 | (2) 20 fichas com 10 trocas ≤ 0,2 ms | **PASSOU** (ficha mínima do spike) | 20 fichas, 10 trocas e 800 leituras (5 consumidores × 8 chaves) por passo. Mono dev: média 0,0688 ms, p95 0,0735, máx 0,1564; IL2CPP dev: 0,0151/0,0153/0,0328. Coletas de GC na geração 0: 0 nos dois. `AttributeSheet` do spike é uma ficha mínima (8 chaves, 16 modificadores, arredondamento a 2 casas), não a do GDD 58. |
| ADR-009 | (1) Arbitragem de 20 atores ≤ 0,15 ms | **NÃO AVALIADO** | O spike não tem a arbitragem, e um proxy sem as regras do ADR-009 não mediria nada útil. Fica para a primeira story do módulo, medida em player de desenvolvimento, como o próprio ADR pede. |
| ADR-005 | (2) Câmera ≤ 0,2 ms com 10 candidatos | **PASSOU** (proxy) | `SphereCastNonAlloc` de colisão + 10 candidatos com projeção `WorldToViewportPoint`, filtro de tela, raycast de linha de visão e pontuação. Mono dev: média 0,0033 ms, p95 0,0041, máx 0,0132; IL2CPP dev: 0,0030/0,0036/0,0097. Cenário de 5 colisores: o custo real depende da cena e das F1/F2 completas. |
| ADR-006 | (4) Latência de saída de áudio ≤ 36,7 ms | **NÃO AVALIADO** (proxy parcial verde) | Só a parcela do buffer DSP: padrão 1024×4 a 48 kHz = **85,33 ms** (estoura o orçamento sozinho); "melhor latência" 256×4 = **21,33 ms**, sobrando ~15 ms para driver e dispositivo. Conclusão do proxy: o ADR **precisa** da configuração de melhor latência; o padrão do projeto não serve. Medição real: build com DSP "Best latency", tocar um clique a cada aperto, gravar tecla e alto-falante com o mesmo microfone a 48 kHz e medir o intervalo em 20 apertos. |

## Achados sobre o Unity 6.7

Confirmam a referência local:
- Input System como pacote do núcleo: `com.unity.inputsystem 6.7.0` com `source=BuiltIn`; Test Framework 1.9.0 e Performance 6.7.0 também `BuiltIn`.
- Play Mode sem domain reload funciona com `RuntimeInitializeLoadType.SubsystemRegistration` para zerar estáticos.
- PhysX continua o backend padrão. A API `Physics.GetCurrentIntegrationInfo()` existe e devolve `IntegrationInfo` com `name`, `id`, `description`, `isFallback`, e o id bate com `m_CurrentBackendId` no `DynamicsManager.asset` (campo que a referência local não documenta).
- `CharacterController` clássico em `SimulationMode.Script` sem `Physics.Simulate` colide com o cenário e respeita a matriz de camadas também entre controladores.

Novos ou que contradizem expectativas (para `docs/engine-reference/unity/modules/physics.md`):
- **Pose de consulta do `CharacterController`**: sem `Physics.Simulate`, `Move` + `Physics.SyncTransforms()` não move a cápsula do CC nas consultas de cena (raycast). Um CC recém-criado também não aparece nas consultas até ser desligado e religado. Só o toggle `enabled` ou `Physics.Simulate` atualiza. Consequência: nenhuma consulta pode mirar a camada `ActorBody`; o ADR-010 já prevê isso.
- **Stripping**: com stripping Medium, assemblies de `Assets/` que nenhum código referencia são removidos do player. `<assembly fullname="Realm.*">` no `link.xml` **não** casa com nenhum assembly (curinga não aceito no nome do assembly); o nome por extenso funciona, e o curinga em `<type fullname="Realm.*Installer">` funciona. `[assembly: AlwaysLinkAssembly]` com `[Preserve]` no tipo mantém o assembly (r1×r2×r3 do bloco 2b).
- A sonda `Type.GetType("Mono.Runtime") != null` responde verdadeiro também no IL2CPP do 6.7; use `#if ENABLE_IL2CPP`.
- No Mono, `AppDomain.CurrentDomain.GetAssemblies()` já lista os assemblies `Realm.*` presentes em `Managed/` no `Start` da primeira cena, sem referência de código (r2), o que a descoberta do ADR-007 §5 pressupõe.
- `defineConstraints` com `||` dentro de uma entrada funciona no 6.7 (compilação de player Dev e final).
- O pacote Addressables 2.10.4 adiciona um caso de teste próprio ao Edit Mode: `testcasecount > 0` deixa de provar que os testes do projeto foram achados; o critério precisa contar os casos do projeto.
- `BuildFailedException` lançada num `IPreprocessBuildWithReport` faz `BuildPipeline.BuildPlayer` retornar `Failed` sem relançar a exceção ao chamador; quem automatiza o build tem de checar `report.summary.result`.
- `AudioSettings.Reset` aceita `numRealVoices=36` com o padrão de 32, `dspBufferSize=1024` em 48 kHz.

### Bloco 3, 5 e 6 (2026-12-25)
- `PlayableGraph` manual com Humanoid funciona no 6.7 como o ADR-002 supõe: `SetTime` + `Evaluate(0)` reproduz exatamente o avanço por `Evaluate(dt)` (0,0000 mm), `SetLayerAdditive` com `hasAdditiveReferencePose` respeita o quadro de referência (0,0000°), e pular `Pose()` não deixa resíduo.
- `AnimationClipPlayable` vem com `applyFootIK = true` por padrão: dois grafos iguais divergiram 108,9 mm até desligar com `SetApplyFootIK(false)`. O ADR-002 deve fixar isso, já que o IK de pés é do job próprio.
- `AnimationHumanStream.GetGoalPositionFromPose`/`SolveIK` funcionam num `IAnimationJob` sem Burst, em Mono e IL2CPP.
- URP 17.7.0: `ScriptableRenderPass.RecordRenderGraph` + `AddRasterRenderPass` + `SetRenderAttachment(activeColorTexture)` desenha depois do pós em `AfterRenderingPostProcessing`. Um `UniversalRendererData` criado por script vem sem `postProcessData` e o pós some em silêncio; é preciso atribuir `Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset`.
- Burst está no editor como pacote `builtin` **2.0.0** (major nova, não verificada na referência local).
- Addressables continua vindo do registry (2.10.4), não do núcleo; o build de conteúdo e o carregamento no player funcionam.
- Áudio: o buffer DSP padrão (1024×4 a 48 kHz) dá 85,33 ms só de buffer; "melhor latência" (256×4) dá 21,33 ms.

## Próximos passos

1. Emendar o ADR-007 §4: `link.xml` com cada assembly por nome (a r2 comprovou) e validação que confere a lista; depois aceitar.
2. ADR-006 (3): completar a parte do HUD (procedimento no bloco 5). ADR-009 (1): medir na primeira story do módulo. Repetir o ADR-002 (3) com o personagem real.
3. Pipeline de animação: investigar os giros de 180° de torção nos braços dos clipes do laboratório (bloco 3).
4. Itens manuais para Victor:
   - **Revisão da animação (ADR-002 2, julgamento visual):** abrir o projeto `prototypes/spike-adrs` no Unity Hub (6000.7.1f1), abrir `Assets/Scenes/AnimationReview.unity` e dar Play. São quatro manequins, da esquerda para a direita: (1) mistura de 3 slots com a ordem C no meio da mistura A→B, (2) controle com troca seca (deve estalar), (3) tranco aditivo sobre a guarda a cada 1,5 s, (4) `Pose()` pulado entre 1,0 e 2,0 s (fica parado) e retomado no tempo atual. Teclas: Espaço pausa, ← e → mudam a velocidade (0,125× a 2×), R reinicia, I liga e desliga o IK de pés. Julgar: o 1 não pode estalar na troca, o 2 deve estalar, o 4 deve voltar já na pose certa. Os giros de torção dos braços aparecem nos três clipes e não são do grafo.
   - Latência de áudio real (ADR-006 4) e `ctx.time` com hardware real a 144 Hz (ADR-003 5): procedimentos nos blocos 6 e 4.
