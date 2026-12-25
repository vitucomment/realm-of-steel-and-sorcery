# Story 004: Pedidos de nascimento e liberação só têm efeito na aplicação da fila, com liberações antes de nascimentos e cada grupo na ordem dos pedidos

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Só entre passos", e Implementation Guideline 2)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (com ADR-003 §4, etapa 0)
**ADR Decision Summary**: `RequestSpawn` e `RequestRelease` entram numa fila; o registro aplica as liberações primeiro e os nascimentos depois, no início do passo (antes da etapa 1) ou no `LateUpdate` sem passo, para que nenhum ator apareça ou suma no meio de uma etapa.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. `SpawnRequest`/`SpawnTicket` vêm de `Realm.Foundation.Abstractions`.

**Control Manifest Rules (this layer)**:
- Required: nascimentos e liberações entram só pela fila do registro, aplicada no pré-passo (etapa 0) ou no `LateUpdate` sem passo
- Forbidden: nunca aplicar nascimento ou liberação durante uma etapa [spawn_release_mid_stage]

---

## Acceptance Criteria

*Do ADR-009 §1 e Implementation Guideline 2, escopo desta story:*

- [x] `RequestSpawn` e `RequestRelease` não mudam `IsAlive`, `ActiveSlots` nem gerações até `ApplyPending()`; `ApplyPending()` aplica todas as liberações antes dos nascimentos (um slot liberado na mesma aplicação já pode ser ocupado por um nascimento dela), os nascimentos na ordem dos pedidos (tickets em ordem recebem os slots livres em ordem crescente) e esvazia a fila; a ordem entre liberações é verificada na story 007

---

## Implementation Notes

*Do ADR-009 §1 e ADR-003 §4:*

- Duas filas pré-alocadas (`SpawnRequest[]` e `ActorId[]`), a de nascimentos com capacidade = `max_atores` (decidido pelo Igris 2026-12-25), a de liberações derivada de `max_atores`; sem `List<T>` crescendo. Transbordo da fila de nascimentos é recusa com diagnóstico (mesmo caminho da story 006).
- `RequestSpawn` devolve um `SpawnTicket` sequencial; o `ActorId` só existe depois da aplicação.
- `ApplyPending()` é o único ponto de mutação. Quem o chama (etapa 0 do `Tick`, `LateUpdate` sem passo) é a story 012; aqui é só o método.
- Liberação de um `ActorId` já morto ou de geração velha é ignorada com diagnóstico, sem tocar o slot (o slot pode já ser de outro ator).
- `RequestRelease` do slot 0 (ambiente) é recusado com diagnóstico.

---

## Out of Scope

- Story 005: callback de resultado
- Story 007: participantes de ciclo de vida
- Story 012: quem chama `ApplyPending()`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryQueueTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: fila só tem efeito em `ApplyPending()`, liberações antes de nascimentos
  - Given: registro com jogador no 1 e inimigos `a` (2) e `b` (3); `ActiveSlots` e gerações copiados
  - When: `RequestRelease(a)` e `RequestSpawn(Enemy)` x2, sem aplicar
  - Then: `IsAlive(a)` segue `true`; `ActiveSlots` e gerações iguais à cópia
  - When: `ApplyPending()`
  - Then: `IsAlive(a) == false`; o 1º nascimento (menor ticket) recebe o slot 2 (liberado na mesma aplicação, geração + 1) e o 2º o slot 4
  - When: um segundo `ApplyPending()` sem pedidos
  - Then: nada muda (fila vazia)
  - Edge cases: nascimento pedido antes da liberação na mesma aplicação ainda recebe o slot liberado; liberação de ID velho ou já liberado → diagnóstico, slot do novo ocupante intocado; `RequestRelease` do slot 0 → diagnóstico; fila de nascimentos cheia: com `max_atores` pedidos já na fila (sem aplicar), o pedido extra é recusado **no `RequestSpawn`** com o código `ActorDiagnostics.SpawnQueueFull` (comparado por igualdade) e resolvido com `ActorId.None` no próximo `ApplyPending`, antes e independente da recusa por falta de slot da story 006 (capacidade da fila = `max_atores`; decidido pelo Igris 2026-12-25); `SpawnTicket` sequencial

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryQueueTests.cs`: must exist and pass

**Status**: [x] EditMode 191/191 — production/qa/evidence/sprint-001-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-003-active-slots-em-ordem-crescente.md`
- Unlocks: `production/epics/atores/story-005-resultado-do-nascimento-por-sink.md`, `production/epics/atores/story-007-ordem-dos-participantes-de-ciclo-de-vida.md`, `production/epics/atores/story-010-nascimento-e-liberacao-no-meio-do-passo.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-001-editmode.xml`
**Reviewed by**: lead-programmer CONCERNS (tratado e testado), qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- Dois lotes pré-alocados separam os pedidos feitos durante callbacks. Até max_atores nascimentos e mais max_atores recusas diferidas. Acima de 2 × max_atores a recusa é síncrona com diagnóstico e ticket, para manter o uso de memória limitado. Não repetir o pedido no callback de recusa. Fronteira coberta. ApplyPending continua na classe até a 012.
