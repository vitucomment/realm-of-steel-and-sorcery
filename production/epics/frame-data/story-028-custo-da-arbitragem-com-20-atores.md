# Story 028: A etapa 2 de arbitragem com 20 atores custa no máximo 0,15 ms por passo em player de desenvolvimento, Mono e IL2CPP

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (regra 15, etapa 2)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (Verification Required 1; Performance Implications)
**ADR Decision Summary**: O custo da etapa 2 com 20 atores deve ser ≤ 0,15 ms em player de desenvolvimento, Mono e IL2CPP. O spike de 2026-12-25 deixou esta verificação **NÃO AVALIADA** ("fica para a primeira story do módulo", `production/qa/evidence/spike-adrs-2026-12-25.md`, bloco 6); por decisão do Igris (2026-12-25), ela pertence a este épico.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM (medição em player de desenvolvimento, dois backends)
**Engine Notes**: Player de desenvolvimento `-batchmode -nographics`, Mono e IL2CPP, 600 passos com 60 de aquecimento descartados (mesmo método do spike). `Unity.PerformanceTesting` só nos testes.

**Control Manifest Rules (this layer)**:
- Guardrail: arbitragem (etapa 2) ≤ 0,15 ms com 20 atores
- Guardrail: custos de simulação medidos só em player de desenvolvimento, Mono e IL2CPP

---

## Acceptance Criteria

*Do ADR-009, Verification Required 1:*

- [ ] Com 20 atores ativos e um roteiro que exercita a etapa 2 (pedido no buffer em todos, aceitação em Livre e por janela de cancelamento, e forçados em parte dos atores), a média e o p95 do custo da etapa 2 ficam ≤ 0,15 ms por passo nos players de desenvolvimento Mono e IL2CPP, com os números guardados em `production/qa/evidence/`

---

## Implementation Notes

*Do ADR-009 e do método do spike:*

- **Ordem de execução:** esta story roda logo depois da story 004, a primeira em que a arbitragem roda, para que um estouro apareça antes do resto do épico ser construído em cima. O roteiro usa o que existir nesse momento (Livre e buffer) e é **reexecutado** quando as stories 008 e 013 fecham (cancelamento e forçados); a story só fecha com a medição sobre a etapa 2 completa.
- Dublês leves para `IActionCommandSink` e relógio (sem `ActionPlayer`), para medir só a etapa 2.
- Cena de medição e script de build em `tools/` ou `Assets/Tests/Performance/`, sem entrar no build final.

---

## Out of Scope

- Story 029: zero alocação
- Custo da etapa 3 do 5 (lote): medido junto, relatado, mas sem orçamento próprio no ADR

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/FrameData/ArbitrationCostBenchmark.cs`
- `production/qa/evidence/frame-data-028-custo-arbitragem-mono.txt`
- `production/qa/evidence/frame-data-028-custo-arbitragem-il2cpp.txt`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: custo da etapa 2 com 20 atores (verificação 1 do ADR-009) — **DEFERRED** (exige players de desenvolvimento)
  - Given: cena de medição com 20 atores ativos, dublês leves de `IActionCommandSink` e relógio, roteiro cíclico com pedido no buffer em todos, aceitações em Livre e por janela de cancelamento, e forçados em pelo menos 5 atores por ciclo
  - When: 300 passos de aquecimento e depois 3600 passos medidos (60 s a 60 Hz), cronometrando só a etapa 2 com `Stopwatch` (ticks) por passo, em player de desenvolvimento Mono e em IL2CPP
  - Then: média ≤ 0,15 ms e p95 ≤ 0,15 ms em cada backend
  - Pass condition: CSV ou log com amostras, média, p95, máximo, backend, commit e máquina (CPU) guardado em `production/qa/evidence/`
  - Edge cases: a primeira medição (após a story 004) cobre Livre e buffer e fica registrada como parcial; a story só fecha com a reexecução após as stories 008 e 013 (cancelamento e forçados); um pico isolado acima do alvo com p95 dentro é registrado, não reprova; nenhum GC durante a janela medida (contagem de coletas igual antes e depois)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: saídas dos players de desenvolvimento Mono e IL2CPP em `production/qa/evidence/frame-data-028-custo-arbitragem-*.txt` (média, p95, máx)

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-004-fim-de-acao-volta-a-livre.md` (para a primeira medição); `production/epics/frame-data/story-008-aceitacao-por-janela-de-cancelamento.md` e `production/epics/frame-data/story-013-matriz-de-forcados.md` (para fechar)
- Unlocks: None
