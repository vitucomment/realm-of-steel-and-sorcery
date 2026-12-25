# Story 007: Os participantes de ciclo de vida recebem OnSpawned na ordem dos dados da composição e OnReleased na ordem inversa

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Participantes de ciclo de vida", e Risks)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (emenda ao ADR-008: o 58 cria e libera a ficha como participante)
**ADR Decision Summary**: O registro chama `IActorLifecycleParticipant.OnSpawned(actor, kind, arquétipo)` e `OnReleased(actor)` em cada participante, na ordem fixada nos dados da composição (Atributos → Frame data → Postura → Animação → Locomoção → demais); a liberação segue a ordem inversa.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. `IActorLifecycleParticipant` mora em Abstractions; os módulos de cima o implementam (inversão).

**Control Manifest Rules (this layer)**:
- Required: o registro avisa nascimento e liberação por `IActorLifecycleParticipant`, na ordem dos dados (architecture.md, inversões)
- Guardrail: zero alocação por passo de combate

---

## Acceptance Criteria

*Do ADR-009 §1, escopo desta story:*

- [x] Com participantes registrados na ordem A, B, C, cada nascimento aplicado chama `OnSpawned(actor, kind, archetype)` em A, B, C, e cada liberação aplicada chama `OnReleased(actor)` em C, B, A, com o `ActorId` correto; `OnReleased` roda com o ator ainda vivo e o slot só fica livre depois do último participante; duas liberações na mesma aplicação chamam os participantes na ordem em que foram pedidas

---

## Implementation Notes

*Do ADR-009 §1 e Risks:*

- O registro recebe os participantes já ordenados (array) no construtor ou numa fase de composição única; ele não ordena nem lê nomes. A ordem vem dos dados da composição (`BootstrapConfig`, épico `bootstrap`); validar essa ordem no Editor é da composição, não deste módulo.
- Participantes registrados depois da primeira aplicação são erro com diagnóstico (a composição já terminou).
- Um participante que pede nascimento ou liberação dentro de `OnSpawned`/`OnReleased` só entra na próxima aplicação (a fila corrente não muda durante a aplicação).
- O teste usa participantes falsos que anotam (participante, evento, ator) num array pré-alocado.

---

## Out of Scope

- Implementações dos participantes (épicos `atributos`, `frame-data`, `animacao`, `locomocao`)
- Validação da ordem nos dados (composição, épico `bootstrap`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryLifecycleTests.cs`

---

## QA Test Cases

- Conferir OnSpawned antes de OnSpawnResolved e nenhuma chamada de OnSpawned para recusa, inclusive por lotação (casos da 005 e 006).

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ordem dos participantes no nascimento e na liberação
  - Given: participantes falsos A, B, C registrados nessa ordem, anotando (participante, evento, actor, kind, archetype, `IsAlive(actor)`) num array pré-alocado
  - When: um nascimento Enemy com arquétipo H é aplicado
  - Then: log = A, B, C com `OnSpawned(id, Enemy, H)` e o mesmo `ActorId`
  - When: a liberação desse ator é aplicada
  - Then: log = C, B, A com `OnReleased(id)`; `IsAlive(id)` era `true` em todas as três chamadas e é `false` depois do `ApplyPending()`
  - Given: inimigos `x` (slot 4) e `y` (slot 2) vivos
  - When: `RequestRelease(x)` e depois `RequestRelease(y)` na mesma aplicação
  - Then: log = C, B, A para `x` e só depois C, B, A para `y` (ordem do pedido, não do slot); repetir com a ordem invertida inverte o log
  - Edge cases: liberação e nascimento na mesma aplicação → todos os `OnReleased` antes de qualquer `OnSpawned`; participante que pede nascimento dentro de `OnSpawned` só é atendido na aplicação seguinte; registro de participante depois da primeira aplicação → diagnóstico

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryLifecycleTests.cs`: must exist and pass

**Status**: [x] EditMode 225/225 — production/qa/evidence/sprint-002-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-004-fila-liberacoes-antes-de-nascimentos.md`
- Unlocks: `production/epics/atores/story-011-zero-alocacao-do-registro.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-002-editmode.xml`
**Reviewed by**: lead-programmer CONCERNS (corrigido), qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- Registro fechado na primeira aplicação, mesmo vazia. Participantes em ordem de composição e liberação inversa. A primeira exceção é relançada ao término. Os dois testes com liberações consecutivas falharam antes de atualizar ActiveSlots a cada saída e passaram após a correção.
