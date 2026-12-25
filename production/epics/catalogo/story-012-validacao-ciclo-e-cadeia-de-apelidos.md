# Story 012: Validação de apelidos dá erro de ciclo, erro de cadeia longa com 9 saltos e passa com 8

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 5; regra 9; F4; Edge Cases "IDs e validação")
**Requirement**: `TR-catalogo-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: O `ContentValidator` checa apelidos e cadeia ≤ `max_cadeia_apelidos`; ciclo é erro.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Nenhuma API pós-corte.

**Control Manifest Rules (this layer)**:
- Required: todo build passa pelo `ContentValidator` (erro bloqueia)

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] **GIVEN** os apelidos A → B e B → A, **WHEN** a validação roda, **THEN** ela retorna erro de ciclo. **GIVEN** uma cadeia de 9 saltos, **THEN** erro de cadeia longa (F4). **GIVEN** uma de 8, **THEN** passa (AC 5)

---

## Implementation Notes

*Do GDD F4 e Edge Cases; ADR-004 §6:*

- `saltos(id)`: quantos apelidos até um ID vivo; 0 se o ID já é vivo. Limite `max_cadeia_apelidos` = 8, constante (não knob).
- Ciclo: detectar com conjunto de visitados por cadeia; erro lista os IDs do ciclo.
- Mesma regra cobre os Edge Cases vizinhos, que são o mesmo código de percorrer a cadeia: apelido apontando para ID aposentado é erro; apelido apontando para ID inexistente é erro.
- A resolução em jogo (story 003) já achata as cadeias; esta story garante que só cadeias válidas chegam ao build.

---

## Out of Scope

- Story 003: resolução em jogo
- Save/load (9, VS): migração

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/AliasChainRule.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorAliasChainTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ciclo e cadeia de apelidos (F4)
  - Given: apelidos `item.a → item.b` e `item.b → item.a`
  - When: a validação roda
  - Then: um Erro de ciclo listando `item.a` e `item.b`, sem laço infinito (teste com `[Timeout]`)
  - Given: cadeia `item.c1 → … → item.c9 → item.vivo` (9 saltos até o ID vivo, `saltos(item.c1) = 9`)
  - Then: Erro de cadeia longa
  - Given: cadeia de 8 saltos até um ID vivo
  - Then: nenhum erro
  - Edge cases: auto-ciclo `item.x → item.x` é ciclo; apelido para ID aposentado é erro; apelido para ID inexistente é erro; o limite vem da constante `max_cadeia_apelidos` (8), não de literal no teste

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorAliasChainTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-003-resolucao-de-apelido.md`, `production/epics/catalogo/story-008-validacao-id-duplicado.md`, `production/epics/catalogo/story-010-validacao-id-aposentado.md`
- Unlocks: `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md`
