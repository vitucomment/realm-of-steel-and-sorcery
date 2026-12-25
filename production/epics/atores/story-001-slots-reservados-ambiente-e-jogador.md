# Story 001: Slot 0 é o ambiente desde a construção e o nascimento do jogador sempre recebe o slot 1

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1 e Implementation Guideline 3)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (com ADR-007 para o assembly)
**ADR Decision Summary**: Um registro por arena atribui `ActorId (Slot, Generation)`; o slot 0 é o ambiente (atacante 0 do ADR-001), o slot 1 é sempre o jogador e inimigos e chefes ocupam os slots seguintes, até `max_atores` (padrão 32, incluindo o 0).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, .NET Standard 2.1. Nenhuma API pós-corte (ADR-009, Engine Compatibility). O assembly não referencia a engine.

**Control Manifest Rules (this layer)**:
- Required: `ActorId` é `(Slot, Generation)`, atribuído só pelo registro de atores
- Required: slot 0 é o ambiente e slot 1 o jogador; nenhum sistema depende de outro número de slot
- Required: `Realm.Foundation.Actors` com `noEngineReferences: true`, referenciando só Shared e Abstractions (Cross-Cutting Constraints)

---

## Acceptance Criteria

*Do ADR-009 §1 e Implementation Guideline 3, escopo desta story:*

- [x] Em `Realm.Foundation.Actors`, um `ActorRegistry` recém-construído já tem o slot 0 vivo com `ActorKind.Environment`, sem passar pela fila; o nascimento de `ActorKind.Player` sempre recebe o slot 1, e os de `Enemy` e `Boss` nunca recebem o 0 nem o 1

---

## Implementation Notes

*Do ADR-009 §1 e Key Interfaces:*

- Asmdef `Realm.Foundation.Actors` em `Assets/Game/Foundation/Actors/`, `noEngineReferences: true`, `autoReferenced: false`, referências `Realm.Shared` e `Realm.Foundation.Abstractions`, gerado pelo template de asmdef do épico `estrutura`.
- `ActorRegistry : IActorRegistry`, C# puro, recebe `max_atores` por construtor (decisão 15 do lote do TD: o valor é `ArenaData.MaxActors` da definição de arena do Bootstrap, lido pelos módulos sem engine por `IArenaLimits.MaxActors` de Abstractions; aqui é só um parâmetro inteiro, sem referência a `ArenaDefinition`). Nada estático.
- O ambiente ocupa o slot 0 com geração ≥ 1, para que `default(ActorId)` (slot 0, geração 0) nunca seja confundido com ele (story-001 do `estrutura`: `default(ActorId)` nunca é um ator válido).
- Slot 1 reservado ao jogador: o nascimento de `Player` vai para o 1; inimigos e chefes procuram a partir do 2. Um segundo `Player` com o slot 1 ocupado é recusado (regra confirmada, decidido pelo Igris 2026-12-25). Aqui o teste só verifica que ele não ocupa slot e não altera o jogador; a asserção `OnSpawnResolved(ticket, ActorId.None)` com diagnóstico fica no QA da story 006.
- `GetKind`/`FromSlot` entram aqui na forma mínima que o teste usa.
- **Mínimo de fila desta story (decidido pelo Igris 2026-12-25):** `RequestSpawn`/`ApplyPending` só no mínimo para o teste pôr Player, Enemy e Boss nos slots, sem as garantias da story 004 (efeito só na aplicação, liberações antes de nascimentos, ordem por ticket, capacidade e esvaziamento da fila), que a 004 implementa e testa. Membros de `IActorRegistry` ainda não implementados viram stubs que lançam `NotImplementedException`.

---

## Out of Scope

- Story 002: menor slot livre e geração
- Story 004: fila e aplicação
- Story 006: recusa por `max_atores`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/Realm.Foundation.Actors.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistrySlotTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: slots reservados do ambiente e do jogador
  - Given: `new ActorRegistry(maxAtores: 8, ...)` recém-construído, sem nenhum `ApplyPending()`
  - When: lê `IsAlive(FromSlot(0))`, `GetKind(FromSlot(0))` e `ActiveSlots`
  - Then: o slot 0 está vivo, com `ActorKind.Environment`, geração ≥ 1, e `ActiveSlots` é [0]
  - Given: pedidos na ordem Enemy, Boss, Player, aplicados juntos
  - Then: o Player recebe o slot 1; Enemy e Boss recebem 2 e 3 (nunca 0 nem 1), mesmo pedidos antes do Player
  - Edge cases: `default(ActorId)` (slot 0, geração 0) não é o ambiente (`IsAlive == false`); segundo Player pedido e aplicado com o slot 1 ocupado não ocupa slot e não altera o jogador: `FromSlot(1)`, `GetKind(FromSlot(1))` e `ActiveSlots` iguais aos de antes do pedido (a asserção `OnSpawnResolved(ticket, ActorId.None)` com diagnóstico está no QA da story 006; decidido pelo Igris 2026-12-25); registro com só Enemy pedidos deixa o slot 1 livre

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistrySlotTests.cs`: must exist and pass

**Status**: [x] EditMode 167/167 — production/qa/evidence/estrutura-006-atores-001-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`
- Unlocks: `production/epics/atores/story-002-menor-slot-livre-e-geracao.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/estrutura-006-atores-001-editmode.xml`
**Reviewed by**: lead-programmer CONCERNS, qa-lead GAPS (quatro grupos de casos acrescentados e aprovados), unity-specialist sem bloqueios.

## Calls beyond the design

- SpawnRequest e SpawnTicket ganharam os campos necessários. ApplyPending permanece na classe até a integração do pré-passo (004/012).
- Reconstrução a cada aplicação até 003. Recusas silenciosas até 005/006.
