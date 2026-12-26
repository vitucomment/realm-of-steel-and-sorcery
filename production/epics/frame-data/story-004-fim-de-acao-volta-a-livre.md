# Story 004: Em Livre, o pedido do buffer é aceito na etapa 2 e o fim natural da ação devolve o ator a Livre

> **Epic**: Frame data e arbitragem
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (regra 7; States and Transitions; Edge Case "a ação atual termina no mesmo passo em que o pedido chega")
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§3 item 3 e §4 "Fim de ação → Livre"; com ADR-002 emenda C2)
**ADR Decision Summary**: Em Livre, o pedido válido do buffer é aceito: o 5 chama `IActionCommandSink.PlayAction(ação, isCancel: false)`, passa a EmAcao e limpa o buffer. `ActionFinished` do `currentAction` passa o ator a Livre (Morto é terminal); um `ActionFinished` de outra ação é ignorado.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. `IActionCommandSink` e `IActionClock` são contratos de Abstractions; os testes usam dublês.

**Control Manifest Rules (this layer)**:
- Required: o Frame data ordena ações só por `IActionCommandSink` (Abstractions)
- Required: o 5 é o único escritor de `combatState`
- Forbidden: nunca usar LINQ ou closures no passo

---

## Acceptance Criteria

*Do ADR-009 §3–4 e da regra 7 do GDD, escopo desta story:*

- [x] Com o ator em Livre e um pedido válido no buffer, a etapa 2 chama `PlayAction(ação, isCancel: false)` no mesmo passo, grava EmAcao e limpa o buffer; `ActionFinished` com o `currentAction` passa o ator a Livre e o pedido pendente sai na etapa 2 seguinte; `ActionFinished` de outra ação não muda nada

---

## Implementation Notes

*Do ADR-009 §3–4:*

- `IActionRequestSink.Request` (do módulo) grava o pedido na etapa 1; um pedido por ator, o mais recente substitui (detalhe na story 009).
- Resolução da ação concreta: pedido por `ActionOrCategory`; em Livre, uma categoria resolve para a ação de entrada da categoria do arquétipo do ator. **De onde vem esse mapa categoria → ação inicial não está escrito no GDD 5 nem no ADR-009** (é conteúdo do Ataque 12/Defesa 13); os testes passam `ActionRequest.Specific` preenchido. Ver relatório do épico.
- `ActionFinished { ActorId, ActionId }` (Shared) chega por `IActionFinishedSink.OnActionsFinished(ReadOnlySpan<ActionFinished> orderedBatch)` (Abstractions), implementado pelo 5 e chamado pelo 4 no fim da etapa 3, logo depois do lote de `IFrameEventSink`, ordenado por `ActorId` (ADR-002; ADR-009 §4; emenda 2026-12-25). Não é `event Action`; só o fim natural chega, nunca o de ação cancelada. Consumido pelo mesmo passo da story 003.
- Edge Case: se a ação termina no passo em que o pedido chega, o ator já está Livre na etapa 2 seguinte e o pedido é aceito ali, sem perda.

---

## Out of Scope

- Story 008: aceitação por janela de cancelamento (F2)
- Story 011: ligação de combo
- Story 025: `PlayResult` diferente de `Played`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/ArbitrationStep.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/IActionRequestSink.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FreeStateAcceptanceTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/Support/FakeActionCommandSink.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: aceitação em Livre e fim de ação
  - Given: ator em Livre e `Request(ActionRequest.Specific(A))` na etapa 1
  - When: roda a etapa 2 do mesmo passo
  - Then: o dublê de `IActionCommandSink` registra exatamente uma `PlayAction(A, isCancel: false)`, `GetState` = EmAcao, `GetCurrentAction` = A e o buffer está vazio
  - Given: ator em EmAcao com A e um pedido B pendente fora de janela
  - When: chega `ActionFinished(ator, A)` no lote da etapa 3
  - Then: `GetState` = Livre ao fim do passo; na etapa 2 seguinte sai `PlayAction(B, isCancel: false)`
  - Given: ator em EmAcao com A
  - When: chega `ActionFinished(ator, X)` com X ≠ A
  - Then: estado, ação atual e buffer não mudam
  - Edge cases: ação termina no mesmo passo em que o pedido chega → aceito na etapa 2 seguinte, sem perda; `ActionFinished` em Morto não tira do Morto; ator sem pedido volta a Livre e a etapa 2 seguinte não chama `PlayAction`
  - Entrega: o teste injeta o fim chamando `OnActionsFinished` com um lote ordenado por `ActorId` (`IActionFinishedSink`)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FreeStateAcceptanceTests.cs`: must exist and pass

**Status**: [x] EditMode 557/557 — production/qa/evidence/sprint-008-editmode.xml

---

## Dependencies

- Depends on: `production/epics/frame-data/story-002-estado-por-slot-e-ciclo-de-vida.md`, `production/epics/frame-data/story-003-quadros-do-relogio-apos-o-tick.md`
- Unlocks: `production/epics/frame-data/story-028-custo-da-arbitragem-com-20-atores.md` (executar logo depois desta), `production/epics/frame-data/story-008-aceitacao-por-janela-de-cancelamento.md`, `production/epics/frame-data/story-013-matriz-de-forcados.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: ArbiterFreeAcceptanceTests 6/6: em Livre o pedido toca PlayAction(ação, false) no mesmo passo, grava EmAcao e limpa o buffer; ActionFinished da ação corrente volta a Livre e o pendente sai na etapa 2 seguinte; ActionFinished de outra ação não muda nada; fim no passo do pedido não perde o pedido passing
**Test Evidence**: `production/qa/evidence/sprint-008-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 557/557.

## Calls beyond the design

- FrameDataArbiter recebe IActionCommandSink e implementa IActionFinishedSink; ArbitrationStep na etapa 2
- Só pedidos com ação específica resolvem; o mapa categoria → ação de entrada fica em aberto (conteúdo do Ataque 12/Defesa 13), como o relatório do épico registra
- PlayAction recusado limpa o buffer e mantém Livre
