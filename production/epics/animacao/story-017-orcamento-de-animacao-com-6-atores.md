# Story 017: Arena do MVP com 6 atores visíveis custa em média até 2,0 ms de animação por quadro

> **Epic**: Controlador de animação (ActionPlayer)
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/controlador-de-animacao.md` (regra 13; F6; Tuning Knobs `teto_animacao`; critério 17)
**Requirement**: `TR-animacao-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual
**ADR Decision Summary**: Pose (`Evaluate`) por ator visível ≤ 0,15 ms com IK de pés; fatia de 2,0 ms por quadro (~0,9 ms com 6 atores); atores fora da tela só pagam tempo, eventos e root motion.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Verification Required (3) do ADR-002: custo de `Evaluate` por ator ≤ 0,15 ms com IK de pés, no Profiler da RTX 4050 Laptop. Medir em player de desenvolvimento (não no Editor), com `ProfilerMarker` próprios em `Tick` e `Pose`.

**Control Manifest Rules (this layer)**:
- Guardrail: Pose (`Evaluate`) por ator visível ≤ 0,15 ms com IK; fatia de 2,0 ms por quadro
- Guardrail: memória da animação — um grafo por ator (dezenas de KB); trilha de raiz ~12 bytes por amostra a 60 Hz
- Global: orçamentos de desempenho da seção Performance Budgets do manifesto

---

## Acceptance Criteria

*Do GDD `design/gdd/controlador-de-animacao.md`, critério 17:*

- [ ] (F6) **GIVEN** a arena do MVP com 6 atores visíveis na RTX 4050 Laptop, **WHEN** medido no Profiler por 60 s de luta, **THEN** o custo médio da animação ≤ 2.0 ms por quadro (meta 0.9 ms).

---

## Implementation Notes

*Do ADR-002 (Performance Implications) e do GDD, F6:*

- `ProfilerMarker` `Realm.Animation.Tick` e `Realm.Animation.Pose`; o custo da animação = soma dos dois por quadro.
- **A arena do MVP e a luta real ainda não existem** (dependem de Frame data, Ataque, IA e da arena). Até lá, a medição roda na cena de bancada `AnimationBench.unity`: 6 atores Humanoid visíveis com IK de pés ligado, trocando ações de golpe, esquiva e locomoção em ciclo por 60 s, mais 4 ocultos para medir `c_oculto`. O fechamento definitivo da story re-mede na arena quando ela existir (ver relatório).
- Registro do resultado (média, p95, `c_visivel`, `c_oculto`) em `production/qa/evidence/animacao-orcamento-[data].md`, com a captura do Profiler.
- Se a média passar da meta de 0,9 ms, o relatório indica a alavanca do GDD (IK dos distantes, número de atores) sem mudar o teto.

---

## Out of Scope

- Otimização do IK de pés além de ligar/desligar por peso
- Lutas em grupo do Vertical Slice (12 visíveis)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Animation/AnimationProfilerMarkers.cs`
- `realm-of-steel-and-sorcery/Assets/Scenes/Bench/AnimationBench.unity`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/AnimationBudgetTests.cs`
- `production/qa/evidence/animacao-orcamento-[data].md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: orçamento de animação com 6 atores (F6)
  - Given: build de desenvolvimento na RTX 4050 Laptop, cena `AnimationBench.unity` com 6 atores Humanoid visíveis com IK de pés e 4 ocultos, trocando golpe, esquiva e locomoção
  - When: `ProfilerRecorder` soma `Realm.Animation.Tick` e `Realm.Animation.Pose` por quadro durante 60 s, depois de 5 s de aquecimento
  - Then: média ≤ 2.0 ms (meta 0.9 ms); relatório em `production/qa/evidence/animacao-orcamento-[data].md` com média, p95, c_visivel, c_oculto e a captura do Profiler
  - Edge cases: média acima de 0.9 ms → o relatório aponta a alavanca do GDD sem mudar o teto. **DEFERRED**: a re-medição na arena do MVP fecha a story quando a arena existir

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Animation/AnimationBudgetTests.cs` (mede com `ProfilerRecorder` e falha acima do teto) e o registro em `production/qa/evidence/` com a captura do Profiler na RTX 4050 Laptop

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/animacao/story-009-ordem-no-meio-da-mistura-sem-salto.md`, `production/epics/animacao/story-014-evento-fora-da-tela-no-mesmo-quadro.md`
- Unlocks: nenhuma story deste épico
