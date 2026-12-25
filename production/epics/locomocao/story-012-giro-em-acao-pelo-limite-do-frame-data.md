# Story 012: Em ação, o yaw do passo é o giro do clipe mais o giro até o alvo limitado por `GetTurnLimit`

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual (emendas C5 e C10)
**ADR Decision Summary**: A Locomoção é dona do yaw da raiz: em ação aplica `yaw_total = YawDeg_clipe + clamp(yaw_intencao, ±GetTurnLimit × dt)`, com `dt` em tempo de ação, depois rotaciona o delta XZ pela frente nova.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Cálculo puro em EditMode com dublês de `IActionArbiter` (`GetTurnLimit`) e `IActionClockProvider` (`Get(ActorId)` devolve o `IActionClock` do ator, com a velocidade efetiva).

**Control Manifest Rules (this layer)**:
- Required: ordem giro → rotação do delta → `Move` (ADR-010, emendas C10 e C14)
- Required: Locomoção lê o yaw e o alvo pelo instantâneo de entrada (`IInputSnapshotReader.Current`; para inimigos, `MoveIntent.FacingTarget`), nunca direto da câmera

---

## Acceptance Criteria

*Do GDD, Core Rules 9, com ADR-002 (Ordem dentro do passo, item b):*

- [ ] Em ação, com `YawDeg` do clipe 2° no passo, `GetTurnLimit` 540°/s, velocidade de ação 1 e alvo a 40°, o yaw do passo é 2° + 9° = 11° e o delta XZ do root motion é rotacionado pela frente já girada; com `GetTurnLimit` 0, o yaw é só o do clipe

---

## Implementation Notes

*Do ADR-002 (Ordem dentro do passo b, c) e GDD Core Rules 9:*

- `dt` do limite é o tempo de ação do passo (1/60 × velocidade efetiva do `IActionClock` obtido por `IActionClockProvider.Get(actor)`, sem guardar a referência além da iteração): com hit-stop o giro também para.
- `yaw_intencao`: ângulo até o alvo travado (`InputStepSnapshot.LockTarget`) ou, sem alvo, até a direção da intenção (`MoveIntent.DirectionWorldXZ`); para inimigos, `FacingTarget`/intenção da IA entregues por `IMoveIntentSink`.
- O limite e a semântica por fase são do Frame data (frame-data story 017); aqui só a aplicação.
- Rotação do delta: `PlanarXZ` local à raiz → mundo pelo yaw novo (não pelo anterior).

---

## Out of Scope

- Cálculo de `GetTurnLimit` por janela: frame-data story 017

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/ActionTurnTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: giro em ação = giro do clipe + giro até o alvo limitado por `GetTurnLimit`
  - Given: ator Em ação, `YawDeg` do clipe 2° no passo, dublê de `GetTurnLimit` 540°/s, velocidade de ação 1 (dt de ação 1/60), alvo a 40° da frente, `PlanarXZ` do passo (0, 0,1) local
  - When: um passo roda
  - Then: o yaw do passo é 11° (± 1e-3); o delta aplicado em mundo é (0, 0,1) rotacionado pelo yaw novo (frente já girada), não pelo anterior
  - Given: `GetTurnLimit` 0
  - Then: o yaw do passo é 2°
  - Edge cases: velocidade de ação 0 (hit-stop) → giro do limite 0; velocidade 0,5 → 4,5°; alvo a −40° gira −9°; alvo a 5° não ultrapassa o alvo; sem alvo usa a direção da intenção; giro do clipe negativo soma com sinal

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/ActionTurnTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 007, story 011; `production/epics/frame-data/story-017-giro-na-preparacao-e-zero-na-ativa.md`
- Unlocks: story 020
