# Story 018: O registro guarda a facção recebida no SpawnRequest por slot e responde IFactionQuery, com Neutral para o ambiente e para ID inválido

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1 e emenda 2026-12-25, decisão 22 do lote do TD; ADR-010 §5 e ADR-001 para o consumo)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (com ADR-010 §5 e ADR-007 §2 para os contratos)
**ADR Decision Summary**: Fonte única de facção: `FactionId` em Shared e `IFactionQuery { FactionId GetFaction(ActorId actor); }` em Abstractions, implementado pelo registro de atores, que guarda a facção por slot a partir do `SpawnRequest` (preenchido pelo `ArenaSpawner` com o arquétipo). O slot 0 (ambiente) é `Neutral` e acerta todos.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, .NET Standard 2.1. Sem API da engine.

**Control Manifest Rules (this layer)**:
- Required: `ActorId` é `(Slot, Generation)`, atribuído só pelo registro de atores
- Required: `Realm.Foundation.Actors` com `noEngineReferences: true`, referenciando só Shared e Abstractions
- Guardrail: zero alocação por passo de combate (consulta de facção sem alocar)

---

## Acceptance Criteria

*Do ADR-009 (emenda 2026-12-25) e da decisão 22 do lote do TD, escopo desta story:*

- [x] O `ActorRegistry` implementa `IFactionQuery`: depois da aplicação da fila, `GetFaction(id)` devolve a `FactionId` que veio no `SpawnRequest` do ator vivo `id`; o slot 0 devolve `Neutral` desde a construção; para `ActorId.None`, `default(ActorId)`, geração velha, slot livre ou slot fora de `[0, max_atores)`, devolve `Neutral` sem lançar exceção, e a facção de um slot liberado não vaza para o ator que o reocupa

---

## Implementation Notes

*Da decisão 22 do lote do TD e do ADR-009 §1:*

- A facção entra no `SpawnRequest` (struct de Abstractions, story `estrutura/002`; `FactionId` em Shared, story `estrutura/001`). O registro a copia para um array por slot, pré-alocado com `max_atores`, no momento em que aplica o nascimento (story 004), e a repõe em `Neutral` quando aplica a liberação. Nada de lista crescendo.
- O ambiente (slot 0) nasce na construção com `Neutral`, sem passar pela fila (story 001).
- **ID inválido (aprovado pelo lead, 2026-12-25):** `GetFaction` de um ID inválido ou de slot livre devolve `Neutral`, sem exceção nem diagnóstico, porque a consulta roda no caminho do passo. Quem consulta continua obrigado a conferir `IsAlive` antes de decidir um golpe.
- O filtro de facção do golpe é do Ataque (12); o 15 mantém o descarte da regra 4 como defesa em profundidade (épico `dano`). Esta story só fornece a fonte única.
- Teste em EditMode com `SpawnRequest` de fixture e sink falso; nenhum `ArenaSpawner` envolvido (o preenchimento pelo spawner é da story 013).

---

## Out of Scope

- Story 013: o `ArenaSpawner` preencher o `SpawnRequest` com a facção do arquétipo
- Filtro de facção do Ataque (12) e descarte de defesa em profundidade do Dano (15)
- Os valores de `FactionId` além de `Neutral` (ADR-010 §5, story 001 do `estrutura`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryFactionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `ActorRegistry` implementa `IFactionQuery`; facção por slot vinda do `SpawnRequest`, `Neutral` para o ambiente e para ID inválido, sem vazamento no reaproveitamento
  - Given: registro recém-construído (`max_atores` de fixture, ex.: 4) com sink falso; `SpawnRequest` de fixture com facções distintas de `Neutral` (`A` para o jogador, `B` para um inimigo)
  - When: `GetFaction` do ID do ambiente, antes de qualquer `ApplyPending()`
  - Then: `Neutral`
  - When: `RequestSpawn` do jogador (facção `A`) e do inimigo `e` (facção `B`), e `GetFaction(e)` antes de aplicar
  - Then: `Neutral` (slot ainda livre; a fila não tem efeito antes da aplicação)
  - When: `ApplyPending()`, com os IDs recebidos pelo sink
  - Then: `GetFaction(jogador) == A`, `GetFaction(e) == B`; o registro é atribuível a `IFactionQuery`
  - When: `RequestRelease(e)`, `ApplyPending()`; depois `RequestSpawn` de `e2` com facção `Neutral` (ou outra diferente de `B`), `ApplyPending()` (reocupa o mesmo slot, geração + 1)
  - Then: `GetFaction(e)` (geração velha) `== Neutral`; `GetFaction(e2)` devolve a facção do pedido de `e2`, nunca `B`; entre a liberação e o novo nascimento, o slot livre devolve `Neutral`
  - Edge cases: `ActorId.None`, `default(ActorId)`, slot −2, slot `== max_atores` e slot `int.MaxValue` → `Neutral`, nenhuma exceção e nenhum diagnóstico no sink falso; ator morto mas não liberado segue com a sua facção (morte não libera); recusa por `max_atores` (ID `ActorId.None`) não grava facção em slot algum

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryFactionTests.cs`: must exist and pass

**Status**: [x] EditMode 225/225 — production/qa/evidence/sprint-002-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-001-slots-reservados-ambiente-e-jogador.md`, `production/epics/atores/story-004-fila-liberacoes-antes-de-nascimentos.md`, `production/epics/estrutura/story-001-realm-shared.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md`
- Unlocks: `production/epics/dano/story-016-mesma-faccao-descartada.md` e `story-020-acerto-resolvido-com-cada-estagio.md` (leem a facção por `IFactionQuery`); a story 013 preenche a facção no `SpawnRequest`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-002-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- Facção por slot, Neutral para ID inválido e ambiente. A morte sem liberação é representada mantendo o slot ocupado. O combate virá em outro épico.
