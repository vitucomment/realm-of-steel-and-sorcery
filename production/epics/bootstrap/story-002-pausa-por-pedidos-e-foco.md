# Story 002: Com pausa pedida pelo menu e pela perda de foco, a volta do foco deixa o jogo pausado até o menu fechar

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Pausa não é estado: é um pedido com dono e motivo, devolvido como `IDisposable` por `IGameClock.RequestPause(PauseReason)`; o jogo fica pausado enquanto houver pelo menos um pedido ativo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: O núcleo da contagem é C# puro. O adaptador de foco assina `Application.focusChanged` (evento estático da engine): desinscrever no `Dispose` e limpar em `RuntimeInitializeLoadType.SubsystemRegistration`, que não está na referência local (verificar no 6.7). `Application.runInBackground = true` é obrigatório para a perda de foco chegar como evento em vez de congelar a engine.

**Control Manifest Rules (this layer)**:
- Required: `Application.runInBackground = true`
- Required: eventos estáticos da engine (`Application.focusChanged`) desinscritos no `Dispose` do serviço e limpos em `SubsystemRegistration`
- Forbidden: estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 11:*

- [x] **GIVEN** Jogando, **WHEN** o menu de pausa e a perda de foco pedem pausa e depois o foco volta, **THEN** o jogo continua pausado (pedidos_pausa = 1) até o menu ser fechado

---

## Implementation Notes

*Do ADR-003 §3 e Key Interfaces; GDD regras 8 e 16:*

- `GameClock` implementa `IGameClock`. `RequestPause(PauseReason reason)` devolve um `IDisposable` cujo `Dispose` retira só aquele pedido; descartar duas vezes é inócuo. `IsPaused` = contagem > 0.
- `PauseReason`: MenuDePausa, MenuDeJogo, Foco, ControleDesconectado, Debug.
- Adaptador de foco (MonoBehaviour fino ou serviço com engine): na perda de foco em Jogando, com `pausar_ao_perder_foco` ligado no `BootstrapConfig`, pede pausa com motivo Foco; na volta, descarta esse pedido. O valor do knob vem do `BootstrapConfig` no MVP (Configurações 53 é VS).
- Ao sair de Jogando por qualquer transição, todos os pedidos de pausa são retirados (modificador Pausado, GDD States and Transitions).
- O pedido de pausa entra pela fila da story 001 com a menor prioridade; a aceitação em Jogando é a story 003.

---

## Out of Scope

- Story 003: recusa da pausa fora de Jogando
- Story 004: F1 (escala zero com pausa)
- Story 029: o menu de pausa (tela) que faz o pedido com motivo MenuDePausa

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameClock.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/IGameClock.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/PauseReason.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/FocusPauseAdapter.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PauseRequestTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pausa por contagem de pedidos
  - Given: `GameClock` em Jogando, sem pedidos de pausa
  - When: o menu pede pausa (motivo Menu), a perda de foco pede pausa (motivo Foco) e depois o foco volta (o `IDisposable` do Foco é descartado)
  - Then: `pedidos_pausa == 1` e a escala continua 0; só depois de descartar o pedido do Menu `pedidos_pausa == 0` e a escala volta a 1
  - Edge cases: descartar o mesmo `IDisposable` duas vezes não baixa a contagem abaixo do real; foco volta antes do menu abrir (contagem 0 → 1 → 0 → 1); dois ciclos seguidos de perda/volta de foco não acumulam pedidos

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PauseRequestTests.cs`: must exist and pass

**Status**: [x] EditMode 294/294 — production/qa/evidence/sprint-003-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-001-fila-de-transicoes-com-prioridade.md`
- Unlocks: `production/epics/bootstrap/story-003-pausa-recusada-fora-de-jogando.md`, `production/epics/bootstrap/story-004-escala-de-tempo-f1.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-003-editmode.xml`
**Reviewed by**: implementação pelo Codex; revisão de código e de QA pelo Igris no Claude Code, independente do implementador. EditMode 294/294, Check-Assemblies OK (13 asmdefs).

## Calls beyond the design

- FocusPauseAdapter recebe o foco encaminhado pelo GameRoot, sem evento estático. Pedidos de pausa entram numa fila e só valem no ResolvePending do quadro seguinte.
