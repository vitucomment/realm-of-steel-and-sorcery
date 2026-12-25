# Story 021: Com um alvo travado, o HUD lê o mesmo ActorId e ponto de trava no quadro da trava e o Frame data recebe o mesmo ActorId pelo instantâneo do passo seguinte

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 14; critério 16, reescrito pelo ADR-005 item 8 e emenda C12 — ver nota)
**Requirement**: `TR-camera-004` (publicação do alvo travado a HUD, Frame data e Locomoção)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 8, com as emendas C3 e C12 e a emenda 2026-12-25, decisão 19+29)
**ADR Decision Summary**: O rig publica `LockedTarget` (`ActorId` + índice do ponto, sem `Transform`), `LockedDistance` e `LockChanged` em `ICameraState`; HUD (50) e VFX (10) leem direto; Frame data (5), Locomoção (3) e IA (20) só pelo `InputStepSnapshot` (`LockTarget`, lido por `IInputSnapshotReader.Current`) que o Input monta na etapa 1. Um quadro de atraso é aceito.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode com leitores falsos (HUD de teste lendo `ICameraState`; montador de instantâneo de teste ou o real do épico `input`).

**Control Manifest Rules (this layer)**:
- Required: na simulação, só o Input lê o `ICameraState`, na etapa 1; Frame data e Locomoção leem pelo instantâneo (emendas C3 e C12)
- Required: leitores da simulação usam a raiz de simulação/`ICombatSkeleton` do alvo, nunca o ponto de trava visual
- Forbidden: ler o Transform do ponto de trava na simulação [simulation_reads_visual_transform]

---

## Acceptance Criteria

*Do GDD 2, critério 16, conforme o ADR-005 item 8 (emenda C12):*

- [ ] **GIVEN** a trava criada no `Update` do rig do quadro N, **THEN** um leitor de `ICameraState` (HUD de teste) vê `LockedTarget` com o mesmo `ActorId` e índice de ponto ainda no quadro N, `LockChanged` dispara uma única vez com esse valor, e o `InputStepSnapshot.LockTarget` do primeiro passo depois do quadro N carrega o mesmo `ActorId` (que é o que o Frame data recebe); ao soltar, os três passam a "nenhum" pelo mesmo caminho

---

## Implementation Notes

*Do ADR-005 item 8, Key Interfaces e emenda C12:*

- **Contradição GDD × ADR:** o critério 16 do GDD pede HUD e Frame data "no mesmo quadro"; o ADR-005 (item 8 e emenda C12) faz o Frame data ler só pelo instantâneo, com um quadro de atraso aceito. A story segue o ADR (ver relatório); o GDD não foi alterado.
- `LockTarget` é `readonly struct` sem `Transform` (Abstractions). `LockChanged` dispara só na mudança, fora do passo (a câmera roda no `LateUpdate`); assinantes são de apresentação.
- `LockedDistance` (jogador–alvo, metros) é publicado junto, para o VFX (ADR-006) e a quebra por distância (story 016).
- A Locomoção (3) também recebe o alvo pelo instantâneo; o teste cobre o Frame data como representante.

---

## Out of Scope

- Indicador de trava e barra do chefe (HUD 50, Presentation)
- Uso do alvo no giro do golpe (épico `frame-data`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraStatePublicationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: alvo publicado igual para os leitores (segue o ADR-005: Frame data com 1 quadro de atraso)
  - Given: cena PlayMode com leitor HUD de teste assinando `LockChanged` e lendo `ICameraState`, e montador de instantâneo (real ou mínimo de teste)
  - When: a trava é criada no `Update` do rig do quadro N
  - Then: no quadro N, `LockedTarget` tem o `ActorId` e o índice de ponto esperados; `LockChanged` dispara exatamente uma vez com esse valor
  - Then: o instantâneo do primeiro passo depois do quadro N carrega o mesmo `ActorId`
  - When: a trava solta → Then: `LockedTarget`, `LockChanged` e o instantâneo seguinte passam a "nenhum" pelo mesmo caminho
  - Edge cases: quadros sem mudança não disparam `LockChanged`; troca A → C dispara uma vez com C; `LockTarget` não carrega `Transform`; `LockedDistance` publicado no mesmo quadro
  - Nota: o critério 16 do GDD ("mesmo quadro" para o Frame data) diverge do ADR-005; a story segue o ADR por decisão registrada

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/CameraStatePublicationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-011-travar-pela-pontuacao-f1.md`, `production/epics/camera/story-020-yaw-publicado-vira-direcao-no-input.md`; instantâneo de entrada do épico `input` (stories em criação, em `production/epics/input/`)
- Unlocks: `production/epics/camera/story-026-devtools-da-camera.md`
