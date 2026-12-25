# Story 022: Os ajustes do dano vêm de uma definição de dados com os padrões do GDD, e um valor fora da faixa segura é um erro do ContentValidator com o ID e o nome do campo

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Config/Data
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Tuning Knobs; Formulas, F1 tabela de variáveis — sem critério de aceite próprio no GDD)
**Requirement**: `TR-dano-???` — nenhum TR do registro cobre os ajustes do 15
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (estágio 3), com a regra global de valores data-driven e o validador de conteúdo do catálogo (ADR-004)
**ADR Decision Summary**: A F1 do estágio 3 usa `piso_defesa`, `mult_ponto_fraco`, `mult_contra` e `mult_quebra` injetados por `DamageTuning`; esses valores vêm de uma definição do catálogo, validada no build pelo `ContentValidator` com validadores registrados pelo dono do tipo.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: A regra de faixa é C# puro no módulo, chamável sem Editor; o adaptador `IDefinitionValidator<T>` e a definição (`ScriptableObject`) ficam em `Authoring` (com engine). O bloqueio do build em si é provado pelo épico catálogo; esta story testa a regra em EditMode, como permite o brief para [Build] testável pelo validador.

**Control Manifest Rules (this layer)**:
- Global: valores de jogo vêm de dados, nunca fixos no código
- Required: definições validadas pelo `ContentValidator`; erro bloqueia o build (épico catálogo)

---

## Acceptance Criteria

*Da seção Tuning Knobs do GDD 15 (faixas seguras):*

- [ ] A definição `dano.ajustes` traz `piso_defesa` 0,2, `mult_ponto_fraco` 1,5, `mult_contra` 1,25 e `mult_quebra` 1,5 e é convertida em `DamageTuning` com esses valores; a regra de validação do 15 emite um erro com o ID da definição e o nome do campo para cada valor fora da faixa da F1 (`piso_defesa` fora de 0,1–0,5; `mult_ponto_fraco` fora de 1–3; `mult_contra` fora de 1–2; `mult_quebra` fora de 1–3), e o adaptador `IDefinitionValidator<T>` repassa os erros ao `IValidationContext`

---

## Implementation Notes

- Faixas de validação = coluna Range da tabela de variáveis da F1 (limites rígidos). A coluna "Faixa segura" dos Tuning Knobs é mais estreita (ex.: `mult_ponto_fraco` 1,2–3,0): fora dela e dentro do Range é **aviso**, não erro. Documentar as duas.
- `mult_golpe` e `fator_bloqueio` **não** entram aqui: são da ficha da ação (Ataque 12) e da Defesa (13).
- `smoke check` da definição real em `production/qa/smoke-[data].md` (Config/Data, ADVISORY).

---

## Out of Scope

- `mult_golpe` (ficha da ação) e `fator_bloqueio` (Defesa)
- O bloqueio do build: épico catálogo

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageTuning.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageTuningRules.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/Authoring/DamageTuningDefinition.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/Authoring/DamageTuningValidator.cs`
- `realm-of-steel-and-sorcery/Assets/Content/Definitions/dano/dano.ajustes.asset`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageTuningRulesTests.cs`
- `production/qa/smoke-[data].md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ajustes do dano por dados
  - Given: a definição `dano.ajustes` com os padrões do GDD
  - When: convertida em `DamageTuning`
  - Then: `piso_defesa` 0,2, `mult_ponto_fraco` 1,5, `mult_contra` 1,25, `mult_quebra` 1,5
  - Given: definições com um campo fora do Range da F1 de cada vez (`piso_defesa` 0,05 e 0,6; `mult_ponto_fraco` 0,9 e 3,1; `mult_contra` 0,9 e 2,1; `mult_quebra` 0,9 e 3,1)
  - When: a regra de validação do 15 roda pelo adaptador `IDefinitionValidator<T>`
  - Then: o `IValidationContext` falso recebe um erro por caso, com o ID da definição e o nome do campo
  - Edge cases: limites exatos (0,1; 0,5; 1; 3; 2) são válidos; valor dentro do Range mas fora da faixa segura dos Tuning Knobs (ex.: `mult_ponto_fraco` 1,1) gera aviso, não erro; dois campos inválidos na mesma definição geram dois erros
  - Smoke check (ADVISORY): a definição real carrega e valida sem erro, registrado em `production/qa/smoke-[data].md`

---

## Test Evidence

**Story Type**: Config/Data
**Required evidence**:
- Smoke check: `production/qa/smoke-[data].md` com a definição real validada
- Teste da regra: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageTuningRulesTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-008-f1-dano-base.md`, `production/epics/catalogo/` (`ContentValidator`, `IDefinitionValidator<T>`, `IDataCatalog<T>`)
- Unlocks: `production/epics/dano/story-023-instalador-na-arena-e-etapa-5.md`
