# Story 025: Quando PlayAction devolve IgnoredDead ou UnknownAction, o pedido é descartado, o estado não muda e o motivo vai ao IDiagnosticSink

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Edge Case "ligação de combo aponta para ação que não existe", em tempo de jogo)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§3 item 4; com ADR-002 para `PlayResult`)
**ADR Decision Summary**: `PlayResult.IgnoredDead` ou `UnknownAction`: o pedido é descartado e o motivo vai ao `IDiagnosticSink`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; `PlayResult` de `Realm.Shared`.

**Control Manifest Rules (this layer)**:
- Required: o Frame data ordena ações só por `IActionCommandSink`
- Required: zero alocação (o diagnóstico usa `DiagnosticCode` e inteiros)

---

## Acceptance Criteria

*Do ADR-009 §3 item 4:*

- [ ] Com um dublê de `IActionCommandSink` que devolve `IgnoredDead` ou `UnknownAction`, o voluntário é descartado (buffer limpo), `combatState` e `currentAction` ficam como estavam, nenhum `CombatStateChanged` é publicado e o `IDiagnosticSink` recebe um relato com o ator e o `ActionId`

---

## Implementation Notes

*Do ADR-009 §3:*

- Os `DiagnosticCode` novos (`ActionIgnoredDead`, `ActionUnknown`) entram no enum de `Realm.Shared`/Abstractions conforme o ADR-008; nomes a fixar com o épico `estrutura` (o enum é dele).
- Para forçados, o mesmo tratamento: um forçado com ação desconhecida não grava o estado novo.

---

## Out of Scope

- Validação no build da ligação para ação inexistente: story 026

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/PlayResultHandlingTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `PlayResult` recusado
  - Given: dublê de `IActionCommandSink` que devolve `IgnoredDead` (e, num segundo caso, `UnknownAction`); ator em Livre com pedido válido no buffer
  - When: roda a etapa 2
  - Then: o buffer está vazio; `GetState` e `GetCurrentAction` são os de antes; nenhum `CombatStateChanged` é publicado no flush; o `IDiagnosticSink` falso recebe um relato com o `ActorId`, o `ActionId` e o código correspondente
  - Edge cases: o mesmo em EmAcao por janela de cancelamento (estado e ação antigos mantidos); forçado com ação desconhecida não grava o estado novo e é relatado; o caminho de descarte não aloca

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/PlayResultHandlingTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-013-matriz-de-forcados.md`, `production/epics/frame-data/story-024-canal-combat-state-changed.md`
- Unlocks: None
