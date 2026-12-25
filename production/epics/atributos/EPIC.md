# Epic: Atributos, modificadores e recursos

> **Layer**: Core
> **GDD**: design/gdd/atributos-modificadores-e-recursos.md
> **Architecture Module**: 58 Atributos (`Realm.Core.Attributes`, `noEngineReferences`)
> **Status**: Ready
> **Stories**: 25 stories (ver tabela)
> **Manifest Version**: 2026-12-25

## Overview

Este épico é a contabilidade do poder. Cada ator tem uma ficha em três camadas. A **base** vem da definição `atributos.<arquetipo>` (para o jogador, de quatro primários, Força, Vitalidade, Destreza e Intelecto, convertidos por fórmulas em dados; no MVP o guerreiro tem valores fixos, vida 200 e postura 124). Os **modificadores** são escritos por qualquer sistema que muda poder, cada um com fonte, e remover a fonte remove o modificador. Os **recursos** (vida, mana, postura) mudam por `alterar(delta, fonte)`, com limites e eventos de mudança. Leitura por `IAttributeReader`/`IResourceReader`; escrita restrita a `Realm.Core.Attributes.Writing`, cuja referência é controlada pela matriz de assemblies.

**Por que assim (ADR-008).** C# puro e sem alocação permite testar todas as fórmulas em EditMode, e eventos fundidos por chave e entregues numa subetapa fixa dão à UI um valor por passo, sem ruído.

**Riscos.** O módulo é LOW (só .NET Standard 2.1); o HIGH vem do catálogo. **Lacuna aceita:** TR-atributos-004 (persistência dos primários e reconstrução de modificadores) depende do ADR de save e fica para o Vertical Slice.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-008: Atributos, recursos, eventos de passo e view models sem alocação | Ficha por ator com modificadores plano/percentual/multiplicador, cache por chaves sujas, recursos com `alterar(delta, fonte)`, eventos de passo fundidos na subetapa 6b, sem alocação | LOW |
| ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables | Atributos e arquétipos como definições do catálogo, injetadas por `IDataCatalog<T>` sem estático | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-atributos-001 | Ficha por ator com modificadores (plano/percentual/multiplicador), cache com chaves sujas e leitura no instante | ADR-008 ✅ |
| TR-atributos-002 | Recursos (vida, mana, postura) com API alterar(delta, fonte), limites e eventos de mudança | ADR-008 ✅ |
| TR-atributos-003 | Catálogo de atributos e arquétipos como definições do banco, injetadas sem estático | ADR-004 ✅ |
| TR-atributos-004 | Persistência de primários e reconstrução de modificadores pelas fontes (VS) | ❌ Sem ADR (lacuna do Vertical Slice) |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/atributos-modificadores-e-recursos.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Extensão `*.DevTools` do módulo (painel ou sobreposição do GDD 56) entregue como última story deste épico, sobre o núcleo do épico `debug`

## Stories

| # | Story | Type | Status | ADR |
|---|-------|------|--------|-----|
| 001 | [Assemblies de leitura e escrita, com o serviço interno inalcançável pelo leitor](story-001-assemblies-leitura-e-escrita.md) | Logic | Ready | ADR-008 |
| 002 | [Definições de atributo, arquétipo e classe montadas do catálogo, com chaves densas](story-002-definicoes-do-catalogo-e-chaves.md) | Logic | Ready | ADR-004 |
| 003 | [F1: dano físico 35, multiplicador 1,32, bruto 46,2; espada 20 com F14 dá 22,4](story-003-f1-valor-final.md) | Logic | Ready | ADR-008 |
| 004 | [Multiplicador 1,5 leva o bruto a 69,3 e, removido, volta a 46,2](story-004-multiplicador-raro.md) | Logic | Ready | ADR-008 |
| 005 | [Remover uma fonte com 4 modificadores devolve as chaves ao valor sem a fonte](story-005-remover-fonte.md) | Logic | Ready | ADR-008 |
| 006 | [A mesma fonte adicionando o mesmo modificador duas vezes conta uma vez](story-006-mesma-fonte-conta-uma-vez.md) | Logic | Ready | ADR-008 |
| 007 | [mult_vel_acao com +0,6 fica em 1,25 com a marca "no limite"](story-007-limite-e-marca-no-limite.md) | Logic | Ready | ADR-008 |
| 008 | [Guerreiro F14 V12 D10 I6: vida_max 200, postura_max 124, dano físico +0,12](story-008-f2-primarios-do-jogador.md) | Logic | Ready | ADR-008 |
| 009 | [Inimigo e jogador com mesma base e modificadores têm valores idênticos](story-009-ficha-generica-por-ator.md) | Logic | Ready | ADR-008 |
| 010 | [F3: 0,25 com resist 0,9 (jogador), 0 com 1,0 (inimigo), 2,0 com −1,5](story-010-f3-multiplicador-de-resistencia.md) | Logic | Ready | ADR-008 |
| 011 | [1000 leituras e 10 trocas de modificador não alocam](story-011-leitura-sem-alocacao.md) | Logic | Ready | ADR-008 |
| 012 | [Add com lista cheia ou chave inexistente devolve false sem efeito; AddRange tudo ou nada](story-012-add-recusado-sem-efeito.md) | Logic | Ready | ADR-008 |
| 013 | [alterar(vida, −25) com vida 10 dá 0 e um zerou; +500 com máximo 200 dá 200](story-013-alterar-recurso.md) | Logic | Ready | ADR-008 |
| 014 | [F4: vida 150/200 → 188/250 → 150/200; mana 10/20 → 0/0 → 0/20](story-014-f4-proporcao-ao-mudar-maximo.md) | Logic | Ready | ADR-008 |
| 015 | [Dano até zero e cura no mesmo passo: um ResourceChanged com Zeroed e After final](story-015-fusao-de-resource-changed.md) | Logic | Ready | ADR-008 |
| 016 | [Assinante de vida_max recebe exatamente um evento com antes e depois](story-016-evento-atributo-mudou.md) | Logic | Ready | ADR-008 |
| 017 | [SetFloor de debug impede zerar e recusa outras fontes](story-017-modo-deus-set-floor.md) | Logic | Ready | ADR-008 |
| 018 | [ActorId velho: Get padrão, Alter IsValid falso, Add false, com diagnóstico](story-018-actor-id-velho.md) | Logic | Ready | ADR-008 |
| 019 | [Resistência 1,2: parcelas por fonte no GetBreakdown, "no limite" e "excedente"](story-019-parcelas-e-excedente.md) | Logic | Ready | ADR-008 |
| 020 | [Multiplicador em item comum dá aviso; chave inexistente dá erro de build](story-020-validacao-de-build-dos-modificadores.md) | Logic | Ready | ADR-004 |
| 021 | [Definições reais do MVP passam no validador e dão vida 200 e postura 124](story-021-definicoes-do-mvp.md) | Config/Data | Ready | ADR-004 |
| 022 | [Ator que nasce na arena ganha ficha cheia; liberado, a ficha some](story-022-ficha-no-ciclo-de-vida-da-arena.md) | Integration | Ready | ADR-008 |
| 023 | [Dois Play Mode sem domain reload não mantêm modificadores](story-023-play-mode-sem-domain-reload.md) | Integration | Ready | ADR-008 |
| 024 | [20 fichas com 10 trocas no mesmo quadro custam ≤ 0,2 ms no player](story-024-orcamento-f5-no-player.md) | Integration | Ready | ADR-008 |
| 025 | [Painel de debug da ficha e comando mod com fonte debug](story-025-painel-da-ficha-devtools.md) | UI | Ready | ADR-008 |
