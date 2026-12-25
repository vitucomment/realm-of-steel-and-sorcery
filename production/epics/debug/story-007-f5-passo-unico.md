# Story 007: Sob pausa exclusiva de debug, três F5 executam exatamente três passos de 1/60 s; com pausa por perda de foco somada, nenhum passo, nem pendente na volta do foco

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 8, Formula F1, Acceptance Criterion 7 na parte do núcleo)
**Requirement**: `TR-debug-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§4, passo manual de debug)
**ADR Decision Summary**: Sob pausa exclusiva de debug, cada F5 aceito executa exatamente um `Tick(1/60)` sem tocar o acumulador e sem ativar o mapa de gameplay; depois dele, `alpha = 1`. Pedido incompatível com o estado ou com outros motivos de pausa é descartado no próprio quadro.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: PlayMode (o laço roda no `Update` do `GameRoot`). `Application.runInBackground = true` e a perda de foco é tratada como pedido de pausa do Bootstrap (regra 16 do GDD 59), simulável no teste pelo serviço de foco do Bootstrap. Play Mode sem recarga de domínio (6.6+): o teste não depende de estado de execuções anteriores.

**Control Manifest Rules (this layer)**:
- Required: `SimulationLoop` em passo fixo de 1/60 s com acumulador `double`; o passo manual não toca o acumulador
- Forbidden: `Time.deltaTime`, `Time.timeScale`, `WaitForSeconds` para lógica
- Guardrail: no máximo `max_passos_por_quadro` passos por quadro

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 8, F1 e critério 7, parte do núcleo), escopo desta story:*

- [ ] Em Jogando, sob pausa exclusiva de debug, três bordas `Step` (F5) fazem o `SimulationLoop` executar exatamente três `Tick(1/60)` (o índice do `SimTick` sobe 3) sem mudar o acumulador; somando a pausa por perda de foco, F5 não executa nenhum passo e, ao recuperar o foco, nenhum passo pendente é executado

---

## Implementation Notes

*Do ADR-003 §4 e GDD 59 regra 9:*

- O núcleo só **solicita** o passo ao Bootstrap, uma solicitação por borda F5. Quem aceita, recusa e executa o `Tick` é o Bootstrap; a API pública de solicitação é `ISimulationDebugControl.RequestSingleStep()` (Realm.Foundation.Bootstrap; ADR-003 §4, emenda 2026-12-25), resolvida pelo `IDevScope`; devolve `bool` e o núcleo não guarda o recusado.
- Recusa não acumula: o núcleo não guarda F5 recusado para depois.
- O critério 7 do GDD também pede que "a ação chegue ao quadro 32" a partir do 29. Essa parte depende de Frame data (5) e fica na extensão `*.DevTools` do épico `frame-data` (ver relatório); aqui a prova é o índice do `SimTick` contado por um `ISimulationStep` de teste.
- Depois do passo manual, `alpha = 1` (interpolação no fim): não é assertado aqui, é do épico `bootstrap`.

---

## Out of Scope

- Story 006: entrar e sair da pausa de debug
- Épico `frame-data`: a ação avançando de 29 para 32
- Épico `bootstrap`: execução do `Tick` manual e o descarte por estado

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Stepping/StepRequester.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/DevTools/DebugStepTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: três F5 = três passos; com perda de foco, nenhum
  - Given: Bootstrap real com `SimulationLoop`, um `ISimulationStep` de teste que conta `Tick` e guarda o índice do `SimTick`, estado Jogando e só o pedido de pausa do F4 ativo (pausa exclusiva de debug)
  - When: três bordas `Step`, em três quadros
  - Then: o contador sobe exatamente 3, cada `Tick` com Δt = 1/60, o índice do `SimTick` sobe 3, e o acumulador lido antes e depois é igual
  - Given: o mesmo, mais um pedido de pausa por perda de foco
  - When: três bordas `Step`
  - Then: o contador não muda
  - When: o foco volta (pedido de foco descartado) e passam 5 quadros sem F5
  - Then: o contador continua igual (nenhum passo pendente executado)
  - Edge cases: F5 sem nenhuma pausa (simulação correndo) não acrescenta passo extra; duas bordas `Step` no mesmo quadro = um passo; F5 fora de Jogando: nenhum passo; a parte "ação chega ao quadro 32" é da extensão do épico `frame-data`, fora daqui

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/DevTools/DebugStepTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-006-f4-pausa-de-debug.md`; épico `bootstrap` (`production/epics/bootstrap/EPIC.md`, `SimulationLoop`, `ISimulationDebugControl.RequestSingleStep`, pausa por perda de foco: bootstrap/story-006 e 008)
- Unlocks: extensão `*.DevTools` do épico `frame-data` (critério 7, quadro 29 → 32)
