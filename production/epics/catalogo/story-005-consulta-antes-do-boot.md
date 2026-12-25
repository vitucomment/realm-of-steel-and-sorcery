# Story 005: Consulta com o banco não inicializado devolve "ausente" com o log "consulta antes do boot"

> **Epic**: Banco de dados de conteúdo (catálogo)
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/banco-de-dados-de-conteudo.md` (Acceptance Criteria 9; States and Transitions; Edge Cases "Em tempo de jogo")
**Requirement**: `TR-catalogo-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-004: Catálogo de conteúdo com ScriptableObjects e referências Addressables
**ADR Decision Summary**: O catálogo tem os estados Não iniciado, Pronto e Falhou; consulta em Não iniciado devolve inválido e registra "consulta antes do boot" (§5b).
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; log verificado com `LogAssert.Expect`. Play Mode sem recarga de domínio (ADR-003): o estado é de instância, nunca estático.

**Control Manifest Rules (this layer)**:
- Required: configuração do catálogo lida por referência direta, fora do catálogo
- Forbidden: estático vivo (ADR-004, tabela prefixo → tipo; vale para o estado do serviço)

---

## Acceptance Criteria

*Do GDD `design/gdd/banco-de-dados-de-conteudo.md`, escopo desta story:*

- [x] **GIVEN** o banco ainda não inicializado, **WHEN** um sistema consulta qualquer ID, **THEN** volta "ausente" com o log "consulta antes do boot" (AC 9)

---

## Implementation Notes

*Do ADR-004 §5b:*

- `ContentCatalog` expõe o estado (`NotInitialized`, `Ready`, `Failed`). Antes de `Build`, `Resolve`, `TryGet`, `OfType` e `WithTag` respondem como ausente ou lista vazia e registram "consulta antes do boot" com o ID e o solicitante, quando houver.
- Nenhum estado estático: uma instância nova de `ContentCatalog` nasce sempre em Não iniciado, mesmo com o domínio não recarregado entre Play Modes.
- O GDD lista um estado "Carregando catálogo"; o ADR-004 §5b tem três estados porque a montagem é síncrona dentro de `Build`. Não crie um estado observável a mais; se alguém consultar durante `Build` (só possível por reentrância), trate como Não iniciado.

---

## Out of Scope

- Story 018: Falhou e a integração com o Bootstrap (59)
- Story 004: ausente com o catálogo Pronto

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/ContentCatalog.cs` (estado)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Catalog/CatalogState.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogStateTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: consulta antes do boot devolve ausente com o log "consulta antes do boot"
  - Given: `new ContentCatalog(...)` sem `Build`
  - When: `Resolve("item.espada_longa_ferro", "teste")`, `TryGet<ItemDefTeste>(...)`, `OfType("item")` e `WithTag(default)`
  - Then: estado `NotInitialized`; `Resolve` devolve handle inválido, `TryGet` devolve `false`, as listas vêm vazias (não `null`); nenhuma exceção; `LogAssert.Expect(LogType.Error, new Regex("consulta antes do boot"))` para cada chamada, com o ID e o solicitante quando houver
  - Edge cases: depois de `Build`, o mesmo `Resolve` funciona e não registra o log; duas instâncias seguidas (uma montada, outra nova) — a nova nasce em `NotInitialized` (nenhum estado estático); só três estados observáveis (`NotInitialized`, `Ready`, `Failed`, ADR-004 §5b), sem "Carregando"

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogStateTests.cs`: must exist and pass

**Status**: [x] EditMode 225/225 — production/qa/evidence/sprint-002-editmode.xml

---

## Dependencies

- Depends on: `production/epics/catalogo/story-001-consulta-por-id-com-contrato-comum.md`
- Unlocks: `production/epics/catalogo/story-018-falha-do-catalogo-leva-bootstrap-a-erro.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-002-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado. Revisão de engine pelo implementador, com revisão independente de código e QA.

## Calls beyond the design

- NotStarted migrou para NotInitialized. Failed fica reservado à 018. A montagem é síncrona.
