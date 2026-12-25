# Story 004: Pausa do Bootstrap no quadro 20 retoma do quadro 20 sem eventos na pausa

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 4; F1; critério 4)
**Requirement**: `TR-animacao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual (com ADR-003 para o passo e ADR-009 para `IActionCommandSink`)
**ADR Decision Summary**: O `Tick` do ActionPlayer roda para todos os atores ativos na etapa 3 do `SimulationLoop`, em ordem de `ActorId`, com o tempo de jogo do Bootstrap (já com pausa e escala global). As ordens do Frame data chegam só por `IActionCommandSink`, implementado pelo serviço de ActionPlayers.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Teste PlayMode com o `GameRoot` e o `SimulationLoop` reais do épico bootstrap. Sob pausa o laço não roda passos de jogo; o ActionPlayer não pode ter caminho próprio de avanço (nada de `Update` próprio).

**Control Manifest Rules (this layer)**:
- Required: ordem do `Tick` — etapa 3 `ActionPlayer.Tick` + Locomoção, em ordem de `ActorId`
- Required: toda etapa que itera atores usa `IActorRegistry.ActiveSlots`, em ordem crescente de slot
- Forbidden: `Time.deltaTime`, `FixedUpdate`, corrotinas com `WaitForSeconds` para lógica
- Forbidden: tocar o grafo por `GameTime` ou `UnscaledGameTime`

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 4:*

- [ ] **GIVEN** o Bootstrap com pausa ativa por 5 s no quadro 20 de uma ação, **WHEN** despausa, **THEN** a ação continua do quadro 20 e nenhum evento disparou durante a pausa.

---

## Implementation Notes

*Do ADR-002 (Decision; Ordem dentro do passo; Sem reentrada), ADR-003 §4 e ADR-009:*

- `ActionPlayerService`: um `ActionPlayerCore` por slot, criado e liberado como participante do ciclo de vida do registro de atores (`IActorLifecycleParticipant`); implementa `ISimulationStep` da etapa 3, `IActionCommandSink` (encaminha `PlayAction(ActorId, ActionId, isCancel)` ao núcleo do ator; `PlayResult` de `Realm.Shared`) e `IActionClockProvider` (`Get(ActorId)` devolve o relógio pré-criado do slot, sem alocação; para ator não vivo, relógio nulo congelado no quadro 0 e diagnóstico; a referência nunca é guardada além da iteração).
- `AnimationInstaller : IServiceInstaller` registra o serviço; lê `AnimationConfig` por referência direta.
- Itera `IActorRegistry.ActiveSlots` em ordem crescente; nunca guarda o span nem slot cru fora da iteração.
- Pedidos feitos por assinantes durante o `Tick` (`PlayAction`, `RequestLocalSpeed`) entram numa fila e valem a partir do próximo passo.
- Ao fim da etapa 3, os eventos de quadro de todos os atores saem num lote ordenado por (`ActorId`, quadro, índice), entregue aos `IFrameEventSink` na ordem fixada nos dados da composição (Frame data primeiro, `FrameEventPresenter` depois). Logo depois, os fins naturais saem em outro lote, ordenado por `ActorId`, entregue ao `IActionFinishedSink.OnActionsFinished(ReadOnlySpan<ActionFinished>)` (lote do TD, decisões 6 e 7).
- O teste: inicia uma ação com evento no quadro 21, pausa pelo `GameStateMachine` no quadro 20, espera 5 s reais, despausa e confere quadro_ref 20 e nenhum evento durante a pausa.

---

## Out of Scope

- Story 016: ID inexistente (`UnknownAction`)
- Story 015: ator Morto (`IgnoredDead`)
- `GameStateMachine`, `GameClock` e `SimulationLoop`: épico bootstrap

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/ActionPlayerService.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/AnimationInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/ActionPlayerPauseTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pausa do Bootstrap retoma no mesmo quadro
  - Given: `GameRoot` com `SimulationLoop` de teste (relógio falso), ator numa ação com eventos nos quadros 21 e 25, parado no quadro_ref 20
  - When: a `GameStateMachine` entra em pausa, roda 5 s (300 quadros de 1/60 s) e despausa
  - Then: quadro_ref = 20 em todo passo da pausa; zero eventos de quadro e zero `ActionFinished` entregue ao `IActionFinishedSink` durante a pausa; o primeiro passo depois da pausa parte do quadro 20 e o evento 21 sai uma vez, depois da despausa
  - Edge cases: pausar e despausar no mesmo quadro não avança nem perde evento; o passo da despausa não acumula os 5 s pausados

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/ActionPlayerPauseTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-003-velocidade-da-acao-e-velocidade-local.md`; `production/epics/bootstrap/` (`GameRoot`, `SimulationLoop`, `GameStateMachine` com pausa; stories a criar); `production/epics/atores/` (`IActorRegistry` e ciclo de vida; stories a criar)
- Unlocks: `production/epics/animacao/story-012-golpe-contra-parede-para-e-termina-no-tempo.md`, `production/epics/animacao/story-013-mesma-acao-mesmos-quadros-para-jogador-e-inimigo.md`, `production/epics/animacao/story-014-evento-fora-da-tela-no-mesmo-quadro.md`, `production/epics/animacao/story-016-acao-inexistente-nao-toca-nada.md`, `production/epics/animacao/story-019-devtools-sobreposicao-de-tempo-e-eventos.md`
