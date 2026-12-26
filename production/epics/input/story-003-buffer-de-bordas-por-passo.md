# Story 003: Cada borda gravada por callback com ctx.time é consumida uma única vez, pelo primeiro passo cujo fim em tempo real é maior ou igual ao seu carimbo, com 0, 1 ou vários passos no quadro

> **Epic**: Input e controlador do jogador
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rules 6 e 8; F5)
**Requirement**: `TR-input-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§4 e §5)
**ADR Decision Summary**: O Input System roda no modo dinâmico, por quadro; o Input grava bordas (`started`, `performed`, `canceled`) por callback num buffer próprio com `ctx.time`; a etapa 1 de cada `Tick` consome as bordas com tempo ≤ fim daquele passo (instante real interpolado pela fração do acumulador, inclusive sob lentidão), e cada borda é consumida uma vez só.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Verificação 5 do ADR-003: `ctx.time` atribui o aperto ao passo correto a 30, 60 e 144 fps. O buffer é C# puro (borda = ação, fase, carimbo `double`), testável em EditMode sem `InputTestFixture`; o adaptador fino dos callbacks é a única parte com Input System. `InputTestFixture` não entrega eventos em `-batchmode` (spike do ADR-013, item 6): o teste do adaptador roda no Editor com foco.

**Control Manifest Rules (this layer)**:
- Required: gameplay consome entrada pelo buffer de bordas do Input (1); nunca `wasPressedThisFrame`
- Forbidden: nunca pôr o buffer de pedidos do 5 no Input (este é o buffer de bordas, não o de pedidos) — ADR-009 Alternative 3
- Guardrail: zero alocação no passo (buffer pré-alocado); Input ≤ 0,1 ms por quadro (GDD 1 F5)

---

## Acceptance Criteria

*Do ADR-003 §5 (Verification 5) e GDD 1 regra 8, escopo desta story:*

- [x] O buffer de bordas, alimentado por callbacks com `ctx.time`, entrega a cada etapa 1 só as bordas com carimbo ≤ fim real daquele passo, cada borda uma única vez: num quadro sem passo nenhuma borda se perde (sai no passo seguinte), num quadro com 3 passos cada borda sai no passo que contém seu carimbo, e o mesmo roteiro de eventos dá a mesma atribuição de passo a 30, 60 e 144 fps

---

## Implementation Notes

*Do ADR-003 §4–5:*

- `InputEdgeBuffer` (C# puro): anel pré-alocado de `InputEdge { ActionIndex, Phase, double Time }`; `Consume(double stepEndRealTime, Span<InputEdge> out)` devolve as bordas até o limite e as remove; ordem de saída = ordem de carimbo.
- O instante real de fim de cada passo vem do `SimulationLoop` (épico `bootstrap`) pelo `SimTick`/relógio; esta story só recebe o valor. Se o contrato ainda não expõe esse instante, registrar e pedir ao dono do laço; não calcular por `Time.time`.
- `InputSystemEdgeAdapter`: inscreve `started`/`performed`/`canceled` das ações de gameplay e grava no buffer; desinscreve no `Dispose`.
- Transbordo do anel: descartar a mais velha e registrar diagnóstico (`IDiagnosticSink`); capacidade vinda de dados.
- Valores contínuos (movimento, órbita) não passam por aqui: são lidos com `ReadValue` no próprio passo (stories 005–009) ou acumulados para a câmera (story 017).
- Testes EditMode com roteiros de bordas em tempos fixos e sequências de passos sintéticas (fim real de cada passo dado), sem relógio real.

---

## Out of Scope

- Story 004: descarte das bordas `canceled` da desativação de mapa
- Story 010 e 011: transformar bordas em gestos e pedidos
- Story 017 e 018: bordas da câmera e da UI (buffers separados)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Edges/InputEdge.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Edges/InputEdgeBuffer.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Edges/InputSystemEdgeAdapter.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputEdgeBufferTests.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/InputSystemEdgeAdapterTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: cada borda consumida uma vez pelo passo cujo fim real ≥ carimbo
  - Núcleo (EditMode, CI em `-batchmode`): `InputEdgeBuffer` C# puro, bordas com carimbos fixos e fins de passo sintéticos; sem relógio real nem `InputTestFixture`
  - Given: bordas em t = 0.010, 0.020 e 0.040 e um quadro sem passo (nenhum `Consume`), depois um passo com fim 0.050
  - When: o passo consome
  - Then: as três saem nesse passo, em ordem de carimbo, e um segundo `Consume(0.050)` devolve vazio
  - Given: um quadro com 3 passos de fins 0.0167, 0.0333, 0.0500 e bordas em 0.005, 0.020, 0.045
  - Then: cada borda sai só no passo que contém seu carimbo (1º, 2º, 3º)
  - Given: o mesmo roteiro de carimbos reamostrado em quadros de 30, 60 e 144 fps (fins de passo iguais, quadros diferentes)
  - Then: a atribuição borda → índice do passo é idêntica nas três taxas
  - Edge cases: carimbo exatamente igual ao fim do passo sai nesse passo (≤); transbordo do anel descarta a mais velha e chama `IDiagnosticSink` uma vez; `Consume` aquecido não aloca (`Is.Not.AllocatingGCMemory()`)
  - Adaptador (PlayMode, Editor com foco, fora do CI batchmode): `InputSystemEdgeAdapter` com `InputTestFixture`, um aperto injetado grava uma borda com `ctx.time`; após `Dispose`, um novo aperto não grava nada
  - Dependência: o instante real de fim de passo vem do `SimulationLoop` (épico `bootstrap`); o teste do núcleo não depende dele

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputEdgeBufferTests.cs`: must exist and pass; `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/InputSystemEdgeAdapterTests.cs` (Editor com foco, não batchmode): must exist and pass

**Status**: [x] EditMode 510/510 — production/qa/evidence/sprint-007-editmode.xml

---

## Dependencies

- Depends on: `production/epics/input/story-001-asset-de-acoes-e-assembly-do-input.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`; laço de simulação em passo fixo do épico bootstrap (`production/epics/bootstrap/`)
- Unlocks: `production/epics/input/story-004-canceled-da-desativacao-descartado.md`, `production/epics/input/story-010-toque-sem-segurar-no-quadro-do-aperto.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: InputEdgeBufferTests: quadro sem passo não perde borda, 3 passos no quadro atribuem cada borda ao passo do carimbo, mesma atribuição a 30/60/144 fps; InputEdgeAdapterTests com InputTestFixture grava ctx.time e desinscreve no Dispose passing
**Test Evidence**: `production/qa/evidence/sprint-007-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 510/510.

## Calls beyond the design

- Capacidade do anel vem de input.ajustes (edgeCapacity 64, novo knob capacidade_bordas)
- Transbordo descarta a mais velha e reporta DiagnosticCode.InputEdgeOverflow=25
- Saída menor que as bordas elegíveis deixa o resto para o passo seguinte, sem perda
- EdgePhase próprio mantém o buffer sem dependência do Input System; ações de valor não são inscritas
- Unity.InputSystem.TestFramework adicionado ao asmdef de teste do Core e à matriz
