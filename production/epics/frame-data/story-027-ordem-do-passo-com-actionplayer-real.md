# Story 027: No SimulationLoop real, a esquiva apertada no quadro 12 do fraco_2 sai no passo em que o quadro chega a 16, a 60 e a 20 fps

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (regra 15; F2, exemplo)
**Requirement**: `TR-framedata-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (com ADR-002 e ADR-009)
**ADR Decision Summary**: O orquestrador roda o passo fixo de 1/60 s em ordem fixa: pré-passo do registro, 1 pedidos, 2 arbitragem, 3 `ActionPlayer.Tick` e lote, 4 varredura, 5 dano, 6 forçados e 6b flush.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH (PlayableGraph manual do ADR-002 e laço do ADR-003)
**Engine Notes**: PlayMode com `ActionPlayer` real e passo manual do `SimulationLoop` (sem `Time`, sem `WaitForSeconds`); a 20 fps o laço roda 3 passos por quadro de render.

**Control Manifest Rules (this layer)**:
- Required: o Frame data ordena ações só por `IActionCommandSink`
- Forbidden: nunca usar `Time.deltaTime`, `FixedUpdate` ou corrotinas com `WaitForSeconds` para lógica de jogo
- Forbidden: o 5 nunca referencia `Realm.Foundation.Animation`

---

## Acceptance Criteria

*Da regra 15 do GDD e do exemplo da F2, com as etapas reais:*

- [ ] Com `SimulationLoop`, registro de atores, `ActionPlayer` real e o 5 compostos, um pedido de esquiva criado na etapa 1 quando o fraco_2 está no quadro 12 gera `PlayAction(esquiva, isCancel: true)` na etapa 2 do passo em que `curFrame` é 16 (idade 4), com o mesmo resultado em passos de 60 Hz e em quadros de render de 20 fps (3 passos por quadro)

---

## Implementation Notes

*Do ADR-003 (`Tick(dt)`) e ADR-009 §3:*

- O 5 entra com dois `ISimulationStep`: etapa 2 (arbitragem) e etapa 3 depois do `Tick` (lote: quadros, idade, `ActionFinished`, sinais). A posição dentro da etapa 3 vem dos dados da composição do `bootstrap`.
- O relógio de cada ator vem de `IActionClockProvider` (serviço de ActionPlayers do 4) e o fim de ação chega por `IActionFinishedSink`, chamado logo depois do lote de `IFrameEventSink` (o 5 é o primeiro sink do lote de eventos de quadro, pela ordem dos dados da composição; ADR-002; ADR-007 §2).
- Ações de teste com trilhas mínimas, sem clipe de produção.
- Instalador do módulo (`FrameDataInstaller`) registra arbiter, sinks e passos na composição.

---

## Out of Scope

- Varredura de golpes e dano reais (etapas 4–5): épicos Ataque (12) e `dano`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/FrameDataInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/FrameData/StepOrderIntegrationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ordem do passo com as peças reais
  - Given: `SimulationLoop`, registro de atores, `ActionPlayer` real (ações de teste com trilhas mínimas, sem clipe de produção) e o 5 compostos pelo `FrameDataInstaller`; um ator tocando fraco_2 de teste com `cancelamento_defesa` [16, 30]; um espião de `IActionCommandSink` em volta do `ActionPlayer` que grava (passo, ação, isCancel, `curFrame` lido do 5)
  - When: um pedido de esquiva entra na etapa 1 do passo em que o fraco_2 está no quadro 12; caso A: `Tick(1/60)` por passo; caso B: `Tick(1/20)` por quadro de render (3 passos por quadro)
  - Then: nos dois casos, uma única `PlayAction(esquiva, isCancel: true)` na etapa 2 do passo em que `curFrame` = 16, com idade do pedido = 4, e o mesmo número de passo simulado desde o pedido
  - Edge cases: sem pedido, nenhuma ordem extra; o `ActionFinished` do fraco_2 cancelado não chega (fim natural só da ação corrente); a ordem das etapas (2 antes do `Tick` da 3, lote do 5 depois do `Tick`) é a da composição do `bootstrap`
  - Local: PlayMode (`Assets/Tests/PlayMode/`) se o `ActionPlayer` real exigir `PlayableGraph` em execução; EditMode se o épico `animacao` provar que o grafo avalia por `Evaluate` manual no Editor
  - Montagem: `IActionClockProvider`, `IFrameEventSink` e `IActionFinishedSink` são registrados pelo `FrameDataInstaller` e pela composição do `bootstrap`; as asserções não dependem disso

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/FrameData/StepOrderIntegrationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-008-aceitacao-por-janela-de-cancelamento.md`, `production/epics/atores/story-012-pre-passo-no-tick-e-no-late-update.md`, épico `bootstrap` (`SimulationLoop` e etapas: `production/epics/bootstrap/`, stories em criação), épico `animacao` (`ActionPlayer` e `IActionCommandSink`: `production/epics/animacao/`, stories a criar)
- Unlocks: épico Ataque (12), marco M1
