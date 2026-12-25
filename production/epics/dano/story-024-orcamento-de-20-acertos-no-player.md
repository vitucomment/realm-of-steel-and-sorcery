# Story 024: Vinte acertos no mesmo passo resolvem em até 0,3 ms e sem alocação, medidos em player de desenvolvimento Mono e IL2CPP

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 15; Formulas, F4)
**Requirement**: `TR-dano-001` (custo do lote; a parte "sem alocação" também serve `TR-dano-004`)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (Engine Compatibility, "Medição própria"; Performance Implications)
**ADR Decision Summary**: Lote com 20 acertos ≤ 0,3 ms por passo e zero alocação depois de aquecer, em player de desenvolvimento, Mono e IL2CPP; entra na fatia de Simulação do orçamento da arquitetura-mestre.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: `Is.Not.AllocatingGCMemory()` (Test Framework 1.9.0, verificação (1) do ADR-008). Tempo medido só no player, nunca no Editor.

**Control Manifest Rules (this layer)**:
- Guardrail: Dano (15) ≤ 0,3 ms por passo com 20 acertos, zero alocação
- Guardrail: custos de simulação medidos só em player de desenvolvimento, Mono e IL2CPP; alocação com `Is.Not.AllocatingGCMemory()` depois de aquecer

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 15:*

- [ ] **GIVEN** 20 acertos no mesmo passo (golpe em área contra um grupo, com estágios de teste e Atributos reais), **THEN** o `ResolveBatch` mais o flush dos canais custam ≤ 0,3 ms por passo (mediana de 1000 passos aquecidos) no player de desenvolvimento em Mono e em IL2CPP, e `Is.Not.AllocatingGCMemory()` passa para o lote

---

## Implementation Notes

- Cenário: 20 pacotes distintos (atacante 1 contra 20 inimigos), metade com bloqueio, um letal, um em parry, para exercitar todos os ramos.
- Resultado salvo como XML do Test Runner em `production/qa/evidence/`, como fez o épico atributos para a F5.
- Se o pior caso estourar, a primeira suspeita é cópia de struct grande (`HitResolved`): medir antes de otimizar (Risks do ADR-001).

---

## Out of Scope

- O orçamento consolidado da Simulação (2,0 ms): arquitetura-mestre

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Damage/DamagePerformanceTests.cs`
- `production/qa/evidence/dano-024-f4-mono.xml`
- `production/qa/evidence/dano-024-f4-il2cpp.xml`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: 20 acertos em ≤ 0,3 ms sem alocação no player
  - Given: teste de desempenho (Performance Testing / Test Runner) com 20 pacotes distintos (atacante 1 contra 20 inimigos), metade com bloqueio, um letal, um em parry, estágios de teste e Atributos reais
  - When: 1000 passos aquecidos de `ResolveBatch` + flush dos canais, em player de desenvolvimento Mono e em IL2CPP
  - Then: a mediana por passo é ≤ 0,3 ms em cada backend, e `Is.Not.AllocatingGCMemory()` passa para o lote; o XML do Test Runner de cada backend fica em `production/qa/evidence/`
  - Edge cases: o letal muda a partir do segundo passo (reiniciar as vidas a cada passo ou usar alvos que renascem, para medir sempre o mesmo pior caso); registrar também o p95 para referência (não bloqueia); a execução em player é DEFERRED até o pipeline de build de player existir, sem bloquear a story no EditMode

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Damage/DamagePerformanceTests.cs`: must exist and pass in Mono and IL2CPP development players, com os XML retidos em `production/qa/evidence/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-021-lote-cheio-gera-diagnostico.md`, `production/epics/dano/story-023-instalador-na-arena-e-etapa-5.md`
- Unlocks: —
