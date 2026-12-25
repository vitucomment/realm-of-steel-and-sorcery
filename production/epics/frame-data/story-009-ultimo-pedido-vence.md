# Story 009: Fraco e depois esquiva antes da janela fazem sair só a esquiva; fraco pedido duas vezes faz sair um único fraco_2

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 5; regra 6; Edge Cases de pedidos)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§2 `buffer`, §3)
**ADR Decision Summary**: Um pedido voluntário por ator; o mais recente substitui o pendente e só vale a última intenção.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: zero alocação — estado em arrays por slot
- Forbidden: nunca pôr o buffer de pedidos no Input (1)

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 5:*

- [ ] **GIVEN** fraco e depois esquiva pedidos antes da janela, **THEN** só a esquiva sai; **GIVEN** fraco pedido duas vezes, **THEN** sai um único fraco_2

---

## Implementation Notes

*Do ADR-009 §2–3:*

- A substituição zera a idade (o pedido novo tem idade própria) e marca `bornThisStep`.
- Depois de aceito, o buffer fica vazio: o segundo "fraco" não gera um fraco_3 porque foi substituído antes, não guardado em fila.

---

## Out of Scope

- Story 011: resolução fraco → fraco_2 pela ligação

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/BufferReplacementTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: só a última intenção vale
  - Given: ator em fraco_1 antes de uma janela que aceita fraco (combo → fraco_2) e esquiva (defesa)
  - When: `Request(fraco)` num passo e `Request(esquiva)` num passo seguinte, ambos antes da janela abrir
  - Then: quando a janela abre, sai uma única `PlayAction(esquiva, isCancel: true)`; nenhuma ordem de fraco_2
  - Given: o mesmo ator em fraco_1
  - When: `Request(fraco)` duas vezes antes da janela de combo
  - Then: sai uma única `PlayAction(fraco_2, isCancel: true)` e, depois dela, o buffer está vazio (nenhum fraco_3 na janela seguinte)
  - Edge cases: a substituição zera a idade (pedido A com idade 8 substituído por B → B começa em 0 e não expira junto com A); dois `Request` no mesmo passo → vale o segundo

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/BufferReplacementTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-008-aceitacao-por-janela-de-cancelamento.md`, `production/epics/frame-data/story-011-ligacao-de-combo.md`
- Unlocks: None
