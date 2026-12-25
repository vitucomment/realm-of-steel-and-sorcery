# Story 006: F4 em Jogando faz o pedido de pausa "debug" (estado Passo a passo) e o segundo F4 o retira; fora de Jogando, F4 não faz pedido

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 2, States and Transitions: Passo a passo)
**Requirement**: `TR-debug-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§4, passo manual de debug)
**ADR Decision Summary**: Pausa, lentidão e passo de debug saem de um lugar só, o `GameClock`; o passo manual de 1/60 s só existe sob pausa exclusiva de debug.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Risco herdado do ADR-003. Nada de `Time.timeScale`.

**Control Manifest Rules (this layer)**:
- Required: pausa por pedido com motivo ao `IGameClock`
- Forbidden: alterar `Time.timeScale` ou `Time.fixedDeltaTime`; estado estático
- Guardrail: nenhum

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 2 e States and Transitions), escopo desta story:*

- [ ] Em Jogando, a borda `DebugPause` (F4) faz um pedido `RequestPause(PauseReason.Debug)` e o Debug entra em Passo a passo; a segunda borda descarta esse pedido e o Debug sai de Passo a passo; fora de Jogando, F4 não faz pedido

---

## Implementation Notes

- O pedido do F4 é um `IDisposable` próprio, separado do pedido do console (story 005). "Pausa exclusiva de debug" significa que os pedidos ativos são só de motivo debug; isso é calculado pelo Bootstrap, não pelo núcleo: `ISimulationDebugControl.RequestSingleStep` (story 007) só é aceito quando o único pedido de pausa ativo tem `PauseReason.Debug`.
- Se o Bootstrap descarta o pedido (troca de estado), o núcleo sai de Passo a passo no quadro seguinte ao ver `IGameClock.IsPaused`/estado; não re-pede sozinho.
- F4 funciona com o console fechado ou aberto.

---

## Out of Scope

- Story 007: F5 (passo único)
- Story 005: pausa do console

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Stepping/DebugPauseController.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DebugPauseControllerTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F4 entra e sai da pausa de debug
  - Given: fonte de atalhos falsa, relógio e estado falsos, estado Jogando
  - When: borda `DebugPause`
  - Then: 1 `RequestPause(PauseReason.Debug)` e o Debug em Passo a passo
  - When: segunda borda `DebugPause`
  - Then: o `IDisposable` desse pedido é descartado e o Debug sai de Passo a passo
  - Given: estado Derrota (e Carregando)
  - When: borda `DebugPause`
  - Then: zero pedidos; o Debug não entra em Passo a passo
  - Edge cases: F4 com o console aberto e o pedido do console ativo cria um segundo pedido independente, e o segundo F4 descarta só o seu; o Bootstrap descarta o pedido (estado vai a Derrota): no quadro seguinte o Debug sai de Passo a passo e não pede de novo

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DebugPauseControllerTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`; épico `bootstrap` (`production/epics/bootstrap/EPIC.md`, `IGameClock.RequestPause`, `PauseReason.Debug`; `ISimulationDebugControl`, bootstrap/story-004, 006 e 008)
- Unlocks: `production/epics/debug/story-007-f5-passo-unico.md`
