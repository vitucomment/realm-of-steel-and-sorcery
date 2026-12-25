# Story 021: Com um ouvinte de encerramento de 10 s e timeout_encerramento = 5 s, o processo fecha aos 5 s (± 1 quadro)

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: O Bootstrap é dono do estado Encerrando e dos ganchos de encerramento (preparados para o save do VS), com espera limitada por `timeout_encerramento`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: A lógica é C# pura com relógio `UiTime` falso e um `IApplicationQuitter` falso. O adaptador real usa `Application.quitting`/`Application.wantsToQuit` e `Application.Quit()`; `wantsToQuit` não está na referência local, verificar no 6.7. `Application.quitting` é evento estático: desinscrever no `Dispose`.

**Control Manifest Rules (this layer)**:
- Required: eventos estáticos da engine (`Application.focusChanged`/`quitting`) desinscritos no `Dispose` e limpos em `SubsystemRegistration`
- Required: knobs no `BootstrapConfig`

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 23 (F4):*

- [ ] **GIVEN** um ouvinte de encerramento que leva 10 s e `timeout_encerramento` = 5 s, **WHEN** chega Encerrar, **THEN** o processo fecha aos 5 s (± 1 quadro)

---

## Implementation Notes

*Do GDD regra 15 e F4:*

- `IShutdownListener` (`Name`, `IsDone`, `Begin()`) registrado na composição; nenhum no MVP (o save é VS), mas o gancho existe.
- `fechar_forcado = t_encerrando > timeout_encerramento`; ao estourar, registra os ouvintes pendentes e fecha.
- Fechar a janela gera Encerrar (o adaptador intercepta o pedido da plataforma por `wantsToQuit` e devolve falso até os ouvintes terminarem).
- O teste verifica que `IApplicationQuitter.Quit()` é chamado no quadro dos 5 s.

---

## Out of Scope

- Story 018: Encerrar durante Carregando
- Save/load (9, VS): o ouvinte real

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/ShutdownSequence.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/IShutdownListener.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/ApplicationQuitAdapter.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/ShutdownTimeoutTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: encerramento com timeout dos ouvintes (F4), relógio real falso a 60 fps
  - Given: ouvinte falso "Save" que só fica `IsDone` aos 10 s, `timeout_encerramento` = 5 s, `IApplicationQuitter` falso
  - When: chega Encerrar
  - Then: `Begin()` do ouvinte chamado uma vez; `Quit()` não chamado em 4.98 s; chamado aos 5 s (± 1 quadro) exatamente uma vez; o log registra "Save" como pendente
  - Edge cases: ouvinte pronto em 1 s → `Quit()` em 1 s; nenhum ouvinte (caso do MVP) → `Quit()` no quadro seguinte; fechar a janela gera Encerrar e `wantsToQuit` devolve falso até os ouvintes terminarem ou o timeout estourar

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/ShutdownTimeoutTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-018-encerrar-durante-carregando.md`
- Unlocks: `production/epics/bootstrap/story-029-menu-de-pausa.md`, `production/epics/bootstrap/story-031-tela-de-erro.md`
