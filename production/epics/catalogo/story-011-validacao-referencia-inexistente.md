# Story 011: Validação retorna erro de referência com o caminho de quem referencia e o ID faltante

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 4; regras 6 e 7; Edge Cases "IDs e validação")
**Requirement**: `TR-catalogo-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: Uma definição referencia outra só por ID textual (`DefinitionRef`); o validador confere que o ID existe e rejeita campo do tipo `Definition`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: A descoberta de campos `DefinitionRef` usa `SerializedObject`/`SerializedProperty` (Editor, anterior ao corte, não reverificado no 6.7).

**Control Manifest Rules (this layer)**:
- Required: uma definição referencia outra só por ID textual (`DefinitionRef`); o validador rejeita campo do tipo `Definition`
- Forbidden: campo do tipo `Definition` (ou subclasse) dentro de uma definição [direct_definition_reference]

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [x] **GIVEN** `ator.chefe_arena` cujo drop aponta para `item.inexistente`, **WHEN** a validação roda, **THEN** ela retorna erro de referência com o caminho do chefe e o ID faltante (AC 4)

---

## Implementation Notes

*Do ADR-004 §6 e Implementation Guidelines:*

- O validador percorre todos os campos `DefinitionRef` de cada definição (inclusive em listas e structs aninhadas) e confere cada ID contra o conjunto de IDs vivos e de apelidos. Referência por apelido é válida (resolve para o ID novo); referência a aposentado é erro.
- A mesma passagem rejeita qualquer campo serializado do tipo `Definition` ou subclasse (diretriz do ADR-004), com o caminho e o nome do campo.
- Chaves locais (ex.: `arma.espada` em tags) são expandidas pelo dono antes de validar (GDD regra 6).
- O fixture usa uma definição de teste `ator.*` com um campo `drop` de `DefinitionRef`; o esquema real do chefe é do épico dono (21).

---

## Out of Scope

- Story 020: referências do conteúdo real do MVP
- Épicos donos: esquemas e validadores próprios (`IDefinitionValidator<T>`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/ReferenceRule.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorReferenceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: referência inexistente
  - Given: definição de teste `ator.chefe_arena` (caminho `.../ator/chefe_arena.asset`) com campo `drop` (`DefinitionRef`) = `item.inexistente`
  - When: a validação roda
  - Then: um Erro de referência com o caminho do chefe e o ID `item.inexistente`
  - Edge cases: `drop` = ID vivo → sem erro; `drop` = apelido de um ID vivo → sem erro; `drop` = ID aposentado → erro; `DefinitionRef` dentro de lista e de struct aninhada com ID faltante → um erro por referência; definição de teste com campo serializado do tipo `Definition` → erro com caminho e nome do campo

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorReferenceTests.cs`: must exist and pass

**Status**: [x] EditMode 461/461 — production/qa/evidence/sprint-007-editmode.xml

---

## Dependencies

- Depends on: `production/epics/catalogo/story-008-validacao-id-duplicado.md`
- Unlocks: `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md`, `production/epics/catalogo/story-020-conteudo-do-mvp-valida-no-build.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-007-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 461/461.

## Calls beyond the design

- ReferenceRule percorre os campos por reflexão, pelas regras de serialização do Unity (público ou [SerializeField], arrays, List<T>, [Serializable] aninhado, profundidade 10), e nomeia o campo no erro (ex.: phases[0].reward.item)
- Códigos: referencia_inexistente, referencia_aposentada, campo_definition; DefinitionRef vazio é ignorado (campo opcional)
- Tags da base aceitam chave local com a mesma expansão do catálogo (tag. + chave)
- ValidationOptions.ForProject lê apelidos e aposentados do CatalogManifest do projeto pelo SerializedObject
