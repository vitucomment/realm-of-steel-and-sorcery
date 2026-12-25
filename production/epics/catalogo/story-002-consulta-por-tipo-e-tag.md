# Story 002: Consulta por tag devolve exatamente os 3 itens marcados e consulta por tipo devolve os 5

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 11; regra 11)
**Requirement**: `TR-catalogo-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: O `ContentCatalog` monta no boot listas por tipo e por tag, prontas; `OfType(string)` e `WithTag(DefHandle)` só devolvem essas listas.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro sobre o catálogo da story 001; nenhuma API pós-corte.

**Control Manifest Rules (this layer)**:
- Required: sistemas resolvem IDs para `DefHandle` fora do laço de combate e consultam por handle dentro dele
- Forbidden: expor coleção de definição como array ou `List<T>` (ADR-004 §5c)
- Guardrail: catálogo com consulta O(1); listas montadas no boot, não a cada pergunta

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [x] **GIVEN** 3 itens com a tag `arma.espada` e 2 sem, **WHEN** se consulta pela tag, **THEN** voltam exatamente os 3. **WHEN** se consulta pelo tipo `item`, **THEN** voltam os 5 (AC 11)

---

## Implementation Notes

*Do ADR-004 §4 e §5c:*

- `OfType(string type)` e `WithTag(DefHandle tag)` devolvem `IReadOnlyList<DefHandle>` montadas em `ContentCatalog.Build`. Nenhuma lista é criada ou filtrada na consulta.
- A tag é consultada pelo handle de `tag.arma.espada`. A chave local `arma.espada` é expandida para `tag.arma.espada` uma única vez, antes de indexar (GDD regra 6).
- Ordem dentro de cada lista: a do manifesto (estável entre execuções), para o teste e o Debug verem sempre a mesma sequência.
- Tipo sem definições devolve lista vazia compartilhada, não `null`.

---

## Out of Scope

- Story 017: custo de consulta medido (F3)
- Story 022: painel do Debug que usa as listas por tipo para spawn

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs` (índices por tipo e tag)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogTypeTagTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: listas por tag e por tipo
  - Given: catálogo Pronto com 5 definições `item.*` (3 com a tag local `arma.espada`, 2 sem tag), 1 definição `tag.arma.espada` e 1 definição de outro tipo (`ator.*`), na ordem do manifesto
  - When: `WithTag(Resolve("tag.arma.espada", "teste"))` e `OfType("item")`
  - Then: `WithTag` devolve exatamente os handles dos 3 itens marcados, na ordem do manifesto; `OfType("item")` devolve os 5 itens, na ordem do manifesto, sem a definição `ator.*`
  - Edge cases: `OfType("tipo_sem_defs")` devolve lista vazia (não `null`) e a mesma instância em duas chamadas; `WithTag(default(DefHandle))` devolve vazia sem exceção; chamar `OfType("item")` duas vezes devolve a mesma instância (montada no boot, não refiltrada) e não aloca (`Is.Not.AllocatingGCMemory()`); a lista devolvida não aceita escrita (cast para `IList` e `Add` lança)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogTypeTagTests.cs`: must exist and pass

**Status**: [x] EditMode 225/225 — production/qa/evidence/sprint-002-editmode.xml

---

## Dependencies

- Depends on: `production/epics/catalogo/story-001-consulta-por-id-com-contrato-comum.md`
- Unlocks: `production/epics/catalogo/story-022-devtools-do-catalogo.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-002-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado. Revisão de engine pelo implementador, com revisão independente de código e QA.

## Calls beyond the design

- Índices somente leitura criados na montagem em ordem de manifesto. Aceita tag local ou canônica. Mede mil consultas por índice no Editor com as chaves preparadas fora do delegate.
