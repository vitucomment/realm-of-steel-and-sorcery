# Story 004: F1 — intensidade 0.75 dá 2.7 m/s, 0.5 dá 1.6 m/s e `correndo` dá 5.8 m/s

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: A Locomoção integra a velocidade livre dos atores em Livre na etapa 3, com o passo fixo de 1/60 s de tempo de jogo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Fórmula pura, testada em EditMode sobre o `LocomotionSolver` (sem cena).

**Control Manifest Rules (this layer)**:
- Required: Frame data e Locomoção leem o yaw da câmera pelo instantâneo de entrada, nunca direto (ADR-005, emenda C12)
- Forbidden: LINQ ou closures no passo
- Guardrail: Locomoção ≤ 0,5 ms por passo com 20 atores

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 1 (F1):*

- [ ] **GIVEN** intensidade 0.75 sem correr e mult_vel 1, **THEN** v_alvo = 2.7 m/s. **GIVEN** intensidade 0.5, **THEN** 1.6. **GIVEN** `correndo`, **THEN** 5.8.

---

## Implementation Notes

*Do GDD, F1 e Core Rules 2 e 4:*

- `LocomotionSolver.TargetSpeed(in MoveIntent, in LocomotionDefinition, float multVel)`: `correndo && m > 0` → `vel_corrida`; `m ≤ limiar_andar` → `vel_andar × m / limiar_andar`; senão interpolação andar→trote; depois `× clamp(mult_vel, …)` (story 005).
- Contrato decidido pelo TD (lote 2026-12-25, #19), em `Realm.Foundation.Abstractions` (pasta `Locomotion/`, mesmo namespace): `MoveIntent { Float2 DirectionWorldXZ (unitária ou zero); float Intensity (0–1); bool Running; ActorId FacingTarget (None = sem alvo) }` e `IMoveIntentSink { void SetIntent(ActorId actor, in MoveIntent intent); }`. A Locomoção (3) implementa o sink; Input (1) e IA (20) chamam na etapa 1. A intenção vale só no passo em que foi dada: sem chamada no passo, intenção zero. `Running` é o `correndo` do GDD. Não há aresta Input → Locomoção.
- Testes com tolerância de 1e-4 m/s; valores da definição de teste vêm de uma fábrica com os padrões do GDD.

---

## Out of Scope

- Story 005: limites do multiplicador
- Story 006: aceleração até o alvo
- Story 024: intenção com direção nula

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSolver.cs`
- Usa (criados em estrutura/story-002): `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Locomotion/MoveIntent.cs`, `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Locomotion/IMoveIntentSink.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/TargetSpeedTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*Contrato de intenção decidido (`MoveIntent` / `IMoveIntentSink`, Abstractions): o teste chama `LocomotionSolver.TargetSpeed` direto e não depende do canal; `correndo` é `MoveIntent.Running`.*

- **AC-1**: F1, velocidade alvo por faixa de intensidade
  - Given: definição da fábrica com os padrões do GDD e mult_vel 1
  - When: `TargetSpeed` é chamado com intensidade 0,75 sem `correndo`; com 0,5 sem `correndo`; com `correndo` e intensidade 1
  - Then: 2,7, 1,6 e 5,8 m/s respectivamente (tolerância 1e-4)
  - Edge cases: intensidade 0 → 0; intensidade 0,25 → 0,8 (andar proporcional); intensidade 1 sem correr → 3,8; `correndo` com intensidade 0 → 0 (não corre parado); `correndo` com intensidade 0,3 → 5,8 (regra `correndo && m > 0`)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/TargetSpeedTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 001; `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`MoveIntent`, `IMoveIntentSink`)
- Unlocks: story 005, story 006, story 008, story 009, story 024
