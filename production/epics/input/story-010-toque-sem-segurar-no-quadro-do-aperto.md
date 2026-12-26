# Story 010: Com o botão de fraco sem segurar mapeado, um aperto no quadro 100 põe o pedido fraco no buffer do Frame data no quadro 100

> **Epic**: Input e controlador do jogador
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rules 6, 7 e 8; F3; F5; Acceptance Criterion 4)
**Requirement**: `TR-input-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5), com ADR-009 (`IActionRequestSink`)
**ADR Decision Summary**: Gestos medidos em tempo real de interface pelos carimbos das bordas; a etapa 1 consome as bordas do passo e entrega os pedidos voluntários por `IActionRequestSink.Request(ActorId, in ActionRequest)` ao buffer do Frame data, no mesmo passo, antes da arbitragem (etapa 2).
**ADR Version**: ADR-003 2026-12-25; ADR-009 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Reconhecedor em C# puro por botão (estados Solto → Apertado → Segurando → Solto, GDD 1 States and Transitions), alimentado pelas bordas do buffer (story 003). Teste EditMode com `IActionRequestSink` falso que registra o índice do passo de cada pedido.

**Control Manifest Rules (this layer)**:
- Required: gameplay consome entrada pelo buffer de bordas do Input (1)
- Forbidden: nunca pôr o buffer de pedidos no Input (1) — o Input entrega e não espera resposta (ADR-009 Alternative 3)
- Guardrail: latência ≤ 1 quadro do evento ao buffer do 5 (GDD 1 F5); zero alocação no passo

---

## Acceptance Criteria

*Do GDD 1, critério 4 (F3), escopo desta story:*

- [x] **GIVEN** o botão de fraco sem `segurar` mapeado em `controle.guerreiro`, **WHEN** apertado com carimbo dentro do passo do quadro 100, **THEN** o pedido `fraco` (origem `input`, ator jogador) chega a `IActionRequestSink.Request` na etapa 1 do quadro 100, sem esperar a soltura

---

## Implementation Notes

*Do GDD 1 (regras 6–8, F3) e ADR-009:*

- `GestureRecognizer` por ação de input, configurado pela tabela da story 002: botão sem `Hold` emite `Tap` no aperto (`instante_do_pedido = t_apertado`); botão com `Hold` emite `Tap` só na soltura antes de `t_segurar` (story 011 cobre o caso com `Press`).
- `GestureRequestRouter` traduz gesto → `ActionRequest` (tabela) e chama `Request(playerId, in request)`.
- **Contradição de formato a relatar:** o GDD 1 (regra 8) diz que o pedido carrega quadro de criação e direção da intenção; o `ActionRequest` do ADR-009 tem só `Category`, `Specific` e `Source`. Implementar pelo ADR-009 (a direção sai de `InputStepSnapshot.PlayerIntent.DirectionWorldXZ`, story 009; a idade do buffer é do 5) e registrar.
- Slots: `slot_n` vazio é entregue igual; o 5 descarta (borda do GDD 1). No Controle, o acorde LB + botão frontal é tratado pelo binding do asset (story 001).
- `t_segurar` em segundos de tempo real, de `InputTuningDef`.

---

## Out of Scope

- Story 011: Defesa com `aperto`, `segurar` e `soltar`
- Story 012: ordem de dois pedidos no mesmo passo
- Buffer, idade e aceitação do pedido (épico `frame-data`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Gestures/GestureRecognizer.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Gestures/GestureRequestRouter.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/TapGestureTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: toque sem `segurar` entregue no passo do aperto
  - Dependência: formato `ActionRequest` (Category, Specific, Source) do ADR-009 (decisão: vale o ADR; a direção vem do instantâneo); `IActionRequestSink` do épico frame-data
  - Given: `controle.guerreiro` com Fraco só `toque`; `IActionRequestSink` falso que grava (passo, ator, pedido); borda de aperto com carimbo dentro do passo 100
  - When: roda a etapa 1 do passo 100
  - Then: `Request` recebe `fraco`, origem `input`, ator jogador, no passo 100; nenhuma soltura é necessária; na soltura posterior nada mais é entregue
  - Edge cases: aperto com carimbo no limite exato do fim do passo 99 sai no 99; dois apertos de Fraco no mesmo passo geram dois pedidos em ordem de carimbo; `slot_n` vazio é entregue igual; botão com `Hold` (Interagir) não emite no aperto, só `Tap` na soltura antes de `t_segurar`; zero alocação

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/TapGestureTests.cs`: must exist and pass

**Status**: [x] Created and passing (9 casos)

---

## Dependencies

- Depends on: `production/epics/input/story-002-definicao-de-dados-do-input.md`, `production/epics/input/story-003-buffer-de-bordas-por-passo.md`; `IActionRequestSink` e `ActionRequest` do épico frame-data (`production/epics/frame-data/`) e de `production/epics/estrutura/story-002-realm-foundation-abstractions.md`
- Unlocks: `production/epics/input/story-011-defesa-aperto-segurar-soltar.md`, `production/epics/input/story-012-ordem-por-carimbo-e-desempate.md`, `production/epics/input/story-013-aperto-fresco-ao-religar-mapa.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: TapGestureTests (com controle.guerreiro, input.ajustes e o mapa gameplay reais): aperto de Fraco no passo 100 entrega LightAttack, origem Input, ator jogador, no passo 100 sem soltura, e a soltura não entrega nada; carimbo exatamente no fim do passo 99 sai no 99; dois apertos de Fraco no mesmo passo geram dois pedidos em ordem de carimbo (com Forte entre eles); Slot1 vazio é entregue igual; Interagir (com segurar) não emite no aperto e emite toque na soltura antes de t_segurar, e nada depois dele; botão sem linha na tabela não pede; Consume aquecido não aloca — passing
**Test Evidence**: `production/qa/evidence/sprint-010-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 663/663, Check-Assemblies OK.

## Calls beyond the design

- **Contradição relatada (como a story pede):** o GDD 1, regra 8, diz que o pedido carrega quadro de criação e direção da intenção; o `ActionRequest` do ADR-009 tem só `Category`, `Specific` e `Source`. Implementado pelo ADR-009: a direção vem de `InputStepSnapshot.PlayerIntent` (input-009) e a idade é do buffer do Frame data. O GDD 1 regra 8 precisa ser alinhado ao ADR.
- `GestureRecognizer` é struct por índice de ação; só a fase `Started` conta como aperto (`Performed` de botão sem interação chega junto e é ignorado), e `Canceled` é a soltura.
- `GestureRequestRouter` resolve a tabela uma vez no construtor (pedido de toque pré-montado por índice); o passo só indexa. `specificAction` é resolvido por `IActionIdResolver` do Frame data; vazio vira `ActionId.None`.
- Capacidade de bordas por passo (`edgesPerStep`) no construtor; o excedente fica no buffer para o passo seguinte.
- O registro do roteador na etapa 1 (junto do `InputSimulationStep`) fica para o registro de passos de módulo na composição (trecho 6 do M1).
