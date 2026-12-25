# Story 023: Com 10 candidatos no raio, trava ativa, colisão e tremor, a câmera custa no máximo 0,2 ms por quadro e não aloca

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (sem critério próprio; orçamento do ADR-005 e do control manifest)
**Requirement**: `TR-camera-003` (varredura sem alocação)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (Performance Implications; Validation Criteria, Profiler)
**ADR Decision Summary**: Meta de ≤ 0,2 ms por quadro com 1 `SphereCast` + até N `Linecast` por candidato no raio, medida com 10 candidatos.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: ADR-005, verificação 2. Medição em player de desenvolvimento, Mono e IL2CPP (manifest); alocação com `Is.Not.AllocatingGCMemory()` depois de aquecer. `Unity.PerformanceTesting` só no asmdef de teste.

**Control Manifest Rules (this layer)**:
- Guardrail: câmera ≤ 0,2 ms por quadro (1 SphereCast + Linecasts por candidato)
- Guardrail: custos medidos só em player de desenvolvimento, Mono e IL2CPP; alocação com `Is.Not.AllocatingGCMemory()` depois de aquecer
- Required: toda consulta de física é NonAlloc, buffers pré-alocados de 64 entradas

---

## Acceptance Criteria

*Do ADR-005 (Validation Criteria e verificação 2), sem critério próprio no GDD:*

- [ ] **GIVEN** a cena de teste com 10 candidatos no raio, trava ativa, uma parede próxima e um tremor ativo, **WHEN** o `CameraRig.Update` roda 1000 quadros depois de aquecer, **THEN** a mediana fica em ≤ 0,2 ms num player de desenvolvimento (Mono e IL2CPP, resultados retidos) e nenhum quadro aloca memória gerenciada

---

## Implementation Notes

*Do ADR-005 Performance Implications e control manifest, Performance Guardrails:*

- O teste de alocação roda em PlayMode no Editor; o tempo vale só no player de desenvolvimento (o Editor serve de sinal, não de prova). Guarde os XML/relatórios das duas execuções como evidência.
- Pontos de custo prováveis: projeção dos pontos de trava (F1/F2 só rodam no aperto ou no gesto, mas a quebra por visão roda todo quadro para o alvo), `Linecast` por candidato só quando a F1 roda.
- Se passar de 0,2 ms, abra um bug com o perfil; não suba o orçamento sem o technical-director.

---

## Out of Scope

- Orçamento de quadro do jogo inteiro (épico `bootstrap`/performance)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraPerformanceTests.cs`
- `production/qa/evidence/` (resultados Mono e IL2CPP)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: orçamento ≤ 0,2 ms sem alocação
  - Given: cena de teste com 10 candidatos no raio, trava ativa, parede próxima e tremor ativo, aquecida por 60 quadros
  - When: `CameraRig.Update` roda 1000 quadros
  - Then (PlayMode no Editor): nenhum quadro aloca (`Is.Not.AllocatingGCMemory()` sobre o `Update`)
  - Then (player de desenvolvimento, Mono e IL2CPP): a mediana dos 1000 tempos é ≤ 0,2 ms; os relatórios das duas execuções ficam retidos como evidência
  - Edge cases: incluir quadros com aperto de trava e gesto (F1/F2 rodando) na amostra; acima de 0,2 ms abre bug com perfil, sem subir o orçamento
  - DEFERRED (aceito): a parte de tempo exige build de player de desenvolvimento; a de alocação roda já no Editor

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraPerformanceTests.cs`: must exist and pass; resultados do player de desenvolvimento (Mono e IL2CPP) retidos em `production/qa/evidence/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-009-colisao-sem-atravessar-parede.md`, `production/epics/camera/story-019-colisao-com-trava-libera-a-visao.md`, `production/epics/camera/story-022-tremor-f6-com-teto-e-escala.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`
- Unlocks: None
