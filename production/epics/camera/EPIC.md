# Epic: Câmera de terceira pessoa e lock-on

> **Layer**: Core
> **GDD**: design/gdd/camera-e-lock-on.md
> **Architecture Module**: 2 Câmera (`Realm.Core.Camera`)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories camera`
> **Manifest Version**: 2026-12-25

## Overview

A câmera é o olho do jogador. Ela segue o filho visual interpolado do jogador, orbita com o mouse ou o analógico direito, desvia de paredes sem atravessá-las e muda de enquadramento conforme o momento: mais aberta na exploração, mais perto no combate, travada num inimigo no lock-on, recuada diante de um chefe. Ela publica `ICameraState` (yaw e alvo travado por `ActorId`, sem `Transform`), que o Input lê ao montar o instantâneo. O lock-on é a parte com regras de jogo: trava no candidato com a melhor pontuação (centro da tela, distância, linha de visão), troca por gesto, transfere quando o alvo morre e quebra quando a linha de visão some. O épico inclui o serviço de tremor (`ICameraShake`) com teto e escala.

**Por que assim (ADR-005).** Uma câmera própria, com APIs estáveis, evita depender do Cinemachine 3, cuja referência local não cobre atualização manual no 6.7, e deixa a ordem de atualização sob controle do orquestrador.

**Riscos.** MEDIUM no módulo. **Lacuna aceita:** TR-camera-005 (fade do jogador por dither abaixo de `dist_fade_jogador`) tem o gatilho decidido pelo ADR-005, mas o shader/material de dither no URP não tem ADR. Pela revisão PR-EPIC, ele **sai deste épico**: vai para a Presentation, e o shader ganha decisão no ADR-016 antes da story. Aqui fica só o pedido de fade, a regra 12 do ADR-005.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos | Câmera própria: órbita em tempo de interface, seguimento em tempo de jogo, colisão por `SphereCast` sem alocação, lock-on por candidatos, tremor com teto, publica `ICameraState` | MEDIUM |
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | Atualizada só pelo orquestrador, depois da pose (etapa 4 do `LateUpdate`) | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-camera-001 | Câmera própria com órbita em tempo real e seguimento em tempo de jogo, rodando após a interpolação visual | ADR-005, ADR-003 (C3 resolvido: `ICameraInputSource`/`ICameraState` em Abstractions) ✅ |
| TR-camera-002 | Registro de candidatos de lock-on com pontuação, troca, transferência e quebra por linha de visão | ADR-005 ✅ |
| TR-camera-003 | Colisão por varredura em esfera sem alocação, com retorno lento, e yaw publicado ao Input | ADR-005 ✅ |
| TR-camera-004 | Serviço de tremor com teto e escala, e publicação do alvo travado a HUD, Frame data e Locomoção | ADR-005 ✅ |
| TR-camera-005 | Fade do jogador por dither (não alfa) abaixo de dist_fade_jogador, compatível com o estilo pintado e a ordenação de transparência | ↪ Fora deste épico: Presentation, com decisão de shader de dither no ADR-016 (PR-EPIC) |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/camera-e-lock-on.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`
