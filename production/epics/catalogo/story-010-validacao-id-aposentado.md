# Story 010: Validação retorna erro "ID aposentado reutilizado" quando uma definição nova usa um ID da lista de aposentados

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 3; regra 3; Edge Cases "IDs e validação")
**Requirement**: `TR-catalogo-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: A lista de IDs aposentados é asset de texto editado à mão, incluído no manifesto; o validador a confronta com as definições.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Nenhuma API pós-corte.

**Control Manifest Rules (this layer)**:
- Required: todo build passa pelo `ContentValidator` (erro bloqueia)

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [x] **GIVEN** um ID na lista de aposentados, **WHEN** uma definição nova usa esse ID, **THEN** a validação retorna erro "ID aposentado reutilizado" (AC 3)

---

## Implementation Notes

*Do ADR-004 §3 e §6:*

- `RetiredIds` (asset de texto, lista de IDs) em `Assets/Content/Catalog/`, lido pelo validador e incluído no manifesto pelo gerador.
- O erro traz o ID e o caminho da definição que o reutiliza. Motivo (GDD): um ID aposentado pode estar num save antigo.
- O formato do asset de aposentados é o mesmo da tabela de apelidos (story 003): asset de texto versionado, editado à mão.

---

## Out of Scope

- Story 012: apelido apontando para ID aposentado
- Save/load (9, VS): save com ID aposentado sem apelido

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/RetiredIds.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/RetiredIdRule.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorRetiredIdTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ID aposentado reutilizado
  - Given: lista de aposentados (texto de fábrica) contendo `item.espada_velha` e uma definição nova com ID `item.espada_velha` no caminho `.../item/espada_velha.asset`
  - When: a validação roda
  - Then: um Erro com mensagem "ID aposentado reutilizado", o ID e o caminho
  - Edge cases: lista de aposentados vazia e a mesma definição → sem erro; ID parecido (`item.espada_velha2`) → sem erro; linhas em branco ou espaços nas pontas do asset de texto não viram IDs aposentados

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorRetiredIdTests.cs`: must exist and pass

**Status**: [x] EditMode 520/520 — production/qa/evidence/sprint-008-editmode.xml

---

## Dependencies

- Depends on: `production/epics/catalogo/story-008-validacao-id-duplicado.md`
- Unlocks: `production/epics/catalogo/story-012-validacao-ciclo-e-cadeia-de-apelidos.md`, `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: ContentValidatorRetiredIdTests 6/6: ID aposentado reutilizado gera erro id_aposentado_reutilizado com ID e caminho; comparação exata; parser do RetiredIds.txt; manifesto grava os aposentados passing
**Test Evidence**: `production/qa/evidence/sprint-008-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 520/520.

## Calls beyond the design

- RetiredIds.txt em Assets/Content/Catalog (um ID por linha, # comenta), unido aos aposentados do manifesto em ValidationOptions.ForProject
- ManifestGenerator.Write recebe a lista de aposentados e a grava no manifesto
