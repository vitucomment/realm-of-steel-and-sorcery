# Story 004: A escala F1 vale 0,1 com lentidões 0,1 e 0,5, sobe ao piso 0,05 com pedido 0,0 e é 0 com pausa ativa

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: `GameClock` expõe `GameScale` (F1), aplicada no início de cada quadro; `Time.timeScale` fica sempre em 1 e só o relógio do jogo escala.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. Nenhuma escrita em `Time.timeScale`.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca alterar `Time.timeScale` nem `Time.fixedDeltaTime` [engine_timescale_write]
- Forbidden: nunca alterar `BootstrapConfig` em runtime
- Required: todo número de design vive em dados (aqui, o `BootstrapConfig`)

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 13 (F1):*

- [x] **GIVEN** pedidos de lentidão 0.1 e 0.5, **WHEN** a escala é calculada, **THEN** = 0.1. **GIVEN** um pedido 0.0, **THEN** = 0.05. **GIVEN** pausa ativa, **THEN** = 0 independentemente dos pedidos

---

## Implementation Notes

*Do GDD F1 e ADR-003 §3:*

- `escala_tempo_jogo = (pedidos_pausa > 0) ? 0 : clamp(clamp(menor_lentidao, escala_min_lentidao, 1) × mult_debug, 0, escala_max)`.
- `menor_lentidao` = mínimo dos pedidos ativos, 1 sem pedidos. Nunca multiplicar pedidos.
- `escala_min_lentidao` (0.05–0.5) vem do `BootstrapConfig`; `escala_max` = 4 é constante. `mult_debug` (0.1–4, só dev; 1 em release) é estado de runtime do `GameClock`, escrito por `ISimulationDebugControl.SetDebugTimeScale(float)` (contrato em `Realm.Foundation.Bootstrap`, ADR-003 §4, emenda 2026-12-25) e lido por `DebugTimeScale`; `SetDebugTimeScale` limita o valor a 0,1–4, e o comando do debug recusa fora da faixa antes (story 032), não aqui.
- `escala_tempo_jogo` também é zero fora de Jogando, por uma fonte interna ligada ao estado (ADR-003, "Tempo na Derrota"); a espera de `t_congelar_derrota` (0,5 s de tempo real) antes de zerar na Derrota é coberta pela story 022.
- `RequestSlowdown(float value, float gameSeconds)` devolve `IDisposable`; a contagem da duração é a story 005.

---

## Out of Scope

- Story 005: duração da lentidão em tempo de jogo
- Story 006: o acumulador que consome a escala

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameClock.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameScaleFormula.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/BootstrapConfig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/GameScaleFormulaTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F1, a escala de tempo de jogo (`escala_min_lentidao` 0.05 e `escala_max` 4 vindos de um `BootstrapConfig` de teste; `mult_debug` 1 por `ISimulationDebugControl.DebugTimeScale`)
  - Given: pedidos de lentidão 0.1 e 0.5, sem pausa
  - Then: escala == 0.1 (tolerância 1e-6)
  - Given: um pedido 0.0
  - Then: escala == 0.05
  - Given: pausa ativa com os pedidos acima
  - Then: escala == 0
  - Edge cases: sem pedidos → 1; `mult_debug` 4 com lentidão 1 → 4; `mult_debug` 4 com lentidão 0.5 → 2; `SetDebugTimeScale` com valor fora de 0.1–4 fica limitado à faixa; pedido 1.5 é limitado a 1; dois pedidos 0.1 dão 0.1, não 0.01

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/GameScaleFormulaTests.cs`: must exist and pass

**Status**: [x] EditMode 294/294 — production/qa/evidence/sprint-003-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-002-pausa-por-pedidos-e-foco.md`
- Unlocks: `production/epics/bootstrap/story-005-lentidao-em-tempo-de-jogo.md`, `production/epics/bootstrap/story-006-simulation-loop-passo-fixo.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-003-editmode.xml`
**Reviewed by**: implementação pelo Codex; revisão de código e de QA pelo Igris no Claude Code, independente do implementador. EditMode 294/294, Check-Assemblies OK (13 asmdefs).

## Calls beyond the design

- O piso de lentidão vale antes do multiplicador F1 de depuração, que fica limitado a [0,1; 4] e só existe em build de desenvolvimento.
