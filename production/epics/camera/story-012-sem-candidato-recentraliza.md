# Story 012: Sem nenhum candidato a até 20 m, apertar a trava recentraliza a câmera atrás do jogador e o alvo publicado fica "nenhum"

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 7; Edge Cases, Travar e trocar; critério 8)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 5)
**ADR Decision Summary**: Sem candidato elegível pela F1, a tecla de trava recentraliza a câmera atrás do jogador e nenhuma trava é criada.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode; o yaw "atrás do jogador" vem do yaw do filho visual do jogador, injetado no teste.

**Control Manifest Rules (this layer)**:
- Required: órbita em tempo de interface; mistura em tempo de jogo
- Forbidden: a câmera girar o personagem (GDD 2, regra 3; a câmera nunca escreve na simulação)

---

## Acceptance Criteria

*Do GDD 2, critério 8:*

- [ ] **GIVEN** nenhum candidato elegível a até `raio_lockon` (20 m), **WHEN** a tecla de trava é consumida, **THEN** o yaw da câmera mistura até o yaw do jogador em `t_mistura_enquadramento`, nenhuma trava é criada, `LockedTarget` fica nulo e `LockChanged` não dispara

---

## Implementation Notes

*Do GDD 2, regra 7 e Edge Cases:*

- Recentralizar é uma mistura de yaw (e pitch para o padrão do enquadramento) em `gameDelta`; a câmera nunca escreve no yaw do jogador.
- Se o jogador mexe a órbita durante a recentralização, a mão vence (Game Feel: nenhuma rotação automática enquanto o jogador mexe a câmera fora da trava): a mistura é cancelada. Anote no teste.
- Um candidato a 20,5 m não conta (fronteira de `raio_lockon`); inclua no teste.

---

## Out of Scope

- Story 011: travar com candidato

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraOrbit.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnSelectorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: sem candidato, a trava recentraliza
  - Given: yaw da câmera 90°, yaw do jogador 0°, nenhum candidato elegível (um candidato a 20,5 m) e a tecla de trava consumida
  - When: o rig roda com `gameDelta` 1/60 s
  - Then: o yaw mistura para 0° e chega a 0° (± 0,5°) aos 0,35 s (`t_mistura_enquadramento`); `LockedTarget` nulo em todos os quadros; `LockChanged` não dispara nenhuma vez; o yaw do jogador não muda
  - Given: o jogador mexe a órbita no meio da recentralização → Then: a mistura é cancelada e o yaw segue só a mão a partir daquele quadro
  - Edge cases: candidato a exatamente 20 m com visão trava (não recentraliza); recentralizar com yaw já igual ao do jogador não causa salto; a mistura usa `gameDelta` (pausa congela)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnSelectorTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-011-travar-pela-pontuacao-f1.md`
- Unlocks: None
