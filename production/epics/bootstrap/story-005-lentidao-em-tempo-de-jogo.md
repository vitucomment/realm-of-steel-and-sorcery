# Story 005: Uma lentidão de 0,2 s pausada aos 0,1 s por 5 s continua por mais 0,1 s ao despausar

> **Epic**: Bootstrap e estados de jogo
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Pedidos de lentidão são objetos com dono, valor e duração; a duração conta em `GameTime`, que para na pausa.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro com relógio falso; o teste avança `UiTime` e `GameTime` à mão, sem `Time` nem cena.

**Control Manifest Rules (this layer)**:
- Required: todo sistema com tempo de jogo lê `IGameClock.GameTime`; nunca `Time.deltaTime`/`Time.time`
- Forbidden: estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 14:*

- [ ] **GIVEN** um pedido de lentidão de 0.2 s em tempo de jogo, **WHEN** a pausa entra aos 0.1 s e dura 5 s, **THEN** ao despausar a lentidão continua por mais 0.1 s

---

## Implementation Notes

*Do GDD regra 10 e Edge Case "pausa durante um hit-stop":*

- O pedido guarda o `GameTime` de início e a duração; expira quando `GameTime − início ≥ duração`. Como `GameTime` não avança com escala 0, a pausa não consome a duração e nada acelera depois.
- A expiração é avaliada no início do quadro, antes de aplicar F1 (ADR-003 §3).
- Descartar o `IDisposable` antes do fim retira o pedido na hora.
- Observação: o `GameTime` avança com a escala da própria lentidão (0,2 s de tempo de jogo com escala 0,3 levam ~0,67 s reais); o teste fixa isso com o relógio falso.

---

## Out of Scope

- Story 004: a fórmula F1
- Story 024: o `GameTimeBridge`, que aplica a escala a VFX, partículas e áudio

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameClock.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SlowdownRequest.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/SlowdownDurationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: a pausa não consome a duração da lentidão (relógio falso, quadros de 1/60 s reais)
  - Given: um pedido de lentidão de 0.2 s de tempo de jogo, com escala da própria lentidão fixada no teste
  - When: aos 0.1 s de `GameTime` a pausa entra e dura 5 s reais
  - Then: durante a pausa `GameTime` não avança; ao despausar o pedido continua ativo e expira quando `GameTime` chega a 0.2 s desde o início (± 1 quadro de jogo), ou seja, mais 0.1 s
  - Edge cases: descartar o `IDisposable` no meio retira o pedido na hora; a expiração é avaliada no início do quadro, antes de F1 (no quadro da expiração a escala já é 1); pausa iniciada no mesmo quadro da expiração não estende o pedido

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/SlowdownDurationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-004-escala-de-tempo-f1.md`
- Unlocks: `production/epics/bootstrap/story-024-game-time-bridge.md`
