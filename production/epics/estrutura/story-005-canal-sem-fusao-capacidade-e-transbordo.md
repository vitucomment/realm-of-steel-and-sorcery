# Story 005: Canal sem fusão com Sequence, capacidade e política de transbordo

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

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

- [ ] O canal sem fusão recebe no construtor a capacidade por lote e a política de transbordo (`OverflowPolicy.Throw`, que lança `InvalidOperationException`, ou `OverflowPolicy.DropNewest`, que descarta o evento novo e reporta um diagnóstico); entrega na ordem de inserção com `Sequence` monotônico por canal, que começa em 0 na criação, não reinicia por lote e não é consumido por evento descartado ou recusado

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

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/estrutura/story-003-step-event-channel-buffer-duplo.md`
- Unlocks: None
