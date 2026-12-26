## QA Sign-Off Report: Sprint 005
**Date**: 2026-12-26

Sprint dos caminhos de falha, tempo e encerramento do Bootstrap, mais a população inicial da arena. Seis stories de lógica com evidência em EditMode e duas de integração com PlayMode (atores-013, bootstrap-024). Regressão: suíte completa dos sprints 1 a 4. Implementação e revisão pelo Igris no Claude Code, em modo autônomo; não houve revisor independente neste sprint.

### Test Coverage Summary

| Story | Type | Auto Test | Manual QA | Result |
|---|---|---|---|---|
| bootstrap-015 | Logic | OptionalServiceFailureTests 5/5 | — | PASS |
| bootstrap-020 | Logic | UnknownSceneTests 6/6 | — | PASS |
| bootstrap-019 | Logic | ReadinessTimeoutTests 4/4 | — | PASS |
| bootstrap-016 | Logic | TransitionTimingTests 15/15 | — | PASS |
| bootstrap-021 | Logic | ShutdownTimeoutTests 5/5 | — | PASS |
| bootstrap-022 | Logic | DefeatContinueTests 10/10 | — | PASS |
| atores-013 | Integration | PlayMode ArenaSpawnerInitialPopulationTests 2/2 | — | PASS |
| bootstrap-024 | Integration | PlayMode GameTimeBridgeTests 7/7 + 1 inconclusivo | Tempo do áudio no Editor pendente | PASS WITH NOTES |

[EditMode](evidence/sprint-005-editmode.xml) 388/388 (45 casos novos) e [PlayMode](evidence/sprint-005-playmode.xml) 18 aprovados + 1 inconclusivo de 19 (10 casos novos), sem falhas nem casos ignorados. O inconclusivo é a checagem de tempo das fontes de áudio: no batchmode não há dispositivo de áudio e `AudioSource.time` não anda. Check-Assemblies OK com 15 asmdefs; avisos só para os módulos futuros do Core.

### Bugs Found

Nenhum bug aberto. Achados durante o sprint, todos corrigidos antes do fechamento:
- `ShutdownSequence` começava os ouvintes um quadro depois de um Encerrar vindo da Inicialização (o teste da Inicialização falhou antes da correção).
- Soma de quadros em `UiTime` (30 × 1/60 ≠ 0,5) acendia a tela de carregamento no limiar inclusivo; prazos e limiar passaram a tolerar 1 µs.
- A tela de carregamento só era pedida depois do limiar, o que impedia ficar visível nele; agora é pedida no limiar se a carga ainda corre.

### Verdict: APPROVED WITH CONDITIONS

Condições: (1) bootstrap-024 sem adaptador real de `VisualEffect`: o projeto não tem URP nem o pacote do VFX Graph; o bridge escreve em `IPlayRateTarget` e o épico de VFX implementa sobre `playRate` quando o pacote entrar (instalar pede confirmação de Victor); (2) rodar `GameTimeBridgeTests` no Editor com áudio para fechar o caso inconclusivo; (3) seguem do sprint 4: fumaça manual da bootstrap-013 e SampleScene como Arena provisória.

### Next Step

Planejar o sprint 6. Antes do primeiro sistema do Core: registro de passos de módulo na composição (hoje o laço nasce só com `PhysicsSyncStep`) e `ArenaDefinition` produzindo `ArenaData`. Restam do épico bootstrap 023 e 025–032; atores 014 e 015 (pool e bind) dependem da 013, agora pronta.
