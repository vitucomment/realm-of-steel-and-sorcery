# Story 017: Dois pedidos Carregar cena (A, depois B) em Carregando resultam em só B carregada ao fim da carga atual

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: A fila de transições do `GameStateMachine` resolve pedidos uma vez por quadro; durante Carregando, um Carregar cena ocupa uma vaga única de espera.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro com `SceneTransitioner` falso controlado pelo teste.

**Control Manifest Rules (this layer)**:
- Required: só o `GameStateMachine` muda o estado; pedidos entram numa fila resolvida uma vez por quadro
- Forbidden: estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 7:*

- [x] **GIVEN** o estado Carregando, **WHEN** chegam dois pedidos Carregar cena (A, depois B), **THEN** ao fim da carga atual só B é carregada

---

## Implementation Notes

*Do GDD Edge Case "Carregar cena durante Carregando":*

- Vaga única: o segundo pedido substitui o primeiro (vale o mais recente), com registro do substituído no log. A carga em curso nunca é abortada.
- Ao fim da carga atual (todos prontos e fade de entrada), se a vaga estiver ocupada, a nova carga começa no mesmo ponto da fila, sem passar por Jogando com input de gameplay.
- Pedidos na mesma resolução: B e A chegando no mesmo quadro seguem a ordem de chegada; o último ocupa a vaga.

---

## Out of Scope

- Story 018: Encerrar durante Carregando
- Story 001: prioridade entre tipos de pedido

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameStateMachine.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PendingLoadSlotTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/Bootstrap/FakeSceneTransitioner.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: vaga única de carga pendente
  - Given: máquina em Carregando com `FakeSceneTransitioner` segurando a carga atual
  - When: chegam Carregar A e depois Carregar B, e a carga atual termina
  - Then: o transicionador recebe só B; A é descartada com registro
  - Edge cases: A e B no mesmo quadro → vale o último a chegar; um único pedido A é carregado; pedido para a mesma cena que está carregando também ocupa a vaga (sem otimização silenciosa); a vaga fica vazia depois de usada

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PendingLoadSlotTests.cs`: must exist and pass

**Status**: [x] EditMode 316/316 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-001-fila-de-transicoes-com-prioridade.md`
- Unlocks: `production/epics/bootstrap/story-018-encerrar-durante-carregando.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 316/316.

## Calls beyond the design

- TransitionRequest ganhou Scene (string) e TransitionRequest.Load(scene). ISceneTransitioner.BeginLoad(scene) é o contrato mínimo; o fim da carga volta como pedido LoadComplete. O SceneTransitioner real é da bootstrap-014 e 016.
- Diagnóstico novo PendingLoadDiscarded (19) para a carga substituída. A nova carga começa sem StateChanged, porque o estado continua Carregando.
- Falha de carga com vaga ocupada vai para Erro e descarta a vaga com registro.
- FakeSceneTransitioner ficou em Tests/EditMode/Foundation/Bootstrap, e não em Tests/Support, porque Realm.Tests.Support não referencia Realm.Foundation.Bootstrap pela matriz de assemblies.
