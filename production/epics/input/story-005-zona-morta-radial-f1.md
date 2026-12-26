# Story 005: Com o analógico em |v| = 0.5 a intensidade é 0.4375 ± 0.001, e em |v| = 0.1 é 0

> **Epic**: Input e controlador do jogador
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 4; F1; Acceptance Criterion 1)
**Requirement**: `TR-input-???` — nenhum TR do registro cobre a intenção de movimento (F1, F2, F4); ver relatório
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5: valores contínuos lidos com `ReadValue` no próprio passo)
**ADR Decision Summary**: Movimento é valor contínuo, lido no passo; a conversão é regra do Input, com parâmetros de dados.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Fórmula em C# puro sobre `Float2` (`Realm.Shared`); não usar o processor `StickDeadzone` do Input System (ele é axial/por configuração do asset e escaparia dos dados do Catálogo) — o binding do analógico fica sem processor de zona morta.

**Control Manifest Rules (this layer)**:
- Required: tipos de `Realm.Shared` (`Float2`) nos contratos
- Forbidden: valor de ajuste literal no código (vem da story 002)
- Guardrail: zero alocação no passo

---

## Acceptance Criteria

*Do GDD 1, critério 1 (F1), escopo desta story:*

- [x] **GIVEN** analógico com |v| = 0.5 e os padrões `zona_morta` 0.15 e `zona_externa` 0.05, **THEN** intensidade = 0.4375 ± 0.001. **GIVEN** |v| = 0.1, **THEN** intensidade 0

---

## Implementation Notes

*Do GDD 1, F1:*

- `m = clamp((|v| − zm) / (1 − zm − ze), 0, 1)`; `direção_tela = v / |v|` só quando `m > 0`, senão direção nula.
- Radial: a mesma magnitude em qualquer ângulo dá a mesma intensidade (diagonal não é mais forte).
- `zm` e `ze` vêm de `InputTuningDef` (story 002). Proteger contra `1 − zm − ze ≤ 0` com diagnóstico (as faixas seguras impedem, mas a definição pode estar errada).
- Classe `StickIntentMath` estática pura (sem estado: permitido, não guarda estado de jogo).

---

## Out of Scope

- Story 006: teclado (F4)
- Story 007: escolha entre teclado e analógico
- Story 008: conversão para o mundo (F2)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Movement/StickIntentMath.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/StickIntentMathTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F1 zona morta radial
  - Given: `zona_morta` 0.15 e `zona_externa` 0.05 da definição (fixture da story 002)
  - When: `StickIntentMath` recebe v com |v| = 0.5
  - Then: intensidade = 0.4375 ± 0.001 e direção = v/|v|
  - When: |v| = 0.1
  - Then: intensidade 0 e direção nula
  - Edge cases: |v| = 0.5 em 0°, 45° e 135° dá a mesma intensidade (radial); |v| = 0.15 dá 0; |v| ≥ 0.95 dá 1 (clamp); v = (0, 0) não divide por zero; definição com `1 − zm − ze ≤ 0` gera diagnóstico e intensidade 0; sem alocação

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/StickIntentMathTests.cs`: must exist and pass

**Status**: [x] EditMode 546/546 — production/qa/evidence/sprint-008-editmode.xml

---

## Dependencies

- Depends on: `production/epics/input/story-002-definicao-de-dados-do-input.md`, `production/epics/estrutura/story-001-realm-shared.md`
- Unlocks: `production/epics/input/story-007-teclado-vence-analogico-sem-soma.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: StickIntentMathTests 6/6: |v| 0.5 com os padrões de input.ajustes dá 0.4375; |v| 0.1 dá 0 e direção nula; radial em qualquer ângulo; zona externa satura em 1; zona morta alterada muda o valor; zonas degeneradas reportam InputTuningInvalid=26 passing
**Test Evidence**: `production/qa/evidence/sprint-008-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 546/546.

## Calls beyond the design

- ScreenMoveIntent (tela, antes da F2) separado do MoveIntent das Abstractions (mundo)
- ProjectInputTuning nos testes lê o asset real pelo InputDefinitions.Load
