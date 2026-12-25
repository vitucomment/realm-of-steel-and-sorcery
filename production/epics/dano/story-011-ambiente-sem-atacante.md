# Story 011: Dano de ambiente físico sem atacante, base 20, golpe 1, defesa 4 e resistência 0 dá 16; com imunidade dá 0 e a F2 mostra "sem dano" sem dividir

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 11a; Core Rules, regras 1 e 11; Formulas, F2)
**Requirement**: `TR-dano-???` — sem TR para a F1/F2 (ver story 008)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (item 1: ambiente usa atacante 0; estágio 3)
**ADR Decision Summary**: Pacotes de ambiente têm atacante no slot 0 e `sem_defesa`; a F1 usa o `dano_base` do pacote no lugar do `dano_atk` e `mult_tipo_atk = 1`, com a resistência do alvo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: ambiente usa atacante 0 (slot 0 do registro de atores)
- Forbidden: nunca aplicar dano fora do pipeline do 15 [damage_outside_pipeline]

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 11a:*

- [ ] **GIVEN** um pacote de ambiente (atacante slot 0, `sem_defesa`), tipo físico, `BaseDamage` 20, `mult_golpe` 1, alvo com `defesa_fisica` 4 e resistência 0, **THEN** dano 16 e nenhuma leitura de atributo do slot 0; **GIVEN** o alvo imune ao tipo, **THEN** dano 0, e `DamageBalance.HitsToKill(vida_max, 0)` devolve o resultado "sem dano neste padrão" sem dividir

---

## Implementation Notes

*Do GDD 15, regras 1 e 11, e F2:*

- Atacante ausente: exigir `BaseDamage ≥ 0` (um negativo é erro de dados: diagnóstico e dano 0).
- F2 (`golpes = ceil(vida_max / dano_medio)` para média positiva) é ferramenta de balanceamento: uma função pura `DamageBalance.HitsToKill` que devolve um resultado com marcador "sem dano" quando a média é 0. Não roda no passo; quem a usa é o painel do Debug (story 025) e o playtest. Fica nesta story porque o AC 11a a cita.
- O `sem_defesa` já pula os estágios 1 e 2 (story 004).

---

## Out of Scope

- Efeitos contínuos (VS, GDD 17)
- Fontes de ambiente da arena: épicos de conteúdo do Nível 0

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageFormula.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageBalance.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageBalanceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ambiente sem atacante = 16 e F2 sem divisão
  - Given: pacote ambiental (atacante slot 0, `NoDefense`), físico, `BaseDamage` 20, `HitMultiplier` 1, alvo `defesa_fisica` 4 e resistência 0; `IAttributeReader` falso que conta leituras por ator
  - When: o lote resolve
  - Then: dano final 16, `Alter` de −16, e zero leituras de atributo do slot 0
  - Given: o alvo com resistência 1,0 ao tipo
  - Then: dano 0, nenhum `Alter`, `Immune` verdadeiro
  - Given: `DamageBalance.HitsToKill(100, 0)`
  - Then: devolve o marcador "sem dano neste padrão" sem lançar `DivideByZeroException`
  - Edge cases: `HitsToKill(100, 18)` = 6 e `HitsToKill(100, 20)` = 5 (ceil); `BaseDamage` negativo gera diagnóstico e dano 0; o `IActionArbiter` também não é consultado para o slot 0

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs` e `DamageBalanceTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-004-flags-pulam-estagios.md`, `production/epics/dano/story-010-f1-piso-e-imunidade.md`
- Unlocks: `production/epics/dano/story-025-log-de-acertos-devtools.md`
