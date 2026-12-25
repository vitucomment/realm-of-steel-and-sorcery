# Story 021: No quadro 10 de uma ação com cancelamento_defesa em 20, "quantos quadros até poder esquivar?" responde 10

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 17; regra 14)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§7)
**ADR Decision Summary**: `FramesUntilWindowAccepting(actor, request)` devolve os quadros de ação até a próxima janela que aceitaria o pedido, contando Livre no fim da ação; −1 se nunca.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca deixar as consultas de `IActionArbiter` mudarem estado
- Required: zero alocação

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 17:*

- [ ] **GIVEN** a IA perguntando "quantos quadros até poder esquivar?" no quadro 10 de uma ação com `cancelamento_defesa` em 20, **THEN** a resposta é 10

---

## Implementation Notes

*Do ADR-009 §7:*

- 0 se já aceita agora; `fim_acao + 1 − curFrame` se nenhuma janela aceita antes do fim (Livre no fim, inclusive em PosturaQuebrada, que termina em Livre); −1 só em Morto.
- **Lacuna:** o ADR não define o resultado em Reagindo com reação que pode ser renovada; a story conta pelo fim da ação atual.
- Varredura no array de janelas ordenado por início; sem alocação.

---

## Out of Scope

- Story 020: `WouldAccept`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FramesUntilWindowTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `FramesUntilWindowAccepting(esquiva)`
  - Given: ator no quadro 10 de uma ação com `cancelamento_defesa` começando no 20
  - When: a IA consulta para um pedido de esquiva
  - Then: a resposta é 10
  - Edge cases: no quadro 20 ou dentro da janela → 0; em Livre → 0; ação de fim 34 sem janela que aceite esquiva, no quadro 10 → 25 (`fim_acao + 1 − curFrame`); PosturaQuebrada com fim 40 no quadro 30 → 11; Morto → −1; janela de combo que não aceita esquiva é ignorada na varredura; consulta sem alocação
  - Lacuna aceita: em Reagindo com reação renovável o valor conta pelo fim da ação atual (nota da story); o teste fixa esse comportamento

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/FramesUntilWindowTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-008-aceitacao-por-janela-de-cancelamento.md`
- Unlocks: épico da IA (20, Feature)
