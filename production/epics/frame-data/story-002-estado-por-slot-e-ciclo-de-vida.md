# Story 002: O nascimento de um ator o deixa Livre com buffer e forçados vazios, e a liberação zera o slot sem alocar

> **Epic**: Frame data e arbitragem
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (States and Transitions: Livre entra no nascimento)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§1 e §2)
**ADR Decision Summary**: O estado da arbitragem fica em arrays por slot alocados com `max_atores` (`combatState`, `currentAction`, `prevFrame`, `curFrame`, `buffer`, `forcedNext`, `forcedNow`); o 5 participa do ciclo de vida do registro por `IActorLifecycleParticipant`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. `Is.Not.AllocatingGCMemory()` vem de `UnityEngine.TestTools.Constraints`, disponível porque o asmdef de teste tem engine.

**Control Manifest Rules (this layer)**:
- Required: o 5 é o único escritor de `combatState`
- Required: zero alocação — estado em arrays por slot
- Required: toda etapa que itera atores usa `IActorRegistry.ActiveSlots` em ordem crescente

---

## Acceptance Criteria

*Do ADR-009 §2 e da tabela de estados do GDD, escopo desta story:*

- [x] `OnSpawned` deixa o slot do ator em Livre, com `currentAction` nulo, buffer e forçados (`forcedNext`, `forcedNow`) vazios; `OnReleased` devolve o slot ao estado zerado; nenhum dos dois aloca, e um `ActorId` de geração antiga não lê nem escreve o estado do ocupante novo

---

## Implementation Notes

*Do ADR-009 §1–2 e Implementation Guidelines 1, 5 e 11:*

- `FrameDataArbiter` (interno) guarda os arrays por slot, dimensionados no construtor com `IArenaLimits.MaxActors` (Abstractions; serviço do `SceneContext` da arena, ADR-009 §1). Os tipos `VoluntaryRequest { ActionOrCategory, RequestSource, int ageFrames, bool valid, bool bornThisStep }` e `ForcedRequest`/`ForcedKind` ficam no módulo; `CombatState` vem de Abstractions.
- Implementa `IActorLifecycleParticipant` (Abstractions). O registro chama na ordem dos dados, só entre passos.
- Todo acesso por `ActorId` confere a geração com `IActorRegistry.IsAlive`; ID velho é ignorado (consultas devolvem valor neutro).
- Slot 0 (ambiente) também recebe estado: o ADR não o exclui, e nenhum sistema depende de outro número de slot.

---

## Out of Scope

- Story 004: transição Livre ↔ Em ação
- Story 024: canal `CombatStateChanged`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/FrameDataArbiter.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/VoluntaryRequest.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/ForcedRequest.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ArbiterLifecycleTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ciclo de vida do slot
  - Given: um `FrameDataArbiter` com um `IArenaLimits` falso (`MaxActors` de teste) e um `IActorRegistry` falso
  - When: `OnSpawned(ator)`
  - Then: `GetState` = Livre, `GetCurrentAction` nulo, buffer e `forcedNext`/`forcedNow` vazios
  - Given: o slot sujo (EmAcao, pedido no buffer, forçado gravado)
  - When: `OnReleased(ator)`
  - Then: o slot volta ao estado zerado; um `OnSpawned` seguinte no mesmo slot começa limpo
  - Then: após aquecimento, `Assert.That(() => { OnSpawned; OnReleased; }, Is.Not.AllocatingGCMemory())`
  - Given: o slot reocupado com geração nova
  - When: o `ActorId` da geração antiga chama `Request`, `RequestForced` e as consultas
  - Then: o estado do ocupante novo não muda e as consultas devolvem o valor neutro (Livre/nulo/falso/0)
  - Edge cases: slot 0 (ambiente) também nasce em Livre; `OnReleased` de um slot já livre não lança nem aloca

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ArbiterLifecycleTests.cs`: must exist and pass

**Status**: [x] EditMode 478/478 — production/qa/evidence/sprint-007-editmode.xml

---

## Dependencies

- Depends on: `production/epics/frame-data/story-001-ficha-de-runtime-imutavel.md`, `production/epics/atores/story-003-active-slots-em-ordem-crescente.md`, `production/epics/atores/story-007-ordem-dos-participantes-de-ciclo-de-vida.md`, `production/epics/atores/story-008-is-alive-com-id-velho.md`
- Unlocks: `production/epics/frame-data/story-003-quadros-do-relogio-apos-o-tick.md`, `production/epics/frame-data/story-004-fim-de-acao-volta-a-livre.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-007-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 478/478.

## Calls beyond the design

- CombatState preenchido em Abstractions: Free = 0 (slot zerado já nasce Livre), InAction, Reacting, PostureBroken, Dead; RequestSource: Input, Ai, Debug
- Estado por slot num array só de ArbiterSlot (estado, ação, prev/cur, buffer, forcedNext, forcedNow), acessado por ref; ação nula é ActionId.None
- ForcedKind ordenado por prioridade (HitReaction < PostureBreak < Death); RequestForced guarda o maior do passo em forcedNext
- IActionRequestSink e IForcedRequestSink declarados no módulo, como no ADR-009
- Consultas de janela devolvem neutro até as stories de janelas (005 em diante); FrameDataArbiter interno com InternalsVisibleTo para os testes do Core
