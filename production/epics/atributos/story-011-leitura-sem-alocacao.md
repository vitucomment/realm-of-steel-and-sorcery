# Story 011: 1000 leituras seguidas de uma chave limpa e 10 trocas de modificador num passo não alocam

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 6; AC 10)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1 Leitura; Validation Criteria)
**ADR Decision Summary**: `Get` devolve `final[key]` numa chave limpa sem percorrer modificadores e nunca aloca; trocas de modificador escrevem na lista de capacidade fixa sem alocar.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Verificação exigida pelo ADR-008: `Is.Not.AllocatingGCMemory()` (`UnityEngine.TestTools.Constraints`, Test Framework 1.9.0, a confirmar) com uma chamada de aquecimento antes; se não existir, `Measure.Method(...).GC()`. Nunca `GC.GetAllocatedBytesForCurrentThread()`.

**Control Manifest Rules (this layer)**:
- Required: ler um atributo é O(1) numa chave limpa e não aloca
- Guardrail: alocação medida com `Is.Not.AllocatingGCMemory()` depois de aquecer

---

## Acceptance Criteria

*Do GDD, AC 10, e ADR-008 Validation Criteria, escopo desta story:*

- [ ] Depois de uma chamada de aquecimento, `Assert.That(..., Is.Not.AllocatingGCMemory())` passa para 1000 chamadas seguidas de `IAttributeReader.Get` numa chave limpa e para 10 trocas de fonte (cada uma `RemoveSource` de 4 e `AddRange` de 4) seguidas das leituras das chaves sujas

---

## Implementation Notes

*Do ADR-008 §1 e Implementation Guidelines 1 e 9:*

- `AddRange` recebe `ReadOnlySpan<Modifier>`; o teste usa um array pré-alocado fora da medição.
- Nada de boxing de `SourceId`/`AttributeKey` em comparação (usar `IEquatable<T>` e `==`).
- Se `Is.Not.AllocatingGCMemory()` não existir no 1.9.0, registrar a troca para `Measure.Method(...).GC()` nas notas de implementação e na evidência.

---

## Out of Scope

- Story 024: custo em milissegundos (F5) no player de desenvolvimento

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeAllocationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: leitura e troca sem alocação
  - Nota de leitura: "10 trocas de modificador (4 `RemoveSource`/`AddRange` de fontes)" é lido como no ADR-008 e na story 024: 10 trocas de fonte, cada uma um `RemoveSource` de uma fonte com 4 modificadores seguido de um `AddRange` de 4.
  - Given: ficha montada com capacidade 48, uma chave limpa, um array de 4 `Modifier` pré-alocado fora da medição e uma chamada de aquecimento de cada operação
  - When: `Assert.That(() => { for 1000: reader.Get(actor, key); }, Is.Not.AllocatingGCMemory())`
  - Then: passa
  - When: `Assert.That(() => { for 10: RemoveSource(f); AddRange(actor, mods); depois Get de cada chave suja }, Is.Not.AllocatingGCMemory())`, incluindo `vida_max` entre as chaves para passar pelo recálculo imediato com F4
  - Then: passa
  - Edge cases: `GetFlags` e `IResourceReader.Get` também sem alocação no mesmo laço; comparação de `SourceId`/`AttributeKey` sem boxing (o teste falha se houver); se `Is.Not.AllocatingGCMemory()` não existir no Test Framework instalado, usar `Measure.Method(...).GC()` com zero e registrar a troca na evidência

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeAllocationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-003-f1-valor-final.md`, `production/epics/atributos/story-005-remover-fonte.md`
- Unlocks: `production/epics/atributos/story-024-orcamento-f5-no-player.md`
