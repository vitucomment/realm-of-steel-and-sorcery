# Story 015: Dano até zero seguido de cura no mesmo passo gera um único ResourceChanged com Zeroed verdadeiro e o After final

> **Epic**: Atributos, modificadores e recursos
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 8; Edge Cases: dois sistemas alteram a vida no mesmo passo)
**Requirement**: `TR-atributos-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§5, fusão nos canais do 58; Validation Criteria)
**ADR Decision Summary**: `ResourceChanged` é fundido por (ator, recurso) a cada lote: `Before` do primeiro `Alter`, `After` e `Max` do último, `Zeroed` verdadeiro se algum `Alter` do lote zerou, `LastSource` do último; entrega ordenada por (`ActorId.Slot`, índice).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. A função `merge` é passada ao `MergingStepEventChannel<T>` do `estrutura` na composição; sem closure alocando por passo (método estático ou delegate em cache).

**Control Manifest Rules (this layer)**:
- Required: tipos de evento são `unmanaged`, pertencem ao assembly do dono e são fundidos por chave
- Required: canais de passo esvaziam na subetapa 6b com buffer duplo
- Forbidden: nunca usar LINQ ou closures no passo

---

## Acceptance Criteria

*Do ADR-008 Validation Criteria e GDD Edge Cases, escopo desta story:*

- [ ] Com vida 10/200, `Alter(vida, −25)` seguido de `Alter(vida, +50)` antes do flush faz o flush entregar um único `ResourceChanged` desse ator e recurso com `Before` 10, `After` 50, `Max` 200, `Zeroed` verdadeiro e `LastSource` da cura; dois atores alterados no mesmo lote saem ordenados por slot

---

## Implementation Notes

*Do ADR-008 §5:*

- Esta é a fusão real que a story 004 do `estrutura` testou com uma fusão de referência; aqui ela vira a função `merge` do 58.
- Cada `Alter` limita a 0..máximo na hora (o retorno do segundo é independente do evento); a cura não desfaz o "zerou" (o Dano já decidiu a morte pelo retorno do primeiro).
- O `ResourceChanged` gerado pela F4 (story 014) entra no mesmo canal e funde com os `Alter` do lote.
- Capacidade = atores × recursos: o canal nunca transborda.

---

## Out of Scope

- Story 016: fusão de `AttributeChanged`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/ResourceChangedMerge.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResourceEventMergeTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: fusão por (ator, recurso) com `Zeroed` pegajoso (vale o ADR-008 §5)
  - Given: vida 10/200; assinante de teste no canal `ResourceChanged`
  - When: `Alter(vida, −25, fonte Dano)` e depois `Alter(vida, +50, fonte Cura)`, sem flush entre eles
  - Then: o primeiro retorno tem `Zeroed` verdadeiro; o segundo tem `Before` 0, `After` 50
  - When: flush
  - Then: o lote tem exatamente 1 `ResourceChanged` para (ator, vida) com `Before` 10, `After` 50, `Max` 200, `Zeroed` verdadeiro e `LastSource` = fonte Cura
  - Given: atores nos slots 3 e 1 alterados nessa ordem no mesmo lote
  - Then: o lote entrega o do slot 1 antes do slot 3
  - Edge cases: vida e postura do mesmo ator no mesmo lote saem como 2 eventos, ordenados pelo índice do recurso; um segundo flush sem alterações entrega lote vazio; um `Alter` feito por um assinante dentro de `OnEvents` sai só no lote seguinte

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ResourceEventMergeTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atributos/story-013-alterar-recurso.md`, `production/epics/estrutura/story-004-canal-fundido-por-chave.md`
- Unlocks: `production/epics/atributos/story-022-ficha-no-ciclo-de-vida-da-arena.md`
