# Story 014: A validação de pré-build recusa o build quando o link.xml não lista, pelo nome completo, um asmdef Realm.* do projeto

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: — (sem critério no GDD 6; trabalho repassado pela story 007 do épico `estrutura`, Out of Scope: "`link.xml` por nome completo e a validação que o compara com os asmdefs: épico `catalogo` (validador do ADR-004)")
**Requirement**: `TR-catalogo-???` — nenhum TR do registro casa; mecanismo da emenda de 2026-12-25 ao ADR-007 §4 (stripping)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código, assemblies, debug e testes (§4, emenda de 2026-12-25, spike item 4), executada pelo pré-build do ADR-004 §6
**ADR Decision Summary**: O curinga no nome do assembly não casa no linker do 6.7; o `link.xml` lista cada assembly `Realm.*` pelo nome completo, preservando `Realm.*Installer`, e a validação do Editor compara essa lista com os asmdefs `Realm.*` e recusa o build se faltar algum.
**ADR Version**: ADR-007 2026-12-25; ADR-004 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Comportamento do linker do 6.7 confirmado no spike (`production/qa/evidence/spike-adrs-2026-12-25.md`, builds r2 e r3, Mono e IL2CPP): curinga em `<assembly fullname>` não casa; curinga em `<type fullname>` funciona.

**Control Manifest Rules (this layer)**:
- Required: todo build passa pelo `ContentValidator` (erro bloqueia)
- Required (ADR-007 diretriz 10): todo `IServiceInstaller` e `IDevInstaller` preservado (`[Preserve]` ou `link.xml`)

---

## Acceptance Criteria

*Do ADR-007 §4 (emenda de 2026-12-25), escopo desta story:*

- [ ] A validação de pré-build lê `Assets/Game/link.xml` e os asmdefs `Realm.*` de runtime do projeto; se algum asmdef não tiver um `<assembly fullname="...">` com o nome completo, ou se houver curinga no nome do assembly, retorna erro com o nome faltante e o build é recusado; com a lista completa, passa

---

## Implementation Notes

*Do ADR-007 §4 e da story 007 do `estrutura`:*

- Regra nova no pré-build da story 013 (`CatalogPreprocessBuild`), como verificação de projeto, não `IDefinitionValidator` (não é uma definição).
- Escopo dos asmdefs: os de runtime (`Realm.*`, sem `*.Editor` e sem `Realm.Tests.*`). `*.DevTools` entram só se o build for de desenvolvimento, porque não existem no final (ADR-007 §5); decida a partir de `BuildOptions.Development` do relatório.
- O núcleo da regra recebe por parâmetro o texto do `link.xml` e a lista de nomes de asmdef, para o teste EditMode não depender de disco.
- O `link.xml` em si é criado pelo primeiro épico que tiver instalador (`bootstrap`); esta story só cria a verificação. Se não houver `link.xml` e houver asmdef com `*Installer`, é erro.

---

## Out of Scope

- `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`: matriz de referências entre assemblies
- Épico `debug`: varredura do build final

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/LinkXmlRule.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/LinkXmlRuleTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: regra do `link.xml` contra os asmdefs `Realm.*` de runtime
  - Given: texto de `link.xml` com `<assembly fullname="Realm.Shared">` e `<assembly fullname="Realm.Foundation.Catalog">` e a lista de asmdefs [`Realm.Shared`, `Realm.Foundation.Catalog`] (por parâmetro, sem disco)
  - When: a regra roda
  - Then: nenhum erro
  - Given: a mesma lista mais `Realm.Core.Combat`, ausente do `link.xml`
  - Then: um erro nomeando `Realm.Core.Combat`, e o pré-build recusa (lança `BuildFailedException`)
  - Given: `link.xml` com `<assembly fullname="Realm.*">`
  - Then: erro de curinga no nome do assembly, mesmo que a lista pareça coberta
  - Edge cases: `Realm.Foundation.Catalog.Editor` e `Realm.Tests.*` fora do link.xml não geram erro; `*.DevTools` faltando gera erro só com `BuildOptions.Development`; curinga em `<type fullname="...*">` dentro de um assembly nomeado é aceito; sem `link.xml` e com um asmdef contendo `*Installer` → erro; sem `link.xml` e sem instaladores → passa; dois asmdefs faltando → dois erros

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/LinkXmlRuleTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-013-erro-de-validacao-bloqueia-build.md`, `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`
- Unlocks: None
