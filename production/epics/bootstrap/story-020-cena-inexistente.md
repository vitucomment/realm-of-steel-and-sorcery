# Story 020: Um pedido para cena inexistente leva a Erro "Cena desconhecida" sem carregar nada

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: Todo carregamento passa pelo `SceneTransitioner` com a lista de cenas do `BootstrapConfig`; um id fora dela é recusado na hora.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; nenhuma chamada a `SceneManager` acontece no caminho de recusa (o teste usa um `ISceneLoader` falso que falha se for chamado).

**Control Manifest Rules (this layer)**:
- Required: só o `GameStateMachine` muda o estado
- Forbidden: estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 10:*

- [x] **GIVEN** um pedido para uma cena inexistente, **WHEN** ele é processado, **THEN** o estado vai para Erro "Cena desconhecida" sem carregar nada

---

## Implementation Notes

*Do GDD Edge Case "cena pedida não existe nos dados":*

- A checagem é feita na resolução do pedido, antes do fade de saída: id fora da lista → Erro "Cena desconhecida: [id]", com o id no log. O jogo nunca carrega uma cena em branco.
- O carregamento real fica atrás de um `ISceneLoader` (adaptador de `SceneManager`) para o teste provar que nada foi chamado.

---

## Out of Scope

- Story 019: falha por timeout
- Story 031: a tela de erro

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/SceneTransitioner.cs` (alteração)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/ISceneLoader.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/UnknownSceneTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: cena inexistente leva a Erro
  - Given: `SceneTransitioner` com `ISceneLoader` falso e uma lista de cenas que não contém "arena_x"
  - When: o pedido Carregar "arena_x" é processado
  - Then: estado == Erro com mensagem "Cena desconhecida: arena_x"; o carregador falso recebeu 0 chamadas (nem descarga da cena atual)
  - Edge cases: id vazio ou nulo segue o mesmo caminho; id com caixa diferente de um válido é recusado (ou aceito) conforme a regra do config, registrada no teste; o fade de saída não começa

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/UnknownSceneTests.cs`: must exist and pass

**Status**: [x] EditMode 358/358 — production/qa/evidence/sprint-005-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-014-primeira-cena-por-dados.md`
- Unlocks: `production/epics/bootstrap/story-031-tela-de-erro.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-005-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 358/358.

## Calls beyond the design

- A checagem fica no GameStateMachine, na resolução do pedido e antes do fade, por ISceneTransitioner.CanLoad (contrato ganhou o método). Vale também para a cena inicial (ServicesReady) e para a vaga de carga pendente.
- Comparação de id exata e sensível a caixa: "Arena" não casa com "arena" (registrado no teste).
- O ISceneLoader da story é o ISceneOps já criado na bootstrap-014; o teste usa SceneOpsProbe e prova zero chamadas.
