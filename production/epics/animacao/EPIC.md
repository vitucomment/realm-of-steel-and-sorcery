# Epic: Controlador de animação (ActionPlayer)

> **Layer**: Foundation
> **GDD**: design/gdd/controlador-de-animacao.md
> **Architecture Module**: 4 Animação (`Realm.Foundation.Animation`)
> **Status**: Ready
> **Stories**: 19 stories (ver tabela)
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

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Ação de 24 quadros a 30 fps termina em 0,8 s com último quadro_ref 48](story-001-acao-termina-no-tempo-e-quadro-certos.md) | Logic | Ready | ADR-002 |
| 002 | [Eventos de quadro nunca pulam, com queda de quadros e em loop](story-002-eventos-de-quadro-nunca-pulam.md) | Logic | Ready | ADR-002 |
| 003 | [Velocidade da ação com teto e piso, e velocidade local que congela](story-003-velocidade-da-acao-e-velocidade-local.md) | Logic | Ready | ADR-002 |
| 004 | [Pausa do Bootstrap no quadro 20 retoma do quadro 20 sem eventos na pausa](story-004-pausa-do-bootstrap-retoma-no-mesmo-quadro.md) | Integration | Ready | ADR-002 |
| 005 | [Ação interrompida no quadro 30 nunca dispara o evento do quadro 40](story-005-acao-interrompida-nao-dispara-eventos-futuros.md) | Logic | Ready | ADR-002 |
| 006 | [Na metade de uma mistura de 0,08 s o quadro_ref já é pelo menos 2](story-006-tempo-corre-durante-a-mistura.md) | Logic | Ready | ADR-002 |
| 007 | [Mistura efetiva de cancelamento é 0,05 e mistura que come a antecipação gera aviso](story-007-mistura-efetiva-e-aviso-de-validacao.md) | Logic | Ready | ADR-002 |
| 008 | [Ação sem loop que termina sem nova ordem volta ao Neutro e toca a locomoção](story-008-fim-da-acao-volta-ao-neutro.md) | Logic | Ready | ADR-002 |
| 009 | [Ordem nova no meio de uma mistura não faz nenhum osso saltar mais de 2 cm](story-009-ordem-no-meio-da-mistura-sem-salto.md) | Integration | Ready | ADR-002 |
| 010 | [Clipe STEP com escala 1 avança 0,600 m e os pés plantados derivam menos de 1 cm](story-010-root-motion-do-clipe-step.md) | Integration | Ready | ADR-002 |
| 011 | [A mesma ação a 60 fps e com quedas para 20 fps desloca o mesmo total](story-011-root-motion-igual-com-queda-de-quadros.md) | Logic | Ready | ADR-002 |
| 012 | [Golpe contra parede a 0,3 m para na parede, termina no tempo e não pula eventos](story-012-golpe-contra-parede-para-e-termina-no-tempo.md) | Integration | Ready | ADR-010 |
| 013 | [Inimigo e jogador com a mesma ação têm os mesmos quadros e eventos](story-013-mesma-acao-mesmos-quadros-para-jogador-e-inimigo.md) | Logic | Ready | ADR-002 |
| 014 | [Inimigo fora da câmera dispara o evento de contato no mesmo quadro_ref](story-014-evento-fora-da-tela-no-mesmo-quadro.md) | Integration | Ready | ADR-002 |
| 015 | [Ação de morte congela no último quadro e ordem posterior é ignorada com log](story-015-morte-congela-e-ignora-ordens.md) | Logic | Ready | ADR-002 |
| 016 | [Ação com ID inexistente não toca nada, mantém o Neutro e registra o ID](story-016-acao-inexistente-nao-toca-nada.md) | Logic | Ready | ADR-002 |
| 017 | [Arena do MVP com 6 atores visíveis custa em média até 2,0 ms de animação](story-017-orcamento-de-animacao-com-6-atores.md) | Integration | Ready | ADR-002 |
| 018 | [Capturas frontal e lateral do golpe forte no quadro de impacto](story-018-capturas-do-golpe-forte-no-impacto.md) | Visual/Feel | Ready | ADR-002 |
| 019 | [Extensão Animation.DevTools mostra, por ator, quadro, ação e eventos](story-019-devtools-sobreposicao-de-tempo-e-eventos.md) | UI | Ready | ADR-007 |
