# Story 015: Um serviço opcional que falha gera aviso no log e o estado chega a Jogando

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: A composição marca cada serviço do `BootstrapConfig` como obrigatório ou opcional; a falha de um opcional só gera aviso e o jogo segue sem ele.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode pelo `CompositionRunner` (story 011) com `SceneTransitioner` falso que completa a carga na hora; sem cena.

**Control Manifest Rules (this layer)**:
- Required: serviços são C# puro injetado por construtor, testáveis em EditMode
- Forbidden: estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 3:*

- [x] **GIVEN** um serviço opcional configurado para falhar, **WHEN** o jogo inicia, **THEN** há um aviso no log e o estado chega a Jogando

---

## Implementation Notes

*Do GDD regra 3 e Edge Case "serviço opcional falha":*

- A falha de um opcional registra aviso com o nome e segue; quem resolve aquele serviço recebe "serviço ausente" (resolução que devolve nulo explícito ou um `TryResolve`; decidir no `ServiceRegistry` e documentar no contrato).
- Exemplo do GDD: o Debug em build de desenvolvimento. Como o Debug entra por `IDevInstaller` (ADR-007 §5), uma exceção num `IDevInstaller` também é tratada como falha de opcional.
- O teste usa o `SceneTransitioner` falso para chegar a Jogando sem carregar cena real.

---

## Out of Scope

- Story 011: falha de serviço obrigatório
- Story 014: a carga real da cena

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/CompositionRunner.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/ServiceRegistry.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/OptionalServiceFailureTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: serviço opcional que falha só avisa
  - Given: `CompositionRunner` com um serviço opcional falso que lança na inicialização, os obrigatórios saudáveis, e transicionador falso que conclui a carga
  - When: a composição roda e a carga inicial termina
  - Then: o logger tem um aviso (nível Warning, não Error) com o nome do serviço; estado == Jogando
  - Edge cases: os serviços depois do opcional são inicializados normalmente; resolver o opcional devolve ausência (ou nulo-objeto) sem exceção para quem depende dele; opcional falhando em `Dispose` também só avisa

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/OptionalServiceFailureTests.cs`: must exist and pass

**Status**: [x] EditMode 358/358 — production/qa/evidence/sprint-005-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-011-servico-obrigatorio-falha.md`, `production/epics/bootstrap/story-014-primeira-cena-por-dados.md`
- Unlocks: nenhuma story deste épico diretamente

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-005-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 358/358.

## Calls beyond the design

- Serviço ausente = Resolve devolve nulo explícito (decisão no ServiceRegistry, documentada em IServiceResolver.Resolve). Não criei TryResolve porque a lista de tipos de Abstractions é controlada pelos ADRs. Serviço nunca registrado continua sendo erro.
- Falha de opcional no Install ou na construção: aviso no nível Warning (CompositionRunner.Warn, ligado a Debug.LogWarning no GameRoot), os tipos do instalador viram ausentes e as instâncias criadas por ele são descartadas. Falha de instalador de dev e de Dispose também vão para Warning (ServiceRegistry.DisposeFailed).
