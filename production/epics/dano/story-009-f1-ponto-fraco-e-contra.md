# Story 009: O golpe do caso 36 no ponto fraco, durante a preparação do alvo, contra defesa 8, dá dano 68

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 2; Formulas, F1 `mult_situacao`; Edge Cases, "ponto_fraco e alvo_quebrado")
**Requirement**: `TR-dano-???` — sem TR para a F1 (ver story 008)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (estágio 3; Consequências, caso "Tronco e costas vulneráveis, mesmo golpe")
**ADR Decision Summary**: A F1 do estágio 3 aplica `mult_situacao = (ponto_fraco ? mult_ponto_fraco : 1) × (contra ? mult_contra : 1) × (alvo_quebrado ? mult_quebra : 1)`; a parte `ponto_fraco` chega no pacote, já escolhida pelo Ataque.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: F1 lê `IAttributeReader` no momento da resolução
- Required: contatos de cada golpe e alvo: ponto fraco ativo primeiro (regra do emissor; o 15 só lê `Part`)

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 2:*

- [ ] **GIVEN** o caso da story 008 com `Part = WeakPoint` no pacote, o alvo na fase de preparação de uma ação de ataque (`contra` verdadeiro) e `defesa_fisica` do alvo 8, **WHEN** o lote resolve, **THEN** o dano final é 68 (bruto 75,6; após defesa 67,6)

---

## Implementation Notes

*Do GDD 15, F1, e Edge Cases:*

- `contra` vem da regra F3, implementada na story 013; aqui o teste injeta o alvo em preparação pelo `IActionArbiter` falso, então esta story depende da 013 ou usa o mesmo avaliador.
- Multiplicadores se multiplicam: incluir no teste ponto fraco + alvo quebrado = × 2,25 (Edge Cases, "é intencional"), mesmo cálculo.
- A escolha da parte `ponto_fraco` entre hitboxes do mesmo golpe (Edge Cases, "duas hitboxes") é do Ataque (ADR-001 item 2, ADR-010); o 15 confia no `Part` do pacote.

---

## Out of Scope

- Story 013: a regra F3 em si
- Escolha da hurtbox: épico Ataque (12)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageFormula.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ponto fraco e contra = 68
  - Given: o caso da story 008 com `Part = WeakPoint`, `defesa_fisica` do alvo 8 e o alvo em preparação de ação `ataque` (avaliador de fase/contra da story 013, ou o falso dela)
  - When: o lote resolve
  - Then: bruto 75,6, após defesa 67,6, dano final 68 no `Alter` e no `HitResult`
  - Edge cases: ponto fraco + alvo quebrado (`CombatState.PosturaQuebrada`) sem contra dá × 2,25 no bruto (90,72 com defesa 8 → 83); só ponto fraco (sem contra) → bruto 60,48 → 52; os multiplicadores vêm do `DamageTuning` injetado (trocar `mult_ponto_fraco` na fábrica muda o resultado)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-008-f1-dano-base.md`, `production/epics/dano/story-013-contra-na-preparacao.md`
- Unlocks: —
