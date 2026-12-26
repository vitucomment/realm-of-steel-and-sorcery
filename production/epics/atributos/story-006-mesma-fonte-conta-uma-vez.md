# Story 006: A mesma fonte adicionando o mesmo modificador duas vezes conta uma vez

> **Epic**: Atributos, modificadores e recursos
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (Edge Cases: mesma fonte duas vezes; AC 8)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1, Modificador)
**ADR Decision Summary**: `Add` com uma tupla `(key, source, op)` que já existe na ficha substitui o valor em vez de criar outra entrada.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca deixar a lista de modificadores crescer depois que a ficha nasce, nem indexá-la por chave

---

## Acceptance Criteria

*Do GDD, AC 8, escopo desta story:*

- [x] Uma fonte que chama `Add` duas vezes com a mesma `(chave, fonte, operação)` deixa uma única entrada na ficha: com o mesmo valor, a chave lê como se tivesse uma adição; com valor diferente na segunda, a chave lê o segundo valor; a contagem de entradas usadas não cresce na segunda chamada

---

## Implementation Notes

*Do ADR-008 §1:*

- A busca da tupla é linear na lista (capacidade ≤ 48); é aceitável e não aloca.
- Substituir mantém a posição original na lista (ordem de inserção para a soma).
- Fontes diferentes com a mesma chave e operação acumulam normalmente.
- Substituir uma tupla existente não consome capacidade: com a lista cheia, `Add` devolve `true` (lote do TD, decisão 16). `AddRange` conta contra a capacidade só as tuplas novas, tudo ou nada (story 012).

---

## Out of Scope

- Story 012: `Add` recusado com a lista cheia

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeSheet.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ModifierSourceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: a tupla (chave, fonte, operação) é única
  - Given: ficha com `dano_fisico` base 0 e contagem de entradas C
  - When: `Add(Flat 30, fonte A)` duas vezes
  - Then: `dano_fisico` = 30 (não 60); contagem C + 1 após a primeira e ainda C + 1 após a segunda; as duas chamadas devolvem `true`
  - When: `Add(Flat 25, fonte A)` em seguida
  - Then: `dano_fisico` = 25; contagem C + 1; `GetBreakdown` mostra uma parcela de A com valor 25
  - Edge cases: mesma chave e fonte com operação diferente (Flat 30 e Percent 0,1 da fonte A) são duas entradas; mesma chave e operação com fontes diferentes (A e B) somam; substituir com a lista cheia é aceito (não ocupa vaga nova) e devolve `true`; a substituição mantém a posição original da entrada na ordem de inserção

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ModifierSourceTests.cs`: must exist and pass

**Status**: [x] EditMode 582/582 — production/qa/evidence/sprint-009-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atributos/story-003-f1-valor-final.md`
- Unlocks: None

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: AttributeSourceRulesTests: mesma (chave, fonte, operação) duas vezes fica uma entrada; valor diferente lê o segundo; capacidade não cresce; substituir com lista cheia devolve true; AddRange conta só tuplas novas passing
**Test Evidence**: `production/qa/evidence/sprint-009-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 582/582.

## Calls beyond the design

- Busca linear da tupla; substituição mantém a posição; teste antigo de lista cheia passou a usar fontes distintas
