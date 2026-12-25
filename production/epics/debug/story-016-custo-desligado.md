# Story 016: Com console, painéis e sobreposições desligados, o Debug custa no máximo 0,01 ms por quadro

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 10, Formula F2, Acceptance Criterion 9 na primeira parte)
**Requirement**: `TR-debug-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5 Custo, Validation Criteria)
**ADR Decision Summary**: Com todos os painéis fechados, o único custo é a leitura do mapa de teclas de debug; o teste de desempenho do debug confirma ≤ 0,01 ms desligado.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `com.unity.test-framework.performance` 6.7.0 (`builtin`) só nos asmdefs de teste. Medir em player de desenvolvimento, Mono e IL2CPP (manifesto, Core Performance Guardrails: medição), não só no Editor.

**Control Manifest Rules (this layer)**:
- Required: zero alocação verificada com `Is.Not.AllocatingGCMemory()` depois de aquecer
- Forbidden: `GC.GetAllocatedBytesForCurrentThread()` para medir
- Guardrail: `custo_debug ≤ 0,01 ms` desligado

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (critério 9, primeira parte), escopo desta story:*

- [ ] Com console, painéis e sobreposições desligados, o custo por quadro do núcleo (leitura dos atalhos e despacho da máquina de estados) é ≤ 0,01 ms e não aloca, medido com `Unity.PerformanceTesting` num player de desenvolvimento em Mono e em IL2CPP

---

## Implementation Notes

*Do ADR-007 §5 e Validation Criteria:*

- Medir o `LateTick` do núcleo com a fonte de atalhos real quando a extensão do Input existir; até lá, com a fonte falsa (anotar no resultado qual foi usada).
- Aquecer antes de medir; mediana de N quadros, com o valor bruto guardado como evidência.
- A segunda parte do critério 9 (tudo ligado, 20 atores, ≤ 2,0 ms) fica para depois das extensões dos módulos (ver relatório); a story 012 já entrega a medição e o alerta.

---

## Out of Scope

- Story 012: medição com painéis ligados e alerta de teto
- Medição "tudo ligado com 20 atores" (depois das extensões)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/DevTools/DevToolsIdleCostTests.cs`
- `production/qa/evidence/debug-016-custo-desligado.md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: custo desligado ≤ 0,01 ms e sem alocação
  - Given: player de desenvolvimento (Mono e, em outra execução, IL2CPP) com o núcleo instalado, console, painéis e sobreposições fechados, fonte de atalhos anotada (falsa ou real)
  - When: `Measure.Method` sobre o `LateTick` do núcleo com aquecimento de 60 quadros e 600 amostras
  - Then: mediana ≤ 0,01 ms nos dois backends, e o GC alocado na janela medida é 0 bytes (`Measure.Custom` do alocador, ou `Is.Not.AllocatingGCMemory()` no Editor)
  - And: os valores brutos ficam em `production/qa/evidence/` com backend, fonte de atalhos e máquina
  - Edge cases: abrir e fechar o console uma vez antes de medir não deixa custo residual; a parte "tudo ligado, 20 atores, ≤ 2,0 ms" fica adiada (critério 9 parte 2). Requer player de desenvolvimento, não build completo do jogo: não é DEFERRED

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/DevTools/DevToolsIdleCostTests.cs`: must exist and pass, com os resultados Mono e IL2CPP em `production/qa/evidence/debug-016-custo-desligado.md`

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`, `production/epics/debug/story-012-medicao-de-custo-e-alerta-de-teto.md`
- Unlocks: None
