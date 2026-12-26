# Story 005: Remover uma fonte com 4 modificadores tira os 4 e devolve as chaves ao valor sem a fonte

> **Epic**: Atributos, modificadores e recursos
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/atributos-modificadores-e-recursos.md` (regra 4; AC 7; Edge Cases: remoção durante recálculo, arena recarrega)
**Requirement**: `TR-atributos-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-008: Atributos, recursos, eventos de passo e view models sem alocação (§1, Key Interfaces `IModifierWriter.RemoveSource`)
**ADR Decision Summary**: Modificadores são adicionados e removidos por `SourceId`; `RemoveSource` tira todas as entradas daquela fonte da lista plana e suja as chaves afetadas; não há recálculo reentrante.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, sem alocação na remoção (compactação in-place da lista).

**Control Manifest Rules (this layer)**:
- Forbidden: nunca deixar a lista de modificadores crescer depois que a ficha nasce, nem indexá-la por chave
- Forbidden: nunca usar LINQ ou closures no passo

---

## Acceptance Criteria

*Do GDD, AC 7, escopo desta story:*

- [x] Uma fonte com 4 modificadores em 3 chaves, adicionada a uma ficha que já tinha outros modificadores, ao passar por `RemoveSource` deixa a ficha sem nenhuma entrada daquela fonte, e as 3 chaves leem o mesmo valor que tinham antes da fonte entrar

---

## Implementation Notes

*Do ADR-008 §1 e Risks:*

- Compactar a lista preservando a ordem de inserção das entradas restantes (a soma segue a ordem de inserção, §1 Determinismo).
- Remoção durante o recálculo de outra chave só marca sujas; o próximo leitor recalcula (Edge Case do GDD).
- O teste de deriva de 10.000 ciclos de equipar e desequipar (ADR-008, Risks) é candidato a caso extra aqui, a critério do qa-lead.

---

## Out of Scope

- Story 014: efeito do `RemoveSource` em chaves de máximo de recurso (F4 imediata)
- Story 016: evento `AttributeChanged` gerado pela remoção

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Attributes/AttributeSheet.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ModifierSourceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `RemoveSource` tira tudo da fonte e restaura as chaves
  - Given: ficha com modificadores prévios de duas outras fontes em `dano_fisico`, `mult_dano_fisico` e `defesa_fisica`; os valores das 3 chaves lidos e guardados como referência
  - When: `AddRange` de uma fonte X com 4 modificadores em 3 chaves (2 em `dano_fisico` com operações diferentes, 1 em `mult_dano_fisico`, 1 em `defesa_fisica`), leitura confirma que as 3 mudaram, e então `RemoveSource(X)`
  - Then: `GetBreakdown` das 3 chaves não lista nenhuma parcela com fonte X; a contagem de entradas usadas volta à de antes de X; as 3 chaves leem os valores de referência (tolerância 1e-4)
  - Then: os modificadores das outras fontes continuam, na mesma ordem de inserção
  - Edge cases: `RemoveSource` de uma fonte sem entradas não muda nada nem relata erro; remover X duas vezes é idempotente; remover X marca suja só as 3 chaves (uma quarta chave limpa não recalcula, verificável por contador interno via `InternalsVisibleTo`); `RemoveSource` feito durante o recálculo de outra chave só marca sujas, sem recálculo reentrante
- **Caso extra (ADR-008, Risks, deriva de float)**: 10 000 ciclos de equipar e desequipar
  - Given: ficha A com a configuração prévia acima; ficha B nova com a mesma configuração e sem ciclos
  - When: em A, 10 000 vezes `AddRange` da fonte X (valores fracionários, ex.: Flat 7,3, Percent 0,15, Multiplier 1,1) seguido de `RemoveSource(X)`, com leitura das chaves em cada ciclo
  - Then: as 3 chaves de A são iguais às de B dentro de 1e-4 (o esperado é igualdade exata, já que não há soma incremental); a contagem de entradas de A é igual à de B
  - Edge cases: rodar o mesmo ciclo com X ainda equipada ao fim dá os valores de B + X

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Attributes/ModifierSourceTests.cs`: must exist and pass

**Status**: [x] EditMode 582/582 — production/qa/evidence/sprint-009-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atributos/story-003-f1-valor-final.md`
- Unlocks: `production/epics/atributos/story-014-f4-proporcao-ao-mudar-maximo.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: AttributeSourceRulesTests: fonte com 4 modificadores em 3 chaves removida devolve as 3 chaves ao valor anterior e libera a lista; 10.000 ciclos de equipar e desequipar sem deriva passing
**Test Evidence**: `production/qa/evidence/sprint-009-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 582/582.

## Calls beyond the design

- RemoveSource compacta mantendo a ordem de inserção (feito na atributos-004, conferido aqui pelo AC 7)
