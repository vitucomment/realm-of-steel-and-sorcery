# Epic: Atributos, modificadores e recursos

> **Layer**: Core
> **GDD**: design/gdd/atributos-modificadores-e-recursos.md
> **Architecture Module**: 58 Atributos (`Realm.Core.Attributes`, `noEngineReferences`)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories atributos`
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
