# Story 007: O orquestrador do LateUpdate chama as etapas 1 a 7 na ordem fixa, com alpha na interpolação e flush só quando nenhum passo rodou

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md` (Game Feel "despausa limpa"; o critério vem do ADR)
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (emenda do aceite do ADR-013 na etapa 7)
**ADR Decision Summary**: Depois do laço, o `LateUpdate` roda numa ordem fixa no orquestrador, não espalhada em scripts: interpolação do filho visual, pose, peças presas a ossos, câmera, flush sem passo, despachante de apresentação e UI.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: O núcleo da ordem é C# puro com participantes registrados por etapa. Só o adaptador (`GameRoot.LateUpdate`, com `DefaultExecutionOrder`) toca a engine.

**Control Manifest Rules (this layer)**:
- Required: ordem do `LateUpdate`, fixa no orquestrador: 1 interpolação do filho visual → 2 pose → 3 peças e efeitos presos a ossos → 4 câmera → 5 flush/liberações/nascimentos se nenhum passo rodou → 6 despachante de apresentação → 7 UI (`IUiFrameDriver.LateTick`)
- Required: atores separam raiz de simulação e filho visual; `IInterpolated` escreve só no filho visual
- Forbidden: escrever na raiz fora do `Tick`

---

## Acceptance Criteria

*Do ADR-003 §4 ("Depois do laço, em `LateUpdate`") — sem critério próprio no GDD:*

- [x] O orquestrador chama, a cada quadro, as etapas 1 (`IInterpolated.Interpolate(alpha)`), 2 (pose), 3 (peças presas a ossos), 4 (câmera), 5 (flush de eventos → liberações → nascimentos, só se nenhum passo rodou no quadro), 6 (despachante de apresentação) e 7 (`IUiFrameDriver.LateTick`), nessa ordem, sem alocar

---

## Implementation Notes

*Do ADR-003 §4 e ADR-013 §3:*

- Participantes registrados na composição por etapa (`LateStage`); a lista congela depois dela. Um participante por etapa em 4 e 7 (câmera e `IUiFrameDriver`); listas em 1, 2, 3 e 6.
- O orquestrador (Foundation) não referencia `IUiFrameDriver` (Presentation): ele chama os participantes por `ILateFrameParticipant { LateStage Stage { get; } void LateTick(); }` (Abstractions; ADR-003 §4, emenda 2026-12-25), e `IUiFrameDriver` estende esse contrato (ADR-013). A etapa 7 é testada com um participante falso de `LateStage` da UI; o caminho crítico do M1 não espera o épico `ui-base`.
- `alpha` vem do `SimulationLoop` (story 006). Depois de um passo manual de debug, `alpha = 1` (story 008).
- `IInterpolated.Capture()` é chamado ao fim de cada `Tick` pelo laço; `Interpolate(alpha)` escreve só no filho visual, como deslocamento local à raiz.
- Etapa 5: a ordem flush → liberações → nascimentos é do ADR-008 e do ADR-009; liberações e nascimentos são chamados pelo contrato do registro de atores (Abstractions), cuja implementação é do épico `atores`.
- O `IUiFrameDriver` é o único consumidor de UI que recebe `IGameClock` e `IGameState` (ADR-013 §4); aqui só a chamada da etapa 7, pelo `ILateFrameParticipant`.
- Teste com fakes que registram a etapa; dois cenários: quadro com 1 passo (etapa 5 não roda) e quadro com 0 passos (etapa 5 roda antes da 6).

---

## Out of Scope

- Story 006: o laço e o `alpha`
- Épicos `animacao`, `camera`, `atores` e a base de UI: os participantes reais de cada etapa

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/LateFrameOrchestrator.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/LateStage.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/LateFrameOrchestratorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ordem das etapas do `LateUpdate` (fakes de cada etapa gravando num registro comum)
  - Given: um `ILateFrameParticipant` falso por etapa 1–7 (o da 7 faz o papel do `IUiFrameDriver`), com `alpha` conhecido vindo do laço
  - When: o orquestrador roda um quadro em que nenhum passo rodou
  - Then: o registro é exatamente 1 (`Interpolate(alpha)` com o alpha do laço), 2, 3, 4, 5a flush → 5b liberações → 5c nascimentos, 6, 7 (`LateTick` do participante de UI)
  - Given: um quadro em que ao menos um passo rodou
  - Then: a etapa 5 inteira não é chamada; as demais sim, na mesma ordem
  - Given: orquestrador aquecido
  - Then: `Assert.That(() => orchestrator.LateTick(), Is.Not.AllocatingGCMemory())`
  - Edge cases: etapa sem nenhum inscrito é pulada sem erro; escala 0 (pausa) continua chamando 1, 4, 6 e 7 a cada quadro; vários `IInterpolated` recebem o mesmo alpha

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/LateFrameOrchestratorTests.cs`: must exist and pass

**Status**: [x] EditMode 294/294 — production/qa/evidence/sprint-003-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-006-simulation-loop-passo-fixo.md`
- Unlocks: `production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md`, `production/epics/bootstrap/story-024-game-time-bridge.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-003-editmode.xml`
**Reviewed by**: implementação pelo Codex; revisão de código e de QA pelo Igris no Claude Code, independente do implementador. EditMode 294/294, Check-Assemblies OK (13 asmdefs).

## Calls beyond the design

- LateStage usa o número da etapa como valor. Câmera e UI são únicas (duplicata lança exceção). As etapas 1 e 5 são executadas pelo próprio SimulationLoop.
