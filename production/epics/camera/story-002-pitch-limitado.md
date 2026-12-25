# Story 002: Com o pitch no limite de 60°, o mouse continuando a subir mantém o pitch em 60°

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 2; critério 2)
**Requirement**: `TR-camera-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 2)
**ADR Decision Summary**: A órbita do `CameraRig` usa o tempo de interface e o ângulo vertical fica entre `pitch_min` e `pitch_max` do asset de configuração.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Matemática pura sobre o estado da órbita; sem API de engine.

**Control Manifest Rules (this layer)**:
- Required: órbita em tempo de interface
- Forbidden: valores de jogo fixos no código (Coding Standards: data-driven)

---

## Acceptance Criteria

*Do GDD 2, critério 2:*

- [ ] **GIVEN** o pitch em `pitch_max` (60°), **WHEN** o delta vertical da órbita continua subindo por vários quadros, **THEN** o pitch fica em 60° (e, simetricamente, em `pitch_min` −35° ao descer)

---

## Implementation Notes

*Do GDD 2, regra 2 e Tuning Knobs:*

- `CameraOrbit` aplica `clamp(pitch, pitch_min, pitch_max)` depois de somar o delta, nunca antes; o excesso é descartado, não acumulado (voltar a descer responde no primeiro quadro).
- Os limites do enquadramento travado (−20° / 35°, Tuning Knobs) entram junto com o enquadramento travado (story 017); aqui só os limites livres. Deixe a função receber os limites como parâmetro.
- Teste com a fonte falsa de `ICameraInputSource` da story 001 (`ConsumeOrbit()` com `PointerDelta`).

---

## Out of Scope

- Story 017: limites de pitch do enquadramento travado

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraOrbit.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraOrbitTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pitch limitado
  - Given: pitch em `pitch_max` (60°) e fonte falsa entregando delta vertical positivo por 5 quadros
  - When: o rig roda os 5 quadros
  - Then: pitch == 60° em todos os quadros
  - Given: o mesmo estado e, no 6º quadro, delta vertical negativo de 5° → Then: pitch == 55° nesse quadro (excesso descartado, não acumulado)
  - Given: pitch em `pitch_min` (−35°) e delta descendo por 5 quadros → Then: pitch == −35°; subindo 5° → −30° no primeiro quadro
  - Edge cases: um único delta enorme (ex.: +500°) clampa em 60°; delta que cruza o limite pela metade (pitch 58°, +5°) fica em 60°; os limites vêm por parâmetro (passar −20°/35° clampa nesses valores, base da story 017)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraOrbitTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-001-orbita-proporcional-a-sensibilidade.md`
- Unlocks: None
