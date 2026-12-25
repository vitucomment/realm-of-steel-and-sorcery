# Story 010: Bruto 5 contra defesa 100 dá dano 1 pelo piso, e resistência 1,0 dá dano 0

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 3; Formulas, F1 `apos_def` e `dano_final`; Edge Cases, "alvo imune ao tipo")
**Requirement**: `TR-dano-???` — sem TR para a F1 (ver story 008)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (estágio 3)
**ADR Decision Summary**: A F1 do estágio 3 tem piso de defesa (`piso_defesa`, padrão 0,2) e mínimo de 1 quando o golpe passou pela defesa e o alvo não é imune; imunidade dá 0 e marca `Immune` no resultado.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: F1 lê `IAttributeReader` no momento da resolução
- Global: valores de jogo vêm de dados (`piso_defesa` de `DamageTuning`)

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 3 (dois GIVENs da mesma linha final da F1, por isso numa story):*

- [ ] **GIVEN** bruto 5 (tipo físico) e `defesa_fisica` 100, **THEN** dano = arred(5 × 0,2) = 1; **GIVEN** resistência do alvo 1,0 ao tipo, **THEN** dano 0, sem o mínimo de 1, com `Immune` verdadeiro no `HitResult` e os estágios 4 e 6 ainda chamados

---

## Implementation Notes

*Do GDD 15, F1 e Edge Cases:*

- Os dois GIVENs exercem a mesma expressão final da F1 (`max(1, arred(...))` só se `apos_bloq > 0` e mult de resistência > 0), por isso juntos.
- Imunidade: "a imunidade é a vida, não a postura": o pipeline segue para postura e impacto; o `HitResolved` marca `Immune` para o HUD (VS: ícone).
- Com dano 0, chamar ou não `Alter(vida, 0)`: não chamar (evita evento vazio); documentar.

---

## Out of Scope

- Story 012: `dano_atk` 0 (outro ramo: sem dano bruto, com aviso)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageFormula.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: piso e imunidade
  - Given: termos que dão bruto 5 (físico) e `defesa_fisica` 100, resistência 0
  - When: o lote resolve
  - Then: dano final 1 (max(5 × 0,2; 5 − 100) = 1; arred = 1) e um `Alter` de −1
  - Given: resistência do alvo 1,0 ao tipo
  - When: o lote resolve
  - Then: dano final 0, nenhum `Alter` de vida, `Immune` verdadeiro no `HitResult`, e os estágios 4 e 6 chamados uma vez cada
  - Edge cases: `apos_bloq` 0,3 com resistência < 1 dá 1 (o mínimo vale); resistência 0,99 dá ≥ 1, não 0; `piso_defesa` trocado para 0,5 na fábrica dá arred(2,5) = 3 (AwayFromZero); parry (fator 0) não marca `Immune`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-008-f1-dano-base.md`
- Unlocks: `production/epics/dano/story-011-ambiente-sem-atacante.md`
