# Story 007: Com WASD em intensidade 1 e o analógico a 0.4 no mesmo quadro, a intenção usa o teclado e não há soma

> **Epic**: Input e controlador do jogador
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 3; Edge Case "WASD e o analógico no mesmo quadro"; Acceptance Criterion 13)
**Requirement**: `TR-input-???` — nenhum TR do registro cobre a intenção de movimento; ver relatório
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5)
**ADR Decision Summary**: Os dois esquemas funcionam ao mesmo tempo; a leitura contínua é feita no passo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro: recebe as duas intenções já calculadas (stories 005 e 006) e escolhe uma.

**Control Manifest Rules (this layer)**:
- Required: os dois esquemas sempre ativos; o esquema ativo só muda ícones e a forma de leitura (GDD 1 regra 3)
- Forbidden: valor de ajuste literal no código
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do GDD 1, critério 13, escopo desta story:*

- [x] **GIVEN** WASD com intensidade 1 e o analógico a |v| = 0.4 no mesmo quadro, **THEN** a intenção publicada é a do teclado (direção e intensidade 1), sem soma de vetores; com intensidades iguais, vence o teclado

---

## Implementation Notes

*Do GDD 1 (borda "WASD e o analógico ativos no mesmo quadro"):*

- `MovementIntentSelector.Select(in keyboard, in stick)`: maior intensidade vence; empate → teclado. Nunca soma (evita andar mais rápido).
- A comparação usa a intensidade final de cada fonte (F1 aplicada ao analógico; F4 com `andar` ao teclado). Um analógico a 0.4 de |v| dá m = 0.3125 com os padrões.
- O resultado ainda está em coordenadas de tela; a story 008 converte.

---

## Out of Scope

- Story 016: troca do esquema ativo (ícones), que não interfere nesta escolha

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Movement/MovementIntentSelector.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/MovementIntentSelectorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: teclado vence o analógico sem soma
  - Given: intenção do teclado (direção (0, 1), intensidade 1) e do analógico |v| = 0.4 para a direita (intensidade 0.3125 pela F1)
  - When: `MovementIntentSelector.Select` escolhe
  - Then: a intenção é exatamente a do teclado (direção (0, 1), intensidade 1); o vetor nunca é soma das duas
  - Given: intensidades iguais (teclado 1, analógico 1)
  - Then: vence o teclado
  - Edge cases: teclado com `andar` (0.5) contra analógico de intensidade 0.8 → vence o analógico (maior intensidade, GDD borda "WASD e o analógico"); só uma fonte ativa → essa; as duas zero → intenção nula

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/MovementIntentSelectorTests.cs`: must exist and pass

**Status**: [x] EditMode 593/593 — production/qa/evidence/sprint-009-editmode.xml

---

## Dependencies

- Depends on: `production/epics/input/story-005-zona-morta-radial-f1.md`, `production/epics/input/story-006-movimento-pelo-teclado-f4.md`
- Unlocks: `production/epics/input/story-009-instantaneo-de-entrada-e-correndo.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: MovementSelectionAndWorldTests: WASD intensidade 1 contra analógico |v| 0.4 (m 0.3125) publica o teclado, sem soma; empate fica com o teclado; analógico mais forte vence passing
**Test Evidence**: `production/qa/evidence/sprint-009-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 593/593.

## Calls beyond the design

- MovementIntentSelector.Select puro, em coordenadas de tela
