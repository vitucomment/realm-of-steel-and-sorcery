# Story 011: Com os candidatos A (5°, 12 m) e B (40°, 3 m), apertar a trava trava em A pela F1, e em B quando A está sem linha de visão

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 7; F1; critério 7)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 5)
**ADR Decision Summary**: F1 roda no rig sobre os candidatos do registro; a linha de visão usa `Physics.Linecast` na máscara `CameraOccluder`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: A seleção (`LockOnSelector`) recebe dados já medidos (ângulo ao centro da tela, distância, visão) e é testada em EditMode sem física; a projeção e o `Linecast` ficam num adaptador (`ILockOnGeometry`) usado na story 019 e na 023. ADR-005, verificação 3: projeção coerente em 16:9 e 21:9 (o ângulo é medido do eixo da câmera, não em pixels).

**Control Manifest Rules (this layer)**:
- Required: linha de visão usa só a máscara `CameraOccluder`
- Forbidden: LINQ ou closures no caminho por quadro (ADR-009, vale para a câmera pelo orçamento)
- Guardrail: câmera ≤ 0,2 ms por quadro

---

## Acceptance Criteria

*Do GDD 2, critério 7 (F1):*

- [ ] **GIVEN** os candidatos A (ângulo 5°, 12 m, pontuação 0,762) e B (40°, 3 m, 0,488) com os pesos padrão, **WHEN** a tecla de trava é consumida, **THEN** a trava vai para A e o alvo publicado é A; **GIVEN** A sem linha de visão, **THEN** a trava vai para B

---

## Implementation Notes

*Do GDD 2, F1, regra 7 e Edge Cases:*

- `pontuacao = w_ang × (1 − ang / ang_max_lockon) + w_dist × (1 − d / raio_lockon)`, só para `d ≤ raio_lockon`, `ang ≤ ang_max_lockon` e com visão; `d` é do jogador ao candidato; `ang` é do centro da tela ao ponto de trava.
- Empate exato: menor `d`; depois menor `ActorId`. Nunca aleatório. O teste inclui um empate.
- Fronteiras do GDD: `d = 0` e `ang = ang_max_lockon` são elegíveis.
- A tecla vem de `ICameraInputSource.ConsumeLockPressed()`. Modo alternar (padrão): a borda de aperto aciona a trava. Modo segurar (`modo_trava`): `ConsumeLockPressed()` trava e `ConsumeLockReleased()` solta e publica `LockChanged` "nenhum"; `IsLockHeld` é o estado contínuo da tecla (decisão 27, ADR-005). O modo é parâmetro do rig, vindo do `CameraConfig`.
- Travar troca o enquadramento para Travado (mistura de 0,35 s, story 007/017) e publica `LockChanged` (story 021).

---

## Out of Scope

- Story 012: nenhum candidato (recentralizar)
- Story 013: troca por gesto
- Story 017: distância travada

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnSelector.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/ILockOnGeometry.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnSelectorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: travar pela pontuação F1 (modo alternar)
  - Given: pesos padrão (0,7/0,3, ang_max 60°, raio 20 m), candidatos A (5°, 12 m) e B (40°, 3 m), ambos com visão, e `ConsumeLockPressed()` verdadeiro num quadro
  - When: o rig roda esse quadro
  - Then: pontuação A = 0,762 e B = 0,488 (± 0,001); a trava vai para A e `ICameraState.LockedTarget` é A
  - Given: A sem linha de visão → Then: a trava vai para B
  - Given: dois candidatos com a mesma pontuação → Then: vence o de menor `d`; com `d` também igual, o de menor `ActorId`
  - Edge cases: `d` = 0 e `ang` = ang_max_lockon são elegíveis; `d` = 20,01 m ou `ang` = 60,01° não são; nenhum candidato não cria trava (story 012)
  - Given: `modo_trava` = segurar e `ConsumeLockPressed()` verdadeiro → Then: trava em A (a mesma escolha da F1); num quadro seguinte com `ConsumeLockReleased()` verdadeiro → Then: a trava solta, e `LockChanged` dispara uma vez em cada borda
  - Contrato: `ICameraInputSource.ConsumeLockPressed()`/`ConsumeLockReleased()`/`IsLockHeld` (emenda 2026-12-25 do ADR-005); o teste usa a fonte falsa

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnSelectorTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-010-registro-de-candidatos.md`
- Unlocks: `production/epics/camera/story-012-sem-candidato-recentraliza.md`, `production/epics/camera/story-013-troca-por-gesto-f2.md`, `production/epics/camera/story-014-transferencia-quando-o-alvo-morre.md`, `production/epics/camera/story-015-quebra-por-perda-de-visao.md`, `production/epics/camera/story-016-quebra-por-distancia.md`, `production/epics/camera/story-017-distancia-travada-f3.md`, `production/epics/camera/story-021-alvo-publicado-igual-para-os-leitores.md`
