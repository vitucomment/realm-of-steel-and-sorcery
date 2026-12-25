# Story 005: Na aplicação da fila, cada nascimento chama OnSpawnResolved do sink indicado no pedido, com o ticket e o ActorId atribuído

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Resultado do nascimento")
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores
**ADR Decision Summary**: `RequestSpawn` devolve um `SpawnTicket`; quando a fila é aplicada, o registro chama `ISpawnResultSink.OnSpawnResolved(ticket, actorId)` numa interface pré-alocada indicada no `SpawnRequest`, nunca numa lambda com captura.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. `ISpawnResultSink` mora em `Realm.Foundation.Abstractions`.

**Control Manifest Rules (this layer)**:
- Required: `ActorId` é `(Slot, Generation)`, atribuído só pelo registro de atores
- Guardrail: zero alocação por passo de combate (nada de closures)

---

## Acceptance Criteria

*Do ADR-009 §1, escopo desta story:*

- [x] Durante `ApplyPending()`, cada nascimento aceito chama `OnSpawnResolved(ticket, actorId)` uma única vez, no sink do seu `SpawnRequest`, na ordem dos pedidos, com o ticket devolvido por `RequestSpawn` e um `actorId` para o qual `IsAlive` já é verdadeiro

---

## Implementation Notes

*Do ADR-009 §1 e Key Interfaces:*

- O sink chega no `SpawnRequest` (struct de Abstractions); o registro guarda a referência só enquanto o pedido está na fila.
- Ordem dentro da aplicação de cada nascimento: ocupar slot → atualizar `ActiveSlots` → participantes (story 007) → `OnSpawnResolved`. O sink é o último, para o spawner (story 015) ativar a instância com as fichas já criadas.
- Sink nulo no pedido é erro de programação: diagnóstico e nascimento recusado.

---

## Out of Scope

- Story 006: recusa (`ActorId.None`)
- Story 015: o que o `ArenaSpawner` faz no callback

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistrySpawnResultTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `OnSpawnResolved` uma vez por nascimento, no sink certo
  - Given: dois sinks falsos S1 e S2 que anotam (ticket, actorId, `IsAlive(actorId)` no momento da chamada); pedidos P1→S1, P2→S2, P3→S1
  - When: `ApplyPending()`
  - Then: anotações na ordem P1, P2, P3; cada ticket igual ao devolvido por `RequestSpawn`; cada sink só recebe os seus; `IsAlive` era `true` dentro da chamada
  - When: um segundo `ApplyPending()` sem pedidos
  - Then: nenhum sink é chamado de novo
  - Edge cases: sink nulo no pedido → diagnóstico e recusa, sem exceção; `OnSpawnResolved` chega depois do `OnSpawned` dos participantes → **DEFERRED** para a atores/story-007: os participantes de ciclo de vida só existem a partir dela, e a ordem é verificada lá com um participante falso no mesmo log (decidido pelo Igris 2026-12-25)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistrySpawnResultTests.cs`: must exist and pass

**Status**: [x] EditMode 191/191 — production/qa/evidence/sprint-001-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-004-fila-liberacoes-antes-de-nascimentos.md`
- Unlocks: `production/epics/atores/story-006-recusa-por-max-atores.md`, `production/epics/atores/story-013-populacao-inicial-na-ordem-da-lista.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-001-editmode.xml`
**Reviewed by**: lead-programmer CONCERNS (tratado e testado), qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- Sink obrigatório. Se um consumidor lançar, a primeira exceção volta ao fim do lote, depois de processar os demais tickets. Regressão observada antes da correção. Ordem com participantes reservada à 007.
