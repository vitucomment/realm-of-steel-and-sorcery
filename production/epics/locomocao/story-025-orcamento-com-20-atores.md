# Story 025: Com 20 atores andando, a Locomoção custa ≤ 1.0 ms por quadro na RTX 4050 Laptop

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (Performance Implications)
**ADR Decision Summary**: Etapa 3 de locomoção com 20 atores (20 `Move`, 190 pares de separação e até 20 `Move` curtos) em ≤ 0,5 ms **por passo**, medida em player de desenvolvimento.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Verificação 3 do ADR-010. Medição em player de desenvolvimento, Mono e IL2CPP; alocação com `Is.Not.AllocatingGCMemory()` depois de aquecer.

**Control Manifest Rules (this layer)**:
- Guardrail: Locomoção (etapa 3) ≤ 0,5 ms por passo com 20 atores
- Guardrail: custos de simulação medidos só em player de desenvolvimento, Mono e IL2CPP

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 15:*

- [ ] **GIVEN** 20 atores andando, **THEN** o custo total da Locomoção ≤ 1.0 ms por quadro na RTX 4050 Laptop (build de desenvolvimento).

---

## Implementation Notes

*Do ADR-010 (Performance Implications) e control manifest (Performance Guardrails):*

- O teste mede também o limite mais estrito do ADR: ≤ 0,5 ms **por passo** (mediana e p95 sobre 600 passos), com 20 atores em intenções variadas e parte deles sobrepostos para exercitar a separação. Os dois limites passam ou a story não fecha.
- Zero alocação por passo: `Assert.That(() => step.Tick(...), Is.Not.AllocatingGCMemory())` depois de aquecer.
- Marcadores de profiler (`ProfilerMarker`) na etapa 3 da Locomoção, reutilizados pela medição de custo do Debug (debug story 012).
- Se a soma Locomoção + varredura passar de 1,0 ms por passo, o corte do MVP (ondas menores) entra antes da otimização (ADR-010).

---

## Out of Scope

- Custo da varredura de golpes: épico do Ataque (12)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/LocomotionPerformanceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*Duas métricas obrigatórias (decisão do Igris): ≤ 1,0 ms por quadro (GDD) e ≤ 0,5 ms por passo (ADR-010). A medição que fecha a story é num build de desenvolvimento na RTX 4050 Laptop; a mesma execução no Editor é só indicativa.*

- **AC-1**: orçamento da Locomoção com 20 atores
  - Given: build de desenvolvimento na RTX 4050 Laptop, cena de teste com 20 atores andando com intenções variadas, parte deles sobrepostos para exercitar a separação, marcadores `ProfilerMarker` da etapa 3
  - When: depois de 120 passos de aquecimento, 600 passos são medidos
  - Then: custo por passo da Locomoção com mediana e p95 ≤ 0,5 ms; custo total da Locomoção por quadro (soma dos passos do quadro) ≤ 1,0 ms em p95
  - Then: `Assert.That(() => step.Tick(...), Is.Not.AllocatingGCMemory())` depois do aquecimento
  - Edge cases: quadro com dois passos (render abaixo de 60 Hz) entra na métrica por quadro; os 20 atores todos sobrepostos num ponto (pior caso de separação) registrados à parte, como informação; resultado gravado com hardware, build e commit em `production/qa/evidence/`

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/LocomotionPerformanceTests.cs`: must exist and pass em player de desenvolvimento (Mono e IL2CPP), com o resultado registrado

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 003, story 017, story 022; `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`, `production/epics/debug/story-012-medicao-de-custo-e-alerta-de-teto.md`
- Unlocks: nenhuma story deste épico
