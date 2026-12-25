# Story 016: Montar um catálogo de teste com 2 000 definições leva t_catalogo ≤ 1,0 s, registrado no log de boot

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 15; F2; Tuning Knobs `meta_t_catalogo`)
**Requirement**: `TR-catalogo-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: Montagem única e síncrona no boot dentro do orçamento de F2; verificação (4) do ADR-004 inclui as trilhas pré-assadas do ADR-002.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Medição com `Unity.PerformanceTesting` em Play Mode (ADR-007 §6: "As medições de custo usam `Unity.PerformanceTesting` em Play Mode, com o limiar declarado no próprio teste"). Máquina de referência: RTX 4050 Laptop. No Editor, a montagem inclui `ScriptableObject.Instantiate` das cópias (ADR-004 §5), então o tempo medido no Editor é o pior caso.

**Control Manifest Rules (this layer)**:
- Guardrail: catálogo com montagem única no boot dentro da F2 do GDD 6
- Required: `meta_t_catalogo` lido do `CatalogConfig` (referência direta)

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] (F2) **GIVEN** um catálogo de teste com 2 000 definições, **WHEN** o banco monta o catálogo na máquina de referência (RTX 4050 Laptop), **THEN** t_catalogo ≤ 1,0 s, registrado no log de boot (AC 15)

---

## Implementation Notes

*Do GDD F2 e ADR-004:*

- `ContentCatalog.Build` mede o próprio tempo (`Stopwatch`) e escreve `t_catalogo` e `n_defs` no log de boot. Se passar de `meta_t_catalogo`, aviso no log (não falha o boot).
- O teste de desempenho gera 2 000 definições de teste em memória (fábrica, com tamanho médio próximo de 4 KB, F1), chama `Build` e afirma `≤ meta_t_catalogo` lido da config de teste. Limiar declarado no teste, como exige a regra de testes de desempenho.
- Determinismo: o teste não usa semente aleatória; a variação é só de tempo, e o limiar tem folga (meta 1,0 s contra 450 ms previstos na F2).
- Fora da máquina de referência (CI sem GPU dedicada), o teste roda e registra, mas o resultado que vale para o critério é o da RTX 4050 Laptop; registre a máquina no evidence.

---

## Out of Scope

- Story 017: custo de consulta (F3)
- Carregamento por região quando F2 passar da meta (Open Question, technical-director)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs` (medição e log de boot)
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Catalog/CatalogBuildPerformanceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: montagem de 2 000 definições ≤ `meta_t_catalogo` (F2), com registro no log de boot
  - Given: 2 000 definições de teste geradas por fábrica (sem semente aleatória, tamanho médio ≈ 4 KB, com tags e apelidos), config de teste com `meta_t_catalogo` = 1,0 s; teste PlayMode com `[Test, Performance]`
  - When: `ContentCatalog.Build` roda (com aquecimento descartado e `Measure.Method` em N iterações)
  - Then: a mediana de `t_catalogo` ≤ `meta_t_catalogo` (limiar declarado no teste); `LogAssert.Expect(LogType.Log, new Regex("t_catalogo=.*n_defs=2000"))`
  - Edge cases: com uma config de teste de meta minúscula (ex.: 0,000001 s), o boot não falha e o log traz um Aviso de meta estourada; o resultado que vale para o critério é o da RTX 4050 Laptop, com máquina, mediana e data registradas na evidência; em CI sem a máquina de referência o teste roda e registra, e uma falha lá é reportada como dado, não como prova de critério

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Catalog/CatalogBuildPerformanceTests.cs`: must exist and pass na máquina de referência

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-002-consulta-por-tipo-e-tag.md`, `production/epics/catalogo/story-003-resolucao-de-apelido.md` (índices completos), `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`
- Unlocks: None
