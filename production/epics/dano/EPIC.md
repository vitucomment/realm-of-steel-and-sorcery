# Epic: Dano e pipeline de acerto

> **Layer**: Core
> **GDD**: design/gdd/dano-e-pipeline-de-acerto.md
> **Architecture Module**: 15 Dano (`Realm.Core.Damage`, `noEngineReferences`)
> **Status**: Ready
> **Stories**: 25 stories (ver tabela)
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
| TR-dano-004 | Evento acerto resolvido entregue uma vez a HUD, IA e Debug (VFX e Áudio do impacto saem do 18, emenda do ADR-001), sem alocação e com diagnóstico de lote cheio | ADR-001, ADR-006 ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/dano-e-pipeline-de-acerto.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Tipos do lote unmanaged e assembly `Realm.Core.Damage` na matriz](story-001-tipos-do-lote-e-assembly.md) | Logic | Ready | ADR-001 |
| 002 | [Ordem determinística do lote em 100 execuções](story-002-ordem-deterministica-do-lote.md) | Logic | Ready | ADR-001 |
| 003 | [Invencível encerra o acerto sem chamar os estágios 2–6](story-003-invencivel-encerra-o-acerto.md) | Logic | Ready | ADR-001 |
| 004 | [`imbloqueavel` pula o 2; `sem_defesa` pula o 1 e o 2](story-004-flags-pulam-estagios.md) | Logic | Ready | ADR-001 |
| 005 | [Parry: sem dano, postura no atacante, impacto chamado](story-005-parry-sem-dano-com-postura-no-atacante.md) | Logic | Ready | ADR-001 |
| 006 | [Estágio obrigatório ausente ou duplicado é erro de composição](story-006-composicao-dos-estagios.md) | Logic | Ready | ADR-001 |
| 007 | [Exceção em estágio: falha em desenvolvimento, descarte em build final](story-007-excecao-dentro-de-estagio.md) | Logic | Ready | ADR-001 |
| 008 | [F1: caso base dá dano 36](story-008-f1-dano-base.md) | Logic | Ready | ADR-001, ADR-008 |
| 009 | [F1: ponto fraco e contra dão 68](story-009-f1-ponto-fraco-e-contra.md) | Logic | Ready | ADR-001 |
| 010 | [F1: piso dá 1; imunidade dá 0](story-010-f1-piso-e-imunidade.md) | Logic | Ready | ADR-001 |
| 011 | [Ambiente sem atacante dá 16; F2 sem divisão por zero](story-011-ambiente-sem-atacante.md) | Logic | Ready | ADR-001 |
| 012 | [`dano_atk` 0 dá dano 0 com aviso](story-012-dano-atk-zero-com-aviso.md) | Logic | Ready | ADR-001, ADR-008 |
| 013 | [F3: contra na preparação, não na recuperação](story-013-contra-na-preparacao.md) | Logic | Ready | ADR-001 |
| 014 | [Jogador e inimigo com fichas iguais recebem dano igual](story-014-mesmo-dano-para-jogador-e-inimigo.md) | Logic | Ready | ADR-001 |
| 015 | [`golpe_id` repetido no mesmo alvo é descartado](story-015-golpe-id-repetido-descartado.md) | Logic | Ready | ADR-001, ADR-010 |
| 016 | [Acerto entre a mesma facção é descartado](story-016-mesma-faccao-descartada.md) | Logic | Ready | ADR-001, ADR-010 |
| 017 | [Morte no lote: forçado Morte, `ActorDied` único, acertos seguintes descartados](story-017-morte-no-lote.md) | Logic | Ready | ADR-001, ADR-008 |
| 018 | [Morte simultânea de jogador e chefe: uma `ReportDefeat`](story-018-derrota-na-morte-simultanea.md) | Logic | Ready | ADR-001, ADR-003 |
| 019 | [Trava de fase do chefe em L + 1](story-019-trava-de-fase-do-chefe.md) | Logic | Ready | ADR-001 |
| 020 | [`HitResolved` único com cada estágio e o dano final](story-020-acerto-resolvido-com-cada-estagio.md) | Logic | Ready | ADR-001, ADR-006, ADR-008 |
| 021 | [Lote cheio gera `HitBatchFull` sem levar pacote ao passo seguinte](story-021-lote-cheio-gera-diagnostico.md) | Logic | Ready | ADR-001 |
| 022 | [Ajustes do dano por dados com faixas validadas](story-022-ajustes-do-dano-por-dados.md) | Config/Data | Ready | ADR-001 |
| 023 | [Instalador na arena: lote na etapa 5, eventos na 6b](story-023-instalador-na-arena-e-etapa-5.md) | Integration | Ready | ADR-001, ADR-003, ADR-008 |
| 024 | [20 acertos em ≤ 0,3 ms sem alocação no player](story-024-orcamento-de-20-acertos-no-player.md) | Integration | Ready | ADR-001 |
| 025 | [Painel Acertos do `Realm.Core.Damage.DevTools`](story-025-log-de-acertos-devtools.md) | UI | Ready | ADR-001, ADR-007 |
