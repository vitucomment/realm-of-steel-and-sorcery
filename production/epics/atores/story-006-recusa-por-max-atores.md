# Story 006: Um nascimento sem slot livre dentro de max_atores chega ao sink como ActorId.None, com diagnóstico, sem ocupar slot nem chamar participantes

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Resultado do nascimento", e Consequences/Negative)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores
**ADR Decision Summary**: A capacidade `max_atores` vem dos dados da arena (padrão 32, incluindo o 0); passar dela recusa o nascimento, que chega como `ActorId.None` (slot −1), com diagnóstico.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. O diagnóstico vai pelo `IDiagnosticSink` de Abstractions, injetado no construtor.

**Control Manifest Rules (this layer)**:
- Required: `ActorId` é `(Slot, Generation)`, atribuído só pelo registro de atores
- Guardrail: zero alocação por passo de combate (o diagnóstico não formata string no caminho do passo)

---

## Acceptance Criteria

*Do ADR-009 §1, escopo desta story:*

- [x] Com todos os slots de 2 a `max_atores − 1` ocupados, um nascimento de inimigo aplicado chama `OnSpawnResolved(ticket, ActorId.None)` e um diagnóstico, com o código `ActorDiagnostics.SpawnRefusedMaxActors`, e não muda `ActiveSlots`, gerações nem chama participantes (participantes verificados na story 007); os nascimentos seguintes da mesma aplicação continuam sendo resolvidos

---

## Implementation Notes

*Do ADR-009 §1:*

- `max_atores` é `ArenaData.MaxActors` (Bootstrap), exposto como `IArenaLimits.MaxActors` de Abstractions; o registro o recebe por construção (decisão 15 do lote do TD).
- `ActorId.None` (slot −1) é o valor de `Realm.Shared`; se a story-001 do `estrutura` não o expuser, ele entra lá, não aqui (ver relatório do épico).
- O mesmo caminho serve para: segundo `Player` com o slot 1 ocupado (story 001), transbordo da fila (story 004) e sink nulo (story 005).
- Diagnóstico com código fixo `ActorDiagnostics.SpawnRefusedMaxActors` e argumentos inteiros (`max_atores`, ticket), sem `string.Format` no passo; o teste compara o código por igualdade (decidido pelo Igris 2026-12-25).
- "Nem chama participantes" é verificado na story 007, onde os participantes de ciclo de vida passam a existir (decidido pelo Igris 2026-12-25).

---

## Out of Scope

- Story 016: o que o `ArenaSpawner` faz com a instância recusada

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistrySpawnResultTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: recusa por `max_atores`
  - Given: `max_atores = 4`, jogador no 1, inimigos no 2 e 3; sink falso e `IDiagnosticSink` falso anotando; `ActiveSlots` e gerações copiados
  - When: na mesma aplicação, pedidos Enemy (E1), Enemy (E2)
  - Then: E1 e E2 recebem `OnSpawnResolved(ticket, ActorId.None)` cada um, na ordem; um diagnóstico para cada, com código igual a `ActorDiagnostics.SpawnRefusedMaxActors` (comparado por igualdade); `ActiveSlots` e gerações iguais à cópia
  - Given: um pedido Enemy recusado na aplicação N
  - When: na aplicação N+1 (outra chamada de `ApplyPending()`), liberação do slot 3 e um pedido Enemy
  - Then: o pedido é resolvido normalmente (slot 3, geração + 1) (decidido pelo Igris 2026-12-25)
  - Given: jogador vivo no slot 1 (vindo da story 001)
  - When: `RequestSpawn(Player)` e `ApplyPending()`
  - Then: `OnSpawnResolved(ticket, ActorId.None)` e um diagnóstico com o código `ActorDiagnostics.SpawnRefusedPlayerSlotTaken` (comparado por igualdade), mesmo com slots livres; o jogador do slot 1 não muda (decidido pelo Igris 2026-12-25)
  - Edge cases: `max_atores = 2` (só ambiente e jogador) recusa todo inimigo; o próximo `RequestSpawn` depois da recusa recebe o ticket seguinte, sem salto nem reuso, e a recusa não consome geração; "nem chama participantes" (nenhum `OnSpawned`) → **DEFERRED** para a story 007, onde os participantes passam a existir (decidido pelo Igris 2026-12-25)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistrySpawnResultTests.cs`: must exist and pass

**Status**: [x] EditMode 191/191 — production/qa/evidence/sprint-001-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-005-resultado-do-nascimento-por-sink.md`
- Unlocks: `production/epics/atores/story-016-liberacao-devolve-ao-pool.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-001-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- ActorDiagnostics fornece constantes de DiagnosticCode. IDiagnosticSink dispõe de um único inteiro de detalhe, usado para o ticket. A capacidade vem dos limites da arena. Participantes serão testados na 007.
