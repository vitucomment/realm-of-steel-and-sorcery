# Story 011: Um serviço obrigatório que falha leva a Erro com o nome do serviço, sem carregar cena de jogo

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: A raiz de composição cria e resolve os serviços na ordem do `BootstrapConfig`; cada serviço é marcado obrigatório ou opcional, e a falha de um obrigatório leva o jogo ao estado Erro.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Testável em EditMode chamando a rotina de inicialização da composição (C# puro) com instaladores falsos; o `GameRoot` só a delega.

**Control Manifest Rules (this layer)**:
- Required: serviços são C# puro injetado por construtor, testáveis em EditMode; MonoBehaviours são adaptadores finos
- Forbidden: estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 2:*

- [x] **GIVEN** um serviço obrigatório configurado para falhar, **WHEN** o jogo inicia, **THEN** o estado vai para Erro, a mensagem nomeia o serviço e nenhuma cena de jogo é carregada

---

## Implementation Notes

*Do GDD regra 3 e Edge Case "serviço obrigatório falha":*

- "Falhar" = exceção no `Install` ou na resolução/inicialização do serviço. A composição captura, registra no log e enfileira Erro com a mensagem "Falha ao iniciar: [serviço]".
- A rotina de composição (`CompositionRunner`, C# puro) é extraída do `GameRoot` para ser testável em EditMode; o `GameRoot` da story 010 passa a delegar a ela.
- Nenhum pedido Carregar cena é emitido depois da falha; a tela de erro (story 031) oferece Tentar de novo / Sair.
- "Tentar de novo" a partir de Erro de inicialização: a transição Erro → Carregando recarrega a última cena pedida (GDD, tabela de estados). Na inicialização não há cena pedida; o comportamento (repetir a composição ou fechar) fica registrado como questão no relatório da criação das stories.

---

## Out of Scope

- Story 015: serviço opcional que falha
- Story 031: a tela de erro

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/CompositionRunner.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameRoot.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/RequiredServiceFailureTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: serviço obrigatório que falha leva a Erro
  - Given: `CompositionRunner` com um serviço obrigatório falso "Catalogo" que lança na inicialização, e um carregador de cena falso
  - When: a composição roda
  - Then: estado == Erro; a mensagem contém "Catalogo" (formato "Falha ao iniciar: Catalogo"); o carregador falso recebeu 0 pedidos
  - Edge cases: os serviços já inicializados antes do que falhou recebem `Dispose` em ordem inversa; serviços depois dele não são inicializados; falha por retorno de erro (sem exceção) segue o mesmo caminho; dois obrigatórios falhando: a mensagem nomeia o primeiro

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/RequiredServiceFailureTests.cs`: must exist and pass

**Status**: [x] EditMode 332/332 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md`
- Unlocks: `production/epics/bootstrap/story-015-servico-opcional-falha.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 332/332.

## Calls beyond the design

- Inicializar um serviço = construir, depois do selo e na ordem do config, todos os tipos que o instalador registrou (um registro gravador por instalador). Falha = exceção no Install, exceção na fábrica ou fábrica que devolve nulo.
- O nome do serviço é o nome do instalador sem o sufixo Installer (CatalogoInstaller → Catalogo). A mensagem vai para GameStateMachine.ErrorMessage, via TransitionRequest.Fail(mensagem), para a tela de erro (bootstrap-031).
- Na falha, os serviços criados depois da máquina de estados recebem Dispose em ordem inversa e são esquecidos pelo registro; os serviços do próprio Bootstrap continuam vivos, para a máquina ir a Erro.
- Falha de opcional já registra aviso e segue; os testes desse caminho são da bootstrap-015.
- Tentar de novo a partir de Erro de inicialização continua questão aberta (repetir a composição ou fechar), como a story previa.
