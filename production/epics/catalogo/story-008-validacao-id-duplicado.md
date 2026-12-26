# Story 008: Validação retorna erro "ID duplicado" com os dois caminhos de arquivo

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 1; regras 3 e 7; Edge Cases "IDs e validação")
**Requirement**: `TR-catalogo-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: `ContentValidator` (Editor) valida formato e unicidade de ID, aposentados, apelidos, referências, tipo registrado, campos obrigatórios, faixas e validadores próprios (`IDefinitionValidator<T>`); um gerador de Editor produz o `CatalogManifest` com a tabela prefixo → tipo por `TypeCache`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `TypeCache` e `AssetDatabase` são APIs de Editor anteriores ao corte, não reverificadas no 6.7. O núcleo do validador recebe a lista de definições e caminhos por parâmetro, para o teste não depender de assets em disco.

**Control Manifest Rules (this layer)**:
- Required: a tabela prefixo → tipo é gerada no Editor com `TypeCache` sobre `DefinitionTypeAttribute` e gravada no manifesto
- Required: todo build passa pelo `ContentValidator` (erro bloqueia)
- Forbidden: reflexão no boot (IL2CPP) ou estático vivo para a tabela prefixo → tipo

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [x] **GIVEN** duas definições com `item.espada_longa_ferro`, **WHEN** a validação roda, **THEN** ela retorna erro "ID duplicado" com os dois caminhos de arquivo (AC 1)

---

## Implementation Notes

*Do ADR-004 §3, §6 e Implementation Guidelines:*

- Asmdef `Realm.Foundation.Catalog.Editor` em `Assets/Game/Foundation/Catalog/Editor/` (`includePlatforms: ["Editor"]`), referenciando `Realm.Foundation.Catalog`. Linha nova na matriz de assemblies.
- `ContentValidator` produz um `ValidationReport` com entradas `{ severidade (Erro/Aviso), código, mensagem, caminho(s) do asset, ID }`. Esta story cria a estrutura do relatório e a primeira regra; as stories 009–012 acrescentam regras ao mesmo validador.
- `IValidationContext` (`ctx.Error(...)`, `ctx.Warning(...)`) e `IDefinitionValidator<in T>` com a assinatura do ADR-004 Key Interfaces; os donos registram os seus validadores (descoberta por `TypeCache` no Editor).
- Duplicado: nunca "o último carregado vence". Com três ou mais repetições, um erro por ID listando todos os caminhos.
- `ManifestGenerator` (Editor) varre `Assets/Content/Definitions/`, monta a tabela prefixo → tipo por `TypeCache.GetTypesWithAttribute<DefinitionTypeAttribute>()` e grava o `CatalogManifest`. Ele roda depois da validação (ordem do ADR-004).
- Comando de menu para validar sob demanda (GDD regra 7). O relatório clicável da UI de Editor é ferramenta interna; um log com caminhos basta nesta story.

---

## Out of Scope

- Stories 009–012: formato, aposentado, referência, apelidos
- Story 013: bloqueio do build
- Story 022: relatório no Debug

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/Realm.Foundation.Catalog.Editor.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/ContentValidator.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/ValidationReport.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/ManifestGenerator.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/IDefinitionValidator.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/IValidationContext.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorDuplicateIdTests.cs`
- `tools/ci/assembly-matrix.json` (linha de `Realm.Foundation.Catalog.Editor`)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ID duplicado gera erro com os dois caminhos
  - Given: duas definições com ID `item.espada_longa_ferro`, passadas ao núcleo do `ContentValidator` com os caminhos `Assets/Content/Definitions/item/a.asset` e `.../item/b.asset` (sem disco)
  - When: a validação roda
  - Then: o `ValidationReport` tem exatamente uma entrada de severidade Erro com código de ID duplicado, mensagem contendo "ID duplicado", o ID e os dois caminhos
  - Edge cases: três repetições geram um único erro com os três caminhos; definições com IDs distintos não geram erro (relatório vazio); a ordem de entrada não muda o resultado (sem "o último vence"); um validador de dono registrado (`IDefinitionValidator<T>` de teste) é chamado e o seu `ctx.Warning` aparece como Aviso no mesmo relatório

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentValidatorDuplicateIdTests.cs`: must exist and pass

**Status**: [x] EditMode 406/406 — production/qa/evidence/sprint-006-editmode.xml

---

## Dependencies

- Depends on: `production/epics/catalogo/story-001-consulta-por-id-com-contrato-comum.md`
- Unlocks: `production/epics/catalogo/story-009-validacao-formato-de-id.md`, `production/epics/catalogo/story-010-validacao-id-aposentado.md`, `production/epics/catalogo/story-011-validacao-referencia-inexistente.md`, `production/epics/catalogo/story-012-validacao-ciclo-e-cadeia-de-apelidos.md`, `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-006-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 406/406.

## Calls beyond the design

- Asmdef novo Realm.Foundation.Catalog.Editor (só Editor), com linha na matriz e referência no asmdef de testes da Foundation. IValidationContext (Error/Warning com código e mensagem; o contexto já sabe ID e caminho) e IDefinitionValidator<in T> ficam no Catalog de runtime, como no ADR-004.
- ContentValidator: núcleo sem disco (Validate sobre ValidationItem definição+caminho) e ValidateProject/FindDefinitions que varrem Assets/Content/Definitions; validadores de dono descobertos por TypeCache (classe concreta com construtor vazio) e chamados por reflexão, só no Editor. Duplicado: um erro por ID com todos os caminhos em ordem ordinal, independente da ordem de entrada.
- ManifestGenerator (menu Realm/Catálogo/Gerar manifesto) valida antes e só grava sem erro, em Assets/Content/Catalog/CatalogManifest.asset, com tipos por DefinitionTypeAttribute; ainda não há conteúdo real, então não foi executado (sem teste automático: ferramenta de Editor que escreve asset). Validação sob demanda em Realm/Catálogo/Validar conteúdo.
