# Story 013: Com a trava em A, C a 20° e D a 50° para a direita, um gesto para a direita troca para C; sem gesto nada muda; com C atrás de parede e E visível a 30°, o gesto escolhe E

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 8; F2; critério 9)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (itens 5 e 9, com a emenda 2026-12-25, decisão 27)
**ADR Decision Summary**: F2 roda no rig; o rig detecta o gesto sobre o `CameraOrbitInput` de `ICameraInputSource.ConsumeOrbit()` com os limiares da câmera (`limiar_gesto_mouse`, `limiar_gesto_stick`), em tempo de interface; `ConsumeSwitchGesture` deixou de existir.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode com dados medidos (direção na tela de cada candidato a partir do alvo atual, visão, distância); a projeção é do adaptador da story 011.

**Control Manifest Rules (this layer)**:
- Required: a entrada da câmera passa por `ICameraInputSource`; o gesto F2 é detectado pelo rig
- Required: linha de visão usa só a máscara `CameraOccluder`
- Forbidden: LINQ ou closures no caminho por quadro

---

## Acceptance Criteria

*Do GDD 2, critério 9 (F2):*

- [ ] **GIVEN** a trava em A, C a 20° e D a 50° da direita na tela, **WHEN** o rig detecta, sobre o `CameraOrbitInput`, um gesto para a direita, **THEN** a trava vai para C (D fica fora do cone de 90°); **WHEN** o movimento fica abaixo do limiar do gesto, **THEN** nada muda; **WHEN** C está sem linha de visão e E está visível a 30°, **THEN** o gesto escolhe E

---

## Implementation Notes

*Do GDD 2, F2, regra 8 e Edge Cases:*

- `escolhido = argmin_c(angulo_tela(direcao_gesto, direcao_tela(c)))`, com `c ≠ alvo_atual`, ponto na tela, visão, `angulo_tela ≤ cone_troca / 2` e `d ≤ raio_lockon`. Empate: o mais perto do alvo atual na tela.
- Gesto sem candidato no cone: nada acontece, sem som, a trava continua.
- **Detecção do gesto (do rig):** a detecção do gesto F2 é da câmera (decisão 27): o rig mede o gesto sobre o `CameraOrbitInput`, com `limiar_gesto_mouse` (80 px de referência em 0,15 s, sobre o `PointerDelta`) e `limiar_gesto_stick` (0,8, sobre o `StickValue`), lidos do `CameraConfig`, em tempo de interface. Um gesto vale uma troca. `LockOnGestureDetector` entrega a direção na tela; a escolha (F2) fica em `LockOnSwitch`.
- Alvo morto no mesmo quadro de um gesto: vale a transferência da regra 9 e o gesto é descartado (story 014).

---

## Out of Scope

- Entrega do `CameraOrbitInput` pelo Input (épico `input`, story 017)
- Story 014: transferência na morte

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnGestureDetector.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnSwitch.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnSwitchTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnGestureDetectorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: troca de alvo por gesto (F2)
  - Given: trava em A; C a 20° e D a 50° à direita de A na tela, ambos com visão e a ≤ 20 m; `cone_troca` 90°; a fonte falsa entrega um `PointerDelta` de 100 px para a direita em 0,1 s (acima do limiar de 80 px em 0,15 s)
  - When: o rig roda esse quadro
  - Then: a trava vai para C (D fora do cone de 45° por lado)
  - Given: `PointerDelta` de 60 px em 0,15 s (abaixo do limiar) ou `StickValue` de 0,7 (abaixo de 0,8) → Then: a trava continua em A e `LockChanged` não dispara
  - Given: C sem linha de visão e E visível a 30° → Then: o gesto escolhe E
  - Edge cases: gesto sem candidato no cone não muda nada e não emite som; candidato a exatamente 45° é elegível; candidato fora da tela ou a mais de `raio_lockon` é ignorado; empate de ângulo → o mais perto de A na tela; o alvo atual nunca é escolhido
  - Gesto: `StickValue` de 0,85 para a direita dispara a troca; um único gesto contínuo vale uma troca (não repete enquanto o movimento continua); o tempo do gesto usa `uiDelta`
  - Fora daqui: a entrega do `CameraOrbitInput` pelo implementador de `ICameraInputSource` é testada no épico `input` (story 017)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnSwitchTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-011-travar-pela-pontuacao-f1.md`
- Unlocks: `production/epics/camera/story-014-transferencia-quando-o-alvo-morre.md`
