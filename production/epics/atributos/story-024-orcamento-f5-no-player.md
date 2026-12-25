# Story 024: 20 fichas com 10 trocas de modificador no mesmo quadro custam no máximo 0,2 ms

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (F5; AC 13)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1 Cálculo; Performance Implications; Engine Compatibility, verificação 2)
**ADR Decision Summary**: Recálculo O(capacidade ≤ 48) só nas chaves sujas; orçamento de 0,2 ms para 20 fichas com 10 trocas no mesmo passo, medido só num player de desenvolvimento, em Mono e em IL2CPP (a medida no Editor, em modo Debug, não vale).
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `Measure.Method(...)` de `Unity.PerformanceTesting` 6.7.0 (a confirmar), permitido só para asmdefs de teste (matriz). Rodar com `-testPlatform` de player standalone de desenvolvimento, uma vez com backend Mono e outra com IL2CPP.

**Control Manifest Rules (this layer)**:
- Guardrail: atributos ≤ 0,2 ms para 20 fichas com 10 trocas no mesmo passo (F5)
- Guardrail: custos de simulação medidos só em player de desenvolvimento, Mono e IL2CPP; alocação com `Is.Not.AllocatingGCMemory()` depois de aquecer

---

## Acceptance Criteria

*Do GDD, AC 13, escopo desta story:*

- [ ] Um teste de desempenho em player de desenvolvimento, com 20 fichas de 48 modificadores e 10 trocas de fonte (4 saem, 4 entram) no mesmo quadro seguidas da leitura das chaves sujas, registra mediana ≤ 0,2 ms em Mono e em IL2CPP, com os dois resultados retidos em `production/qa/evidence/`

---

## Implementation Notes

*Do ADR-008 §1 e Performance Implications:*

- Aquecer antes de medir; medir várias iterações e usar a mediana (o percentil exigido, se outro, é do qa-lead).
- O cenário inclui chaves de máximo (recálculo imediato com F4) para não medir só o caminho preguiçoso.
- Se o orçamento estourar, a correção é de algoritmo dentro do ADR-008; mudar a abordagem (soma incremental, índice por chave) exige novo ADR (Alternative 5 rejeitada).

---

## Out of Scope

- Story 011: alocação zero em EditMode

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Attributes/AttributesPerformanceTests.cs`
- `production/qa/evidence/atributos-024-f5-mono.xml`
- `production/qa/evidence/atributos-024-f5-il2cpp.xml`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25; DEFERRED: exige player de desenvolvimento, não bloqueia a entrada no sprint):*

- **AC-1**: F5 em player de desenvolvimento, Mono e IL2CPP
  - Given: player de desenvolvimento (não o Editor) com 20 fichas de capacidade 48 cheias; 10 fontes de 4 modificadores prontas em arrays pré-alocados; as trocas incluem fontes que tocam `vida_max` ou `postura_max` (recálculo imediato com F4)
  - When: por quadro, 10 trocas de fonte (cada uma `RemoveSource` de 4 e `AddRange` de 4) distribuídas pelas fichas e leitura de todas as chaves sujas; 10 quadros de aquecimento descartados e pelo menos 100 quadros medidos (Performance Testing `Measure.Method` ou `Stopwatch` em ticks)
  - Then: mediana ≤ 0,2 ms em Mono e mediana ≤ 0,2 ms em IL2CPP; o percentil 95 é registrado como informação, sem gate
  - Then: os dois resultados (backend, versão, máquina, mediana, p95, número de amostras) ficam em `production/qa/evidence/`
  - Edge cases: zero alocação no quadro medido (o profiler do player ou o contador de GC não sobe); se o resultado estourar, a evidência registra a falha e a correção segue o ADR-008 (nunca afrouxar o orçamento no teste)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Attributes/AttributesPerformanceTests.cs`: must exist and pass em player de desenvolvimento
- Resultados Mono e IL2CPP retidos em `production/qa/evidence/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-011-leitura-sem-alocacao.md`, `production/epics/atributos/story-022-ficha-no-ciclo-de-vida-da-arena.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`
- Unlocks: None
