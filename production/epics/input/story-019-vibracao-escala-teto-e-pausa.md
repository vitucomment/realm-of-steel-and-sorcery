# Story 019: Com escala_vibracao 0.5 e pedido 1.0 o motor recebe 0.5, com escala 1.0 e pedido 1.0 recebe 0.8, e na pausa recebe 0

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 13; Edge Case "vibração pedida com o tempo parado"; Acceptance Criterion 12)
**Requirement**: `TR-input-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-015: Vibração do controle (§3 e §4)
**ADR Decision Summary**: O `RumbleService` (`Realm.Core.Input`) implementa `IRumbleOutput`, recebe uma intensidade bruta por quadro do despachante e aplica `motor = min(bruta × escala_vibracao, vibracao_max)` nos dois motores; saída 0 com Teclado+Mouse ativo e, como segunda barreira, com `IsPaused` ou `GameScale == 0`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: A escrita no dispositivo fica atrás de `IGamepadMotor` (interno ao Input), trocado por falso no teste; nenhum `Gamepad` real no EditMode. `SetMotorSpeeds(float, float)` confirmado no código do pacote 6.7.0 (ADR-015).

**Control Manifest Rules (this layer)**:
- Required: `RumbleService` aplica `min(bruta × escala_vibracao, vibracao_max)` e saída 0 com Teclado+Mouse — ADR-015
- Forbidden: API de háptica fora do `RumbleService` [haptics_outside_rumble_service]
- Guardrail: uma comparação por quadro; comando ao dispositivo só na mudança

---

## Acceptance Criteria

*Do GDD 1, critério 12 (regra 13), escopo desta story:*

- [ ] **GIVEN** esquema Controle, `escala_vibracao` 0.5 e `SetFrameIntensity(1.0)`, **THEN** o `IGamepadMotor` falso recebe 0.5 nos dois motores. **GIVEN** escala 1.0 e 1.0, **THEN** recebe 0.8 (`vibracao_max`). **GIVEN** `IGameClock.IsPaused` verdadeiro, **THEN** recebe 0

---

## Implementation Notes

*Do ADR-015 §3–4:*

- `RumbleService : IRumbleOutput, IRumbleSettings`; `Scale` (0–1) vale no quadro seguinte; 0 desliga na hora.
- Esquema e controle ativo vêm do `ActiveSchemeTracker` (story 016); Teclado+Mouse → 0.
- `escala_vibracao` e `vibracao_max` iniciais vêm de `InputTuningDef` (story 002).
- O envelope (duração, máximo das entradas, tempo de jogo do dono, `duracao_max_vibracao`) é do despachante da Presentation (ADR-006/ADR-015 §2), não deste épico.
- Registrado pelo `InputInstaller` (ADR-007 §4).

---

## Out of Scope

- Story 020: escrita só na mudança, troca de controle, construção e `Dispose`
- `RumbleEnvelope` e chamada de `SetFrameIntensity` (despachante da Presentation, ADR-006)
- Escrita de `escala_vibracao` pelas Configurações (53, VS)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Rumble/RumbleService.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Rumble/IGamepadMotor.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Rumble/IRumbleSettings.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/RumbleServiceFormulaTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: fórmula `min(bruta × escala, vibracao_max)` e 0 na pausa
  - Given: esquema Controle, `IGamepadMotor` falso, `escala_vibracao` 0.5, `vibracao_max` 0.8 e `SetFrameIntensity(1.0)`
  - Then: o motor falso recebe (0.5, 0.5)
  - Given: escala 1.0 e 1.0
  - Then: recebe (0.8, 0.8)
  - Given: `IGameClock.IsPaused` verdadeiro (e, em outro caso, `GameScale == 0`)
  - Then: recebe 0
  - Edge cases: Teclado+Mouse ativo → 0; `Scale` alterado vale no quadro seguinte e `Scale` 0 desliga na hora; bruta 0.4 com escala 1.0 → 0.4; nenhum `Gamepad` real no EditMode

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/RumbleServiceFormulaTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-002-definicao-de-dados-do-input.md`, `production/epics/input/story-016-troca-automatica-de-esquema.md`; `IRumbleOutput` em `production/epics/estrutura/story-002-realm-foundation-abstractions.md`; `IGameClock` do épico bootstrap (`production/epics/bootstrap/`)
- Unlocks: `production/epics/input/story-020-vibracao-escrita-so-na-mudanca.md`
