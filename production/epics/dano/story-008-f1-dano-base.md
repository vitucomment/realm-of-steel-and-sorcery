# Story 008: Com dano_atk 20, mult_dano_fisico 1,12, golpe forte 1,8, defesa 4 e resistência 0, o dano final é 36

> **Epic**: Dano e pipeline de acerto
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Acceptance Criteria 1; Formulas, F1; Core Rules, regras 5.3 e 12)
**Requirement**: `TR-dano-???` — nenhum TR do registro cobre a F1 (os quatro TRs do 15 são de lote, consumo, morte e evento); o mais próximo é `TR-dano-001` (estágios em ordem fixa)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação ("Estágios", estágio 3), com ADR-008 (`IAttributeReader`, `IResourceWriter.Alter`, `ResourceChange`)
**ADR Decision Summary**: O estágio 3 é do 15: a F1 lê os atributos no momento da resolução por `IAttributeReader` e escreve a vida por `IResourceWriter.Alter(vida, −dano, …, ResourceWriteReason.Damage)`, síncrono, usando o `ResourceChange` devolvido.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, `float`. O arredondamento final (`arred`) precisa de regra única documentada (`MathF.Round` com `MidpointRounding.AwayFromZero`, para 0,5 → 1); confirmar com o systems-designer se o GDD não especifica (ele não especifica).

**Control Manifest Rules (this layer)**:
- Required: estágio 3: F1 lê `IAttributeReader` no momento da resolução; a escrita de vida passa por `IResourceWriter.Alter(vida, …, ResourceWriteReason.Damage)`
- Forbidden: nunca guardar um valor final de atributo entre passos [attribute_value_cached_across_steps]
- Forbidden: nunca escrever recurso fora de `IResourceWriter.Alter` [resource_write_outside_writer]
- Global: valores de jogo vêm de dados, nunca fixos no código

---

## Acceptance Criteria

*Do GDD 15, Acceptance Criteria 1:*

- [x] **GIVEN** atacante com `dano_fisico` 20 e `mult_dano_fisico` 1,12, golpe físico com `mult_golpe` 1,8, alvo com `defesa_fisica` 4 e resistência física 0, sem ponto fraco, contra ou quebra, sem bloqueio, **WHEN** o lote resolve o acerto, **THEN** o dano final é 36 e o `IResourceWriter` falso recebe `Alter(alvo, vida, −36, …, ResourceWriteReason.Damage)`

---

## Implementation Notes

*Do GDD 15, F1, e ADR-001 estágio 3:*

- `DamageFormula` é uma função pura (`static` sem estado, testável à parte) que recebe os termos e devolve o dano final e os termos intermediários (`bruto`, `apos_def`, `apos_res`, `apos_bloq`) para o log do Debug (story 025). Função pura estática não fere a regra 15 (nada estático **mutável**).
- `bruto = dano_atk × mult_golpe × mult_tipo_atk × mult_situacao`; `apos_def = max(bruto × piso_defesa, bruto − defesa_fisica_alvo)` só para tipo físico; `apos_res = apos_def × (1 − resist_alvo(tipo))`; `apos_bloq = apos_res × fator_bloqueio` (1 sem bloqueio, `BlockFactor` do `DefenseOutcome` com bloqueio); `dano_final = (apos_bloq > 0 e mult de resistência > 0) ? max(1, arred(apos_bloq)) : 0`.
- Termos lidos na hora (regra 12): `dano_fisico`/`dano_magico` e `mult_dano_*` do atacante, `defesa_fisica` e resistência do alvo (F3 dos Atributos, já limitada) por `IAttributeReader`. As chaves de atributo vêm das definições do catálogo de atributos.
- `piso_defesa`, `mult_ponto_fraco`, `mult_contra`, `mult_quebra` vêm de `DamageTuning` injetado (struct de valores); a definição de dados e a validação das faixas são da story 022. Nos testes, uma fábrica de `DamageTuning` com os padrões do GDD.
- `alvo_quebrado` = `IActionArbiter.GetState(alvo) == CombatState.PosturaQuebrada` (lido no estágio 3).
- Ponto fraco e contra estão nas stories 009 e 013; piso e imunidade na 010.

---

## Out of Scope

- Story 009: ponto fraco e contra (AC 2)
- Story 010: piso de defesa e imunidade (AC 3)
- Story 019: piso de fase dos chefes
- Story 022: a definição de dados de `DamageTuning`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageFormula.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/DamageTuning.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs` (estágio 3)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/Fakes/FakeAttributes.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/Fakes/DamageTuningFactory.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F1 caso base = 36
  - Given: `IAttributeReader` falso com atacante `dano_fisico` 20 e `mult_dano_fisico` 1,12, alvo `defesa_fisica` 4 e resistência física 0; pacote físico com `HitMultiplier` 1,8, `Part = Normal`; `IActionArbiter` sem preparação nem postura quebrada; `IDefenseStage` devolvendo `None`; `DamageTuning` da fábrica com os padrões do GDD
  - When: o lote resolve o acerto
  - Then: dano final 36 (bruto 40,32; após defesa 36,32); o `IResourceWriter` falso recebe exatamente `Alter(alvo, vida, −36, …, ResourceWriteReason.Damage)`; o `HitResult` traz os termos `bruto`, `apos_def`, `apos_res`, `apos_bloq`
  - Edge cases: `DamageFormula` testada à parte com arredondamento `MidpointRounding.AwayFromZero` (decisão do Igris): `apos_bloq` 36,5 → 37 e 2,5 → 3 (o arredondamento bancário daria 36 e 2); com `Block` e `BlockFactor` 0,2 o mesmo golpe dá arred(36,32 × 0,2) = 7; tipo não físico ignora a defesa (`apos_def = bruto`); resistência negativa (−0,5) aumenta o dano (54); os atributos são lidos no momento da resolução (mudar o falso entre dois lotes muda o resultado)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs`: must exist and pass

**Status**: [x] Created and passing (12 casos)

---

## Dependencies

- Depends on: `production/epics/dano/story-003-invencivel-encerra-o-acerto.md`, `production/epics/atributos/` (`IAttributeReader`, `IResourceWriter`, `ResourceChange` e a F3 de resistência)
- Unlocks: `production/epics/dano/story-009-f1-ponto-fraco-e-contra.md`, `production/epics/dano/story-010-f1-piso-e-imunidade.md`, `production/epics/dano/story-011-ambiente-sem-atacante.md`, `production/epics/dano/story-012-dano-atk-zero-com-aviso.md`, `production/epics/dano/story-014-mesmo-dano-para-jogador-e-inimigo.md`, `production/epics/dano/story-017-morte-no-lote.md`, `production/epics/dano/story-022-ajustes-do-dano-por-dados.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: DamageFormulaTests: caso do GDD dá 36 (bruto 40,32; após defesa 36,32) e o IResourceWriter falso recebe Alter(alvo, vida, −36, Damage), com os termos no HitResult; arredondamento meio para longe do zero (36,5 → 37; 2,5 → 3); bloqueio 0,2 → 7; tipo não físico ignora a defesa (40); resistência −0,5 → 54; atributos lidos na resolução (mudar entre lotes muda o resultado); postura quebrada × 1,5 → 56; alvo imune → 0 sem escrita; mínimo 1; ambiente usa o dano do pacote; tipo desconhecido não causa dano — passing
**Test Evidence**: `production/qa/evidence/sprint-010-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 684/684, Check-Assemblies OK.

## Calls beyond the design

- `DamageStage` é uma classe do estágio 3 injetada num construtor novo do `HitBatchResolver` (entre defesa e postura); o construtor antigo continua, sem dano.
- `IDamageTypeTable` (handle do pacote → físico ou não, e elemento) é a interface para os tipos de dano do catálogo; a implementação sobre o catálogo fica para quando a arena montar o pipeline.
- A resistência vem de `IAttributeReader.GetDamageTakenMultiplier(alvo, elemento)`, lido como `1 − resist`. **Atenção:** no `AttributeService` real esse método ainda lança "pendente atributos-010", e a atributos-010 saiu do sprint 10. Ela precisa entrar antes do trecho 5 do M1 (dano na arena).
- Atacante com slot ≤ 0 (ambiente ou `None`) usa `HitPacket.BaseDamage` com mult_tipo_atk 1.
- `mult_situacao` aqui só tem a quebra; ponto fraco e contra são das stories 009 e 013. O `ResourceChange` devolvido ainda não decide a morte (épico dano, stories seguintes).
- A escrita de vida usa `SourceId` padrão; a fonte do golpe entra quando o log do Debug (story 025) precisar.
