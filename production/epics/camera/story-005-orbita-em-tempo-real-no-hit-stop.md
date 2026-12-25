# Story 005: Sob hit-stop global de escala 0,1, a rotação da câmera pelo mouse tem a mesma velocidade que sem hit-stop

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 2; Edge Cases, câmera lenta global; critério 5)
**Requirement**: `TR-camera-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 2), com os relógios do ADR-003 §3
**ADR Decision Summary**: Órbita e gesto de troca usam `uiDelta` (tempo real); o seguimento usa `gameDelta`, que encolhe com a lentidão do `GameClock`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode; o teste fornece `uiDelta` e `gameDelta = uiDelta × 0,1` direto ao rig, sem `GameClock` real.

**Control Manifest Rules (this layer)**:
- Required: órbita em tempo de interface; seguimento em tempo de jogo
- Forbidden: alterar `Time.timeScale` (ADR-003)

---

## Acceptance Criteria

*Do GDD 2, critério 5:*

- [ ] **GIVEN** um hit-stop global de escala 0,1 (`gameDelta = 0,1 × uiDelta`), **WHEN** a órbita recebe o mesmo delta por quadro que numa execução sem hit-stop, **THEN** o yaw por segundo de tempo real é igual nas duas execuções, enquanto o seguimento fica 10 vezes mais lento

---

## Implementation Notes

*Do ADR-005 item 2 e GDD 2, Game Feel:*

- A órbita é um delta acumulado de entrada (não uma velocidade × tempo); a sensibilidade não multiplica `gameDelta`. Se alguma parte da órbita usar tempo (ex.: velocidade do analógico direito em graus por segundo), ela usa `uiDelta`.
- O teste cobre os dois casos de entrada: delta de mouse (independente de tempo) e inclinação de analógico (graus/s × `uiDelta`). Se o `ICameraInputSource` já entregar o analógico convertido em delta de quadro, documente isso no teste.
- A segunda metade da assertiva (seguimento mais lento) confere que o rig não usou `uiDelta` no seguimento por engano.

---

## Out of Scope

- Hit-stop e lentidão em si (épico `bootstrap`, `RequestSlowdown`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraOrbit.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraRigClockTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: órbita em tempo real sob hit-stop
  - Given: duas execuções de 60 quadros com uiDelta 1/60 s e o mesmo delta de órbita por quadro; na execução B, `gameDelta` = 0,1 × uiDelta
  - When: os dois rigs rodam
  - Then: o yaw final é igual nas duas (± 0,001°), logo o yaw por segundo de tempo real é igual
  - Then: com o alvo de seguimento saltando 1 m no início, a fração percorrida em B após 1 s real é igual (± 0,01) à de A após 0,1 s (seguimento 10× mais lento, prova de que o seguimento usa `gameDelta`)
  - Given: entrada de analógico como velocidade (graus/s × uiDelta) → Then: o mesmo resultado nas duas execuções; se `ICameraInputSource` já entregar delta de quadro, o teste documenta isso e cobre só o caminho do delta
  - Edge cases: hit-stop com `gameDelta` 0 (escala 0) ainda gira a câmera; a sensibilidade nunca multiplica `gameDelta`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraRigClockTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-001-orbita-proporcional-a-sensibilidade.md`, `production/epics/camera/story-003-seguimento-f4-independente-de-fps.md`
- Unlocks: None
