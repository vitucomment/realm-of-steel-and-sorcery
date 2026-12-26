# Story 001: Carregar cena e morte do jogador no mesmo quadro levam a Derrota, com a carga descartada e registrada

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md`
**Requirement**: `TR-bootstrap-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: `GameStateMachine` (C# puro) é o único que muda o estado; pedidos entram numa fila resolvida uma vez por quadro, antes do laço de simulação, pela prioridade Encerrar > Erro > Derrota > Carregar cena > pausa, e publica `StateChanged(anterior, novo, motivo)`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro, sem API da engine. O assembly `Realm.Foundation.Bootstrap` tem engine (por causa do `GameRoot` e do `SceneTransitioner`), mas a máquina de estados não usa nenhum tipo dela e é testada em EditMode sem cena.

**Control Manifest Rules (this layer)**:
- Required: só o `GameStateMachine` muda o estado; pedidos entram numa fila resolvida uma vez por quadro, antes do laço de simulação, pela prioridade Encerrar > Erro > Derrota > Carregar cena > pausa
- Required: serviços são C# puro injetado por construtor, testáveis em EditMode
- Forbidden: estado de jogo em campo `static` [static_game_state]

---

## Acceptance Criteria

*Do GDD `design/gdd/bootstrap-e-estados-de-jogo.md`, critério 6:*

- [x] **GIVEN** o estado Jogando, **WHEN** chegam no mesmo quadro um pedido Carregar cena e um evento de morte do jogador, **THEN** o estado vai para Derrota e o pedido de carga é descartado com registro

---

## Implementation Notes

*Do ADR-003 §2 e Key Interfaces; GDD regras 6, 7 e States and Transitions:*

- `GameStateMachine` implementa `IGameState` (`Current`, `RequestTransition(TransitionRequest)`, `event StateChanged(GameStateId, GameStateId, TransitionReason)`). Enum `GameStateId`: Inicialização, Carregando, Jogando, Derrota, Encerrando, Erro. Menu principal fica fora do MVP (o valor pode existir no enum, sem transição para ele).
- `RequestTransition` só enfileira. Um método `ResolvePending()` é chamado uma vez por quadro pelo `GameRoot`, **antes** do `SimulationLoop` (o adaptador que chama é da story 010; aqui só o método).
- Na resolução, vence a maior prioridade (Encerrar > Erro > Derrota > Carregar cena > pausa). Os perdedores são descartados com uma linha no log por `IDiagnosticSink` (Abstractions), com tipo e motivo do pedido. Encerrar nunca é descartado.
- A tabela de transições válidas é a de "States and Transitions" do GDD. Transições inválidas (Derrota fora de Jogando; Carregar cena em Inicialização ou Encerrando) são descartadas com registro. Pausa não é estado: o pedido de pausa é encaminhado ao `GameClock` (story 002) só quando sobrevive à resolução.
- Fila e buffers pré-alocados; a resolução não aloca (a fila não está no passo de combate, mas roda todo quadro).
- `IGameOutcomeSink.ReportDefeat` (Abstractions, story 002 do épico estrutura) é implementado por um adaptador que enfileira um pedido Derrota; o Dano (15) chama, o Bootstrap filtra o jogador (Interactions, linha Dano).

---

## Out of Scope

- Story 002: contagem de pedidos de pausa e foco
- Story 017: vaga única de espera para Carregar cena durante Carregando
- Story 018: Encerrar durante Carregando
- Story 010: o `GameRoot` que chama `ResolvePending()` a cada quadro

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Realm.Foundation.Bootstrap.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameStateMachine.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/IGameState.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameStateId.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/TransitionRequest.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/GameOutcomeSink.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/GameStateMachineTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: morte vence carga no mesmo quadro
  - Given: `GameStateMachine` em Jogando, com logger falso
  - When: no mesmo quadro entram um pedido Carregar cena e o evento de morte do jogador (nas duas ordens de chegada, em casos separados)
  - Then: ao resolver a fila, `Current == Derrota`; o transicionador falso não recebeu carga; o logger tem uma entrada de descarte do pedido de carga
  - Edge cases: a mesma ordem de chegada invertida dá o mesmo resultado (prioridade, não FIFO); dois pedidos de carga mais a morte descartam os dois; no quadro seguinte, um novo pedido Carregar cena em Derrota segue a regra da Derrota, sem herdar o descartado

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/GameStateMachineTests.cs`: must exist and pass

**Status**: [x] EditMode 294/294 — production/qa/evidence/sprint-003-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`
- Unlocks: `production/epics/bootstrap/story-002-pausa-por-pedidos-e-foco.md`, `production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md`, `production/epics/bootstrap/story-017-vaga-unica-de-espera-na-carga.md`, `production/epics/bootstrap/story-018-encerrar-durante-carregando.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-003-editmode.xml`
**Reviewed by**: implementação pelo Codex; revisão de código e de QA pelo Igris no Claude Code, independente do implementador. EditMode 294/294, Check-Assemblies OK (13 asmdefs).

## Calls beyond the design

- Fila fixa de 32 pedidos; cheia, descarta o de menor prioridade (no empate, o mais novo) e Quit nunca é descartado nem registrado. Prioridade avaliada no estado da resolução. DiagnosticDetail = destino << 8 | motivo.
