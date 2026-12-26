# Story 004: Multiplicador 1,5 sobre o multiplicador físico leva o bruto a 69,3 e, removido, volta a 46,2

> **Epic**: Atributos, modificadores e recursos
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regras 4 e 5; F1; AC 2)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1)
**ADR Decision Summary**: A F1 multiplica o resultado pelo produto dos modificadores de operação `Multiplier`, depois dos planos e da soma dos percentuais; remover um modificador suja a chave e o próximo `Get` recalcula do zero.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro. Tolerância 1e-4 nas comparações.

**Control Manifest Rules (this layer)**:
- Required: ler um atributo é O(1) numa chave limpa e não aloca
- Forbidden: nunca guardar um valor final de atributo entre passos nem recalcular a cada leitura sem cache [attribute_value_cached_across_steps]

---

## Acceptance Criteria

*Do GDD, AC 2, escopo desta story:*

- [x] Sobre a ficha do caso da story 003, um modificador `Multiplier` 1,5 em `mult_dano_fisico` faz o produto `dano_fisico × mult_dano_fisico` dar 69,3; removido esse modificador (pela sua fonte), o produto volta a 46,2 (tolerância 1e-4)

---

## Implementation Notes

*Do ADR-008 §1:*

- Ordem da F1: base → + planos → × (1 + Σ percentuais) → × Π multiplicadores → limite. O produto começa em 1.
- O aviso de validação para item comum com multiplicador é de build (story 020), não de runtime.
- A remoção usa `RemoveSource` com a fonte só do multiplicador; a semântica completa de `RemoveSource` é da story 005.

---

## Out of Scope

- Story 005: remoção de uma fonte com vários modificadores
- Story 020: aviso de validação do multiplicador em item comum

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeSheet.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeFormulaTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: multiplicador raro entra e sai pela fonte
  - Given: a ficha do caso da story 003 (produto 46,2)
  - When: `Add` de `Multiplier` 1,5 em `mult_dano_fisico` com uma fonte própria (ex.: Effect 1)
  - Then: `mult_dano_fisico` = 1,98 e o produto = 69,3 (tolerância 1e-4)
  - When: `RemoveSource` dessa fonte
  - Then: `mult_dano_fisico` = 1,32 e o produto volta a 46,2
  - Edge cases: dois multiplicadores de fontes diferentes (1,5 e 2,0) multiplicam entre si (3,96 em `mult_dano_fisico`); o multiplicador aplica depois de (1 + Σ percentuais), não somado a eles (1,32 × 1,5, nunca 1 + 0,32 + 0,5); remover a fonte do multiplicador não tira os percentuais das outras fontes

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/AttributeFormulaTests.cs`: must exist and pass

**Status**: [x] EditMode 535/535 — production/qa/evidence/sprint-008-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atributos/story-003-f1-valor-final.md`
- Unlocks: None

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: AttributeRareMultiplierTests 3/3: multiplicador 1,5 em mult_dano_fisico dá bruto 69,3; RemoveSource da fonte volta a 46,2; outras fontes intactas e capacidade liberada passing
**Test Evidence**: `production/qa/evidence/sprint-008-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 535/535.

## Calls beyond the design

- RemoveSource implementado já nesta story (compacta a lista mantendo a ordem e suja as chaves afetadas); o AC completo de 4 modificadores em 3 chaves continua com a atributos-005
