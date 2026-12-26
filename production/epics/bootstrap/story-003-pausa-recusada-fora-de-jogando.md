# Story 003: Pedido de pausa em Carregando, Derrota ou Menu principal é descartado e pedidos_pausa continua 0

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
**ADR Decision Summary**: A pausa é um modificador por pedidos que só existe dentro de Jogando; pedidos fora desse estado são transições inválidas, descartadas com registro.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, EditMode sem cena.

**Control Manifest Rules (this layer)**:
- Required: só o `GameStateMachine` muda o estado; pedidos entram na fila com prioridade
- Forbidden: estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 12:*

- [x] **GIVEN** os estados Carregando, Derrota e Menu principal, **WHEN** chega um pedido de pausa, **THEN** ele é descartado e pedidos_pausa continua 0

---

## Implementation Notes

*Do GDD regra 8 e "Transições inválidas"; Edge Case "perda de foco durante Derrota, Carregando ou Menu principal":*

- A checagem fica na resolução da fila (story 001): pedido de pausa com `Current != Jogando` é descartado com registro e o `IDisposable` devolvido é inerte (descartá-lo não muda a contagem).
- Menu principal é VS: o teste usa o valor do enum diretamente para provar a regra, sem cena de menu.
- A perda de foco nesses estados não gera pedido (o adaptador da story 002 já consulta o estado; aqui só a recusa na fila).

---

## Out of Scope

- Story 002: contagem e retirada de pedidos em Jogando
- Story 022: timers da Derrota em `UiTime`, que continuam correndo com a janela sem foco

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameStateMachine.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PauseOutsidePlayingTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pausa recusada fora de Jogando (`[TestCase]` por estado: Carregando, Derrota, MenuPrincipal pelo valor do enum)
  - Given: a máquina no estado do caso, `pedidos_pausa == 0`
  - When: chega um pedido de pausa e a fila é resolvida
  - Then: `pedidos_pausa == 0`, a escala não muda, há um registro de descarte
  - Edge cases: descartar o `IDisposable` devolvido não muda a contagem (fica 0, nunca −1); depois de voltar a Jogando, o pedido antigo não reaparece; um pedido de pausa no mesmo quadro de uma transição para Jogando segue o estado resultante da fila

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PauseOutsidePlayingTests.cs`: must exist and pass

**Status**: [x] EditMode 294/294 — production/qa/evidence/sprint-003-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-002-pausa-por-pedidos-e-foco.md`
- Unlocks: nenhuma story deste épico diretamente

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-003-editmode.xml`
**Reviewed by**: implementação pelo Codex; revisão de código e de QA pelo Igris no Claude Code, independente do implementador. EditMode 294/294, Check-Assemblies OK (13 asmdefs).

## Calls beyond the design

- Pedido de pausa feito em Carregando no mesmo quadro em que a carga termina é avaliado no estado resultante (Jogando) e aceito; coberto por PauseAlongsideCompletedLoad_UsesResultingPlayingState.
