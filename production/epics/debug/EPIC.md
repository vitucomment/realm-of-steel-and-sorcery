# Epic: Debug e balanceamento

> **Layer**: Foundation
> **GDD**: design/gdd/debug-e-balanceamento.md
> **Architecture Module**: 56 Debug (núcleo `Realm.Foundation.DevTools`)
> **Status**: Ready
> **Stories**: Not yet created — run `/create-stories debug`
> **Manifest Version**: 2026-12-25

## Overview

O Debug é a bancada do Nível 0: a hipótese do MVP (o combate é divertido) só se testa ajustando quadros, danos e velocidades enquanto se joga. O épico entrega o **console** (crase ou F1, mapa de debug do Input), com comandos para criar e remover atores, dar itens, modo deus, imortalidade, escala de tempo de debug, recarga das definições e teleporte; os **painéis**, que leem os sistemas só pelas interfaces públicas (linha do tempo de ações, ficha de atributos, log do pipeline de acerto, input, locomoção, estado de jogo, orçamento de VFX); e as **sobreposições em cena** (gizmos e linhas em runtime). **Este épico cobre só o núcleo** (revisão PR-EPIC): `IDevRegistry`, console e a sobreposição de quadros, o corte do MVP da `architecture.md`. Cada extensão `*.DevTools` (painel ou sobreposição de um módulo) entra como última story do épico daquele módulo, para que o debug nunca trave o Core. Comandos do console que dependem de Feature ("dar itens" depende do Inventário 35; modo deus e imortalidade dependem do Dano e da Postura) entram como extensões nos épicos deles; o núcleo entrega o console e o registro de comandos.

**Por que assim (ADR-007).** O assembly condicional mantém todo o código de debug fora do build final sem `#if` espalhado. Ficar na Foundation garante a bancada antes do primeiro teste jogável.

**Riscos.** HIGH (herdado dos ADR-003/004). Risco aceito e registrado: os canais de escrita do debug (imortalidade, fonte debug, pausa debug) ficam no build final sem chamador (ADR-007). O orçamento de custo dos painéis precisa ser medido.


## Governing ADRs

| ADR | Decision Summary | Engine Risk |
|-----|------------------|-------------|
| ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes | Debug em assemblies `*.DevTools` com `defineConstraints UNITY_EDITOR || DEVELOPMENT_BUILD`, leitura por `I<Módulo>DevView`, escrita só por canais públicos | MEDIUM |
| ADR-003: Bootstrap, passo fixo de simulação e estados de jogo | Passo único sob pausa exclusiva de debug e escala de tempo pedida ao Bootstrap | HIGH |
| ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables | Recarga a quente de definições com validação, entre passos, sem afetar ações em curso | HIGH |

## GDD Requirements

| TR-ID | Requirement | ADR Coverage |
|-------|-------------|--------------|
| TR-debug-001 | Código de debug em assembly condicional, ausente do build final | ADR-007 ✅ |
| TR-debug-002 | Passo único de simulação sob pausa exclusiva e escala de tempo via Bootstrap | ADR-003 ✅ |
| TR-debug-003 | Recarga a quente de definições com validação, sem afetar ações em curso | ADR-004 ✅ |
| TR-debug-004 | Painéis e gizmos lendo view models de debug de cada sistema, com teto de custo e sem custo desligado | ADR-007 ✅ |

## Definition of Done

- Every story implemented, reviewed and closed with `/story-done`
- Every acceptance criterion of design/gdd/debug-e-balanceamento.md verified
- Logic and Integration stories have passing tests in the test root (`Assets/Tests/EditMode/`, `Assets/Tests/PlayMode/` do projeto Unity)
- Visual/Feel and UI stories have retained screenshots in `production/qa/evidence/`
  (a lead sign-off too for Visual/Feel)
- Regras do `docs/architecture/control-manifest.md` (versão 2026-12-25) respeitadas
- Os painéis por módulo do GDD 56 não são exigidos aqui: são entregues nos épicos dos módulos
