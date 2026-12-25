# Story 012: Com fraco e esquiva no mesmo carimbo, os pedidos são entregues como fraco e depois esquiva, e o buffer fica com esquiva

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 9; Edge Case "dois botões no mesmo passo"; Acceptance Criterion 6)
**Requirement**: `TR-input-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5), com ADR-009 (buffer de um pedido por ator)
**ADR Decision Summary**: As bordas de um passo saem em ordem de carimbo; o buffer do Frame data guarda um pedido por ator e o mais recente substitui o anterior.
**ADR Version**: ADR-003 2026-12-25; ADR-009 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; ordenação estável sem LINQ (inserção num span pequeno).

**Control Manifest Rules (this layer)**:
- Required: gameplay consome entrada pelo buffer de bordas do Input (1)
- Forbidden: LINQ ou closures no passo (ADR-009)
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do GDD 1, critério 6 (regra 9), escopo desta story:*

- [ ] **GIVEN** os gestos de fraco e de esquiva reconhecidos com o mesmo carimbo no mesmo passo, **THEN** `IActionRequestSink.Request` recebe `fraco` e depois `esquiva` (da menor para a maior prioridade de `esquiva > defesa > forte > fraco > slots > interagir`), e um buffer de um pedido por ator termina com `esquiva`; com carimbos diferentes, a ordem é a dos carimbos

---

## Implementation Notes

*Do GDD 1, regra 9:*

- Os pedidos do passo são juntados num span e ordenados por (carimbo crescente, prioridade crescente) antes da entrega; prioridade é uma tabela de dados ou constante de regra do GDD (não é knob de ajuste; se o game-designer quiser em dados, vai para `controle.<classe>`).
- O teste usa um sink falso que imita o "último vence" do 5 para conferir o estado final.

---

## Out of Scope

- A regra "último vence" do buffer (épico `frame-data`, story de último pedido)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Gestures/GestureRequestRouter.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/SameStepOrderTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: mesmo carimbo → ordem por prioridade crescente; carimbos diferentes → ordem de carimbo
  - Given: gestos de fraco e esquiva com o mesmo carimbo no mesmo passo; sink falso que registra a ordem e imita o "último vence" do buffer do Frame data
  - When: a etapa 1 entrega os pedidos
  - Then: ordem de chegada `fraco`, `esquiva`; estado final do buffer falso = `esquiva`
  - Given: esquiva em t = 0.010 e fraco em t = 0.012 no mesmo passo
  - Then: ordem `esquiva`, `fraco`; buffer termina com `fraco`
  - Edge cases: três no mesmo carimbo (interagir, forte, defesa) saem `interagir`, `forte`, `parry`; ordenação estável para iguais em tudo; sem LINQ e sem alocação

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/SameStepOrderTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-010-toque-sem-segurar-no-quadro-do-aperto.md`
- Unlocks: None
