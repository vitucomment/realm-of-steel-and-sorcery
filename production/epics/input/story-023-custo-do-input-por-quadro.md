# Story 023: Em 1000 quadros com eventos injetados, o custo médio do Input é no máximo 0.1 ms por quadro, sem alocação

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (F5; Acceptance Criterion 16)
**Requirement**: `TR-input-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§4–5), com a regra de medição do manifesto (ADRs 008, 009, 001)
**ADR Decision Summary**: O Input roda na etapa 1 de cada passo e nos callbacks do Input System; custos de simulação são medidos só em player de desenvolvimento (Mono e IL2CPP), e alocação com `Is.Not.AllocatingGCMemory()` depois de aquecer.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `Unity.PerformanceTesting` só em asmdef de teste (matriz). O custo inclui callbacks (adaptador), etapa 1 (reconhecedores, montagem do `InputStepSnapshot` e chamada a `IMoveIntentSink.SetIntent`, roteamento), `CameraInputSource`, `UiCommandSource` e `RumbleService`. Eventos injetados por `InputTestFixture` não chegam em batchmode: medir no player de desenvolvimento ou no Editor com foco, e a cifra que vale é a do player.

**Control Manifest Rules (this layer)**:
- Required: medição em player de desenvolvimento, Mono e IL2CPP; alocação depois de aquecer
- Forbidden: LINQ ou closures no passo (ADR-009)
- Guardrail: Input ≤ 0,1 ms por quadro (GDD 1 F5); zero alocação por passo

---

## Acceptance Criteria

*Do GDD 1, critério 16 (F5), escopo desta story:*

- [ ] **GIVEN** 1000 quadros a 60 fps com um roteiro fixo de eventos injetados (movimento contínuo, toques, Defesa segurada, trocas de esquema, órbita), **THEN** o custo médio do Input é ≤ 0,1 ms por quadro no player de desenvolvimento (Mono e IL2CPP), e a etapa 1 aquecida não aloca (`Is.Not.AllocatingGCMemory()`)

---

## Implementation Notes

*Do GDD 1 (F5) e manifesto (Performance Guardrails):*

- Teste de desempenho com marcadores de profiler próprios em volta do adaptador e da etapa 1 (`ProfilerMarker` do módulo), coletados por `Measure.ProfilerMarkers`.
- O roteiro de eventos é uma fixture constante (sem aleatoriedade).
- Registrar o resultado (média, p95, máximo, Mono e IL2CPP) em `production/qa/evidence/`.
- Se passar do teto, o relatório aponta o bloco mais caro; não se relaxa a meta sem emenda.

---

## Out of Scope

- Orçamento da simulação inteira (spike de arquitetura)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/InputProfilerMarkers.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/InputPerformanceTests.cs`
- `production/qa/evidence/` (resultado da medição)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: custo médio ≤ 0,1 ms por quadro e etapa 1 sem alocação
  - DEFERRED: a cifra que vale exige player de desenvolvimento (Mono e IL2CPP); não bloqueia a entrada no sprint, bloqueia o fechamento
  - Given: fixture constante de roteiro de 1000 quadros a 60 fps (movimento contínuo, toques, Defesa segurada, trocas de esquema, órbita), sem aleatoriedade
  - When: `InputPerformanceTests` roda no player de desenvolvimento com `Measure.ProfilerMarkers` nos marcadores do adaptador e da etapa 1
  - Then: média ≤ 0,1 ms por quadro em Mono e em IL2CPP; média, p95 e máximo retidos em `production/qa/evidence/`
  - Given: etapa 1 aquecida (EditMode, CI)
  - Then: `Is.Not.AllocatingGCMemory()`
  - Edge cases: resultado acima do teto aponta o bloco mais caro e a story não fecha; rodada no Editor com foco vale só como indicação

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/InputPerformanceTests.cs`: must exist and pass no player de desenvolvimento; números retidos em `production/qa/evidence/`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-009-instantaneo-de-entrada-e-correndo.md`, `production/epics/input/story-012-ordem-por-carimbo-e-desempate.md`, `production/epics/input/story-017-camera-input-source.md`, `production/epics/input/story-018-ui-command-source.md`, `production/epics/input/story-020-vibracao-escrita-so-na-mudanca.md`, `production/epics/estrutura/story-008-asmdefs-de-teste-e-execucao-cli.md`
- Unlocks: None
