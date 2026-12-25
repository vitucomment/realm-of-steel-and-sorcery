# Story 013: Qualquer erro de validação faz o build falhar antes de compilar o player; só avisos deixam o build continuar

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 6, [Build]; regra 7)
**Requirement**: `TR-catalogo-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: Um `IPreprocessBuildWithReport` executa a validação e lança `BuildFailedException` em qualquer erro; avisos vão ao console e ao relatório. Ordem: validação → manifesto → build de conteúdo Addressables → build do Player, também por Build Profile.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Verificações (3) e (5) do ADR-004: `IPreprocessBuildWithReport` lançando `BuildFailedException` bloqueia o build, e um build disparado por **Build Profile** (6.x) executa o pré-processamento. `IPreprocessBuildWithReport` está marcado "verificar" no EPIC.md. O passo Addressables da ordem só existe depois que o pacote for instalado (story 020); até lá a ordem é validação → manifesto → Player.

**Control Manifest Rules (this layer)**:
- Required: todo build passa pelo `ContentValidator` (erro bloqueia), na ordem validação → manifesto → build de conteúdo Addressables → build do Player, também por Build Profile
- Forbidden: desativar ou pular a validação para o build passar

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [ ] **GIVEN** qualquer erro de validação, **WHEN** o build é iniciado, **THEN** o build falha antes de compilar o player e o relatório lista os erros. **GIVEN** só avisos, **THEN** o build continua (AC 6)

---

## Implementation Notes

*Do ADR-004 §6 e Implementation Guidelines:*

- `CatalogPreprocessBuild : IPreprocessBuildWithReport` em `Realm.Foundation.Catalog.Editor`, `callbackOrder` baixo para rodar antes de outros pré-processadores. Roda o `ContentValidator`; com erro, escreve o relatório e lança `BuildFailedException`; sem erro, roda o `ManifestGenerator`.
- O relatório de validação vai para um arquivo legível (ex.: `Logs/content-validation.txt` no projeto Unity) e para o console. Avisos não bloqueiam.
- Evidência no pipeline de build: dois builds em linha de comando (`-batchmode -buildTarget ... -executeMethod` ou Build Profile) — um com uma definição duplicada plantada (falha, sem player gerado) e um só com aviso (passa). Registre os dois resultados em `production/qa/evidence/catalogo-013-evidence.md`.
- Um teste EditMode cobre a decisão "erro → lança / aviso → não lança" chamando o pré-processador com um relatório falso; o build real é a evidência de integração.

---

## Out of Scope

- Story 014: conferência do `link.xml` no mesmo pré-build
- Story 015: medição de memória no relatório
- Story 020: build com o conteúdo do MVP e o passo Addressables

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/Editor/CatalogPreprocessBuild.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/CatalogPreprocessBuildTests.cs`
- `production/qa/evidence/catalogo-013-evidence.md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25; a parte de build real é DEFERRED para o pipeline de build, não BLOCKED):*

- **AC-1**: erro de validação bloqueia o build; só avisos deixam continuar
  - Given: `CatalogPreprocessBuild` com um relatório falso contendo 1 Erro (EditMode)
  - When: `OnPreprocessBuild(report)` é chamado
  - Then: lança `BuildFailedException`; o relatório escrito (`Logs/content-validation.txt` ou caminho injetado) lista o erro; o `ManifestGenerator` não roda
  - Given: relatório falso só com Avisos
  - Then: não lança; o `ManifestGenerator` roda; os avisos aparecem no relatório
  - Given (build real, CLI `-batchmode` ou Build Profile): projeto com uma definição duplicada plantada
  - When: o build é iniciado
  - Then: o build termina com falha, nenhum executável é gerado na pasta de saída e o log/relatório lista o erro de ID duplicado
  - Given (build real): projeto só com um aviso
  - Then: o build termina com sucesso e o executável existe
  - Edge cases: relatório vazio (sem erro nem aviso) passa; `callbackOrder` menor que o de qualquer outro pré-processador do projeto; o build disparado por Build Profile também executa o pré-processamento (verificação 5 do ADR-004); os dois resultados de build ficam registrados com comando, saída e data em `production/qa/evidence/catalogo-013-evidence.md`

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/CatalogPreprocessBuildTests.cs` passando + registro dos dois builds em `production/qa/evidence/catalogo-013-evidence.md`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/catalogo/story-008-validacao-id-duplicado.md`, `production/epics/catalogo/story-009-validacao-formato-de-id.md`, `production/epics/catalogo/story-010-validacao-id-aposentado.md`, `production/epics/catalogo/story-011-validacao-referencia-inexistente.md`, `production/epics/catalogo/story-012-validacao-ciclo-e-cadeia-de-apelidos.md`
- Unlocks: `production/epics/catalogo/story-014-pre-build-confere-link-xml.md`, `production/epics/catalogo/story-015-memoria-dos-metadados-no-relatorio-de-build.md`, `production/epics/catalogo/story-020-conteudo-do-mvp-valida-no-build.md`
