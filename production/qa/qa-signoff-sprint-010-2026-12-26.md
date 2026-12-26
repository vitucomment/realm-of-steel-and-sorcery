## QA Sign-Off Report: Sprint 010
**Date**: 2026-12-26

Este sprint é o primeiro trecho do caminho mínimo do M1:
- **Animação:** relógio de ação (t_acao, quadro_ref) e eventos de quadro que nunca pulam, inclusive em loop.
- **Locomoção:** aceleração, parada e inversão (F2) e giro livre de 180° em 0,25 s (F3).
- **Input:** instantâneo de entrada único por passo, e toque entregue no quadro do aperto.
- **Atributos:** escrita de recurso limitada a 0..máximo, com "zerou" só na transição.
- **Dano:** estágio 3 com a F1 do dano base.

As oito stories são de lógica. A regressão rodou a suíte completa dos sprints 1 a 9. Implementação e revisão foram minhas (Igris, no Claude Code, em modo autônomo), sem revisor independente.

### Test Coverage Summary

| Story | Type | Auto Test | Manual QA | Result |
|---|---|---|---|---|
| animacao-001 | Logic | ActionPlayerCoreTimeTests 12/12 | — | PASS |
| animacao-002 | Logic | FrameEventCursorTests 11/11 | — | PASS |
| locomocao-006 | Logic | AccelerationTests 8/8 | — | PASS |
| locomocao-007 | Logic | FreeTurnTests 6/6 | — | PASS |
| input-009 | Logic | InputSnapshotBuilderTests 10/10 | Fonte concreta e registro na composição pendentes | PASS WITH NOTES |
| input-010 | Logic | TapGestureTests 9/9 | Registro do roteador na composição pendente | PASS WITH NOTES |
| atributos-013 | Logic | ResourceAlterTests 9/9 | — | PASS |
| dano-008 | Logic | DamageFormulaTests 12/12 | — | PASS |

Resultados:
- [EditMode](evidence/sprint-010-editmode.xml): 684/684, com 77 casos novos.
- [PlayMode](evidence/sprint-010-playmode.xml): 18 aprovados e 1 inconclusivo, o mesmo caso de áudio em batchmode.
- [Test-CheckAssemblies](evidence/sprint-010-check-assemblies-fixtures.txt): tudo passou. Check-Assemblies: OK com 27 asmdefs; entraram `Realm.Foundation.Animation` e `Realm.Core.Locomotion`.

### Verdict: APPROVED WITH CONDITIONS

Condições:
1. **atributos-010 antes do trecho 5 do M1.** O `DamageStage` lê a resistência por `GetDamageTakenMultiplier`, que no `AttributeService` real ainda lança "pendente atributos-010". Nos testes, as entradas falsas cobrem isso; na arena, o primeiro acerto lançaria exceção.
2. **Composição (trecho 6).** O `InputSimulationStep`, a fonte concreta sobre `RealmInputActions` e o `GestureRequestRouter` ainda não estão registrados na composição. Nada disso aparece na tela ainda; não houve screenshot porque nenhuma story mudou algo visível ao jogador.
3. **GDD 1, regra 8, desalinhado do ADR-009** quanto ao formato do pedido (relatado na input-010). Alinhar o GDD.
4. Herdadas do sprint 9 e ainda abertas: teste manual rápido no Editor da bootstrap-013 e da bootstrap-023, e GameTimeBridgeTests com áudio.
