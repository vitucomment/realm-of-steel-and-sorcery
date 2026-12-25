# Story 005: Abrir o console em Jogando com `pausar_no_console` ligado pede pausa "debug" e fechá-lo a retira; fora de Jogando ou com a opção desligada, nenhum pedido

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 3; Edge Case "console aberto durante Derrota ou Carregando"; Tuning Knob `pausar_no_console`)
**Requirement**: `TR-debug-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Pausa é um pedido com dono e motivo (`IGameClock.RequestPause(PauseReason)` devolve `IDisposable`; `Dispose` retira o pedido); o jogo pausa enquanto houver pelo menos um pedido, e a pausa só é aceita em Jogando.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Risco herdado do ADR-003 (Play Mode sem recarga de domínio no 6.6+): o `IDisposable` do pedido não pode sobreviver ao Play Mode; o serviço do núcleo o descarta no próprio `Dispose`.

**Control Manifest Rules (this layer)**:
- Required: só o `GameStateMachine` muda o estado; o Debug só pede
- Forbidden: alterar `Time.timeScale`; estado estático
- Guardrail: nenhum

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 3 e Edge Cases), escopo desta story:*

- [ ] Abrir o console em Jogando com `pausar_no_console` ligado faz um pedido `RequestPause(PauseReason.Debug)` e fechá-lo descarta esse mesmo pedido; em Derrota ou Carregando, ou com `pausar_no_console` desligado, abrir o console não faz pedido de pausa

---

## Implementation Notes

*Do ADR-003 Key Interfaces e GDD 59 regra 8:*

- O núcleo recebe `IGameClock` e `IGameState` por construtor; os testes usam falsos que registram os pedidos.
- `pausar_no_console` vem do asset de configuração do núcleo (padrão ligado), lido por referência direta, fora do catálogo (mesmo padrão da configuração do Bootstrap).
- Se o estado sai de Jogando com o console aberto, o pedido é descartado pelo próprio Bootstrap; o núcleo só garante que descarta o seu `IDisposable` ao fechar, e que não pede de novo em outro estado.
- Este pedido é independente do F4 (story 006): os dois podem coexistir, cada um com o seu `IDisposable`.
- O valor exato do enum (`PauseReason.Debug`) é definido no épico `bootstrap`.

---

## Out of Scope

- Story 006: pausa de debug por F4
- Story 013: comandos "indisponível neste estado"

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Console/ConsolePauseController.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/DevToolsConfig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/ConsolePauseControllerTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pedido de pausa ao abrir o console
  - Given: `IGameClock` e `IGameState` falsos (registram pedidos e descartes), estado Jogando, `pausar_no_console = true`
  - When: o console abre
  - Then: exatamente 1 `RequestPause(PauseReason.Debug)`
  - When: o console fecha
  - Then: o `IDisposable` desse pedido é descartado 1 vez; nenhum pedido ativo
  - Given: estado Derrota (e, em outro caso, Carregando)
  - When: o console abre
  - Then: zero pedidos de pausa
  - Given: Jogando com `pausar_no_console = false`
  - Then: abrir o console faz zero pedidos
  - Edge cases: abrir e fechar 3 vezes faz 3 pedidos e 3 descartes, nunca dois ativos; estado sai de Jogando com o console aberto e o console é reaberto em Derrota: nenhum pedido novo, e fechar não descarta duas vezes; com o pedido do F4 (story 006) ativo, fechar o console descarta só o seu

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/ConsolePauseControllerTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`; épico `bootstrap` (`production/epics/bootstrap/EPIC.md`, stories a criar: `IGameClock.RequestPause`, `PauseReason.Debug`, `IGameState`)
- Unlocks: `production/epics/debug/story-013-comandos-indisponiveis-fora-de-jogando.md`
