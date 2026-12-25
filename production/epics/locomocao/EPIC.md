# Epic: Locomoção

> **Layer**: Core
> **GDD**: design/gdd/locomocao.md
> **Architecture Module**: 3 Locomoção (`Realm.Core.Locomotion`)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories locomocao`
> **Manifest Version**: 2026-12-25

## Overview

A Locomoção desloca o corpo no mundo. Cada ator tem uma cápsula cinemática (`CharacterController`) e o mesmo componente de locomoção: jogador e inimigo andam pelo mesmo código, e só muda quem fornece a intenção (Input ou IA). Ela trabalha em dois regimes, decididos pelo Frame data. No **livre**, a intenção vira velocidade com aceleração curta e giro rápido; com alvo travado, o ator entra em guarda e anda de lado em volta dele. No **em ação**, o deslocamento vem do root motion do ActionPlayer, aplicado com colisão. O épico entrega a aplicação de movimento só na etapa 3 do passo, o yaw da raiz (dono único), a colisão e separação suave entre atores, os empurrões externos com decaimento em qualquer regime e `ILocomotionReader`/`IPushSink`/`ILocomotionTeleport`.

**Por que assim (ADR-010).** Mover a cápsula fora do `FixedUpdate`, dentro do passo próprio, mantém a simulação determinística e igual para jogador e IA.

**Riscos.** MEDIUM no domínio de física (referência escrita para o 6.3; o 6.7 traz um Character Controller novo, que é do Entities e fica fora do escopo). Orçamento de 0,5 ms por passo (ADR-010 §Performance).


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-002: Execução de ações e animação por PlayableGraph manual | Aplica o delta de root motion local à raiz e publica velocidade e regime ao animador | HIGH |
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | Cápsula movida só dentro do passo fixo de 60 Hz, estável a 30 e 60 Hz de render | HIGH |
| ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes | `CharacterController` na camada `ActorBody`, matriz de camadas, separação entre atores em C# (XZ), empurrões analíticos, dono do yaw da raiz | MEDIUM |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-locomocao-001 | Cápsula cinemática (CharacterController) movida só dentro do passo fixo de 60 Hz, estável a 30/60 Hz de render | ADR-003, ADR-010 ✅ |
| TR-locomocao-002 | Aplicação do delta de root motion com colisão e publicação de velocidade/regime ao animador | ADR-002 ✅ |
| TR-locomocao-003 | Colisão entre atores, separação suave e matriz de camadas físicas (cenário, atores, hurtboxes, câmera) | ADR-010 ✅ |
| TR-locomocao-004 | Empurrões externos com decaimento aplicados em qualquer regime | ADR-010 ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/locomocao.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`
