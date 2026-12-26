# Story 022: Na tela de derrota, "continuar" em 1,0 s é ignorado, em 1,6 s começa a recarga, e sem aperto a recarga começa em 2,5 s

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Derrota é estado do `GameStateMachine`; seus timers usam `UiTime`, e o `GameClock` zera a escala só depois de `t_congelar_derrota` (0,5 s reais), com o mundo correndo a 1× sem input de gameplay nesse intervalo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro com relógio `UiTime` falso. O "continuar" chega como comando (do `IUiSystemRequests` da tela de derrota, story 030); aqui é um método do controlador da Derrota.

**Control Manifest Rules (this layer)**:
- Required: menus, fades e telas de carga usam `UiTime`
- Required: knobs no `BootstrapConfig`
- Forbidden: `Time.deltaTime`/`WaitForSeconds` para lógica

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 19 (F3):*

- [x] **GIVEN** a tela de derrota, **WHEN** "continuar" é apertado em 1.0 s, **THEN** é ignorado. **WHEN** é apertado em 1.6 s, **THEN** a recarga começa. **WHEN** ninguém aperta, **THEN** a recarga começa em 2.5 s

---

## Implementation Notes

*Do GDD regra 14, F3 e Edge Cases de Derrota; ADR-003 "Tempo na Derrota":*

- `t_derrota_min` 1,5 s e `t_derrota_auto` 2,5 s no `BootstrapConfig` (`t_derrota_min ≤ t_derrota_auto`, validado na carga do config).
- Antes de `t_derrota_min`, o aperto é ignorado e **não fica guardado**.
- MVP: continuar = pedido Carregar cena da arena atual, do zero.
- Ao entrar em Derrota: todos os pedidos de pausa são retirados (morte com pausa ativa), o mapa de gameplay é desligado, e a fonte interna do `GameClock` espera `t_congelar_derrota` (0,5 s reais, art bible Seção 2) antes de zerar a escala. Incluir esse instante no teste como condição de contexto.
- A recarga que falha leva a Erro com "Tentar de novo" (Edge Case), pelo caminho das stories 019 e 020.

---

## Out of Scope

- Story 030: a tela de derrota visível e a dica "Continuar"
- Story 025: morte simultânea de jogador e chefe
- Morte e retorno (26, VS): continuar entregando o controle ao santuário

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/DefeatController.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameClock.cs` (alteração: congelamento atrasado da Derrota)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/DefeatContinueTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F3, continuar na derrota (`t_derrota_min` 1.5, `t_derrota_auto` 2.5, relógio `UiTime` falso a 60 fps)
  - Given: entrada em Derrota no t = 0
  - When: "continuar" em 1.0 s
  - Then: ignorado; nenhuma carga; e o aperto não fica guardado (em 1.5 s nada acontece)
  - When: "continuar" em 1.6 s (caso separado)
  - Then: pedido Carregar cena da arena atual no mesmo quadro
  - When: ninguém aperta
  - Then: o pedido sai em 2.5 s (± 1 quadro), exatamente uma vez
  - Edge cases: aperto exatamente em 1.5 s é aceito; entrar em Derrota com pausa ativa zera os pedidos de pausa; a escala só vai a 0 depois de `t_congelar_derrota` (0.5 s reais); aperto em 1.6 s seguido do automático em 2.5 s não gera segunda carga; config com `t_derrota_min > t_derrota_auto` é recusado na carga

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/DefeatContinueTests.cs`: must exist and pass

**Status**: [x] EditMode 388/388 — production/qa/evidence/sprint-005-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-001-fila-de-transicoes-com-prioridade.md`, `production/epics/bootstrap/story-004-escala-de-tempo-f1.md`, `production/epics/bootstrap/story-014-primeira-cena-por-dados.md`
- Unlocks: `production/epics/bootstrap/story-025-morte-simultanea-jogador-e-chefe.md`, `production/epics/bootstrap/story-030-tela-de-derrota.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-005-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 388/388.

## Calls beyond the design

- DefeatController (puro, UiTime) observa a entrada em Derrota; Continue() antes de t_derrota_min devolve falso sem guardar; a partir dele pede Carregar cena da arena atual no mesmo quadro; o automático sai em t_derrota_auto; uma carga por Derrota. Limites toleram 1 µs (1,5 s exatos aceitos). O GameRoot o cria e expõe Defeat para a tela da bootstrap-030; a cena vem de IdOfPath(CurrentScenePath).
- Congelamento atrasado: o GameStateMachine chama GameClock.SetDefeatFreeze ao entrar em Derrota (t_congelar_derrota, knob DefeatFreezeSeconds 0–1, padrão 0,5) e ao sair; nesse intervalo GameScale = F1 com lentidão 1 (o multiplicador de debug continua valendo). As pausas já eram zeradas ao sair de Jogando.
- t_derrota_min > t_derrota_auto: BootstrapConfig.ValidationError, e a composição vai a Erro antes dos instaladores. Desligar o mapa de gameplay fica com o Input, que lê o estado (épico input); aqui não há mapa a desligar.
