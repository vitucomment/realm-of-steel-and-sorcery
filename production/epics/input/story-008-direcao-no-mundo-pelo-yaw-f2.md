# Story 008: Com giro da câmera 90° e o analógico para a frente, a direção no mundo é (1, 0, 0) ± 0.001

> **Epic**: Input e controlador do jogador
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 4; F2; Edge Case "a câmera ainda não publicou o giro"; Acceptance Criterion 2)
**Requirement**: `TR-input-???` — nenhum TR do registro cobre a intenção de movimento; ver relatório
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (emendas C3 e C12)
**ADR Decision Summary**: Na simulação, só o Input lê o `ICameraState` (o publicado no último `LateUpdate`), na etapa 1, ao montar o instantâneo; o yaw está em graus, no mundo. Input e Câmera não se referenciam: o contrato mora em Abstractions.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: C# puro com `ICameraState` falso no teste; `Yaw` em graus com 0 = +Z do mundo (GDD 1 F2). Trigonometria em `float` (`MathF`), sem `UnityEngine.Mathf` no núcleo da fórmula.

**Control Manifest Rules (this layer)**:
- Required: só o Input lê `ICameraState` na simulação, na etapa 1 — ADR-005 (C3, C12)
- Forbidden: `Realm.Core.Input` referenciando `Realm.Core.Camera` [input_camera_cross_reference]
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do GDD 1, critério 2 (F2), escopo desta story:*

- [x] **GIVEN** `ICameraState.Yaw` = 90° e o analógico para a frente (d = (0, 1)), **THEN** a direção no mundo da intenção é (1, 0, 0) ± 0.001

---

## Implementation Notes

*Do GDD 1, F2, e ADR-005:*

- `direção_mundo = (d.x·cos ψ + d.y·sin ψ, 0, −d.x·sin ψ + d.y·cos ψ)`, resultado unitário no plano XZ; direção nula continua nula.
- Antes da primeira publicação da câmera (primeiro quadro de Jogando), usar o yaw do ponto de nascimento do jogador (borda do GDD 1; a câmera nasce atrás dele, regra 15 do GDD 2). Esse yaw chega ao Input na composição/nascimento; registrar de onde (registro de atores ou Locomoção) na implementação.
- É o critério 15 do GDD da Câmera visto do lado do 1 (2 → 1).
- `WorldDirectionMath.ToWorld(in Float2 d, float yawDeg)` pura. O resultado alimenta `MoveIntent.DirectionWorldXZ` (`Float2`, plano XZ, unitária ou zero; contrato de Abstractions, TD 2026-12-25 #19) montado na story 009. O resultado alimenta `MoveIntent.DirectionWorldXZ` (`Float2`, plano XZ, unitária ou zero; contrato de Abstractions, TD 2026-12-25 #19) montado na story 009.

---

## Out of Scope

- Story 009: montagem do instantâneo e o momento da leitura do `ICameraState`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Movement/WorldDirectionMath.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/WorldDirectionMathTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F2 direção no mundo pelo yaw
  - Given: `ICameraState` falso com `Yaw` = 90° e d = (0, 1)
  - When: `WorldDirectionMath.ToWorld` converte
  - Then: direção no mundo = (1, 0, 0) ± 0.001
  - Edge cases: yaw 0° e d = (0, 1) → (0, 0, 1); yaw 180° → (0, 0, −1); yaw −90° e 270° dão o mesmo; d = (1, 0) com yaw 90° → (0, 0, −1); direção nula continua nula; resultado unitário no plano XZ (y = 0); antes da primeira publicação da câmera usa o yaw do nascimento injetado (caso com fonte falsa)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/WorldDirectionMathTests.cs`: must exist and pass

**Status**: [x] EditMode 593/593 — production/qa/evidence/sprint-009-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`ICameraState`), `production/epics/estrutura/story-001-realm-shared.md`
- Unlocks: `production/epics/input/story-009-instantaneo-de-entrada-e-correndo.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: MovementSelectionAndWorldTests: yaw 90° com frente dá (1, 0, 0); yaw 0 é identidade; yaw 180° com direita dá −X; direção nula continua nula passing
**Test Evidence**: `production/qa/evidence/sprint-009-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 593/593.

## Calls beyond the design

- WorldDirectionMath.ToWorld devolve Float2 no plano XZ (Y = mundo Z), pronto para MoveIntent.DirectionWorldXZ
- Yaw do ponto de nascimento antes da primeira publicação da câmera fica para a input-009, que monta o MoveIntent
