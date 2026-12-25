# Story 002: Um nascimento recebe o menor slot livre e incrementa a geração desse slot

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Atribuição determinística")
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores
**ADR Decision Summary**: Slots densos reaproveitados com geração por slot; um nascimento recebe o menor slot livre e incrementa a geração dele, o que torna inválido qualquer `ActorId` antigo daquele slot.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, sem API pós-corte.

**Control Manifest Rules (this layer)**:
- Required: `ActorId` é `(Slot, Generation)`, atribuído só pelo registro de atores
- Forbidden: nunca atribuir `ActorId` por `GetInstanceID`/`EntityId`, nem por contador global sem reuso de slot

---

## Acceptance Criteria

*Do ADR-009 §1, escopo desta story:*

- [x] Quando a fila é aplicada, cada nascimento de inimigo ou chefe recebe o menor slot livre a partir do 2, e a geração desse slot passa a ser a anterior + 1; um slot liberado e reocupado devolve um `ActorId` com o mesmo `Slot` e `Generation` maior

---

## Implementation Notes

*Do ADR-009 §1 e Alternative 1 (rejeitada):*

- Arrays por slot pré-alocados no construtor (`generation[]`, `occupied[]`, `kind[]`, `archetype[]`), tamanho `max_atores`.
- Busca do menor livre linear sobre `max_atores` (32): sem estrutura extra. Determinístico: o resultado só depende da sequência de pedidos.
- A geração por slot é lida e escrita num armazenamento injetado (a story 009 o torna persistente entre recargas); aqui basta um array do próprio registro atrás de uma interface interna.

---

## Out of Scope

- Story 003: `ActiveSlots`
- Story 009: persistência das gerações entre recargas

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistrySlotTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: menor slot livre e geração + 1
  - Given: registro aplicado com Player (1) e inimigos nos slots 2, 3, 4
  - When: libera 3 e 2, aplica; depois pede dois inimigos e aplica
  - Then: o primeiro recebe o slot 2 e o segundo o 3 (menor livre primeiro), cada um com `Generation` = anterior do slot + 1
  - Given: o `ActorId` antigo do slot 2 guardado antes da liberação
  - Then: o novo `ActorId` tem o mesmo `Slot` e `Generation` maior
  - Edge cases: slot 1 livre (sem jogador) não é usado por inimigo; o mesmo slot liberado e reocupado 3 vezes dá gerações estritamente crescentes; a mesma sequência de pedidos em dois registros novos dá os mesmos `ActorId`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistrySlotTests.cs`: must exist and pass

**Status**: [x] EditMode 191/191 — production/qa/evidence/sprint-001-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-001-slots-reservados-ambiente-e-jogador.md`
- Unlocks: `production/epics/atores/story-003-active-slots-em-ordem-crescente.md`, `production/epics/atores/story-008-is-alive-com-id-velho.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-001-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- Armazenamento de gerações injetável interno com array local até a 009. Arquétipo por slot. O menor livre é escolhido por varredura.
