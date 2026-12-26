# Story 012: Instalado no SceneContext da arena, o registro aplica a fila na etapa 0 de cada Tick e, em quadro sem passo, no LateUpdate depois do flush 6b

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Só entre passos" e "Ordem no `LateUpdate` sem passo"; ADR-003 §4)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (emenda do ADR-009: etapa 0) e ADR-009
**ADR Decision Summary**: O `Tick` começa pelo pré-passo do registro (etapa 0) antes de Input e IA; se nenhum passo roda no quadro, o `LateUpdate` faz flush 6b → liberações → nascimentos, nessa ordem, antes do despachante de apresentação.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Risco HIGH herdado do ADR-003 (Play Mode sem recarga de domínio no 6.6+). O registro é C# puro; a ligação ao `SimulationLoop` e ao orquestrador do `LateUpdate` fica no assembly `Realm.Foundation.Bootstrap`.

**Control Manifest Rules (this layer)**:
- Required: ordem do `Tick`: 0 pré-passo do registro de atores → 1 Input e IA → … → 6b `EventFlush`
- Required: ordem do `LateUpdate`: … 5 flush/liberações/nascimentos se nenhum passo rodou → 6 despachante de apresentação
- Forbidden: nunca guardar estado de jogo em campo `static`

---

## Acceptance Criteria

*Do ADR-009 §1 e ADR-003 §4, escopo desta story:*

- [x] Em PlayMode, com a arena carregada, um nascimento pedido entre passos é aplicado antes da etapa 1 do próximo `Tick`; com o jogo pausado (nenhum passo no quadro), o mesmo pedido é aplicado no `LateUpdate`, depois do flush dos canais de passo e antes do despachante, e o `ActorGenerationStore` é o mesmo objeto do contexto persistente entre duas cargas da arena

---

## Implementation Notes

*Do ADR-009 §1 e ADR-003 §1 e §4:*

- Um passo da etapa 0 (`ISimulationStep`) chama `IActorRegistry`/`ApplyPending()`; o mesmo método é chamado pelo orquestrador do `LateUpdate` no item 5, depois do flush 6b. Um só caminho de código para os dois casos (ADR-009).
- O `ActorRegistry` é criado pelo `SceneContext` da arena; o `ActorGenerationStore` (story 009) é serviço do contexto persistente do `GameRoot`.
- Instalação conforme a matriz de assemblies (story-007 do `estrutura`); `Realm.Foundation.Actors` continua sem engine.
- O teste instrumenta as etapas com passos falsos que anotam a ordem.

---

## Out of Scope

- `SimulationLoop`, `GameRoot`, `SceneContext` e o orquestrador do `LateUpdate` (épico `bootstrap`)
- Story 013: população inicial

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Arena/ActorRegistryPreStep.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Arena/ArenaActorsInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ActorRegistryPreStepTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pré-passo na etapa 0 e no `LateUpdate` sem passo
  - Given: PlayMode com a arena de teste carregada e passos falsos nas etapas 1–6 e no flush 6b anotando a ordem; um participante/sink falso anotando o nascimento
  - When: um `RequestSpawn` feito entre quadros, com a simulação rodando
  - Then: o nascimento é resolvido antes da anotação da etapa 1 do próximo `Tick`
  - Given: jogo pausado (nenhum passo no quadro)
  - When: o mesmo pedido
  - Then: resolvido no `LateUpdate` do mesmo quadro, depois do flush sem passo e antes do despachante de apresentação
  - Given: duas cargas da arena em sequência
  - Then: `ReferenceEquals` entre o `ActorGenerationStore` recebido pelo registro na 1ª e na 2ª carga; o registro é outro objeto
  - Edge cases: quadro com 2 passos aplica a fila só uma vez por passo e nada no `LateUpdate`; mesmo método de aplicação nos dois caminhos (contagem de chamadas)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ActorRegistryPreStepTests.cs`: must exist and pass

**Status**: [x] EditMode 343/343 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-009-geracao-monotonica-entre-recargas.md`; `SimulationLoop` com etapas, orquestrador do `LateUpdate` com flush 6b e `SceneContext` da arena do épico `production/epics/bootstrap/` (stories em criação)
- Unlocks: `production/epics/atores/story-013-populacao-inicial-na-ordem-da-lista.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 343/343.

## Calls beyond the design

- Evidência PlayMode 9/9 (ActorRegistryPreStepTests, em Tests/PlayMode/Foundation/Bootstrap/): TestArena com SceneContext e o registro de atores; nascimento aplicado no quadro seguinte rodando e no LateUpdate do mesmo quadro pausado; recarga da arena com registro novo, o mesmo ActorGenerationStore e geração maior no mesmo slot.
- Um caminho só: ActorQueueSlot (persistente, no Bootstrap) é o IActorQueue do SimulationLoop, chamado na etapa 0 de cada Tick e no item 5 do LateUpdate; a arena prende o seu ActorRegistry ao slot por ActorRegistryPreStep, descartado com a cena.
- Ordem etapa 0 antes da etapa 1, flush antes do despachante e uma aplicação por passo cobertas em EditMode (ActorQueueSlotTests) com o mesmo laço. No PlayMode não há passos falsos nas etapas 1 a 6, porque a composição ainda não recebe passos de módulo; o registro de passos por módulo entra com o primeiro módulo do Core.
- Assembly novo Realm.Foundation.Bootstrap.Arena (Shared, Abstractions, Actors, Bootstrap) com ArenaActorsInstaller (cena) e ActorGenerationInstaller (global, listado no BootstrapConfig.asset). Realm.Foundation.Actors continua sem engine. link.xml e matriz atualizados.
- O SceneContext passou a construir na hora todos os serviços da cena depois do selo (ServiceRegistry.InitializeAll), como a composição global faz.
