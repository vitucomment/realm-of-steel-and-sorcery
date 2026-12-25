# Story 011: Com a ligação fraco_1 → fraco_2 em [16, 26], fraco pedido no quadro 18 faz o 4 receber acao.guerreiro.fraco_2 com flag de cancelamento

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 7; regra 7)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§3 item 3; com ADR-002 emenda C2)
**ADR Decision Summary**: Aceito o pedido, a ação concreta é resolvida pela ligação de combo já resolvida para `ActionId` na ficha, e a ordem vai por `IActionCommandSink.PlayAction(ator, ação, isCancel: estado ≠ Livre)`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; dublê de `IActionCommandSink` que grava as chamadas.

**Control Manifest Rules (this layer)**:
- Required: o Frame data ordena ações só por `IActionCommandSink` (Abstractions)
- Forbidden: o 5 nunca referencia `Realm.Foundation.Animation` nem `IActionPlayer`

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 7:*

- [ ] **GIVEN** a ligação de combo fraco_1 → fraco_2 em [16, 26], **WHEN** fraco é pedido no quadro 18, **THEN** o 4 recebe a ordem `acao.guerreiro.fraco_2` com flag de cancelamento

---

## Implementation Notes

*Do ADR-009 §3 e regra 7:*

- A janela `cancelamento_combo` ativa carrega as ligações (categoria → `ActionId`); a primeira janela ativa, pela ordem de início, que tem ligação para a categoria decide.
- Pedido com `Specific` preenchido e aceito pela janela toca o `Specific`; pedido só por categoria usa a ligação.
- O ID textual aparece só no teste (resolvido para `ActionId` na montagem da ficha falsa).

---

## Out of Scope

- Story 025: ligação que resolve para ação inexistente em tempo de jogo (`UnknownAction`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/ComboResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ComboLinkTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ligação fraco_1 → fraco_2
  - Given: ficha falsa de fraco_1 com `cancelamento_combo` [16, 26] ligando a categoria fraco a `acao.guerreiro.fraco_2` (resolvido para `ActionId` na montagem); ator em fraco_1
  - When: `Request(categoria fraco)` na etapa 1 do passo do quadro 18
  - Then: na etapa 2 desse passo, o dublê de `IActionCommandSink` registra uma `PlayAction(ActionId de fraco_2, isCancel: true)`; `GetCurrentAction` = fraco_2
  - Edge cases: pedido no quadro 15 → aceito no 16 com a mesma ligação; pedido no 27 → não sai por combo; pedido com `Specific` preenchido e aceito pela janela toca o `Specific`, não a ligação; duas janelas de combo ativas com ligação para a mesma categoria → decide a de menor início

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ComboLinkTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-008-aceitacao-por-janela-de-cancelamento.md`
- Unlocks: `production/epics/frame-data/story-009-ultimo-pedido-vence.md`
