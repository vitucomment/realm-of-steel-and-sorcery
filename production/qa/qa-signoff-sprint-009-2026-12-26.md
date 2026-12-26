## QA Sign-Off Report: Sprint 009
**Date**: 2026-12-26

Este sprint fecha as regras básicas dos módulos do Core:
- **Atributos:** remoção por fonte conferida, fonte única por tupla e limite com a marca `AtLimit`.
- **Frame data:** invencibilidade quadro a quadro e janelas avaliadas por intervalo na queda de quadros.
- **Lote de dano:** as flags `imbloqueavel` e `sem_defesa` pulam estágios.
- **Input:** o teclado vence o analógico sem somar, e a direção no mundo sai pela F2.
- **Bootstrap:** liga os mapas de ação por estado, pausa e tela, a partir de dados.

Foram oito stories de lógica e uma de integração (bootstrap-023). A regressão rodou a suíte completa dos sprints 1 a 8. Implementação e revisão foram minhas (Igris, no Claude Code, em modo autônomo), sem revisor independente.

### Test Coverage Summary

| Story | Type | Auto Test | Manual QA | Result |
|---|---|---|---|---|
| atributos-005 | Logic | AttributeSourceRulesTests (remoção, 10.000 ciclos) | — | PASS |
| atributos-006 | Logic | AttributeSourceRulesTests (tupla única, capacidade) | — | PASS |
| atributos-007 | Logic | AttributeLimitTests 5/5 | — | PASS |
| frame-data-005 | Logic | ArbiterWindowTests (quadro a quadro) | — | PASS |
| frame-data-006 | Logic | ArbiterWindowTests (intervalo, ponto congelado, tabela) | — | PASS |
| dano-004 | Logic | StageSkipFlagsTests 4/4 | — | PASS |
| input-007 | Logic | MovementSelectionAndWorldTests (seleção) | — | PASS |
| input-008 | Logic | MovementSelectionAndWorldTests (F2) | — | PASS |
| bootstrap-023 | Integration | InputMapControllerTests 10/10 + InputMapSwitchTests 4/4 | Fiação na composição pendente | PASS WITH NOTES |

Resultados:
- [EditMode](evidence/sprint-009-editmode.xml): 607/607, com 50 casos novos.
- [PlayMode](evidence/sprint-009-playmode.xml): 18 aprovados e 1 inconclusivo, o mesmo caso de áudio de sempre.
- [Test-CheckAssemblies](evidence/sprint-009-check-assemblies-fixtures.txt): tudo passou.
- Check-Assemblies: OK, com 25 asmdefs.

### Bugs Found

Nenhum bug aberto. Achados durante o sprint, todos corrigidos antes do fechamento:
- Com a fonte única por tupla, o teste antigo de lista cheia (atributos-003) passou a substituir em vez de somar. Ele agora usa fontes distintas.
- O enum `InputMaps` nasceu no mesmo arquivo do contrato e violou a regra "um tipo público por arquivo" das Abstractions. Foi separado em arquivo próprio.

### Verdict: APPROVED WITH CONDITIONS

Condições:
1. Ainda não há instalador do Input publicando o `IInputMapSwitch`, e o `InputMapController.Sync` não é chamado por quadro. Isso entra no registro de passos de módulo, que é a mesma pendência dos passos do árbitro e do relógio.
2. A bootstrap-023 foi verificada em EditMode, ligando e desligando os mapas de um asset em memória e conferindo `enabled`. O PlayMode com `InputTestFixture` no Editor, que a story pede, fica para a fumaça manual, porque o caso não envolve evento de dispositivo.
3. O yaw do ponto de nascimento, usado antes da primeira publicação da câmera, fica para a input-009.
4. Continuam abertas as condições dos sprints anteriores:
   - o mapa categoria → ação de entrada;
   - a escrita de vida no lote;
   - o fim real do passo no `SimulationLoop`;
   - o manifesto do catálogo;
   - os `GameTimeBridgeTests` com áudio;
   - a fumaça da bootstrap-013.

### Next Step

Planejar o sprint 10 com o registro de passos de módulo na composição como prioridade, porque ele liga tudo que ficou solto nos sprints 7 a 9. Também entram a input-004 (agora destravada), a input-009 (montagem do `MoveIntent`) e a escrita de recursos (atributos-013), que destrava a dano-005.
