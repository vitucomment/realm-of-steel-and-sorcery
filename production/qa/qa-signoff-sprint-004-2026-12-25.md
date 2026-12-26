## QA Sign-Off Report: Sprint 004
**Date**: 2026-12-25

Sprint de composição e carga. Oito stories de lógica com evidência em EditMode e duas de integração (bootstrap-010, bootstrap-014, atores-012 e bootstrap-012 com PlayMode). Regressão: suíte completa dos sprints 1 a 3. Implementação e revisão pelo Igris no Claude Code, em modo autônomo; não houve revisor independente neste sprint.

### Test Coverage Summary

| Story | Type | Auto Test | Manual QA | Result |
|---|---|---|---|---|
| bootstrap-008 | Logic | SingleStepDebugTests 9/9 | — | PASS |
| bootstrap-009 | Logic | TimeScaleWriteScanTests 2/2 | — | PASS |
| bootstrap-017 | Logic | PendingLoadSlotTests 5/5 | — | PASS |
| bootstrap-018 | Logic | QuitDuringLoadTests 6/6 | — | PASS |
| bootstrap-010 | Integration | ServiceRegistryTests 10/10; PlayMode ServiceInitOrderTests 2/2 | — | PASS |
| bootstrap-011 | Logic | RequiredServiceFailureTests 6/6 | — | PASS |
| bootstrap-012 | Integration | PlayMode PlayModeResetTests 2/2 | — | PASS |
| bootstrap-013 | Integration | PlayModeStartSceneTests 3/3 | Fumaça no Editor pendente | PASS WITH NOTES |
| bootstrap-014 | Integration | SceneTransitionerTests 4/4; PlayMode InitialSceneLoadTests 1/1 | — | PASS |
| atores-012 | Integration | ActorQueueSlotTests 4/4; PlayMode ActorRegistryPreStepTests 3/3 | — | PASS |

[EditMode](evidence/sprint-004-editmode.xml) 343/343 (49 casos novos) e [PlayMode](evidence/sprint-004-playmode.xml) 9/9, sem casos ignorados. Check-Assemblies OK com 15 asmdefs; avisos só para os módulos futuros do Core. A varredura de estáticos mutáveis do Bootstrap foi vista falhando com uma sonda temporária antes de ser aceita.

### Bugs Found

Nenhum bug aberto. Durante o sprint: referência ao config perdida na cena gerada (corrigida e protegida por teste PlayMode da cena real) e MonoBehaviour de teste num arquivo de outro nome (separado).

### Verdict: APPROVED WITH CONDITIONS

Condições: (1) fumaça manual da bootstrap-013 no Editor (abrir uma cena de conteúdo, apertar Play, ver Bootstrap + cena aditiva no Hierarchy) com captura em production/qa/evidence/; (2) o BootstrapConfig real usa SampleScene como "Arena" provisória até a arena existir.

### Next Step

Planejar o sprint 5. Candidatas: bootstrap-015, 016, 019, 020 (dependem da 014, agora pronta), bootstrap-024 (ponte do GameTime) e atores-013 (população inicial). Registrar passos de módulo na composição antes do primeiro sistema do Core.
