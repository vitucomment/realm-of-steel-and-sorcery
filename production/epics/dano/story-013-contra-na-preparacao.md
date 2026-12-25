# Story 013: Com o alvo na preparação de um ataque, contra é verdadeiro; com o alvo na recuperação, é falso

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 13; Formulas, F3)
**Requirement**: `TR-dano-???` — sem TR para a F3 do 15
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (estágio 3), com ADR-009 (`IActionArbiter` de leitura)
**ADR Decision Summary**: A F1 lê o estado do alvo no momento da resolução; a fase e a ação corrente vêm do Frame data (5) por `IActionArbiter`, sem efeito colateral.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: o 5 é o único escritor de `combatState`; os demais leem por `IActionArbiter`
- Forbidden: nunca deixar as consultas de `IActionArbiter` mudarem estado

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 13:*

- [ ] **GIVEN** o alvo numa ação de categoria `ataque` no quadro de referência da fase de preparação, **THEN** `contra` é verdadeiro; **GIVEN** o mesmo alvo num quadro da fase de recuperação, **THEN** `contra` é falso

---

## Implementation Notes

*Do GDD 15, F3, e GDD 5, regra das fases:*

- `contra = (fase ∈ {Preparacao, Ativa}) e (categoria ∈ {ataque, magia})`, avaliado no quadro do acerto.
- A fase vem de `IActionArbiter.GetPhase(ActorId actor)` (Abstractions), com `ActionPhase { None, Preparacao, Ativa, Recuperacao }`, calculada pelo 5 a partir da ficha e de `curFrame` (ADR-009 §7, emenda 2026-12-25). O 15 **não** lê a ficha do Frame data nem o catálogo para isso; o teste injeta um `IActionArbiter` falso que devolve a fase. Livre ou ator sem ação devolve `ActionPhase.None` (contra falso).
- Incluir as bordas: quadro `inicio_ativa` (ativa → verdadeiro), `fim_ativa + 1` (recuperação → falso), alvo em Livre (falso), ação de esquiva em preparação (categoria fora → falso).

---

## Out of Scope

- A ficha de quadros: épico frame-data

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/CounterHitRule.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/CounterHitRuleTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: contra na preparação, não na recuperação
  - Given: alvo numa ação de categoria `ataque` com `inicio_ativa` 10 e `fim_ativa` 14, avaliado no quadro de referência 5 (preparação)
  - Then: `contra` verdadeiro
  - Given: o mesmo alvo no quadro 20 (recuperação)
  - Then: `contra` falso
  - Edge cases: quadro 10 (`inicio_ativa`, ativa) → verdadeiro; quadro 15 (`fim_ativa` + 1) → falso; alvo em Livre (sem ação) → falso; ação de categoria `magia` em preparação → verdadeiro; ação de esquiva em preparação → falso
  - Fase por `IActionArbiter.GetPhase` (falso nos testes): as bordas do quadro (`inicio_ativa`, `fim_ativa` + 1) são calculadas pelo 5 e entram aqui como o `ActionPhase` devolvido pelo falso

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/CounterHitRuleTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-001-tipos-do-lote-e-assembly.md`, `production/epics/frame-data/story-032-getphase-e-actionphase.md` (`GetPhase` do 5), `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`IActionArbiter`, `ActionCategory`)
- Unlocks: `production/epics/dano/story-009-f1-ponto-fraco-e-contra.md`
