# Story 009: Travado e `correndo`, o regime é Livre a 5.8 m/s e o corpo gira para o movimento

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: A Locomoção publica velocidade e regime ao animador; em Livre e Guarda o giro é o da F3 do GDD 3, aplicado pela Locomoção (emenda C10).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Lógica de regime pura, testada em EditMode.

**Control Manifest Rules (this layer)**:
- Forbidden: LINQ ou closures no passo

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 6 (regra 7):*

- [ ] **GIVEN** alvo travado e `correndo`, **THEN** o regime é Livre, a velocidade é 5.8 m/s e o corpo gira para a direção do movimento.

---

## Implementation Notes

*Do GDD, Core Rules 7, States and Transitions e Edge Cases:*

- A seleção de regime é uma função pura de (estado do Frame data, alvo de guarda, `correndo`, intensidade): `EmAcao` vence; `correndo && m > 0` → Livre; alvo presente → Guarda; senão Livre.
- Soltar `correndo` com alvo: volta à Guarda, gira para o alvo a `vel_giro_guarda` e a velocidade desce para `vel_guarda` pela desaceleração da F2 (GDD, Edge Cases); este caso entra no mesmo teste como segundo cenário, pois é a mesma função.
- Sem stamina nem limite de tempo (decisão de 2026-12-24).

---

## Out of Scope

- Regime Em ação: stories 011–013

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionRegime.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/RunBreaksGuardTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: travado e `correndo`, regime Livre a 5,8 m/s girando para o movimento
  - Given: alvo travado a norte, intenção para leste com intensidade 1 e `correndo`
  - When: o regime é escolhido e o solver roda 30 passos
  - Then: regime Livre em todos os passos; velocidade 5,8 m/s (± 1e-3) em +X depois da aceleração; o yaw converge para leste (± 0,5°) a até 12° por passo
  - Given: o mesmo cenário e `correndo` solto
  - Then: regime Guarda no passo seguinte; o corpo gira de volta ao alvo a até 6° por passo; a velocidade desce para 2,2 m/s pela desaceleração (24 m/s²), sem salto
  - Edge cases: `correndo` com intensidade 0 e alvo → Guarda; `EmAcao` vence `correndo` (regime Em ação); a tabela de seleção (`EmAcao`, `correndo && m > 0`, alvo, nada) coberta caso a caso; sem limite de tempo correndo (600 passos seguidos continuam Livre)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/RunBreaksGuardTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 006, story 008
- Unlocks: story 010
