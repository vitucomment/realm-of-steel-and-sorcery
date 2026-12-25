# Story 004: Canal de eventos fundido por chave

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Complete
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

- [x] `MergingStepEventChannel<T>` recebe no construtor a capacidade (atores × chaves), a função de chave (slot, índice) e a função `merge(acumulado, novo)`; para eventos de mesma chave no lote, chama `merge` na ordem de inserção e entrega um evento por chave, ordenado por (Slot, índice); chave fora da capacidade é descartada com um diagnóstico no `IDiagnosticSink`, sem exceção; o pior caso (todas as chaves de todos os atores) é entregue sem diagnóstico

---

## Implementation Notes

- *Da estrutura-003 (LP-CODE-REVIEW, 2026-12-25):* o `StepEventChannel<T>` expõe `protected Span<T> PendingEvents`, `virtual bool Append(in T)` e `virtual void OnOverflow(in T)`, mas um `Append` sobrescrito só funde no lugar ou acrescenta no fim. A entrega ordenada por (`Slot`, índice da chave) do ADR-008 §5 pede inserção ordenada ou um gancho antes da entrega (ex.: `protected virtual void OnBeforeDeliver()` chamado no `Flush` antes de trocar o buffer). Decidir aqui; o ajuste não quebra a 003.

*Do ADR-008 §5:*

- O canal é genérico: ele não conhece `Before`/`After`/`Zeroed`. A semântica de `ResourceChanged` (Before do primeiro `Alter`, After/Max/LastSource do último, Zeroed se algum zerou; cura posterior não retira o "zerou") é a função `merge` que o 58 vai passar. Aqui ela é testada com um evento falso e uma **fusão de referência** em `Realm.Tests.EditMode.Foundation` (ver Completion Notes: decisão de não ir para o Support).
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
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/ReferenceMergeEvent.cs`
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

**Status**: [x] Exists — testes de `MergingStepEventChannelTests.cs` passam (EditMode batchmode 2026-12-25; 89/89 no total)

---

## Dependencies

- Depends on: `production/epics/estrutura/story-003-step-event-channel-buffer-duplo.md`
- Unlocks: None (no épico; o épico `atributos` o consome)

## Completion Notes
**Completed**: 2026-12-25
**Criteria**: 1/1 passing (AC-1 e todos os casos do QA cobertos por `MergingStepEventChannelTests.cs`)
**Deviations**: ADVISORY — `ReferenceMergeEvent.cs` fica em `Tests/EditMode/Foundation/Events/` e não em `Tests/Support/`: usa `EventKey` de `Realm.Foundation.Events`, e o Support referencia só Shared e Abstractions (decisão, não pendência; confirmada pelo LP). ADVISORY — alocação medida só no Mono do Editor (IL2CPP fica para o perf do M1, como na 003). Pendente para depois da 005 (mesmo arquivo): atualizar o xmldoc de `StepEventChannel.cs` que ainda cita a 004 no futuro e considerar `Debug.Assert(written == PendingEvents.Length)` no `OnBeforeDeliver`.
**Test Evidence**: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/MergingStepEventChannelTests.cs`
**Reviewed by**: lead-programmer (LP-CODE-REVIEW APPROVE, 3 itens menores: 2 resolvidos aqui, 1 adiado para depois da 005); QL-TEST-COVERAGE ADEQUATE; revisão de engine (unity-specialist) sem bloqueios

## Calls beyond the design
Mantidas pelo Igris por delegação de Victor (modo automático, 2026-12-25); Victor pode mudar qualquer uma:
- `MergingStepEventChannel<T>` herda de `StepEventChannel<T>` e ganha o gancho `protected virtual OnBeforeDeliver()` na base · kept 2026-12-25
- Ordenação (Slot, índice) no próprio gancho, via bitset `ulong[]`, sem comparação nem alocação · kept 2026-12-25
- Chave fora da faixa: códigos `EventKeySlotOutOfRange = 1` / `EventKeyIndexOutOfRange = 2`, ator `ActorId.None`, detail = valor recebido; `Publish` devolve `false` · kept 2026-12-25
- `OnOverflow` vazio no canal fundido (a capacidade atores × chaves não transborda); a 005 deve manter esse caminho fora da política de transbordo · kept 2026-12-25
- `EventKey`, `EventKeySelector` e `EventMerge` no mesmo arquivo da classe; separar se o épico `atributos` reutilizar · kept 2026-12-25
- Eventos reais (`ResourceChanged`, `AttributeChanged`) devem ser `readonly struct` para o `in` não gerar cópia defensiva (nota para o épico `atributos`) · kept 2026-12-25
