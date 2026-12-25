# Epic: Registro de atores e spawner da arena

> **Layer**: Foundation
> **GDD**: — (sem GDD próprio; fonte: ADR-009 e `docs/architecture/architecture.md`, Module Ownership)
> **Architecture Module**: Registro de atores (`Realm.Foundation.Actors`, `noEngineReferences`) e `ArenaSpawner` (no Bootstrap)
> **Status**: Ready
> **Stories**: 18 stories (ver tabela)
> **Manifest Version**: 2026-12-25

## Overview

Separado do Bootstrap pela revisão PR-EPIC (2026-12-25). O registro de atores dá a cada ator vivo um `ActorId (Slot, Generation)` estável. Ele mantém os slots ativos em ordem determinística e processa as filas de nascimento e liberação em pontos fixos do passo, com um contador de geração monotônico que torna inválido qualquer ID guardado de um ator que já morreu. Os módulos que guardam estado por ator (Frame data, Locomoção, Atributos, Dano) participam do ciclo de vida por `IActorLifecycleParticipant`. O `ArenaSpawner` com pool por arquétipo, que fica no Bootstrap, cria os atores da arena do MVP.

**Por que assim (ADR-009).** IDs com geração em vez de referências a `GameObject` deixam os módulos de combate sem engine e protegem contra uso de ator já liberado. Fazer nascimento e liberação só em pontos fixos do passo mantém a ordem determinística.

**Riscos.** LOW no registro (C# puro). O item 1 das verificações do ADR-009 (custo da arbitragem, 20 atores ≤ 0,15 ms) ficou não avaliado no spike de 2026-12-25; ele mede a arbitragem da etapa 2 e foi movido para o épico `frame-data` (decisão do Igris, 2026-12-25, ao revisar as stories).


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-009: Runtime de arbitragem do Frame data e registro de atores | `ActorId (Slot, Generation)`, slots ativos em ordem, filas de nascimento e liberação, contador de geração monotônico, `IActorLifecycleParticipant` | LOW |
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | O `ArenaSpawner` (com engine) fica no Bootstrap, com pool por arquétipo em contêiner inativo | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| — | Sem TR próprio: o registro serve TR-framedata-004 (runtime por ator) e os TRs de Locomoção e Dano que endereçam atores por `ActorId` | ADR-009 ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Validation Criteria do ADR-009 da parte do registro verificados (o item 1, custo da arbitragem, é verificado no épico `frame-data`)
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | Slot 0 é o ambiente desde a construção e o nascimento do jogador sempre recebe o slot 1 | Logic | Ready | ADR-009 |
| 002 | Um nascimento recebe o menor slot livre e incrementa a geração desse slot | Logic | Ready | ADR-009 |
| 003 | ActiveSlots devolve os slots vivos em ordem crescente e só muda quando a fila é aplicada | Logic | Ready | ADR-009 |
| 004 | Pedidos só têm efeito na aplicação da fila, com liberações antes de nascimentos | Logic | Ready | ADR-009 |
| 005 | OnSpawnResolved do sink do pedido com o ticket e o ActorId atribuído | Logic | Ready | ADR-009 |
| 006 | Recusa por max_atores chega como ActorId.None, com diagnóstico | Logic | Ready | ADR-009 |
| 007 | Participantes: OnSpawned na ordem dos dados, OnReleased na inversa | Logic | Ready | ADR-009 |
| 008 | IsAlive é false para ActorId velho, slot livre ou ActorId.None | Logic | Ready | ADR-009 |
| 009 | Gerações monotônicas entre recargas da arena | Logic | Ready | ADR-009 |
| 010 | Nascimento e liberação no meio do passo não mudam a ordem; slot reaproveitado no passo seguinte | Logic | Ready | ADR-009 |
| 011 | Fila e ActiveSlots sem alocação | Logic | Ready | ADR-009 |
| 012 | Pré-passo na etapa 0 do Tick e no LateUpdate sem passo | Integration | Ready | ADR-003, ADR-009 |
| 013 | População inicial no passo 0, na ordem da lista da arena | Integration | Ready | ADR-009, ADR-003 |
| 014 | Pool por arquétipo em contêiner inativo, sem Instantiate em combate | Integration | Ready | ADR-003, ADR-009 |
| 015 | Bind do ActorId antes da ativação | Integration | Ready | ADR-009 |
| 016 | Liberação devolve ao pool; recusa não ativa a instância | Integration | Ready | ADR-009 |
| 017 | Painel Atores em Realm.Foundation.Actors.DevTools | UI | Ready | ADR-007 |
| 018 | Facção por slot e IFactionQuery no registro | Logic | Ready | ADR-009 |
