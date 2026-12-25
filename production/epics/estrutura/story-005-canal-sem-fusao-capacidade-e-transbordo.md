# Story 005: Canal sem fusão com Sequence, capacidade e política de transbordo

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-008 §5, "Demais canais")
**Requirement**: N/A — sem TR registrado; mecanismo dos canais de Inventário, Chefes, Câmera e Loot
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação
**ADR Decision Summary**: Os canais que não fundem entregam na ordem de inserção com um `int Sequence` preenchido pelo canal e capacidade dimensionada pelo pior caso. Se transbordarem: assert em desenvolvimento; no build final, diagnóstico e descarte dos eventos mais novos.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. O módulo sem engine não usa `UnityEngine.Assertions`. O "assert" vira a política `Throw`, injetada.

**Control Manifest Rules (this layer)**:
- Required: tipos de evento com capacidade declarada
- Required: diagnóstico pelo `IDiagnosticSink` injetado, sem debug no runtime
- Guardrail: zero alocação no publish/flush (exceto a exceção da política `Throw`)

---

## Acceptance Criteria

*Do ADR-008 §5, escopo desta story (revisado no QL-STORY-READY):*

- [x] O canal sem fusão recebe no construtor a capacidade por lote e a política de transbordo (`OverflowPolicy.Throw`, que lança `InvalidOperationException`, ou `OverflowPolicy.DropNewest`, que descarta o evento novo e reporta um diagnóstico); entrega na ordem de inserção com `Sequence` monotônico por canal, que começa em 0 na criação, não reinicia por lote e não é consumido por evento descartado ou recusado

---

## Implementation Notes

*Do ADR-008 §5:*

- `Sequence` é gravado pelo canal no momento do `Publish` aceito. O tipo de evento expõe o campo (ou o canal entrega um par `(Sequence, T)`; escolha do implementador, desde que sem alocação).
- A capacidade vale por lote: depois do flush cabem de novo `capacidade` eventos.
- **DEFERRED** (anotado pelo QA): a escolha da política por tipo de build (`Throw` em Editor/desenvolvimento, `DropNewest` no build final) é do instalador e fica para a story de instalador do épico `bootstrap`. Aqui as duas políticas são testadas em EditMode com `IDiagnosticSink` falso.
- O descarte no build final conta como defeito de capacidade a corrigir nos dados (ADR-008 §5).

---

## Out of Scope

- Story 004: canais fundidos
- Escolha da política por build: épico `bootstrap`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Events/StepEventChannel.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Events/OverflowPolicy.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Events/SequencedStepEventChannel.cs` (acrescentado na implementação: o `Sequence` não cabe na base genérica)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Abstractions/Diagnostics/DiagnosticCode.cs` (alteração: `EventChannelOverflow = 3`)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/StepEventChannelOverflowTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE na 2ª rodada, 2026-12-25):*

- **AC-1**: ordem, Sequence e transbordo
  - Given: 3 eventos
  - Then: entrega na ordem de inserção com Sequence 0, 1, 2; no lote seguinte, 2 eventos saem com 3 e 4
  - Given: capacidade 2 com `Throw`
  - When: chega o 3º evento
  - Then: `InvalidOperationException`; o lote entregue tem só os 2 primeiros
  - Given: capacidade 2 com `DropNewest`
  - When: chega o 3º evento
  - Then: ele é descartado, o sink registra 1 diagnóstico e os 2 primeiros são entregues
  - Edge cases: depois do flush cabem de novo 2 eventos; o evento descartado ou recusado não consome Sequence (o próximo aceito recebe o número seguinte ao último entregue)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/StepEventChannelOverflowTests.cs`: must exist and pass

**Status**: [x] Exists — `StepEventChannelOverflowTests.cs` 12/12 Passed (EditMode batchmode 2026-12-25; 125/125 no total, incluindo os testes de alocação) — `production/qa/evidence/estrutura-005-009-editmode-results.xml`

---

## Dependencies

- Depends on: `production/epics/estrutura/story-003-step-event-channel-buffer-duplo.md`
- Unlocks: None

## Completion Notes
**Completed**: 2026-12-25
**Criteria**: 1/1 passing (todos os QA Test Cases com teste; EditMode 125/125)
**Deviations**: ADVISORY — `SequencedStepEventChannel.cs` e `DiagnosticCode.cs` acrescentados ao Files (o `Sequence` não cabe na base genérica). ADVISORY — o construtor público antigo da base (`capacity, maxSubscribers`) é um canal de transbordo silencioso, sem diagnóstico; serve à fusão e aos testes da 003, mas um canal de produção montado com ele perde eventos calado: reavaliar torná-lo `protected` quando a bootstrap montar os canais. ADVISORY — a volta do `Sequence` em `int.MaxValue` não tem teste (exigiria semear o contador); comportamento documentado, consumidor compara por diferença com sinal. ADVISORY — alocação medida só no Mono do Editor (IL2CPP no perf do M1).
**Test Evidence**: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Events/StepEventChannelOverflowTests.cs`
**Reviewed by**: lead-programmer (LP-CODE-REVIEW APPROVE; itens 2, 3 e 5 aplicados: writer não chamado com lote cheio, doc da volta, Files); QL-TEST-COVERAGE ADEQUATE; revisão de engine (unity-specialist) sem bloqueios. Junto: pendências da 004 aplicadas (xmldoc do `StepEventChannel` sem "story 004" no futuro; `Debug.Assert` no `OnBeforeDeliver`).

## Calls beyond the design
Mantidas pelo Igris por delegação de Victor (modo automático, 2026-12-25); Victor pode mudar qualquer uma:
- `Sequence` numa subclasse `SequencedStepEventChannel<T>` com delegate `SequenceWriter<T>(ref T, int)`, sem interface nova em Abstractions · kept 2026-12-25
- `OverflowPolicy` (`Throw = 0`, `DropNewest = 1`) em `Realm.Foundation.Events`, não em Abstractions · kept 2026-12-25
- Política na base por construtor novo; o antigo vira transbordo silencioso · kept 2026-12-25
- `IDiagnosticSink` obrigatório também com `Throw` · kept 2026-12-25
- Diagnóstico `EventChannelOverflow = 3`, ator `ActorId.None`, detail = capacidade do lote · kept 2026-12-25
- `Sequence` dá a volta em `int.MaxValue` com `unchecked`, sem checagem · kept 2026-12-25
