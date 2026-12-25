# Story 008: F4 — travado a norte com intenção a leste, o corpo encara o alvo e anda de lado a 2.2 m/s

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

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual (com ADR-005, emenda C12)
**ADR Decision Summary**: A Locomoção publica a velocidade local ao animador por `IActionPlayer.SetLocomotionState(in LocomotionAnimState)` (emenda do lote 2026-12-25, #21); o alvo travado do jogador chega pelo instantâneo de entrada, e a posição do alvo vem de `ILocomotionReader`, nunca do Transform visual.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: `LocomotionAnimState.LocalVelocity` usa `Float2` de `Realm.Shared` (emenda C2 do ADR-002); tipo em `Realm.Foundation.Animation`. Cálculo puro testado em EditMode com dublês do instantâneo e do `IActionPlayer`.

**Control Manifest Rules (this layer)**:
- Required: leitores da simulação usam o instantâneo de entrada do passo e a raiz de simulação do alvo lida em `ILocomotionReader`
- Forbidden: ler o Transform do ponto de trava ou do filho visual na simulação

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 5 (F4):*

- [ ] **GIVEN** alvo travado a norte e intenção para leste, **THEN** o corpo permanece virado ao alvo (± 2°) e a velocidade é 2.2 m/s para leste; a direção local enviada ao 4 é (1, 0).

---

## Implementation Notes

*Do GDD, F4, Core Rules 6 e States and Transitions:*

- Regime Guarda: Livre (Frame data) + alvo de guarda + sem `correndo`. Alvo do jogador = alvo travado do instantâneo de entrada (épico `production/epics/input/`, que lê o `ICameraState`); alvo dos inimigos = alvo de guarda da IA, entregue no mesmo ponto de entrada da intenção (`IMoveIntentSink.SetIntent`, story 004: campo `MoveIntent.FacingTarget`). O alvo do jogador vem do `InputStepSnapshot.LockTarget` lido por `IInputSnapshotReader.Current` (Abstractions; sem aresta Input → Locomoção).
- `v_alvo_vetor = direção_intenção × m × vel_guarda × clamp(mult_vel, …)`, acelerada pela F2; corpo gira para o alvo a até `vel_giro_guarda`.
- `direção_local = rotacionar(direção_intenção, −ψ_corpo)` vai ao `IActionPlayer.SetLocomotionState` (campo `LocalVelocity` do `LocomotionAnimState`) como parte da saída da story 010.
- O alvo morto ou solto: a Locomoção segue o que estiver publicado no passo seguinte (GDD, Edge Cases); o teste troca o alvo para nenhum e confere a volta a Livre no passo seguinte.

---

## Out of Scope

- Story 009: `correndo` quebra a guarda
- Escolha e troca do alvo travado: épico `production/epics/camera/`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSolver.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionRegime.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/GuardTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*A direção local é conferida no `LocalVelocity` que a Locomoção entrega ao `SetLocomotionState` (dublê de `IActionPlayer`; canal decidido, story 010). Convenção assumida: x = lado (+ direita), y = frente; confirmar contra o `Float2` do ADR-002.*

- **AC-1**: F4, guarda lateral encarando o alvo
  - Given: ator na origem virado a norte, alvo travado no `InputStepSnapshot.LockTarget` (dublê de `IInputSnapshotReader`), com posição (0, 0, 10) lida por um dublê de `ILocomotionReader`, sem `correndo`, mult_vel 1
  - When: intenção para leste (+X), intensidade 1, por 30 passos
  - Then: regime Guarda; em todos os passos o yaw fica a ± 2° da direção ao alvo; depois da aceleração (≥ 9 passos) a velocidade é 2,2 m/s (± 1e-3) em +X; a `LocalVelocity` enviada ao dublê de `SetLocomotionState` aponta para (1, 0) (± 1e-3)
  - Given: o alvo some do instantâneo num passo
  - Then: no passo seguinte o regime é Livre e o corpo passa a girar para a intenção
  - Edge cases: mult_vel 2,0 limita a guarda a 2,86 m/s; ator começando virado a sul gira para o alvo a no máximo 6° por passo (360°/s); o alvo se movendo ao redor mantém ± 2° enquanto a variação angular por passo for ≤ 6°; posição do alvo lida só da raiz de simulação (o Transform visual do dublê é deslocado e o resultado não muda)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/GuardTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 005, story 007; `production/epics/input/story-009-instantaneo-de-entrada-e-correndo.md` (contrato `InputStepSnapshot` / `IInputSnapshotReader`, em Abstractions)
- Unlocks: story 009, story 010
