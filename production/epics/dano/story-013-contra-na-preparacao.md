# Story 013: Com o alvo na preparação de um ataque, contra é verdadeiro; com o alvo na recuperação, é falso

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 13; Formulas, F3)
**Requirement**: `TR-dano-???` — sem TR para a F3 do 15
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (estágio 3), com ADR-009 (`IActionArbiter` de leitura)
**ADR Decision Summary**: A F1 lê o estado do alvo no momento da resolução; a fase e a ação corrente vêm do Frame data (5) por `IActionArbiter`, sem efeito colateral.
**ADR Version**: 2026-12-24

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

- `contra = (fase ∈ {preparacao, ativa}) e (categoria ∈ {ataque, magia})`, avaliado no quadro do acerto.
- **Lacuna de contrato (relatada):** o `IActionArbiter` do ADR-009 não expõe a fase. A fase é derivada da ficha (`preparacao` = [0, inicio_ativa−1], `ativa` = [inicio_ativa, fim_ativa]) e de `GetReferenceFrame`. O 15 lê a ação corrente (`GetCurrentAction`) e a `ActionFrameSheet` dela (épico frame-data, ficha de runtime imutável) pelo catálogo. Antes de implementar, confirmar com o technical-director se o 15 lê a ficha direto ou se o `IActionArbiter` ganha uma consulta de fase (emenda ao ADR-009). Até lá, o teste injeta um avaliador de fase falso.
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
  - **Ponto dependente (lote do technical-director)**: de onde vem a fase (o 15 lê a `ActionFrameSheet` direto ou o `IActionArbiter` ganha consulta de fase, emenda ao ADR-009). Até a decisão o teste injeta um avaliador de fase falso; as asserções acima não mudam com a resposta, só a montagem do teste

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/CounterHitRuleTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-001-tipos-do-lote-e-assembly.md`, `production/epics/frame-data/` (ficha de runtime imutável e fases), `production/epics/estrutura/story-002-realm-foundation-abstractions.md` (`IActionArbiter`, `ActionCategory`)
- Unlocks: `production/epics/dano/story-009-f1-ponto-fraco-e-contra.md`
