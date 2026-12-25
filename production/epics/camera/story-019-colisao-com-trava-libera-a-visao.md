# Story 019: Com a trava ativa e uma parede entre a posição desejada da câmera e o alvo, com o jogador vendo o alvo, a linha câmera → ponto de trava fica livre em até 0,3 s

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: L
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 12; Edge Cases, Colisão; critério 6b)
**Requirement**: `TR-camera-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 10, com a emenda C6)
**ADR Decision Summary**: Com trava ativa, além do `SphereCast` até a posição desejada, um `Linecast` do ponto de seguimento ao ponto de trava; se bloqueado, a câmera se aproxima ao longo dessa linha até liberar a visão.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode com cena de teste (parede na camada `Environment`, jogador e alvo de teste). `Physics.Linecast` não tem variante NonAlloc (não aloca); use `QueryTriggerInteraction.Ignore` e a máscara explícita. Verificação 1 do ADR-005 (cena sincronizada na 3b) vale aqui.

**Control Manifest Rules (this layer)**:
- Required: linha de visão e colisão da câmera usam só a máscara `CameraOccluder`, `QueryTriggerInteraction.Ignore`
- Forbidden: atores ou oclusores móveis na máscara `CameraOccluder`
- Guardrail: câmera ≤ 0,2 ms por quadro

---

## Acceptance Criteria

*Do GDD 2, critério 6b:*

- [ ] **GIVEN** a trava ativa e uma parede entre a posição desejada da câmera e o ponto de trava, sem parede entre o jogador e o alvo, **WHEN** a câmera converge, **THEN** a linha da câmera ao ponto de trava fica livre em ≤ 0,3 s de tempo de jogo, com a câmera ainda fora da geometria em todos os quadros e nunca mais perto do ponto de seguimento que `dist_min`

---

## Implementation Notes

*Do ADR-005 item 10 e GDD 2, regra 12 e Edge Cases:*

- A aproximação é ao longo da linha ponto de seguimento → posição desejada, até a linha câmera → ponto de trava ficar livre ou chegar a `dist_min`; a busca por quadro é limitada (ex.: poucos passos de bissecção) para caber nos 0,2 ms.
- Se mesmo em `dist_min` não há visão, não há mais aproximação: vale a quebra por `t_perda_visao` (story 015).
- O ponto de trava é Transform do filho visual (só a câmera e o HUD usam o ponto visual; ADR-005, Risks).
- O teste mede o tempo até a linha ficar livre em quadros a 60 fps e também a 30 fps (a aproximação usa `gameDelta`).

---

## Out of Scope

- Story 009: colisão sem trava e pedido de fade
- Story 015: contagem de perda de visão

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraCollision.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnGeometry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraLockCollisionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: colisão com trava libera a visão em até 0,3 s
  - Given: cena PlayMode com trava ativa, parede entre a posição desejada da câmera e o ponto de trava, sem parede entre jogador e alvo
  - When: o rig converge, numa execução a 60 fps e noutra a 30 fps
  - Then: o `Linecast` da câmera ao ponto de trava fica livre em ≤ 0,3 s de tempo de jogo nas duas taxas
  - Then: em todos os quadros `CheckSphere` na posição da câmera é falso e a distância ao ponto de seguimento é ≥ `dist_min`
  - Edge cases: parede que bloqueia a visão mesmo em `dist_min` → a câmera para em `dist_min` e a quebra fica com a story 015; sem parede, a câmera fica na distância F3; a busca por quadro não aloca

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraLockCollisionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-009-colisao-sem-atravessar-parede.md`, `production/epics/camera/story-015-quebra-por-perda-de-visao.md`
- Unlocks: `production/epics/camera/story-023-orcamento-da-camera.md`
