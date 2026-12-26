## QA Sign-Off Report: Sprint 007
**Date**: 2026-12-26

O sprint passa do esqueleto ao comportamento. O validador do catálogo agora confere o formato dos IDs e as referências. Os atributos ganham catálogo denso com arquétipos e classe do jogador. A arbitragem tem estado por slot e o dano resolve o lote em ordem total determinística. O console de dev tem registro, parser e histórico. O Input lê ajustes e a tabela do guerreiro do catálogo, e as bordas são consumidas por passo. São sete stories de lógica e uma de dados (input-002, com smoke). A regressão rodou a suíte completa dos sprints 1 a 6. Implementação e revisão foram feitas pelo Igris no Claude Code, em modo autônomo, sem revisor independente.

### Test Coverage Summary

| Story | Type | Auto Test | Manual QA | Result |
|---|---|---|---|---|
| catalogo-009 | Logic | ContentValidatorIdFormatTests 16/16 | — | PASS |
| catalogo-011 | Logic | ContentValidatorReferenceTests 8/8 | — | PASS |
| atributos-002 | Logic | AttributeCatalogTests 10/10 | — | PASS |
| frame-data-002 | Logic | ArbiterLifecycleTests 7/7 | — | PASS |
| dano-002 | Logic | HitOrderTests 6/6 | — | PASS |
| debug-002 | Logic | CommandRegistryTests 9/9 + DevToolsInstallerTests 5/5 | Console sem UI ainda | PASS |
| input-002 | Config/Data | InputDefinitionTests 6/6 | [smoke-2026-12-26.md](smoke-2026-12-26.md) | PASS |
| input-003 | Logic | InputEdgeBufferTests 9/9 + InputEdgeAdapterTests 2/2 (InputTestFixture) | — | PASS |

Resultados:
- [EditMode](evidence/sprint-007-editmode.xml): 510/510, com 73 casos novos.
- [PlayMode](evidence/sprint-007-playmode.xml): 18 aprovados e 1 inconclusivo, o mesmo caso de áudio de antes, sem dispositivo no batchmode.
- [Test-CheckAssemblies](evidence/sprint-007-check-assemblies-fixtures.txt): tudo passou.
- Check-Assemblies: OK com 25 asmdefs. Os dois novos são `Realm.Core.Attributes.Authoring` e `Realm.Core.Input.Authoring`.

### Bugs Found

Nenhum bug aberto. Achados do sprint, todos corrigidos antes do fechamento:
- A checagem de campos estáticos dos atributos pegava o cache de lambdas do compilador (`<>c`). Tipos gerados pelo compilador agora ficam de fora.
- O `DevToolsInstaller` passou a resolver `IDiagnosticSink`. Os testes que montavam o escopo sem ele quebraram e agora registram o sink.

### Verdict: APPROVED WITH CONDITIONS

Condições:
1. Os primeiros assets reais de definição (`input.ajustes`, `controle.guerreiro`) foram escritos à mão em YAML. O manifesto do catálogo ainda não foi gerado pelo menu, então a composição ainda não instala `InputDefinitions`. Isso entra com o registro de passos de módulo.
2. O buffer recebe o fim real de cada passo como valor, mas o `SimulationLoop` ainda não expõe esse instante no contrato. O pedido fica com o dono do laço, no épico bootstrap.
3. A disputa LB+X (Slot1) com X (Fraco) no Controle continua aberta. O buffer grava as duas bordas, e quem decide é a story de gestos (input-010/011).
4. Seguem pendentes dos sprints anteriores:
   - `AttributeService` sem comportamento (atributos-003).
   - `GameTimeBridgeTests` no Editor com áudio.
   - Fumaça manual da bootstrap-013.

### Next Step

Planejar o sprint 8. Candidatos:
- atributos-003: comportamento da ficha.
- Leitura e validação das fichas de frame data.
- Contrato do fim real do passo no `SimulationLoop`.
- Gestos do Input (010/011).
- Registro de passos de módulo na composição, instalando `InputDefinitions` a partir do catálogo.
