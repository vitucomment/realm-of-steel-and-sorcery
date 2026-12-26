## QA Sign-Off Report: Sprint 008
**Date**: 2026-12-26

Neste sprint os módulos do Core passam a ter comportamento:
- A ficha de atributos calcula a F1 com recálculo preguiçoso, multiplicador raro e remoção por fonte.
- O árbitro aceita o pedido em Livre, volta a Livre no fim natural da ação e lê os quadros do relógio.
- O lote de dano encerra no estágio 1 os acertos em alvo invencível.
- O Input calcula a intenção pela zona morta radial (F1) e pelo teclado (F4).
- O console ganha o comando `ajuda`.
- O catálogo recusa a reutilização de IDs aposentados.

São nove stories de lógica. A regressão rodou a suíte completa dos sprints 1 a 7. Eu (Igris, no Claude Code, em modo autônomo) implementei e revisei tudo; não houve revisor independente.

### Test Coverage Summary

| Story | Type | Auto Test | Manual QA | Result |
|---|---|---|---|---|
| catalogo-010 | Logic | ContentValidatorRetiredIdTests 6/6 | — | PASS |
| debug-003 | Logic | HelpCommandTests 4/4 + DevToolsInstallerTests | — | PASS |
| atributos-003 | Logic | AttributeSheetF1Tests 8/8 | — | PASS |
| atributos-004 | Logic | AttributeRareMultiplierTests 3/3 | — | PASS |
| frame-data-003 | Logic | ArbiterClockTests 5/5 | — | PASS |
| frame-data-004 | Logic | ArbiterFreeAcceptanceTests 6/6 | — | PASS |
| dano-003 | Logic | InvulnerableStageTests 4/4 | — | PASS |
| input-005 | Logic | StickIntentMathTests 6/6 | — | PASS |
| input-006 | Logic | KeyboardIntentMathTests 5/5 | — | PASS |

Resultados:
- [EditMode](evidence/sprint-008-editmode.xml): 557/557, com 47 casos novos.
- [PlayMode](evidence/sprint-008-playmode.xml): 18 aprovados e 1 inconclusivo. É o mesmo caso de áudio dos sprints anteriores.
- [Test-CheckAssemblies](evidence/sprint-008-check-assemblies-fixtures.txt): tudo passou.
- Check-Assemblies: OK, 25 asmdefs.

### Bugs Found

Nenhum bug aberto. Achados do sprint, todos corrigidos antes do fechamento:
- O tipo novo `MoveIntent` do Input colidia com o `MoveIntent` das Abstractions, que é a intenção no mundo depois da F2. Foi renomeado para `ScreenMoveIntent`.
- O plano do sprint saiu sem o campo `completed` nas entradas do yaml, e a ferramenta de fechamento recusou a primeira story. O campo foi acrescentado.

### Verdict: APPROVED WITH CONDITIONS

Condições:

1. **Árbitro:** só resolve pedidos com ação específica. Ainda não existe o mapa categoria → ação de entrada, que é conteúdo do Ataque e da Defesa.
2. **Passos novos:** `ArbitrationStep` e `FrameClockStep` existem, mas nada os registra na composição. O registro de passos de módulo continua pendente. A ordem dentro da etapa 3 vem dos dados da composição.
3. **Lote de dano:** ainda não escreve vida. "A vida não muda" vale por construção até o estágio 6 real.
4. **Pendências de sprints anteriores:**
   - Fim real do passo no contrato do `SimulationLoop`.
   - Manifesto do catálogo nunca gerado pelo menu.
   - `GameTimeBridgeTests` no Editor com áudio.
   - Fumaça manual da bootstrap-013.

### Next Step

Planejar o sprint 9. Candidatos:
- Registro de passos de módulo na composição.
- Atributos 005 a 007: remover fonte, mesma fonte conta uma vez, limite.
- Frame data 005 e 006: invencibilidade quadro a quadro e avaliação por intervalo.
- Dano 004 e 005: flags e parry.
- Input 007 e 008: teclado vence analógico, direção no mundo pela F2.
- Bootstrap-023: mapas por estado, que destrava a input-004.
