# Epic: Dano e pipeline de acerto

> **Layer**: Core
> **GDD**: design/gdd/dano-e-pipeline-de-acerto.md
> **Architecture Module**: 15 Dano (`Realm.Core.Damage`, `noEngineReferences`)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories dano`
> **Manifest Version**: 2026-12-25

## Overview

O Dano é o tribunal que recebe cada golpe que encostou em alguém. O sistema do golpe (Ataque no MVP) detecta o contato e entrega um **pacote de acerto**. O pipeline o passa por estágios sempre na mesma ordem: invencibilidade (Frame data), defesa (Defesa), dano (calcula e tira vida pelos Atributos; sem crítico, ponto fraco 1,5, contra-ataque 1,25), postura, efeitos de estado (VS) e impacto. O épico entrega o lote síncrono por passo com ordenação determinística, o conjunto consumido (um acerto por golpe e alvo), o estado Vivo/Morto, a regra de derrota prevalecer e o evento de acerto resolvido. Os estágios de Defesa, Postura, Impacto e Chefes entram como **interfaces próprias** (`IDefenseStage`, `IPostureStage`, `IImpactStage`, `IPhaseThresholdProvider`), que os épicos de Feature implementam depois. Aqui elas são testadas com dublês.

**Por que assim (ADR-001).** Resolver todo acerto num único lote ordenado dentro do passo elimina dependência de ordem de eventos e de física, e torna o combate reproduzível e testável sem cena.

**Riscos.** O módulo é LOW (C# puro); o HIGH vem da apresentação (ADR-006) e do bootstrap. As revisões apontaram ajuste de texto pendente sobre VFX/áudio neste GDD; conferir antes das stories.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-001: Resolução de acertos em um passo de simulação | Lote síncrono de acertos por passo, ordem determinística, estágios fixos, um acerto por golpe e alvo, morte no lote | LOW |
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | Vitória/Derrota pelo `IGameOutcomeSink` do Bootstrap; derrota prevalece na morte simultânea | HIGH |
| ADR-006: Apresentação de combate: VFX Graph em pool, sinais e áudio por eventos | Evento de acerto resolvido entregue uma vez a HUD, VFX, Áudio e IA pela fila de apresentação, sem alocação | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-dano-001 | Lote síncrono de acertos por passo, ordenação determinística e estágios em ordem fixa | ADR-001 ✅ |
| TR-dano-002 | Um acerto por golpe e alvo (conjunto consumido), IDs de golpe atribuídos antes das consultas | ADR-001 ✅ |
| TR-dano-003 | Morte no lote, derrota prevalece na morte simultânea, sem inserção de dano por assinantes | ADR-001, ADR-003 ✅ |
| TR-dano-004 | Evento acerto resolvido entregue uma vez a HUD, VFX, Áudio e IA, sem alocação e com diagnóstico de lote cheio | ADR-001, ADR-006 ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/dano-e-pipeline-de-acerto.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`
