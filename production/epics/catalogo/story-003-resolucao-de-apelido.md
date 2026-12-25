# Story 003: Consulta por um ID com apelido devolve a definição do ID novo

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 10; regra 9; F4)
**Requirement**: `TR-catalogo-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: A tabela de apelidos vem no manifesto (asset de texto editado à mão, incluído pelo gerador); `Resolve` segue a cadeia até um ID vivo, no máximo `max_cadeia_apelidos` saltos.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; nenhuma API pós-corte.

**Control Manifest Rules (this layer)**:
- Required: sistemas resolvem IDs para `DefHandle` fora do laço de combate e consultam por handle dentro dele
- Guardrail: consulta O(1)

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] **GIVEN** o apelido `item.espada_ferro → item.espada_longa_ferro`, **WHEN** se consulta `item.espada_ferro`, **THEN** volta a definição de `item.espada_longa_ferro` (AC 10)

---

## Implementation Notes

*Do ADR-004 §3, §4 e Key Interfaces:*

- Na montagem, o catálogo **achata** cada cadeia de apelidos para o ID final e grava `id_antigo → DefHandle` no mesmo dicionário de IDs vivos. A consulta continua sendo uma única busca, sem seguir a cadeia em tempo de jogo.
- O achatamento para em `max_cadeia_apelidos` (constante 8). Ciclo e cadeia longa são erro de **validação** (story 012); se mesmo assim chegarem ao boot (validação pulada no Editor), o apelido fica sem handle e cai no caminho de ausente (story 004).
- O ID antigo nunca vira uma definição nova (regra 3); a tabela só aponta.
- Apelidos e aposentados também servem ao Save/load (9) para migrar saves; a migração em si é do VS (critério adiado, ver EPIC.md e relatório).

---

## Out of Scope

- Story 012: validação de ciclo, cadeia longa e apelido para ID aposentado
- Save/load (9, VS): migração de save por apelido

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs` (achatamento de apelidos)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/AliasTable.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogAliasTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: apelido resolve para o ID novo
  - Given: catálogo Pronto com `item.espada_longa_ferro` e a tabela de apelidos `item.espada_ferro → item.espada_longa_ferro`
  - When: `Resolve("item.espada_ferro", "teste")`
  - Then: o handle é igual ao de `Resolve("item.espada_longa_ferro", "teste")` e `Get<T>` devolve a definição cujo `id` é `item.espada_longa_ferro`; nenhum erro no log (`LogAssert.NoUnexpectedReceived()`)
  - Edge cases: cadeia de 2 saltos (`a → b → item.espada_longa_ferro`) resolve para o mesmo handle (achatamento); cadeia com exatamente 8 saltos resolve; ciclo (`x → y → x`) ou 9 saltos chegando ao boot deixam o apelido sem handle e caem no caminho de ausente (handle inválido, erro de ausente no log, sem exceção nem laço infinito); `OfType("item")` não lista o ID antigo como definição a mais

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogAliasTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-001-consulta-por-id-com-contrato-comum.md`
- Unlocks: `production/epics/catalogo/story-012-validacao-ciclo-e-cadeia-de-apelidos.md`
