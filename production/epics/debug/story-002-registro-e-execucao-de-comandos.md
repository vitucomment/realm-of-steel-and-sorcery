# Story 002: `AddCommand` registra um comando e o console executa a linha com os argumentos; nome repetido é recusado e nome desconhecido responde "comando desconhecido"

> **Epic**: Debug e balanceamento
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 3; lente do tools-programmer: comandos registrados com ajuda automática)
**Requirement**: `TR-debug-???` (nenhum TR do registro cobre o registro de comandos do console; o mais próximo é TR-debug-004, que fala de painéis)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5, Key Interfaces)
**ADR Decision Summary**: O núcleo `Realm.Foundation.DevTools` mantém o registro de painéis e comandos (`IDevRegistry.AddPanel`, `AddCommand(name, help, handler)`); cada extensão registra os seus comandos, que escrevem só pelos canais públicos do dono.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; nada pós-corte. O parser roda no `LateUpdate`, fora da simulação, e só quando há linha enviada.

**Control Manifest Rules (this layer)**:
- Required: serviço C# puro injetado por construtor, testável em EditMode
- Forbidden: estado estático; reflexão no boot para descobrir comandos (IL2CPP)
- Guardrail: custo zero com o console fechado

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (regra 3) e ADR-007 Key Interfaces, escopo desta story:*

- [x] `IDevRegistry.AddCommand(nome, ajuda, handler)` registra um comando; executar a linha `nome a b` chama o handler uma vez com os argumentos `[a, b]` e a resposta vai ao histórico do console; um nome repetido é recusado com diagnóstico e o primeiro registro continua valendo; uma linha com nome desconhecido responde "comando desconhecido: <nome>" sem chamar nenhum handler

---

## Implementation Notes

*Do ADR-007 §5 e da regra 3 do GDD 56:*

- `DevCommandHandler` recebe os argumentos já separados (espaços; aspas agrupam um argumento) e devolve um resultado com texto e severidade (ok, aviso, erro). O núcleo nunca interpreta os argumentos de uma extensão.
- Nomes de comando em minúsculas, comparados sem diferença de caixa; o nome é a primeira palavra da linha.
- As extensões obtêm o `IDevRegistry` pelo `IDevScope` em `Install` (publicado pelo núcleo, story 001; ADR-007 §5, emenda 2026-12-25).
- O registro é por chamada (`AddCommand`), como no ADR-007. A lente do GDD fala em "registrados por atributo": não usar descoberta por atributo/reflexão (ver contradição no relatório do épico).
- Uma exceção dentro do handler vira resposta de erro no histórico, com o nome do comando; o console continua vivo.
- O histórico guarda as linhas e as respostas num buffer circular de tamanho de dados (padrão 200), alocado uma vez.
- Os comandos do MVP que dependem de outros sistemas (`criar`, `remover`, `dar`, `deus`, `imortal`, `mod`, `ir`, `ia`, `recarregar_arena`) são registrados pelas extensões dos épicos donos, não aqui.

---

## Out of Scope

- Story 003: `ajuda`
- Story 013: marca "depende de Jogando" e a resposta "indisponível neste estado"
- Story 018: a interface do console (entrada, histórico visível, Tab)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Console/DevCommandHandler.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Console/CommandRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Console/CommandLineParser.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Console/ConsoleHistory.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/CommandRegistryTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: registro, execução, nome repetido e nome desconhecido
  - Given: `AddCommand("eco", "ajuda", spy)` num registro novo
  - When: a linha `eco a b` é executada
  - Then: o spy é chamado exatamente 1 vez com `["a", "b"]` e a linha e a resposta entram no histórico, nessa ordem
  - Given: um segundo `AddCommand("eco", ..., spy2)`
  - Then: o registro é recusado com diagnóstico; `eco x` chama só o spy original
  - Given: a linha `zzz 1`
  - Then: a resposta é "comando desconhecido: zzz" e nenhum handler é chamado
  - Edge cases: `ECO a` chama o mesmo comando (sem diferença de caixa); `eco "a b" c` passa `["a b", "c"]`; linha vazia ou só espaços não chama nada; handler que lança exceção vira resposta de erro com o nome do comando e a linha seguinte ainda executa; com 201 entradas o histórico guarda as 200 mais recentes sem realocar

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/DevTools/CommandRegistryTests.cs`: must exist and pass

**Status**: [x] EditMode 493/493 — production/qa/evidence/sprint-007-editmode.xml

---

## Dependencies

- Depends on: `production/epics/debug/story-001-assembly-nucleo-devtools.md`
- Unlocks: `production/epics/debug/story-003-comando-ajuda.md`, `production/epics/debug/story-008-comando-tempo.md`, `production/epics/debug/story-009-recarregar-valido.md`, `production/epics/debug/story-010-log-de-diagnosticos.md`, `production/epics/debug/story-013-comandos-indisponiveis-fora-de-jogando.md`, `production/epics/debug/story-017-build-final-sem-debug.md`, `production/epics/debug/story-018-interface-do-console.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-007-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 493/493.

## Calls beyond the design

- Nome repetido deixa de lançar (comportamento da debug-001) e passa a ser recusado com DiagnosticCode.DevCommandRejected (23); o teste da debug-001 foi atualizado
- DevRegistry recebe o IDiagnosticSink do escopo de dev (registrado pelo BootstrapInstaller); os testes do instalador registram um no runtime
- Execução num DevConsole (Console/DevConsole.cs) em vez de um CommandRegistry separado: o registro continua sendo o DevRegistry da debug-001
- Nomes guardados em minúsculas; o handler recebe uma cópia dos argumentos
