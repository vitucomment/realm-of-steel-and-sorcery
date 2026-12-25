# Story 004: F1 — intensidade 0.75 dá 2.7 m/s, 0.5 dá 1.6 m/s e `correndo` dá 5.8 m/s

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: A Locomoção integra a velocidade livre dos atores em Livre na etapa 3, com o passo fixo de 1/60 s de tempo de jogo.
**ADR Version**: 2026-12-24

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
- `MoveIntent` = (direção unitária no plano XZ, intensidade 0–1, `correndo`). O formato é do Input (GDD regra 2; dono do formato: épico `production/epics/input/`). Nenhum ADR fixa o tipo nem o canal pelo qual Input e IA entregam a intenção: esta story cria o struct em `Realm.Core.Locomotion` e o ponto de entrada `ILocomotionIntentSink.SetIntent(ActorId, in MoveIntent)`, sujeitos à confirmação do technical-director (ver relatório do épico).
- Testes com tolerância de 1e-4 m/s; valores da definição de teste vêm de uma fábrica com os padrões do GDD.

---

## Out of Scope

- Story 005: limites do multiplicador
- Story 006: aceleração até o alvo
- Story 024: intenção com direção nula

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSolver.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/MoveIntent.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/ILocomotionIntentSink.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/TargetSpeedTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*Depende do contrato de intenção (`MoveIntent` / `ILocomotionIntentSink`) no lote do technical-director: o teste chama `LocomotionSolver.TargetSpeed` direto e não depende do canal; só a construção do `MoveIntent` muda se o formato mudar.*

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

- Depends on: story 001
- Unlocks: story 005, story 006, story 008, story 009, story 024
