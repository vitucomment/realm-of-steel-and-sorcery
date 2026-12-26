# Story 003: Depois do Tick, prevFrame e curFrame vêm do relógio de ação do ator, com base −1 após uma troca de ação

> **Epic**: Frame data e arbitragem
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Core Rules, regra 4)
**Requirement**: `TR-framedata-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§2 e §5; com ADR-002 para `IActionClock`)
**ADR Decision Summary**: `prevFrame` e `curFrame` são o `IActionClock.ReferenceFrame` antes e depois do último `Tick`; depois de um `PlayAction` na etapa 2, `prevFrame = −1` para os intervalos, para que uma janela no quadro 0 seja detectada.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. O relógio é o contrato `IActionClock` de Abstractions; nos testes, um relógio falso com quadro controlado.

**Control Manifest Rules (this layer)**:
- Required: tempo de combate só pelo `IActionClock` (ADR-002)
- Forbidden: nunca usar `Time` ou o passo real para janelas ou idade do buffer
- Forbidden: o 5 nunca referencia `Realm.Foundation.Animation` nem `IActionPlayer`

---

## Acceptance Criteria

*Do ADR-009 §2 e §5, escopo desta story:*

- [x] Ao processar o lote do fim da etapa 3, o 5 grava `curFrame` = `ReferenceFrame` do relógio do ator e `prevFrame` = o `curFrame` anterior; num passo em que a etapa 2 chamou `PlayAction`, `prevFrame` vale −1; com o relógio congelado, `prevFrame` = `curFrame`

---

## Implementation Notes

*Do ADR-009 §2, §5 e do diagrama da etapa 3:*

- O 5 roda um `ISimulationStep` na etapa 3, depois do `ActionPlayer.Tick` de todos os atores (ordem dentro da etapa pelos dados da composição, épico `bootstrap`).
- O relógio de cada ator vem de `IActionClockProvider { IActionClock Get(ActorId actor); }` (Abstractions), implementado pelo serviço de ActionPlayers do 4 (ADR-002 Key Interfaces). Devolve o relógio pré-criado do slot, sem alocação; para ator não vivo, um relógio nulo (congelado, quadro 0) e diagnóstico. **A referência devolvida nunca é guardada além da iteração corrente.** O teste usa um `FakeActionClockProvider`.
- Guardar, por slot, um bit "trocou de ação neste passo", ligado pela etapa 2 e consumido aqui.

---

## Out of Scope

- Story 010: envelhecimento do buffer pelo mesmo avanço
- Story 019: varredura de sinais no mesmo lote

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/FrameDataPostTickStep.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ReferenceFrameTrackingTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/FakeActionClock.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/FakeActionClockProvider.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `prevFrame`/`curFrame` gravados no lote do fim da etapa 3
  - Given: um ator em EmAcao com relógio falso em `ReferenceFrame` 10
  - When: o relógio avança para 11 e o passo da etapa 3 do 5 processa o lote
  - Then: `prevFrame` = 10 e `curFrame` = 11 (`GetReferenceFrame` = 11)
  - Given: a etapa 2 chamou `PlayAction` neste passo e o relógio da ação nova está em 1
  - Then: `prevFrame` = −1 e `curFrame` = 1; no passo seguinte, sem troca, `prevFrame` volta a ser o `curFrame` anterior
  - Given: relógio congelado em 10 (`IsFrozen`)
  - Then: `prevFrame` = `curFrame` = 10 em todos os passos congelados
  - Edge cases: dois atores com relógios diferentes não se misturam (provedor por `ActorId`); o bit "trocou de ação" é consumido e não vaza para o passo seguinte; troca de ação com o relógio já congelado no passo da troca
  - Provedor: o teste usa um `FakeActionClockProvider`; ator não vivo recebe o relógio nulo (congelado, quadro 0) com diagnóstico; nenhuma referência de relógio é guardada entre passos

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ReferenceFrameTrackingTests.cs`: must exist and pass

**Status**: [x] EditMode 557/557 — production/qa/evidence/sprint-008-editmode.xml

---

## Dependencies

- Depends on: `production/epics/frame-data/story-002-estado-por-slot-e-ciclo-de-vida.md`
- Unlocks: `production/epics/frame-data/story-005-invencibilidade-quadro-a-quadro.md`, `production/epics/frame-data/story-006-avaliacao-por-intervalo-na-queda-de-quadros.md`, `production/epics/frame-data/story-010-idade-do-buffer-congela-no-hit-stop.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: ArbiterClockTests 5/5: curFrame do relógio e prevFrame do curFrame anterior; passo com PlayAction dá prevFrame −1 e o bit é consumido uma vez; relógio congelado dá prevFrame = curFrame; FrameClockStep na etapa 3 passing
**Test Evidence**: `production/qa/evidence/sprint-008-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 557/557.

## Calls beyond the design

- Bit SwitchedThisStep no ArbiterSlot, ligado pela etapa 2 e consumido em ReadClocks; relógio nulo (ator sem relógio) é pulado
- FakeActionClockProvider e demais fakes em Tests/EditMode/Core/FrameData/Fakes
