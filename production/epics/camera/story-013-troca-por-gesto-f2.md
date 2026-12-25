# Story 013: Com a trava em A, C a 20° e D a 50° para a direita, um gesto para a direita troca para C; sem gesto nada muda; com C atrás de parede e E visível a 30°, o gesto escolhe E

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 8; F2; critério 9)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (itens 5 e 9)
**ADR Decision Summary**: F2 roda no rig; o gesto chega por `ICameraInputSource.ConsumeSwitchGesture(out direction)`, consumido uma vez, em tempo de interface.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode com dados medidos (direção na tela de cada candidato a partir do alvo atual, visão, distância); a projeção é do adaptador da story 011.

**Control Manifest Rules (this layer)**:
- Required: a entrada da câmera passa por `ICameraInputSource`
- Required: linha de visão usa só a máscara `CameraOccluder`
- Forbidden: LINQ ou closures no caminho por quadro

---

## Acceptance Criteria

*Do GDD 2, critério 9 (F2):*

- [ ] **GIVEN** a trava em A, C a 20° e D a 50° da direita na tela, **WHEN** a fonte entrega um gesto para a direita, **THEN** a trava vai para C (D fica fora do cone de 90°); **WHEN** a fonte não entrega gesto (caso do gesto abaixo do limiar), **THEN** nada muda; **WHEN** C está sem linha de visão e E está visível a 30°, **THEN** o gesto escolhe E

---

## Implementation Notes

*Do GDD 2, F2, regra 8 e Edge Cases:*

- `escolhido = argmin_c(angulo_tela(direcao_gesto, direcao_tela(c)))`, com `c ≠ alvo_atual`, ponto na tela, visão, `angulo_tela ≤ cone_troca / 2` e `d ≤ raio_lockon`. Empate: o mais perto do alvo atual na tela.
- Gesto sem candidato no cone: nada acontece, sem som, a trava continua.
- **Limiar do gesto:** o ADR-005 põe a detecção do gesto do lado do Input (`ConsumeSwitchGesture` só informa gesto válido), mas `limiar_gesto_mouse`/`limiar_gesto_stick` são knobs da câmera (ver relatório). Nesta story, o caso "abaixo do limiar" é a fonte não entregar gesto; a medição do limiar (80 px de referência em 0,15 s; 0,8 no analógico) e a regra "um gesto vale uma troca" ficam com o implementador do `ICameraInputSource` no épico `input`, lendo os knobs do `CameraConfig` ou cópia deles.
- Alvo morto no mesmo quadro de um gesto: vale a transferência da regra 9 e o gesto é descartado (story 014).

---

## Out of Scope

- Detecção do gesto e limiares (épico `input`)
- Story 014: transferência na morte

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnSwitch.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnSwitchTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: troca de alvo por gesto (F2)
  - Given: trava em A; C a 20° e D a 50° à direita de A na tela, ambos com visão e a ≤ 20 m; `cone_troca` 90°; a fonte falsa entrega um gesto para a direita
  - When: o rig roda esse quadro
  - Then: a trava vai para C (D fora do cone de 45° por lado)
  - Given: a fonte não entrega gesto → Then: a trava continua em A e `LockChanged` não dispara
  - Given: C sem linha de visão e E visível a 30° → Then: o gesto escolhe E
  - Edge cases: gesto sem candidato no cone não muda nada e não emite som; candidato a exatamente 45° é elegível; candidato fora da tela ou a mais de `raio_lockon` é ignorado; empate de ângulo → o mais perto de A na tela; o alvo atual nunca é escolhido
  - Fora daqui: a medição do limiar (80 px em 0,15 s; 0,8 no analógico) e "um gesto vale uma troca" são testadas no épico `input`, pelo implementador de `ICameraInputSource`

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
