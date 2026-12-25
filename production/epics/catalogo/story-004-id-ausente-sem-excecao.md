# Story 004: Consulta por ID inexistente devolve "ausente" sem exceção e registra o ID e quem pediu

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 8; regra 10; Edge Cases "Em tempo de jogo")
**Requirement**: `TR-catalogo-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: `Resolve(id, requester)` e `TryGet(id, out def, requester)` devolvem inválido para ID ausente e registram erro com o solicitante; o dono decide o substituto.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: O assembly do catálogo tem engine; o teste verifica o log com `LogAssert.Expect` (Unity Test Framework, anterior ao corte).

**Control Manifest Rules (this layer)**:
- Required: sistemas resolvem IDs para `DefHandle` fora do laço de combate e consultam por handle dentro dele
- Guardrail: consulta O(1)

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [x] **GIVEN** o catálogo Pronto, **WHEN** se consulta `item.nao_existe`, **THEN** volta "ausente", o jogo não lança exceção e o log registra o ID e quem pediu (AC 8)

---

## Implementation Notes

*Do ADR-004 Key Interfaces e GDD regra 10:*

- `Resolve` devolve `default(DefHandle)` (`IsValid == false`); `TryGet` devolve `false` com `def = null`; `Get<T>(handle inválido)` devolve `null`. Nenhum caminho lança exceção.
- A mensagem de erro contém o ID pedido e o `requester`. O texto só é montado no caminho de erro; o caminho de acerto não aloca.
- `IDiagnosticSink` (ADR-008) carrega `(DiagnosticCode, ActorId, int)` e não leva o ID textual nem o solicitante. Use o log do módulo; mostrar o erro na tela em build de desenvolvimento é da story 022.
- Substituto por tipo (`item` some, `ator` não nasce, `acao` volta ao neutro, `som`/`vfx` silêncio) é dos GDDs donos, não daqui.

---

## Out of Scope

- Story 005: consulta antes do boot
- Story 022: erro de ID ausente na tela (Debug 56)
- Épicos donos: substituto por tipo

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs` (caminho de ausente)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogMissingIdTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ID ausente devolve "ausente", sem exceção, e registra ID e solicitante no log do módulo
  - Given: catálogo Pronto sem `item.nao_existe`
  - When: `Resolve("item.nao_existe", "Inventario.Teste")`
  - Then: `Assert.DoesNotThrow`; handle com `IsValid == false`; `LogAssert.Expect(LogType.Error, new Regex("item\\.nao_existe.*Inventario\\.Teste"))` (ID e solicitante no texto do log do módulo, não no `IDiagnosticSink`)
  - Given: o mesmo catálogo
  - When: `TryGet<ItemDefTeste>("item.nao_existe", out def, "Inventario.Teste")` e `Get<ItemDefTeste>(default)`
  - Then: `TryGet` devolve `false` com `def == null` e registra o mesmo erro; `Get` devolve `null` sem exceção
  - Edge cases: `Resolve(null, ...)` e `Resolve("", ...)` devolvem inválido sem exceção; `requester` nulo não lança e o log ainda traz o ID; o caminho de acerto (`Resolve` de ID existente) não aloca (`Is.Not.AllocatingGCMemory()`) e não escreve log

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogMissingIdTests.cs`: must exist and pass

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

- Erro inclui ID e solicitante. O teste de mil consultas válidas captura as strings fora do delegate para medir apenas consultas.
