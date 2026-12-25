# Story 017: Jogador e chefe (massa 10×) nascidos sobrepostos se separam em ≤ 1 s, com o chefe movendo ≤ 10%

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (§3)
**ADR Decision Summary**: Depois de todos os `Move`, os pares sobrepostos são afastados na linha entre centros, velocidade total limitada por `vel_separacao` e dividida pela razão de `massa_separacao`, aplicada por um segundo `Move` curto por ator, em ordem de slot.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode: o `Move` curto precisa impedir que o ator separado entre no cenário; o `Move` curto não altera o estado de chão (vem do `Move` principal).

**Control Manifest Rules (this layer)**:
- Required: `Move` só na etapa 3: uma vez por ator, mais o `Move` curto da separação; estado de chão vem do `Move` principal
- Guardrail: 190 pares de separação dentro de 0,5 ms por passo com 20 atores

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 11 (regra 12):*

- [ ] **GIVEN** jogador e chefe (massa 10×) nascidos sobrepostos, **THEN** em ≤ 1 s não estão mais sobrepostos e o chefe moveu ≤ 10% da separação.

---

## Implementation Notes

*Do ADR-010 §3 e GDD Core Rules 12:*

- Partilha por massa: `parte_a = m_b / (m_a + m_b)` da velocidade de separação do par; soma por ator dos pares em ordem de slot, limitada a `vel_separacao × dt`.
- Centros coincidentes (nascimento exato no mesmo ponto): direção determinística (por exemplo, +X do menor slot) para não dividir por zero.
- Ator teletransportado no passo pula a separação (ADR-010 §2; story 022).
- `massa_separacao` vem de `locomocao.<arquetipo>` (story 001); o chefe de teste usa massa 10.

---

## Out of Scope

- Três atores num canto: story 018

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/ActorSeparation.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/ActorSeparationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*Fixture: a sobreposição inicial precisa caber em `vel_separacao` × 1 s; o teste usa jogador raio 0,4 e chefe com o raio da definição de teste, centros a uma distância que dá 0,5 m de sobreposição.*

- **AC-1**: separação suave com partilha por massa
  - Given: jogador (massa 1) e chefe de teste (massa 10) nascidos com 0,5 m de sobreposição, sem intenção, `vel_separacao` 1,0
  - When: rodam até 60 passos
  - Then: até o passo 60 (≤ 1 s) a distância entre centros ≥ soma dos raios − 0,001 m; o deslocamento do chefe é ≤ 10% da separação total (esperado 1/11 ≈ 9,1%)
  - Then: em nenhum passo a correção de um ator passa de `vel_separacao` × dt
  - Edge cases: centros coincidentes separam numa direção determinística (igual em duas execuções) e sem NaN, num tempo ≤ (r_a + r_b) / `vel_separacao` + 1 passo; massas iguais dividem meio a meio; ator teletransportado no passo não participa da separação naquele passo; a separação perto de uma parede não empurra ninguém para dentro dela (`Move` curto)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/ActorSeparationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 002, story 016
- Unlocks: story 018
