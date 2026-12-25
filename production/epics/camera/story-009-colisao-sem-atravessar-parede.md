# Story 009: Com o jogador de costas contra uma parede, nenhum quadro tem a câmera dentro da geometria e, abaixo de 1,0 m, a câmera pede o fade do jogador

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 12; Edge Cases, Colisão; critério 6, sem a parte do material de dither)
**Requirement**: `TR-camera-003`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 6, com a emenda C6 e a emenda 2026-12-25, decisão 26), sobre as camadas do ADR-010 §1
**ADR Decision Summary**: `Physics.SphereCast` NonAlloc do ponto de seguimento à posição desejada na máscara `CameraOccluder` (= `1 << PhysicsLayers.Environment`); aproxima na hora, volta com `tau_retorno_colisao`; abaixo de `dist_fade_jogador`, pede o fade do jogador por `ICameraFadeTarget.SetCameraFade(alpha01)`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: ADR-005, verificação 1: com `autoSyncTransforms` desligado, o `SphereCast` usa a cena sincronizada na etapa 3b do último passo. Usar `Physics.SphereCastNonAlloc` (buffer de 64, ADR-010), `QueryTriggerInteraction.Ignore`, pivô recuado e `Physics.CheckSphere` antes, para sobreposição inicial.

**Control Manifest Rules (this layer)**:
- Required: linha de visão e colisão da câmera usam só a máscara `CameraOccluder` (só geometria estática), NonAlloc, `QueryTriggerInteraction.Ignore`, pivô recuado e `Physics.CheckSphere` antes
- Required: toda consulta de física é NonAlloc, com máscara explícita (ADR-010)
- Forbidden: atores ou oclusores móveis na máscara `CameraOccluder`

---

## Acceptance Criteria

*Do GDD 2, critério 6 (a parte "o jogador usa o material de dither" saiu do épico com o TR-camera-005; aqui fica o pedido de fade, ADR-005 item 6):*

- [ ] **GIVEN** o jogador de costas contra uma parede da camada `Environment`, **WHEN** a câmera procura a distância de combate por vários quadros, **THEN** em nenhum quadro a posição da câmera está dentro da geometria (verificado por `Physics.CheckSphere` com o raio da câmera), a câmera chega a no mínimo `dist_colisao_min` (0,5 m), e enquanto a distância fica abaixo de `dist_fade_jogador` (1,0 m) o pedido de fade do jogador (`ICameraFadeTarget.SetCameraFade(alpha01)`) está ativo (`alpha01` > 0), voltando a 0 quando ela volta acima

---

## Implementation Notes

*Do ADR-005 itens 6 e Implementation Guidelines e GDD 2, regra 12 e Edge Cases:*

- `CameraCollision` com buffer `RaycastHit[64]` pré-alocado; aproxima no mesmo quadro (sem suavização) e volta com F4 usando `tau_retorno_colisao` (0,3 s, `gameDelta`), mais devagar que a aproximação, para não pulsar.
- Começo dentro de geometria (Edge Cases): o `CheckSphere` no pivô recuado detecta e a câmera vai ao primeiro ponto livre no mesmo quadro, sem mistura.
- Cenário que não deve ocluir vai na camada 7 `EnvironmentNoCamera`; atores (camada 8) nunca entram na máscara. O teste inclui um ator entre a câmera e o jogador para provar que ele é ignorado.
- **Pedido de fade:** `ICameraFadeTarget { void SetCameraFade(float alpha01); }` mora em `Realm.Core.Camera` (emenda 2026-12-25 do ADR-005, decisão 26), chamado só quando o valor muda. Quem implementa é um componente de apresentação do ator jogador, ligado no bind do nascimento, seguindo o ADR-016 (sem `MaterialPropertyBlock` em material de mundo) e validado pelo technical-artist; o shader/material de dither é da Presentation (TR-camera-005). A curva de `alpha01` entre 0 e 1 não está definida no documento de decisões (ver relatório): o teste cobre só 0 e > 0. O teste usa um falso que anota as chamadas.
- `dist_colisao_min` aparece no Edge Cases do GDD mas falta na tabela Tuning Knobs (ver relatório): ponha no `CameraTuning` com 0,5 m.

---

## Out of Scope

- Material de dither e fade visual do jogador (TR-camera-005, Presentation)
- Story 019: colisão com a trava ativa (linha até o ponto de trava)
- Fade de obstáculos finos (questão aberta do Vertical Slice)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraCollision.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/ICameraFadeTarget.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraRig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraCollisionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: colisão sem atravessar parede e pedido de fade
  - Given: cena PlayMode com o jogador de costas a 0,3 m de uma parede da camada `Environment`, câmera procurando `dist_base` e `ICameraFadeTarget` falso que anota as chamadas
  - When: o rig roda 120 quadros a 60 fps
  - Then: em todos os quadros `Physics.CheckSphere(posicao_camera, raio_camera, mascara)` é falso; a distância fica ≥ `dist_colisao_min` (0,5 m)
  - Then: `SetCameraFade` recebe um valor > 0 uma vez quando a distância cai abaixo de 1,0 m; ao afastar o jogador da parede, recebe 0 uma vez quando ela volta acima de 1,0 m; nenhuma chamada repetida sem mudança de valor
  - Then: o retorno à distância desejada segue F4 com `tau_retorno_colisao` 0,3 s (mais lento que a aproximação, que acontece no mesmo quadro)
  - Edge cases: posição desejada já dentro da geometria no primeiro quadro → primeiro ponto livre no mesmo quadro, sem mistura; um ator (camada 8) entre câmera e jogador é ignorado; cenário na camada 7 `EnvironmentNoCamera` não oclui; a varredura não aloca (buffer `RaycastHit[64]`)
  - Contrato: `ICameraFadeTarget` (emenda 2026-12-25 do ADR-005); o material de dither é da Presentation (TR-camera-005) e não é testado aqui

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Camera/CameraCollisionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-006-rig-na-etapa-4-do-orquestrador.md`, `production/epics/estrutura/story-001-realm-shared.md` (`PhysicsLayers`); configuração de física e camadas do épico `locomocao` (stories em criação, em `production/epics/locomocao/`)
- Unlocks: `production/epics/camera/story-019-colisao-com-trava-libera-a-visao.md`, `production/epics/camera/story-023-orcamento-da-camera.md`
