# Epic: Locomoção

> **Layer**: Core
> **GDD**: design/gdd/locomocao.md
> **Architecture Module**: 3 Locomoção (`Realm.Core.Locomotion`)
> **Status**: Ready
> **Stories**: 26 stories (ver tabela)
> **Manifest Version**: 2026-12-26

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
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-26) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Definição `locomocao.<arquetipo>` e cápsula cinemática configurada | Logic | Ready | ADR-010 |
| 002 | Camadas, matriz de colisão e validador de física que bloqueia o build | Logic | Ready | ADR-010 |
| 003 | `Move` só na etapa 3, uma vez por ator em ordem de slot, igual a 30 e 60 Hz de render | Integration | Ready | ADR-003 |
| 004 | F1: intensidade 0.75 dá 2.7 m/s, 0.5 dá 1.6 m/s e `correndo` dá 5.8 m/s | Logic | Ready | ADR-003 |
| 005 | F1: mult_vel 2.0 limita o trote a 4.94 m/s | Logic | Ready | ADR-003 |
| 006 | F2: trote em 0.24 s, parada em 0.16 s, inversão em 0.40 s | Logic | Ready | ADR-003 |
| 007 | F3: giro de 180° em 0.25 s com o movimento já na direção nova | Logic | Ready | ADR-010 |
| 008 | F4: guarda lateral a 2.2 m/s encarando o alvo, direção local (1, 0) | Logic | Ready | ADR-002 |
| 009 | Travado e `correndo`: regime Livre a 5.8 m/s | Logic | Ready | ADR-002 |
| 010 | F6: taxa 1.06 publicada ao animador | Logic | Ready | ADR-002 |
| 011 | Ação a partir de 5.8 m/s desloca só os 0.5 m do root motion | Integration | Ready | ADR-002 |
| 012 | Giro em ação = giro do clipe + giro limitado por `GetTurnLimit` | Logic | Ready | ADR-002 |
| 013 | Mobilidade soma 0.5 m só dentro da janela | Logic | Ready | ADR-002 |
| 014 | Empurrão de 4 m/s com tau 0.15 recua 0.6 m, igual a 30 e 60 Hz | Logic | Ready | ADR-010 |
| 015 | Golpe de 1 m contra parede a 0.3 m para sem atravessar | Integration | Ready | ADR-010 |
| 016 | Recorte entre atores com divisão do vão (≤ 1 mm, qualquer ordem de slot) | Logic | Ready | ADR-010 |
| 017 | Separação suave com massa: chefe move ≤ 10% em ≤ 1 s | Integration | Ready | ADR-010 |
| 018 | Três atores num canto sem oscilar nem entrar na parede | Integration | Ready | ADR-010 |
| 019 | Pausa e hit-stop congelam Δroot e empurrão | Integration | Ready | ADR-010 |
| 020 | Jogador e inimigo com trajetórias idênticas | Integration | Ready | ADR-010 |
| 021 | `ILocomotionReader` devolve a raiz anterior guardada antes do giro | Integration | Ready | ADR-010 |
| 022 | `Teleport` + `Move` parte da posição nova e iguala a raiz anterior | Integration | Ready | ADR-010 |
| 023 | Fora da área jogável: volta ao último ponto com chão e registra erro | Integration | Ready | ADR-010 |
| 024 | Intenção com direção nula vira intensidade 0 e é registrada | Logic | Ready | ADR-003 |
| 025 | Orçamento com 20 atores (≤ 1.0 ms/quadro e ≤ 0,5 ms/passo) | Integration | Ready | ADR-010 |
| 026 | DevTools: setas, regime, cápsula, colisões e teleporte | UI | Ready | ADR-010 |
