# Story 004: Canal de eventos fundido por chave

> **Epic**: Estrutura de código, contratos e testes
> **Status**: In Progress
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-008 §5, "Fusão nos canais do 58")
**Requirement**: N/A — sem TR registrado; mecanismo de TR-atributos-002 (eventos de mudança fundidos)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação
**ADR Decision Summary**: Os canais do 58 fundem eventos por (ator, chave) a cada lote e entregam ordenados por (`ActorId.Slot`, índice da chave), com buffer dimensionado para atores × chaves, que nunca transborda.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, sem engine.

**Control Manifest Rules (this layer)**:
- Required: `Realm.Foundation.Events` sem engine, refs só Shared e Abstractions
- Required: tipos de evento `unmanaged`, com capacidade declarada ou fundidos por chave
- Guardrail: zero alocação no flush

---

## Acceptance Criteria

*Do ADR-008 §5, escopo desta story (revisado no QL-STORY-READY):*

- [ ] `MergingStepEventChannel<T>` recebe no construtor a capacidade (atores × chaves), a função de chave (slot, índice) e a função `merge(acumulado, novo)`; para eventos de mesma chave no lote, chama `merge` na ordem de inserção e entrega um evento por chave, ordenado por (Slot, índice); chave fora da capacidade é descartada com um diagnóstico no `IDiagnosticSink`, sem exceção; o pior caso (todas as chaves de todos os atores) é entregue sem diagnóstico

---

## Implementation Notes

- *Da estrutura-003 (LP-CODE-REVIEW, 2026-12-25):* o `StepEventChannel<T>` expõe `protected Span<T> PendingEvents`, `virtual bool Append(in T)` e `virtual void OnOverflow(in T)`, mas um `Append` sobrescrito só funde no lugar ou acrescenta no fim. A entrega ordenada por (`Slot`, índice da chave) do ADR-008 §5 pede inserção ordenada ou um gancho antes da entrega (ex.: `protected virtual void OnBeforeDeliver()` chamado no `Flush` antes de trocar o buffer). Decidir aqui; o ajuste não quebra a 003.

*Do ADR-008 §5:*

- O canal é genérico: ele não conhece `Before`/`After`/`Zeroed`. A semântica de `ResourceChanged` (Before do primeiro `Alter`, After/Max/LastSource do último, Zeroed se algum zerou; cura posterior não retira o "zerou") é a função `merge` que o 58 vai passar. Aqui ela é testada com um evento falso e uma **fusão de referência** em `Realm.Tests.Support`.
- Armazenamento por índice `slot * chaves + índice` num array pré-alocado, com um bitset/lista de chaves ocupadas para a entrega ordenada sem ordenar por comparação (sem alocação).
- Reaproveita o buffer duplo e a entrega da story 003 (herança ou composição; escolha do implementador).
- Diagnóstico pelo `IDiagnosticSink` injetado (contrato de Abstractions, ADR-008 §3).

---

## Out of Scope

- A fusão real de `ResourceChanged`/`AttributeChanged`: épico `atributos`
- Story 005: canais sem fusão

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Events/MergingStepEventChannel.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/Events/ReferenceMergeEvent.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/MergingStepEventChannelTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE na 2ª rodada, 2026-12-25):*

- **AC-1**: fusão por chave
  - Given: 3 eventos com a mesma chave (slot 2, índice 1)
  - When: há flush
  - Then: sai 1 evento; `merge` foi chamado 2 vezes, na ordem de inserção
  - Given: eventos publicados nas chaves (5,0), (1,2), (1,0)
  - Then: a entrega é (1,0), (1,2), (5,0)
  - Given: a fusão de referência
  - Then: Before vem do 1º evento; After, Max e LastSource do último; Zeroed verdadeiro se algum zerou, inclusive quando o último é uma cura
  - Given: capacidade 4 × 3 com as 12 chaves publicadas
  - Then: 12 eventos entregues e 0 diagnósticos no sink falso
  - Edge cases: chave com slot ≥ atores ou índice ≥ chaves é descartada, gera 1 diagnóstico, não lança, e as demais chaves são entregues; evento único na chave não chama `merge`; lotes seguidos não carregam acumulado do anterior

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/MergingStepEventChannelTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/estrutura/story-003-step-event-channel-buffer-duplo.md`
- Unlocks: None (no épico; o épico `atributos` o consome)
