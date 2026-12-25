# Story 014: Empurrão de 4 m/s com tau 0.15 recua 0.6 m, igual a 30 e 60 Hz

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (§4)
**ADR Decision Summary**: O Impacto chama `IPushSink.ApplyPush(actor, v0)`; um empurrão novo substitui o anterior; por passo, deslocamento `= v × tau × (1 − exp(−dt_local / tau))` e `v ← v × exp(−dt_local / tau)`, com `dt_local = (1/60) × EffectiveSpeed`; zerado abaixo de 0,01 m/s; somado em qualquer regime.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Integração pura em EditMode (`PushIntegrator`); sem física.

**Control Manifest Rules (this layer)**:
- Required: empurrão pela integral analítica da F5 com o tempo local do ator
- Forbidden: integrar empurrão por Euler

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 9 (F5):*

- [ ] **GIVEN** empurrão de 4 m/s com tau 0.15, **THEN** o recuo total é 0.6 m ± 0.03. Repetir a 30 e 60 Hz sem obstáculos e comparar o deslocamento em 0,5 s com 0,6 × (1 − exp(−0,5/0,15)) m, tolerância de 1 mm.

---

## Implementation Notes

*Do ADR-010 §4 e GDD Core Rules 10, F5:*

- `IPushSink` em `Realm.Core.Locomotion` (seta Feature → Core); estado `v` por slot no `LocomotionState`.
- "30 e 60 Hz": a simulação é sempre 60 Hz (ADR-003, nota de ordem); o teste chama o integrador com dt 1/30 e 1/60 para provar que a integral exata não depende do tamanho do passo, e o teste PlayMode da story 003 cobre a taxa de render.
- Somado ao deslocamento em Livre, Guarda e Em ação; um segundo `ApplyPush` substitui o primeiro (cenário do mesmo teste).
- O empurrão vem do Impacto (18) só a partir do VS (GDD, Cross-References); no MVP o caminho existe e é exercido por teste e pelo DevTools.

---

## Out of Scope

- Pausa do empurrão no hit-stop em cena: story 019
- Decisão de quando empurrar: Impacto (18, épico ainda não criado)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/IPushSink.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/PushIntegrator.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/PushIntegratorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: empurrão analítico, recuo de 0,6 m igual com dt 1/30 e 1/60
  - Given: ator parado em Livre, sem obstáculos, `tau_empurrao` 0,15
  - When: `ApplyPush` de 4 m/s em +X e o integrador roda por 2 s (≥ 13 tau)
  - Then: o recuo total é 0,6 m ± 0,03 (esperado 0,600 m)
  - Given: o mesmo empurrão
  - When: o integrador roda 15 passos de dt 1/30 e, separadamente, 30 passos de dt 1/60
  - Then: o deslocamento em 0,5 s, nos dois casos, é 0,6 × (1 − exp(−0,5/0,15)) = 0,5786 m ± 0,001, e a diferença entre os dois é ≤ 0,001 m
  - Edge cases: um segundo `ApplyPush` no meio substitui o primeiro (velocidade passa ao valor novo, não soma); empurrão somado em Guarda e Em ação desloca o mesmo recuo além do movimento próprio; velocidade de empurrão abaixo do limiar de corte vai a zero sem resto infinito

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/PushIntegratorTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 001, story 003
- Unlocks: story 018, story 019
