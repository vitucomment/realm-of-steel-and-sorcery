# Story 006: O SimulationLoop executa Tick(1/60) pelo acumulador double, na ordem das etapas 0 a 6b, com teto de passos e descarte do excesso

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md` (regra 9; o critério vem do ADR, o GDD não tem critério próprio para o laço)
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (com as emendas do ADR-008 e do ADR-009 na ordem do `Tick`)
**ADR Decision Summary**: Um laço próprio em passo fixo de 1/60 s de tempo de jogo roda no `Update` do `GameRoot`, alimentado por `Time.unscaledDeltaTime × escala_tempo_jogo`, e executa os `ISimulationStep` registrados por etapa; a física fica em modo `Script` com `SyncTransforms` na etapa 3b.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: O núcleo do laço é C# puro, testado com delta injetado. O adaptador usa `Time.unscaledDeltaTime`, `Physics.simulationMode = SimulationMode.Script`, `Physics.autoSyncTransforms = false` e `Physics.SyncTransforms()`; os três últimos **não estão na referência local** (ADR-003, Verification Required 1): verificar no 6.7 na primeira execução. `DefaultExecutionOrder` no `GameRoot` deixa o laço antes de qualquer script de jogo.

**Control Manifest Rules (this layer)**:
- Required: o `SimulationLoop` roda no `Update` do `GameRoot` em passo fixo de 1/60 s, com acumulador `double` alimentado por `Time.unscaledDeltaTime × escala_tempo_jogo`
- Required: ordem do `Tick`: 0 pré-passo do registro de atores → 1 Input e IA → 2 Arbitragem → 3 `ActionPlayer.Tick` + Locomoção → 3b `Physics.SyncTransforms()` → 4 varredura de golpes → 5 Dano → 6 soltura de guarda e forçados → 6b `EventFlush`
- Required: `max_passos_por_quadro` vem de dados (5 em release, 16 em desenvolvimento); o excesso do acumulador é descartado, nunca acumulado
- Forbidden: `FixedUpdate`, `Time.deltaTime`, `Time.time` ou corrotinas com `WaitForSeconds` para lógica de jogo
- Guardrail: no máximo `max_passos_por_quadro` passos por quadro; a 60 fps, 1 passo; zero alocação por passo (`Is.Not.AllocatingGCMemory()`)

---

## Acceptance Criteria

*Do ADR-003 §4 e Implementation Guidelines (sem critério próprio no GDD):*

- [x] O `SimulationLoop` soma `unscaledDelta × GameScale` a um acumulador `double`, executa `Tick(1/60)` enquanto houver ao menos 1/60 s acumulado e `passos < max_passos_por_quadro`, chama os `ISimulationStep` registrados na ordem das etapas 0, 1, 2, 3, 3b, 4, 5, 6 e 6b (dentro da etapa, na ordem do `BootstrapConfig`), descarta o excesso com aviso quando o teto corta passos, expõe `alpha = acumulador / (1/60)` e não aloca por passo

---

## Implementation Notes

- *Da estrutura-003 (LP-CODE-REVIEW, 2026-12-25):* exceção de um assinante propaga do `Flush` do canal e os assinantes seguintes daquele canal perdem o lote (comportamento testado). O laço que dá flush em todos os canais na subetapa 6b deve proteger cada `Flush` (try/catch por canal, com diagnóstico), para que um assinante com defeito não derrube o flush dos canais seguintes no mesmo passo.

- *Da estrutura-002 (LP-CODE-REVIEW, 2026-12-25):* `SimStage` nasceu em `Abstractions/Composition/SimStage.cs` sem valores. Esta story fixa os valores **explícitos** (1–6, mais `PhysicsSync` para 3b e `EventFlush` para 6b), porque a ordem do passo depende deles; não confiar na numeração implícita.

*Do ADR-003 §4 e Implementation Guidelines; ADR-007 §4 (ordem dos `ISimulationStep`):*

- `SimStage` (enum em Abstractions; a numeração 1–6 é a da regra 15 do GDD 5; 3b = `PhysicsSync`, 6b = `EventFlush`). Etapa 0 = pré-passo do registro de atores (ADR-009).
- O registro de `ISimulationStep` é feito só na composição; depois dela a lista é congelada (array pré-alocado por etapa).
- Pseudocódigo do ADR-003 §4: acumulador += delta × escala; enquanto acumulador ≥ 1/60 e passos < max: `Tick`; acumulador −= 1/60. Se passos == max, descartar o excesso e registrar aviso (o Debug mostra o aviso na tela, story 032).
- `SimTick` (`Index`, `Dt` = 1/60) é passado por `in`.
- Etapa 3b: `Physics.SyncTransforms()` por um participante interno com engine; não há `Physics.Simulate` no MVP. A configuração `SimulationMode.Script` e `autoSyncTransforms = false` é aplicada na composição.
- Etapa 6b: o laço esvazia os canais `StepEventChannel` (épico estrutura, story 003) na ordem fixada pela composição. O flush sem passo (no `LateUpdate`) é da story 007.
- Para o Input (1), o laço calcula, por passo, o instante real do fim do passo (interpolação entre início e fim do quadro pela fração do acumulador consumida; ADR-003 §5) e o expõe para o consumo de bordas. O consumo é do épico input.
- `ISimulationDebugControl` (ADR-003 §4, emenda 2026-12-25) é implementado junto do laço e do `GameClock`: o passo manual aceito roda no próximo `Update`, depois da fila de transições, fora do acumulador e com `alpha = 1` (regra da story 008); o laço conta os passos cortados do quadro e os expõe em `StepsClippedLastFrame` (leitura do aviso pelo painel da story 032).
- Teste com fakes de `ISimulationStep` que registram a etapa num buffer pré-alocado; deltas de 1/30, 1/60, 1/144 e um salto de 1 s.

---

## Out of Scope

- Story 007: a ordem do `LateUpdate`, a interpolação e o flush sem passo
- Story 008: o passo manual de debug (F5)
- Épico `atores`: o pré-passo do registro (etapa 0) em si
- Story 010: o `GameRoot` que chama o laço no `Update`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SimulationLoop.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SimTick.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/PhysicsSyncStep.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/SimulationLoopTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: laço de passo fixo (relógio e passos falsos que registram a ordem)
  - Given: escala 1 e um quadro de 1/30 s
  - When: o laço roda
  - Then: 2 `Tick(1/60)`; com quadro de 1/120 s, 0 ticks no primeiro quadro e 1 no segundo; `alpha == acumulador / (1/60)` após cada quadro
  - Given: um passo falso registrado em cada etapa 0, 1, 2, 3, 3b, 4, 5, 6, 6b, dois deles na mesma etapa
  - Then: a chamada segue as etapas nessa ordem e, dentro da etapa, a ordem do `BootstrapConfig`
  - Given: um quadro de 0.5 s com `max_passos_por_quadro` = 4 (config de teste)
  - Then: exatamente 4 ticks, um aviso de passos cortados, acumulador < 1/60 depois
  - Given: laço aquecido
  - Then: `Assert.That(() => loop.Advance(dt), Is.Not.AllocatingGCMemory())`
  - Edge cases: escala 0 → nenhum tick e acumulador parado; escala 0.5 com quadro 1/30 → 1 tick; 600 quadros de 1/60 dão 600 ticks (acumulador `double` sem deriva)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/SimulationLoopTests.cs`: must exist and pass

**Status**: [x] EditMode 294/294 — production/qa/evidence/sprint-003-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-004-escala-de-tempo-f1.md`, `production/epics/estrutura/story-003-step-event-channel-buffer-duplo.md`
- Unlocks: `production/epics/bootstrap/story-007-orquestrador-do-late-update.md`, `production/epics/bootstrap/story-008-passo-manual-de-debug.md`, `production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-003-editmode.xml`
**Reviewed by**: implementação pelo Codex; revisão de código e de QA pelo Igris no Claude Code, independente do implementador. EditMode 294/294, Check-Assemblies OK (13 asmdefs).

## Calls beyond the design

- SimStage com valores fixos (PhysicsSync = 7, EventFlush = 8) e ordem do ADR por tabela. Dentro da etapa, a ordem é a do array entregue pela composição (o BootstrapConfig não lista passos). Exceções só são capturadas em 6b. PhysicsSyncStep põe Physics.simulationMode = Script sem chamar Simulate. RequestSingleStep devolve false até bootstrap-008. SimTick ganhou RealEndTime. ProjectSettings/DynamicsManager.asset foi reserializado pela Unity 6.7.
