# Story 012: Add com a lista cheia ou chave fora do catálogo devolve false, não muda nada e grava diagnóstico; AddRange é tudo ou nada

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (Edge Cases: modificador para chave inexistente, ignorado e registrado em tempo de jogo)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1 Modificador; §3 Diagnóstico)
**ADR Decision Summary**: Com a lista cheia, `Add` recusa de forma determinística: devolve `false`, não muda nada e grava um diagnóstico pelo `IDiagnosticSink` injetado; `AddRange` aplica tudo ou nada.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. `IDiagnosticSink` é contrato de `Realm.Foundation.Abstractions`.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca deixar a lista de modificadores crescer depois que a ficha nasce
- Required: diagnóstico sem debug no runtime, pelo `IDiagnosticSink` (ADR-008 §3)

---

## Acceptance Criteria

*Do ADR-008 §1 e GDD Edge Cases, escopo desta story:*

- [ ] Numa ficha com capacidade 4 e 4 entradas usadas, `Add` de uma tupla nova devolve `false`, os valores e a contagem não mudam e o `IDiagnosticSink` falso recebe um relato; `Add` com `AttributeKey` fora de 0..N−1 tem o mesmo resultado; `AddRange` de 3 modificadores com só 2 vagas devolve `false` e não aplica nenhum

---

## Implementation Notes

*Do ADR-008 §1 e §3:*

- **Agrupamento declarado:** chave inexistente e lista cheia são o mesmo guarda de entrada de `Add` (devolve `false` + diagnóstico), testados no mesmo arquivo; por isso entram juntos.
- Substituição de tupla existente (story 006) não conta como vaga nova: com a lista cheia, `Add` de uma tupla já presente substitui e devolve `true` (lote do TD, decisão 16); `AddRange` conta contra a capacidade só as tuplas novas, tudo ou nada.
- `DiagnosticCode` novo (ex.: `ModifierCapacityFull`, `UnknownAttributeKey`) no enum de Abstractions.
- Em build de desenvolvimento, o `Realm.Foundation.DevTools` mostra o diagnóstico; no build final vai para o log.
- A validação de dados que prova a capacidade por arquétipo é de build (story 020).

---

## Out of Scope

- Story 018: `ActorId` velho
- Story 020: validação da capacidade nos dados

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeSheet.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Diagnostics/DiagnosticCode.cs` (valores novos)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ModifierCapacityTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: recusa determinística sem efeito
  - Given: ficha com capacidade 4 e 4 entradas usadas; valores das chaves guardados; `IDiagnosticSink` falso contando relatos
  - When: `Add` de uma tupla (chave, fonte, operação) nova
  - Then: devolve `false`; valores, contagem e `GetBreakdown` iguais aos de antes; o sink recebe 1 relato com o código de capacidade e o ator
  - When: `Add` com `AttributeKey` de índice N (e outro com −1)
  - Then: mesmo resultado, com 1 relato por chamada e código de chave inválida
  - Given: ficha com capacidade 4 e 2 entradas usadas
  - When: `AddRange` de 3 modificadores novos
  - Then: devolve `false`; nenhum dos 3 aplicado; contagem continua 2; 1 relato
  - Edge cases: `AddRange` de 3 em que 1 é substituição de tupla existente e 2 são novos cabe em 2 vagas e devolve `true`; `AddRange` com um modificador de chave inválida no meio recusa todos; `AddRange` de span vazio devolve `true` sem efeito; nenhuma chave fica suja após uma recusa

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ModifierCapacityTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-006-mesma-fonte-conta-uma-vez.md`
- Unlocks: None
