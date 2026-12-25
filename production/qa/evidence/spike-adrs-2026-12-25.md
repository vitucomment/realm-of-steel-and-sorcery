# Spike de verificação dos ADRs — resultados (2026-12-25)

> **Executado por**: Igris (Claude Code, unity-specialist), modo autônomo autorizado por Victor
> **Roteiro**: `production/spike-verificacao-adrs.md`
> **Projeto descartável**: `prototypes/spike-adrs/` (Unity 6000.7.1f1, Windows 11, i7-13620H, RTX 4050 Laptop, 32 GB)
> **Evidências brutas**: `production/qa/evidence/spike-adrs-2026-12-25/`
> **Estado**: PARCIAL (atualizado com as rodadas r2 e r3 de build). Blocos 1, 2 e 4 avaliados; 3 e 5 NÃO AVALIADOS; 6 só com o proxy de locomoção.
> Os ADRs não foram alterados. Nenhum commit.

## Resumo

| Bloco | Passou | Falhou | Não avaliado |
|---|---|---|---|
| 1. Passo fixo e física | 10 (inclui ADR-010 C10) | 0 | 0 |
| 2. Testes e assemblies | 5 | 0 | 0 |
| 2b. Extras de assemblies (ADR-007 4, fora do roteiro do bloco) | 0 | 1 (como escrito no ADR; passa com a correção) | 0 |
| 3. Animação | 0 | 0 | 4 |
| 4. Entrada | 2 | 0 | 0 |
| 5. Apresentação | 2 (ADR-006 7, ADR-004 3) | 0 | 6 |
| 6. Custo no player | 1 (ADR-010 3, proxy) | 0 | 5 |

Execuções de teste (batchmode, uma instância por vez):

| Execução | Arquivo | testcasecount | Resultado |
|---|---|---|---|
| Edit Mode | `spike-adrs-2026-12-25/editmode-1.xml`, log `editmode-1.log`, `editmode-1-performance.json` | 21 | 21 passaram |
| Play Mode | `spike-adrs-2026-12-25/playmode-1.xml`, log `playmode-1.log` | 19 | 18 passaram, 1 falhou (diagnóstico, ver ADR-003 1) |
| Play Mode (com ADR-010 C10) | `spike-adrs-2026-12-25/playmode-2.xml`, log `playmode-2.log` | 20 | 19 passaram, a mesma falha diagnóstica |
| Players r1 (4 builds de 2026-12-24) | `spike-adrs-2026-12-25/player-<Backend>-dev<bool>.txt` e `.log` | — | instaladores removidos pelo linker (2b) |
| Players r2 (correção, 3 builds) | `player-r2-*.txt`, builds `build-r2-*.log` | — | instaladores instanciados em Mono e IL2CPP |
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

| ADR | Item | Resultado | Motivo e procedimento manual |
|---|---|---|---|
| ADR-002 | (1) Grafo manual com `Evaluate(0)` após `SetTime` posa Humanoid com mistura de 2 entradas e aditiva | **NÃO AVALIADO** | O spike não tem modelo Humanoid nem clipes. Exige importar um rig Humanoid e dois clipes. |
| ADR-002 | (2) Pesos trocados no mesmo quadro sem estalo | **NÃO AVALIADO** | Precisa de olho humano. Procedimento: cena com o Humanoid, trocar pesos 0↔1 no mesmo quadro em câmera lenta (Time.timeScale 0,1) e gravar com o Recorder; Victor avalia. |
| ADR-002 | (4) Pular `Evaluate` fora da tela não quebra a pose ao voltar | **NÃO AVALIADO** | Depende do item 1. |
| ADR-002 | (5) Aditiva Humanoid com `SetLayerAdditive` sem deriva | **NÃO AVALIADO** | Depende de um clipe autorado contra a pose de guarda. |

## Bloco 4 — Entrada

| ADR | Item | Resultado | Evidência e números |
|---|---|---|---|
| ADR-003 | (4) Troca de mapas sem perder a pausa; desativar mapa dispara `canceled` sem gerar pedido | **PASSOU** | `editmode-1.xml`, `ADR003_4_...`: após `Disable` com J segurado, `canceled=1 requests=1 phase=Disabled`; final `requests=2 pauses=2 canceled=2` (pausa funcionou nos dois estados; J com o mapa desligado não gerou pedido). |
| ADR-003 | (5) `ctx.time` atribui o aperto ao passo certo a 30, 60 e 144 fps | **PASSOU** (simulado) | `InputTestFixture` com eventos de tempo conhecido, 24 apertos perto das bordas de passo, laço de passo fixo de 1/60 s: 30, 60 e 144 fps com erro máximo `ctx.time − evento = 0` e 0 passos errados. Base de tempo no Play Mode: `InputState.currentTime=0,4160` e `realtimeSinceStartupAsDouble=0,4161` (mesma base). **Fica manual**: confirmar com teclado e monitor reais a 144 Hz que o carimbo do driver não chega atrasado (procedimento: build de desenvolvimento a 144 fps com vsync off, registrar `ctx.time` e o instante do passo por 1 min e conferir que nenhum aperto cai no passo seguinte ao do evento). |

## Bloco 5 — Apresentação

| ADR | Item | Resultado | Evidência ou motivo |
|---|---|---|---|
| ADR-006 | (7) `numRealVoices` comporta `vozes_max + 4` | **PASSOU** | `playmode-1.log`: antes=32, pedido=36 (vozes_max hipotético 32), `Reset=True`, depois=36; dspBuffer=1024, 48 kHz, estéreo. Confirmar com o `vozes_max` real do GDD 52. |
| ADR-006 | (1) `VisualEffect.playRate` congela e retoma | **NÃO AVALIADO** | O spike não tem URP nem grafo VFX; exige um asset `.vfx`. |
| ADR-006 | (2) `VisualEffect` do pool com `Reinit`/`Play` sem alocação | **NÃO AVALIADO** | Idem. |
| ADR-006 | (3) Renderer Feature em `AfterRenderingPostProcessing` sob o HUD | **NÃO AVALIADO** | Exige URP, Render Graph e captura de tela com GPU (não roda em `-nographics`). |
| ADR-006 | (6) Versão do Visual Effect Graph compatível | **NÃO AVALIADO** | O `manifest.json` do spike pede `com.unity.visualeffectgraph 17.7.0` e o projeto compila, mas sem URP nem um grafo construído não há prova de funcionamento. |
| ADR-004 | (1) Addressables instala e constrói | **NÃO AVALIADO** | O pacote `com.unity.addressables 2.10.4` resolve e compila (aparece o caso de teste dele no XML); falta o build de conteúdo. |
| ADR-004 | (2) `AssetReferenceT<AnimationClip>` não carrega o clipe com o manifesto | **NÃO AVALIADO** | Sem conteúdo. |
| ADR-004 | (3) `IPreprocessBuildWithReport` com `BuildFailedException` bloqueia o build | **PASSOU** | `build-expectfail.log`: `Error building Player: BuildFailedException: SPIKE validação de catálogo falhou de propósito` e `SPIKE_BUILDFAIL result=Failed exception=none exeExists=False`. `BuildPipeline.BuildPlayer` não propaga a exceção: devolve `BuildResult.Failed` e não gera o executável. Feito por `BuildPlayerOptions`, não por Build Profile, então o item (5) continua em aberto. |

## Bloco 6 — Custo no player de desenvolvimento

| ADR | Item | Resultado | Evidência ou motivo |
|---|---|---|---|
| ADR-010 | (3) Locomoção de 20 atores ≤ 0,5 ms por passo | **PASSOU** (proxy) | `LocomotionBench`, 600 passos, 60 de aquecimento descartados, 20 `Move` + 190 pares de separação XZ + `Move` de separação + `SyncTransforms`. r1 Mono dev: média 0,1262 ms, p95 0,1892, máx 0,2822. r1 IL2CPP dev: média 0,1775 ms, p95 0,2369, máx 0,3339. r2 Mono dev: 0,1336/0,2125/0,3085; r2 IL2CPP dev: 0,1278/0,2029/0,3884. (Finais, só referência: Mono 0,1387/0,1880; IL2CPP 0,1683/0,2177.) Proxy: chão e 4 caixas, sem malha de cenário real nem root motion. Arquivos `player-*.txt`. |
| ADR-002 | (3) `Evaluate` ≤ 0,15 ms por ator com IK | **NÃO AVALIADO** | Sem Humanoid (bloco 3). |
| ADR-008 | (2) 20 fichas com 10 trocas ≤ 0,2 ms | **NÃO AVALIADO** | A ficha mínima do spike chega ao player na r2, mas o bench de 20 fichas não foi escrito nesta sessão. |
| ADR-009 | (1) Arbitragem de 20 atores ≤ 0,15 ms | **NÃO AVALIADO** | Sem implementação no spike. |
| ADR-005 | (2) Câmera ≤ 0,2 ms com 10 candidatos | **NÃO AVALIADO** | Sem implementação no spike. |
| ADR-006 | (4) Latência de saída de áudio ≤ 36,7 ms | **NÃO AVALIADO** | Exige medição física (microfone ou loopback). Procedimento: build com DSP "Best latency", tocar um clique a cada aperto, gravar teclado e alto-falante com o mesmo microfone a 48 kHz e medir o intervalo entre o som da tecla e o clique, em 20 apertos. |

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

## Próximos passos

1. Emendar o ADR-007 §4: `link.xml` com cada assembly por nome (a r2 comprovou) e validação que confere a lista; depois aceitar.
2. Blocos 3 e 5: importar um Humanoid com dois clipes e configurar URP + VFX Graph no spike (dia 2 do roteiro).
3. Itens manuais para Victor: estalo de animação (ADR-002 2), latência de áudio (ADR-006 4), `ctx.time` com hardware real a 144 Hz (ADR-003 5).
