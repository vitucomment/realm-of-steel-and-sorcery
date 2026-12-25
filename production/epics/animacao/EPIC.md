# Epic: Controlador de animação (ActionPlayer)

> **Layer**: Foundation
> **GDD**: design/gdd/controlador-de-animacao.md
> **Architecture Module**: 4 Animação (`Realm.Foundation.Animation`)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories animacao`
> **Manifest Version**: 2026-12-25

## Overview

O ActionPlayer **toca** o corpo de cada ator, com o mesmo componente para jogador, inimigos e chefes. Ele recebe ordens no formato "toque a ação `acao.guerreiro.fraco_1`", mistura com a ação anterior, avança o tempo da ação no relógio de jogo e entrega três coisas: o tempo da ação em quadros de referência (`IActionClock`, para o Frame data), os eventos de quadro (contato do pé, início do golpe, som, efeito), nunca pulados mesmo em loop ou com queda de quadros, e o root motion XZ e o giro Y como delta local à raiz, para a Locomoção. Ele **não decide nada**: cancelamento, acerto e invencibilidade são do Frame data. Fora da tela, tempo, eventos e root motion continuam; só a pose é pulada, dentro do orçamento de 2,0 ms.

**Por que assim (ADR-002).** O grafo manual dá controle do tempo por ator (velocidade local por pedidos, a menor vence), essencial para hit-stop e janelas exatas, coisa que o Animator Controller não garante.

**Riscos.** HIGH: o 6.7 é pós-corte e a referência de animação foi escrita para o 6.3. A camada aditiva Humanoid é a maior incerteza técnica do projeto (gate de 2026-12-25), e a cena `AnimationReview.unity` do spike ainda espera o julgamento visual de Victor. `SetApplyFootIK(false)` vem da emenda do spike. O pipeline de clipes (Blender/Kimodo → Humanoid) já existe em `tools/animation/`.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-002: Execução de ações e animação por PlayableGraph manual | `PlayableGraph` manual por ator, relógio de ação em tempo de jogo, eventos por intervalo absoluto, root motion local à raiz, camada aditiva e IK de pés desligável | HIGH |
| ADR-009: Runtime de arbitragem do Frame data e registro de atores | Ordens chegam do Frame data só por `IActionCommandSink` (Abstractions), por `ActorId` | LOW |
| ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes | Root motion entregue à Locomoção, que é dona do yaw e aplica o movimento com colisão (emenda C10) | MEDIUM |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-animacao-001 | Relógio de ação por ator em tempo de jogo, com velocidade local por pedidos (menor vence), única fonte de tempo do combate | ADR-002 ✅ |
| TR-animacao-002 | Eventos de quadro nunca pulados (intervalo absoluto, inclusive em loop e com queda de quadros) | ADR-002 ✅ |
| TR-animacao-003 | Root motion XZ e giro Y extraído por passo e entregue como delta à Locomoção | ADR-002 (emenda C5: Locomoção dona do yaw; delta local à raiz), ADR-009, ADR-010 (emenda C10) ✅ |
| TR-animacao-004 | Tempo, eventos e root motion continuam fora da tela; só a pose é pulada; orçamento de 2,0 ms | ADR-002 ✅ |
| TR-animacao-005 | Esqueleto Humanoid compartilhado e Generic próprio, camada aditiva de reação e IK de pés desligável | ADR-002 ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/controlador-de-animacao.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`
