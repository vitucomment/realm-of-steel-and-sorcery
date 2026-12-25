# Story 016: Ação com ID inexistente não toca nada, mantém o Neutro, registra o ID e não lança exceção

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (Edge Cases "Dados ausentes e morte"; critério 16)
**Requirement**: `TR-animacao-???` — nenhum TR do registro cobre a consulta segura de ação ausente
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual (com ADR-009 e ADR-004)
**ADR Decision Summary**: `IActionCommandSink.PlayAction` não recusa ordens válidas; ID inexistente no catálogo → `PlayResult.UnknownAction`, não toca nada e registra erro. Sistemas resolvem IDs para `DefHandle` fora do laço e consultam por handle dentro dele.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode com catálogo falso (`IDataCatalog<T>` de Abstractions) e `IDiagnosticSink` falso, ambos injetados.

**Control Manifest Rules (this layer)**:
- Required: sistemas resolvem IDs para `DefHandle` fora do laço de combate e consultam por handle dentro dele
- Required: o núcleo é C# puro, testável em EditMode com relógio injetado

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 16:*

- [ ] **GIVEN** uma ação cujo ID não existe, **WHEN** pedida, **THEN** nada toca, o ator fica em Neutro, o log registra o ID e o jogo não lança exceção.

---

## Implementation Notes

*Do ADR-002 (Key Interfaces, `IActionCommandSink`) e do GDD (Edge Cases):*

- `ActionPlayerService.PlayAction` resolve o `ActionId` por consulta segura do catálogo; ausente → `UnknownAction`, log com o ID, estado e tempo inalterados.
- Clipe referenciado que não carregou: mesmo caminho (edge case do GDD); no build de desenvolvimento o Debug mostra o ID (story 019).
- `ActionFinished` **não** entra no lote do `IActionFinishedSink` (ADR-002: só no fim natural). GDD 4 e ADR-002 estão alinhados: ID inexistente devolve `UnknownAction`, o estado não muda e não sai `ActionFinished` (decidido pelo Igris 2026-12-25).
- O mesmo caso vale se o ator estava executando outra ação? O critério fala do ator em Neutro; com ação em curso, a ordem inválida não interrompe a atual (mesmo código: nada muda). O qa-lead decide se vira caso de teste.

---

## Out of Scope

- Story 015: ator Morto (`IgnoredDead`)
- Regra geral de consulta segura do catálogo: épico catalogo

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/ActionPlayerService.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/UnknownActionTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ação inexistente não toca nada
  - Given: catálogo sem o ID X e ator em `Neutral`
  - When: `PlayAction(X)`
  - Then: devolve `UnknownAction` (ADR-002); o ator fica em `Neutral` e nenhum slot muda; log de erro contendo X (`LogAssert.Expect`); `Assert.DoesNotThrow`
  - Edge cases: ator no meio da ação A recebe X → A continua sem mudança; o ID default/vazio tem o mesmo tratamento

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Animation/UnknownActionTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-004-pausa-do-bootstrap-retoma-no-mesmo-quadro.md`, `production/epics/animacao/story-007-mistura-efetiva-e-aviso-de-validacao.md`; `production/epics/catalogo/` (consulta segura por ID; stories a criar)
- Unlocks: `production/epics/animacao/story-019-devtools-sobreposicao-de-tempo-e-eventos.md`
