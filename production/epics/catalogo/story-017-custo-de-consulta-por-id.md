# Story 017: Em 1 000 consultas por ID seguidas, o tempo médio por consulta fica ≤ 2 µs

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 16; F3; Tuning Knobs `teto_consultas_quadro`)
**Requirement**: `TR-catalogo-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: Sistemas resolvem IDs para `DefHandle` uma vez e consultam por handle no combate: O(1), sem alocação.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Medição com `Unity.PerformanceTesting` em Play Mode (ADR-007 §6); alocação com `Is.Not.AllocatingGCMemory()` ou `GC.GetAllocatedBytesForCurrentThread` (ADR-004 Validation Criteria).

**Control Manifest Rules (this layer)**:
- Required: sistemas resolvem IDs para `DefHandle` fora do laço de combate e consultam por handle dentro dele
- Guardrail: consulta O(1); `teto_consultas_quadro` 0,1 ms

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] (F3) **GIVEN** 1 000 consultas por ID seguidas, **WHEN** medidas, **THEN** o tempo médio por consulta ≤ 2 µs (AC 16)

---

## Implementation Notes

*Do GDD F3 e ADR-004 §4:*

- O critério fala em "consulta por ID": meça `Resolve(id textual)` (o caminho mais caro, inclusive por apelido) e, no mesmo teste, `Get<T>(handle)`, que é o caminho do combate. As duas médias ≤ 2 µs; registre as duas.
- `Get<T>(handle)` não aloca; `Resolve` no caminho de acerto não aloca (o requester é string já existente).
- Limiar declarado no teste; aquecimento antes de medir; IDs de teste criados por fábrica antes da medição (sem montar strings dentro do laço medido).
- A regra de projeto que mantém o quadro barato é dos consumidores: guardar a definição ao criar a instância (F3). Não há teste disso aqui.

---

## Out of Scope

- Story 016: tempo de montagem
- Épicos consumidores: guardar a definição ao criar a instância

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Catalog/CatalogQueryPerformanceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: 1 000 consultas por ID seguidas, média ≤ 2 µs (F3)
  - Given: catálogo Pronto com ≥ 2 000 definições de fábrica, 1 000 IDs (incluindo alguns apelidos) e os handles correspondentes criados antes da medição; aquecimento feito
  - When: `Measure.Method` mede um laço de 1 000 `Resolve(id, requester)` e, separado, um laço de 1 000 `Get<T>(handle)`
  - Then: média por consulta (tempo do laço / 1 000) ≤ 2 µs para cada um, com o limiar declarado no teste; as duas médias registradas no resultado do teste
  - Edge cases: `Assert.That(() => catalog.Get<T>(h), Is.Not.AllocatingGCMemory())` e o mesmo para `Resolve` no caminho de acerto; nenhuma string montada dentro do laço medido; medição na RTX 4050 Laptop é a que vale para o critério (máquina registrada)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Catalog/CatalogQueryPerformanceTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-003-resolucao-de-apelido.md`, `production/epics/catalogo/story-004-id-ausente-sem-excecao.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`
- Unlocks: None
