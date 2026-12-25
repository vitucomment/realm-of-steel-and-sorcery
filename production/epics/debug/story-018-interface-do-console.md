# Story 018: O console abre pela borda Console com linha de entrada, histórico, navegação do histórico e autocompletar por Tab, tudo pelo teclado

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 3, UI Requirements, Game Feel)
**Requirement**: `TR-debug-???` (nenhum TR cobre a interface do console)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5), com ADR-013 (UI de runtime) para a camada de painel
**ADR Decision Summary**: O console é do núcleo `Realm.Foundation.DevTools`; se usar UI Toolkit, fica num `PanelSettings` `ScreenSpaceOverlay` próprio com `sortingOrder ≥ 1000`, acima de HUD, menus e telas de sistema, só em Editor e build de desenvolvimento.
**ADR Version**: 2026-12-25 (ADR-007); 2026-12-25 (ADR-013)

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: UI Toolkit de runtime no 6.7 verificado no spike do ADR-013 (`production/qa/evidence/spike-adr013-2026-12-25.md`). A matriz (story 007 do épico `estrutura`) permite UI Toolkit ao 56 "se usar UI Toolkit": registrar o uso na linha do 56. O `TextField` recebe teclado pelo mapa `ui` (ações de projeto), ligado pelo `GameStateMachine` com o console aberto.

**Control Manifest Rules (this layer)**:
- Required: UI Toolkit de runtime em painel `ScreenSpaceOverlay`; DevTools com `sortingOrder ≥ 1000` (manifesto, Presentation Layer Rules, ADR-013 §1)
- Forbidden: runtime de UI referenciando `*.DevTools` (a dependência é só do DevTools para baixo)
- Guardrail: console fechado não custa nada além do atalho (story 016)

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (UI Requirements), escopo desta story:*

- [ ] O console abre e fecha pela borda Console, num `PanelSettings` de DevTools com `sortingOrder ≥ 1000`, com linha de entrada que executa ao Enter, histórico rolável das linhas e respostas (com cor por severidade), seta para cima/baixo percorrendo as linhas já enviadas e Tab completando o nome do comando a partir do registro; tudo operável só pelo teclado, com screenshot retido em `production/qa/evidence/`

---

## Implementation Notes

*Do GDD 56 UI Requirements e ADR-013 §1:*

- UXML/USS próprios do núcleo, sem `RealmTheme.tss` obrigatório (ferramenta interna; Visual/Audio Requirements dispensam a art bible, exceto as cores reservadas).
- A interface só mostra o que as stories 002, 003 e 010 já guardam (histórico, respostas, diagnósticos); nenhuma lógica de comando aqui.
- Tab com várias opções: completa o prefixo comum e lista as opções no histórico.
- O foco vai para a linha de entrada ao abrir e volta ao jogo ao fechar.
- Game Feel do GDD (abrir, mudar um número, recarregar e voltar a lutar em menos de 10 s) é verificado no critério 10, adiado (ver relatório).
- Screenshot num build de desenvolvimento (ou Play Mode no Editor) com o console aberto, uma linha `ajuda` executada e um diagnóstico no histórico.

---

## Out of Scope

- Story 019: painéis
- Story 017: ausência no build final

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/UI/DevConsoleView.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/UI/DevConsole.uxml`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/UI/DevTools.uss`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/UI/PS_DevTools.asset`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/ConsoleCompletionTests.cs`
- `production/qa/evidence/debug-018-console.png`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: interface do console só pelo teclado
  - Manual check:
    - Setup: Play Mode no Editor ou build de desenvolvimento, arena de teste, um diagnóstico de aviso emitido; mouse não usado
    - Verify: crase e F1 abrem e fecham o console; foco na linha de entrada ao abrir e no jogo ao fechar; `ajuda` + Enter executa; seta para cima traz `ajuda` de volta e seta para baixo limpa; `aj` + Tab completa para `ajuda`; com dois comandos de prefixo comum, Tab completa o prefixo e lista as opções; erro em vermelho de severidade, aviso e ok com cores distintas; histórico rola com teclado; o console fica sobre qualquer outra UI (`sortingOrder ≥ 1000`, conferido no `PanelSettings`)
    - Pass condition: tudo acima feito só pelo teclado, e screenshot retido em `production/qa/evidence/` com o console aberto, `ajuda` executado e o diagnóstico no histórico
  - Edge cases: Enter com a linha vazia não cria entrada; abrir em Derrota funciona

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: `production/qa/evidence/debug-018-console.png` (screenshot retido do console aberto)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`, `production/epics/debug/story-003-comando-ajuda.md`, `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`, `production/epics/debug/story-010-log-de-diagnosticos.md`
- Unlocks: `production/epics/debug/story-019-host-de-paineis.md`
