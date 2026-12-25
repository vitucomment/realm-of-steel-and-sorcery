# Story 006: Um nascimento sem slot livre dentro de max_atores chega ao sink como ActorId.None, com diagnóstico, sem ocupar slot nem chamar participantes

> **Epic**: Registro de atores e spawner da arena
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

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

- [ ] Com todos os slots de 2 a `max_atores − 1` ocupados, um nascimento de inimigo aplicado chama `OnSpawnResolved(ticket, ActorId.None)` e um diagnóstico, e não muda `ActiveSlots`, gerações nem chama participantes; os nascimentos seguintes da mesma aplicação continuam sendo resolvidos

---

## Implementation Notes

*Do ADR-009 §1:*

- `max_atores` é `ArenaData.MaxActors` (Bootstrap), exposto como `IArenaLimits.MaxActors` de Abstractions; o registro o recebe por construção (decisão 15 do lote do TD).
- `ActorId.None` (slot −1) é o valor de `Realm.Shared`; se a story-001 do `estrutura` não o expuser, ele entra lá, não aqui (ver relatório do épico).
- O mesmo caminho serve para: segundo `Player` com o slot 1 ocupado (story 001), transbordo da fila (story 004) e sink nulo (story 005).
- Diagnóstico com código fixo e argumentos inteiros (`max_atores`, ticket), sem `string.Format` no passo.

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
  - Given: `max_atores = 4`, jogador no 1, inimigos no 2 e 3; participante falso e sink falso anotando; `ActiveSlots` e gerações copiados
  - When: na mesma aplicação, pedidos Enemy (E1), Enemy (E2)
  - Then: E1 e E2 recebem `OnSpawnResolved(ticket, ActorId.None)` cada um, na ordem; um diagnóstico com código fixo para cada; `ActiveSlots` e gerações iguais à cópia; nenhum `OnSpawned`
  - Given: uma liberação do slot 3 e um pedido Enemy na mesma aplicação, depois de um pedido recusado
  - Then: o seguinte é resolvido normalmente (slot 3, geração + 1)
  - Edge cases: `max_atores = 2` (só ambiente e jogador) recusa todo inimigo; recusa não consome ticket nem geração

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistrySpawnResultTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atores/story-005-resultado-do-nascimento-por-sink.md`
- Unlocks: `production/epics/atores/story-016-liberacao-devolve-ao-pool.md`
