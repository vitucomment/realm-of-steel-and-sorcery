# Story 006: Com W + D e giro 0° a direção no mundo é (0.707, 0, 0.707) com intensidade 1, e com W + S a intensidade é 0

> **Epic**: Input e controlador do jogador
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 4; F4; Acceptance Criterion 3)
**Requirement**: `TR-input-???` — nenhum TR do registro cobre a intenção de movimento; ver relatório
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5)
**ADR Decision Summary**: Movimento é valor contínuo, lido no passo; a conversão é regra do Input, com parâmetros de dados.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro sobre o estado das quatro teclas e a marca de andar; o binding WASD do asset entrega as teclas cruas (sem composite normalizado do Input System, para a fórmula ficar no código testável).

**Control Manifest Rules (this layer)**:
- Required: tipos de `Realm.Shared` (`Float2`, `Float3`) nos contratos
- Forbidden: valor de ajuste literal no código (`intensidade_andar` vem da story 002)
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do GDD 1, critério 3 (F4), escopo desta story:*

- [x] **GIVEN** W + D apertadas e giro da câmera 0°, **THEN** a intenção tem direção no mundo (0.707, 0, 0.707) ± 0.001 e intensidade 1. **GIVEN** W + S, **THEN** intensidade 0 e direção nula

---

## Implementation Notes

*Do GDD 1, F4 e regra 4:*

- `d = normalizar((D − A), (W − S))`; `m = d ≠ 0 ? (andar ? intensidade_andar : 1) : 0`.
- "Andar" é alternado por Ctrl esquerdo (toque alterna); o estado de alternância vive na instância do leitor, zerado na construção (regra 15).
- A conversão para o mundo usa a F2 (story 008); este teste usa giro 0°, em que direção_tela (x, y) = mundo (x, 0, y).
- Classe `KeyboardIntentMath` pura.

---

## Out of Scope

- Story 007: teclado contra analógico no mesmo quadro
- Story 008: giro diferente de 0°

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Movement/KeyboardIntentMath.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/KeyboardIntentMathTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F4 teclado
  - Given: W + D apertadas, `andar` desligado, giro 0°
  - When: `KeyboardIntentMath` calcula a intenção
  - Then: direção no mundo (0.707, 0, 0.707) ± 0.001 e intensidade 1
  - Given: W + S
  - Then: intensidade 0 e direção nula
  - Edge cases: A + D também anula; W + A + D = só frente (0, 0, 1); com `andar` alternado a intensidade vira `intensidade_andar` da definição (0.5), não literal; nenhuma tecla → 0; o estado de `andar` começa desligado numa instância nova

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/KeyboardIntentMathTests.cs`: must exist and pass

**Status**: [x] EditMode 546/546 — production/qa/evidence/sprint-008-editmode.xml

---

## Dependencies

- Depends on: `production/epics/input/story-002-definicao-de-dados-do-input.md`, `production/epics/estrutura/story-001-realm-shared.md`
- Unlocks: `production/epics/input/story-007-teclado-vence-analogico-sem-soma.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: KeyboardIntentMathTests 5/5: W+D com giro 0° dá (0.707, 0, 0.707) e intensidade 1; W+S dá 0 e direção nula; andar alternado usa intensidade_andar da definição; leitor nasce sem andar passing
**Test Evidence**: `production/qa/evidence/sprint-008-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 546/546.

## Calls beyond the design

- KeyboardIntentReader guarda a alternância de andar na instância; KeyboardIntentMath pura
