# Story 031: O painel do Frame data mostra, por ator, fases e janelas coloridas, o quadro atual, o pedido no buffer com idade e o último pedido aceito ou descartado

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (UI Requirements; regra 14) e `design/gdd/debug-e-balanceamento.md` (regras 4–6)
**Requirement**: `TR-framedata-004` (API de consulta usada pelo Debug)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (com ADR-009 §7–8)
**ADR Decision Summary**: Ferramentas de debug vão em `*.DevTools` com `defineConstraints UNITY_EDITOR || DEVELOPMENT_BUILD`, leem o módulo só por `I<Módulo>DevView` e escrevem só por canais públicos.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM (UI de runtime do núcleo do debug)
**Engine Notes**: Usa a tecnologia de painel que o núcleo do épico `debug` escolher; nada de UI própria fora dele.

**Control Manifest Rules (this layer)**:
- Required: DevTools só em Editor e build de desenvolvimento
- Forbidden: runtime referenciando `*.DevTools` [runtime_references_devtools_assembly]
- Required: cores fora da paleta reservada do combate (janelas em ciano, GDD 56 regra 5)

---

## Acceptance Criteria

*Do GDD 5, UI Requirements (escopo do painel):*

- [ ] Com o painel ligado (F2) e um ator selecionado, `Realm.Core.FrameData.DevTools` mostra a linha do tempo da ação atual com fases e janelas coloridas, o quadro atual, o pedido no buffer com idade e o último pedido aceito ou descartado, lendo só `IFrameDataDevView`/`IActionArbiter` e `CombatStateChanged`; screenshot retido em `production/qa/evidence/`

---

## Implementation Notes

*Do ADR-007 e GDD 56:*

- `IFrameDataDevView` (no módulo) expõe ficha atual, buffer (categoria, idade, origem) e último resultado (aceito, descartado, expirado), sem alocação.
- Seleção de ator pelo núcleo do debug (alvo travado ou jogador, GDD 56 regra 6).
- Sobreposição de janelas em cena (faixa sobre a cabeça, regra 5 do GDD 56) só se o núcleo do debug já oferecer a primitiva; senão fica registrada como pendência.

---

## Out of Scope

- Editor visual de linha do tempo das fichas (Vertical Slice)
- Console e registro de painéis: núcleo do épico `debug`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/DevTools/Realm.Core.FrameData.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/DevTools/FrameDataTimelinePanel.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/IFrameDataDevView.cs`
- `production/qa/evidence/frame-data-031-painel-linha-do-tempo.png`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: painel de linha do tempo do Frame data
  - Manual check:
    - Setup: build de desenvolvimento ou Play Mode com o núcleo do debug; um ator selecionado (alvo travado ou jogador) executando fraco_1 → fraco_2 com uma esquiva pedida antes da janela
    - Verify: com F2, o painel mostra a linha do tempo da ação atual com fases e cada tipo de janela em cor distinta e legenda; o marcador do quadro atual avança e para no hit-stop; o pedido no buffer aparece com categoria, idade e origem; o último pedido aparece como aceito, descartado ou expirado; trocar o ator selecionado troca a linha do tempo; F2 de novo esconde o painel
    - Pass condition: screenshots retidos em `production/qa/evidence/` (um com pedido no buffer, um com aceito, um com expirado ou descartado)
  - Verificação de código (sem screenshot): o asmdef `Realm.Core.FrameData.DevTools` referencia só o que dá acesso a `IFrameDataDevView`/`IActionArbiter` e ao canal `CombatStateChanged`, nunca o estado interno do arbiter
  - Edge cases: nenhum ator selecionado → painel com mensagem de vazio, sem erro; ator morto → estado Morto e sem pedido; a sobreposição sobre a cabeça fica como pendência se o núcleo do debug não tiver a primitiva

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: `production/qa/evidence/frame-data-031-painel-linha-do-tempo.png` (screenshot retido)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-024-canal-combat-state-changed.md`, `production/epics/frame-data/story-027-ordem-do-passo-com-actionplayer-real.md`, núcleo do épico debug (stories a criar)
- Unlocks: None
