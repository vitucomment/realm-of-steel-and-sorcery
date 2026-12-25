## QA Sign-Off Report: Sprint 001 — Esqueleto do ADR-007
**Date**: 2026-12-25

Confirmo a estratégia do [plano de QA](qa-plan-sprint-001-2026-12-25.md) para Windows e Unity 6000.7.1f1. As 16 stories têm evidência de execução. A avaliação cobre os critérios e casos previstos para 15 stories de lógica e uma de integração. Não há cena nem alteração visível ao jogador neste sprint.

### Test Coverage Summary

| Story | Type | Auto Test | Manual QA | Result |
|---|---|---|---|---|
| estrutura-001 | Logic | SharedAssemblyTests 13/13 | — | PASS |
| estrutura-002 | Logic | AbstractionsAssemblyTests 36/36 | — | PASS |
| estrutura-003 | Logic | StepEventChannelTests 21/21 | — | PASS |
| estrutura-004 | Logic | MergingStepEventChannelTests 16/16 | — | PASS |
| estrutura-005 | Logic | StepEventChannelOverflowTests 12/12 | — | PASS |
| estrutura-006 | Logic | StepEventSubscriptionTests 18/18 | — | PASS |
| estrutura-007 | Logic | 14 cenários de CI e 12 asmdefs | Evidência e workflow conferidos | PASS |
| estrutura-008 | Integration | CLI, 4/4 assemblies de EditMode | XML e conferência dos contratos registrados na story | PASS |
| estrutura-009 | Logic | ModuleTemplateTests 34/34 | — | PASS |
| atores-001 | Logic | ActorRegistrySlotTests, reservas | — | PASS |
| atores-002 | Logic | ActorRegistrySlotTests, reuso e geração | — | PASS |
| atores-003 | Logic | ActorRegistryActiveSlotsTests 2/2 | — | PASS |
| atores-004 | Logic | ActorRegistryQueueTests 8/8 | — | PASS |
| atores-005 | Logic | ActorRegistrySpawnResultTests, entrega aos sinks | — | PASS |
| atores-006 | Logic | ActorRegistrySpawnResultTests, recusas | — | PASS |
| catalogo-001 | Logic | ContentCatalogLookupTests 5/5, AC 7 | — | PASS |

O [EditMode](evidence/sprint-001-editmode.xml) terminou com 191/191, zero falhas e zero ignorados. As duas suítes compartilhadas de atores contam uma vez cada, com 15/15 em slots e 7/7 em resultados. O [PlayMode](evidence/sprint-001-playmode.xml) passou 1/1 em infraestrutura.

O [smoke](smoke-2026-12-25.md) registrou **PASS WITH WARNINGS**. A compilação terminou sem erros de C#. Os avisos do verificador apontam módulos futuros sem asmdef (FrameData, Defense, Damage, Posture e Attributes). Nenhum deles integra a entrega atual. A [evidência de CI](evidence/estrutura-007-evidence.md) registra as falhas esperadas das sete regras e o caso limpo. O [workflow](../../.github/workflows/tests.yml) inclui os dois scripts. Os resultados locais constam no smoke, sem atestar execução remota.

### Bugs Found

Nenhum bug aberto registrado no escopo. As cinco falhas intermediárias da suíte de slots passaram após a atualização do sink de teste.

### Verdict: APPROVED

Todas as stories passaram, sem impedimentos de QA para a revisão do sprint. A cobertura de linhas, o desempenho no hardware alvo, o fluxo de menu e a persistência ficam fora deste parecer. O teste de consulta sem alocação não mede latência.

### Next Step

Levar o sprint à revisão. Em atores-007, verificar a ordem das liberações, a chamada de OnSpawned antes de OnSpawnResolved e a ausência de chamadas aos participantes em recusas. Conferir os avisos da matriz quando cada módulo futuro ganhar seu asmdef.
