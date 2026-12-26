# Story 009: Validação gera erro de formato para IDs com maiúscula, espaço, acento ou mais de 64 caracteres

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 2; regra 2; Tuning Knobs `tamanho_max_id`)
**Requirement**: `TR-catalogo-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: O `ContentValidator` checa formato e unicidade de ID; o prefixo é sempre o tipo registrado.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Regra de texto pura; nenhuma API pós-corte.

**Control Manifest Rules (this layer)**:
- Required: toda definição tem o prefixo do tipo registrado
- Required: configuração do catálogo lida por referência direta (`tamanho_max_id` no `CatalogConfig`)

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [x] **GIVEN** os IDs `Item.Espada`, `item.espada longa`, `item.espáda` e um ID de 65 caracteres, **WHEN** a validação roda, **THEN** cada um gera erro de formato. `item.espada_longa_ferro` passa (AC 2)

---

## Implementation Notes

*Do GDD regra 2 e ADR-004 §6:*

- Formato: minúsculas ASCII, dígitos, `_` entre palavras e `.` entre níveis; pelo menos dois níveis (`tipo.nome`); sem `.` ou `_` nas pontas nem repetidos. Escreva a regra como verificação de caracteres sem `Regex` compilado em estático vivo (ou com `Regex` local ao validador de Editor; não roda em jogo).
- Tamanho máximo vem de `CatalogConfig.tamanho_max_id` (padrão 64). O caso de 65 caracteres usa o valor da config no teste, não um 64 literal espalhado (exceto o próprio valor de borda, que é o ponto do teste).
- O prefixo (primeiro nível) é o tipo; prefixo não registrado é erro de "tipo não registrado" (GDD regra 7), coberto aqui na mesma regra de formato porque é o mesmo código de leitura do prefixo.
- Cada ID inválido gera um erro próprio com o caminho do asset.

---

## Out of Scope

- Story 008: unicidade
- Story 020: prefixo desconhecido bloqueando o build com o conteúdo do MVP

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/IdFormatRule.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorIdFormatTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: formato de ID
  - Given: prefixo `item` registrado; definições com `Item.Espada`, `item.espada longa`, `item.espáda`, um ID `item.` + letras até 65 caracteres (comprimento derivado de `config.tamanho_max_id + 1`) e `item.espada_longa_ferro`
  - When: a validação roda (`[TestCase]` por ID)
  - Then: cada um dos quatro primeiros gera um erro de formato próprio, com o ID e o caminho; `item.espada_longa_ferro` não gera erro
  - Edge cases: ID com exatamente `tamanho_max_id` (64) caracteres passa (borda); `item` (um nível só), `.item.x`, `item.x.`, `item..x`, `item.__x` e `item_.x` dão erro; dígitos (`item.espada_2`) passam; prefixo não registrado (`xyz.espada`) dá erro de "tipo não registrado"; nenhum ID gera mais de um erro de formato

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorIdFormatTests.cs`: must exist and pass

**Status**: [x] EditMode 453/453 — production/qa/evidence/sprint-007-editmode.xml

---

## Dependencies

- Depends on: `production/epics/catalogo/story-008-validacao-id-duplicado.md`
- Unlocks: `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-007-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 453/453.

## Calls beyond the design

- ValidationOptions (tamanho máximo, prefixos registrados, apelidos, aposentados) como terceiro parâmetro opcional de ContentValidator.Validate; nulo usa ValidationOptions.ForProject (prefixos por DefinitionTypeAttribute via TypeCache e o primeiro CatalogConfig do projeto)
- Códigos novos: id_formato e tipo_nao_registrado; o tipo não registrado sai pelo mesmo leitor de prefixo, no máximo um erro por ID
- ID vazio também é erro de formato
