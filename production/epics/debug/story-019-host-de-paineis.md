# Story 019: F2 mostra os painéis registrados em janelas arrastáveis e semitransparentes, cada painel lido só enquanto aberto, navegáveis pelo teclado

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: UI
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 4, UI Requirements)
**Requirement**: `TR-debug-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5, Key Interfaces `IDevPanel`), com ADR-013 (UI de runtime) para a camada de painel
**ADR Decision Summary**: Cada extensão registra um `IDevPanel` (`Id`, `Draw(in DevDrawContext)`) com `IDevRegistry.AddPanel`; o painel lê só enquanto aberto, no `LateUpdate`, fora da simulação, e lê o módulo só pela `I<Módulo>DevView`.
**ADR Version**: 2026-12-25 (ADR-007); 2026-12-25 (ADR-013)

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: UI Toolkit de runtime no mesmo `PanelSettings` de DevTools da story 018. Arrastar com `PointerManipulator` e navegação por teclado com `focusable`/`tabIndex`; verificar no 6.7 (nada disso está na referência local).

**Control Manifest Rules (this layer)**:
- Required: DevTools com `sortingOrder ≥ 1000`; leitura de módulo só pela `I<Módulo>DevView`
- Forbidden: `IDebugViewRegistry` no runtime; painel lendo campo interno
- Guardrail: painel fechado não é chamado; ligados, a soma entra em `teto_debug` (story 012)

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 4 e UI Requirements), escopo desta story:*

- [ ] A borda F2 mostra e esconde os painéis registrados por `IDevRegistry.AddPanel` em janelas arrastáveis e semitransparentes, com a lista de painéis para abrir e fechar cada um pelo teclado; `IDevPanel.Draw` é chamado só para painéis abertos e só no `LateUpdate`, e o alerta de `teto_debug` aparece no host; screenshot retido em `production/qa/evidence/` com um painel de exemplo

---

## Implementation Notes

*Do ADR-007 §5 e GDD 56 regra 4:*

- Cada extensão registra o painel com `IDevRegistry.AddPanel`, obtendo o `IDevRegistry` pelo `IDevScope` (story 001; ADR-007 §5, emenda 2026-12-25).
- `DevDrawContext` entrega ao painel o contêiner de UI Toolkit dele, o ator selecionado (story 011) e o tempo de interface; o painel não guarda referência ao host.
- Painel de exemplo só para a evidência (lista dos comandos registrados ou o próprio `custo_debug`), no núcleo. Os painéis do MVP (Frame data, Atributos, Acertos, Input, Locomoção, Estado de jogo, VFX, Desempenho) são das extensões dos épicos donos.
- Posição e transparência de cada janela ficam na sessão (não persistem entre execuções no MVP).
- Falta de um sistema desliga só o painel dele (Dependencies do GDD 56): um painel cujo `Draw` lança exceção é marcado com erro e deixa de ser chamado, sem derrubar os outros.

---

## Out of Scope

- Story 018: console
- Story 020: sobreposições em cena
- Painéis por módulo (extensões dos outros épicos)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/UI/DevPanelHost.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/UI/DevPanelWindow.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/UI/DevPanelHost.uxml`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Panels/CostPanel.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/DevPanelHostTests.cs`
- `production/qa/evidence/debug-019-paineis.png`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: host de painéis (F2)
  - Manual check:
    - Setup: Play Mode ou build de desenvolvimento com o painel de exemplo do núcleo e um segundo painel de teste registrados; `teto_debug` baixado (1,0) e um painel de teste lento para provocar o alerta
    - Verify: F2 mostra e esconde o host; a lista abre e fecha cada painel pelo teclado; janelas arrastam com o mouse e o jogo aparece por trás (semitransparência); o alerta de `teto_debug` aparece no host com o maior contribuinte
    - Pass condition: tudo acima observado e screenshot retido em `production/qa/evidence/` com o painel de exemplo aberto
  - Given/When/Then automatizável (EditMode, junto da UI): com dois painéis registrados e um aberto, `Draw` do fechado tem 0 chamadas e o do aberto 1 por `LateUpdate`, nenhuma fora dele; um painel cujo `Draw` lança exceção é marcado com erro, não é chamado de novo, e o outro continua
  - Edge cases: F2 com o console aberto mostra os dois; fechar o host para todas as chamadas de `Draw`

---

## Test Evidence

**Story Type**: UI
**Required evidence**:
- UI: `production/qa/evidence/debug-019-paineis.png` (screenshot retido do host com um painel aberto)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`, `production/epics/debug/story-012-medicao-de-custo-e-alerta-de-teto.md`, `production/epics/debug/story-018-interface-do-console.md` (`PanelSettings` de DevTools)
- Unlocks: os painéis das extensões `*.DevTools` dos outros épicos
