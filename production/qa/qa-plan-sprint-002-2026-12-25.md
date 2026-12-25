# Plano de QA · Sprint 2 · 2026-12-25

Unity 6000.7.1f1. Dez stories Logic, testes EditMode. Entrada com a base do sprint 1 aprovada. O mínimo de regressão é a suíte anterior de 191 casos e a infraestrutura PlayMode.

## Casos por story

### atores-007

- Conferir OnSpawned antes de OnSpawnResolved e nenhuma chamada de OnSpawned para recusa, inclusive por lotação (casos da 005 e 006).

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryLifecycleTests.cs`: must exist and pass

Com participantes registrados na ordem A, B, C, cada nascimento aplicado chama `OnSpawned(actor, kind, archetype)` em A, B, C, e cada liberação aplicada chama `OnReleased(actor)` em C, B, A, com o `ActorId` correto; `OnReleased` roda com o ator ainda vivo e o slot só fica livre depois do último participante; duas liberações na mesma aplicação chamam os participantes na ordem em que foram pedidas

- Given: participantes falsos A, B, C registrados nessa ordem, anotando (participante, evento, actor, kind, archetype, `IsAlive(actor)`) num array pré-alocado
- When: um nascimento Enemy com arquétipo H é aplicado
- Then: log = A, B, C com `OnSpawned(id, Enemy, H)` e o mesmo `ActorId`
- When: a liberação desse ator é aplicada
- Then: log = C, B, A com `OnReleased(id)`; `IsAlive(id)` era `true` em todas as três chamadas e é `false` depois do `ApplyPending()`
- Given: inimigos `x` (slot 4) e `y` (slot 2) vivos
- When: `RequestRelease(x)` e depois `RequestRelease(y)` na mesma aplicação
- Then: log = C, B, A para `x` e só depois C, B, A para `y` (ordem do pedido, não do slot); repetir com a ordem invertida inverte o log
- Edge cases: liberação e nascimento na mesma aplicação → todos os `OnReleased` antes de qualquer `OnSpawned`; participante que pede nascimento dentro de `OnSpawned` só é atendido na aplicação seguinte; registro de participante depois da primeira aplicação → diagnóstico

### atores-008

- GetKind de ID inválido retorna ActorKind.None = -1, preservando os quatro valores existentes. Substitui a exceção provisória testada em atores-001.

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryIsAliveTests.cs`: must exist and pass

`IsAlive` devolve `false` para um `ActorId` cujo slot foi liberado e reocupado (geração antiga), para um slot livre, para `ActorId.None`, para `default(ActorId)` e para um slot fora de `[0, max_atores)`, e `true` só para o par (slot, geração) corrente de um slot ocupado

- Given: registro com `max_atores = 8`, inimigo `a` no slot 2; `a` liberado e o slot 2 reocupado por `b`
- Then: `IsAlive(a) == false`, `IsAlive(b) == true`
- Then: `false` para um slot livre (ex.: `FromSlot(5)` sem ocupante e um `ActorId(5, 1)` montado à mão), `ActorId.None`, `default(ActorId)`, `ActorId(-3, 1)`, `ActorId(8, 1)` e `ActorId(int.MaxValue, 1)`
- Edge cases: nenhuma dessas chamadas lança exceção; `ActorId(2, b.Generation + 1)` (geração futura) dá `false`; `GetKind(a)` devolve o valor neutro documentado, não o kind de `b`

### atores-009

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorGenerationStoreTests.cs`: must exist and pass

Dois `ActorRegistry` construídos em sequência com o mesmo `ActorGenerationStore` (simulando recarga da arena) atribuem ao mesmo slot gerações sempre maiores que as do registro anterior, e um `ActorId` emitido pelo primeiro dá `IsAlive == false` no segundo, inclusive para os slots 0 e 1

- Given: um `ActorGenerationStore`; registro R1 com ambiente, jogador e inimigo no 2; `ActorId` de 0, 1 e 2 guardados
- When: R2 é construído com o mesmo store e recebe o jogador e um inimigo
- Then: para os slots 0, 1 e 2, `Generation` em R2 > a de R1; `R2.IsAlive(idDeR1) == false` para os três
- Given: R3 com `max_atores` maior que R1 e R2 no mesmo store
- Then: os slots antigos seguem crescendo e os novos começam válidos (geração ≥ 1)
- Edge cases: dois stores diferentes não compartilham gerações (controle); geração no limite do `int` gera diagnóstico, sem wrap silencioso (store semeado no teste)

### atores-010

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryMidStepTests.cs`: must exist and pass

Num roteiro gravado de passos com 6 etapas falsas que anotam os slots iterados, um `RequestSpawn` e um `RequestRelease` feitos na etapa 3 do passo N deixam idênticas as sequências de slots das etapas 4–6 do passo N às de um roteiro sem esses pedidos; no passo N+1 o slot liberado aparece ocupado pelo nascimento com geração maior, e o resultado é o mesmo em 100 execuções

- Given: roteiro fixo de 3 passos, 6 etapas falsas que anotam os slots iterados em `ActiveSlots`; inimigos nos slots 2, 3, 4 e nenhum slot livre abaixo do que será liberado; o laço chama `ApplyPending()` no início de cada passo
- When: na etapa 3 do passo N, `RequestRelease(slot 3)` e `RequestSpawn(Enemy)`
- Then: as sequências anotadas nas etapas 4–6 do passo N são iguais às do roteiro de controle sem pedidos
- Then: no passo N+1, o slot 3 aparece em todas as etapas com um `ActorId` de geração maior que a do liberado
- Then: 100 execuções do roteiro produzem a sequência anotada inteira idêntica
- Edge cases: nascimento sem liberação no meio do passo aparece só no N+1; liberação sem nascimento some só no N+1; a ordem de `PlayAction` fica para o épico `frame-data`

### atores-011

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryAllocationTests.cs`: must exist and pass

Com registro, participantes falsos e sink aquecidos, 1000 ciclos de `RequestSpawn` + `RequestRelease` + `ApplyPending()` + iteração completa de `ActiveSlots` + `IsAlive` passam em `Is.Not.AllocatingGCMemory()`, incluindo ciclos com recusa por `max_atores` e diagnóstico

- Given: registro com `max_atores` pequeno (ex.: 4), participantes falsos, sink falso e `IDiagnosticSink` falso sem alocação; um ciclo de aquecimento completo, incluindo uma recusa
- When: `Assert.That(() => { for 1000 ciclos: RequestSpawn; RequestRelease; ApplyPending(); foreach slot in ActiveSlots; IsAlive(...) }, Is.Not.AllocatingGCMemory())`
- Then: passa; os ciclos incluem pedidos recusados por `max_atores` com diagnóstico
- Edge cases: fila cheia até a capacidade; liberação de ID velho (diagnóstico) dentro do laço; o delegate do assert é criado fora do laço medido

### atores-018

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryFactionTests.cs`: must exist and pass

O `ActorRegistry` implementa `IFactionQuery`: depois da aplicação da fila, `GetFaction(id)` devolve a `FactionId` que veio no `SpawnRequest` do ator vivo `id`; o slot 0 devolve `Neutral` desde a construção; para `ActorId.None`, `default(ActorId)`, geração velha, slot livre ou slot fora de `[0, max_atores)`, devolve `Neutral` sem lançar exceção, e a facção de um slot liberado não vaza para o ator que o reocupa

- Given: registro recém-construído (`max_atores` de fixture, ex.: 4) com sink falso; `SpawnRequest` de fixture com facções distintas de `Neutral` (`A` para o jogador, `B` para um inimigo)
- When: `GetFaction` do ID do ambiente, antes de qualquer `ApplyPending()`
- Then: `Neutral`
- When: `RequestSpawn` do jogador (facção `A`) e do inimigo `e` (facção `B`), e `GetFaction(e)` antes de aplicar
- Then: `Neutral` (slot ainda livre; a fila não tem efeito antes da aplicação)
- When: `ApplyPending()`, com os IDs recebidos pelo sink
- Then: `GetFaction(jogador) == A`, `GetFaction(e) == B`; o registro é atribuível a `IFactionQuery`
- When: `RequestRelease(e)`, `ApplyPending()`; depois `RequestSpawn` de `e2` com facção `Neutral` (ou outra diferente de `B`), `ApplyPending()` (reocupa o mesmo slot, geração + 1)
- Then: `GetFaction(e)` (geração velha) `== Neutral`; `GetFaction(e2)` devolve a facção do pedido de `e2`, nunca `B`; entre a liberação e o novo nascimento, o slot livre devolve `Neutral`
- Edge cases: `ActorId.None`, `default(ActorId)`, slot −2, slot `== max_atores` e slot `int.MaxValue` → `Neutral`, nenhuma exceção e nenhum diagnóstico no sink falso; ator morto mas não liberado segue com a sua facção (morte não libera); recusa por `max_atores` (ID `ActorId.None`) não grava facção em slot algum

### catalogo-002

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogTypeTagTests.cs`: must exist and pass

**GIVEN** 3 itens com a tag `arma.espada` e 2 sem, **WHEN** se consulta pela tag, **THEN** voltam exatamente os 3. **WHEN** se consulta pelo tipo `item`, **THEN** voltam os 5 (AC 11)

- Given: catálogo Pronto com 5 definições `item.*` (3 com a tag local `arma.espada`, 2 sem tag), 1 definição `tag.arma.espada` e 1 definição de outro tipo (`ator.*`), na ordem do manifesto
- When: `WithTag(Resolve("tag.arma.espada", "teste"))` e `OfType("item")`
- Then: `WithTag` devolve exatamente os handles dos 3 itens marcados, na ordem do manifesto; `OfType("item")` devolve os 5 itens, na ordem do manifesto, sem a definição `ator.*`
- Edge cases: `OfType("tipo_sem_defs")` devolve lista vazia (não `null`) e a mesma instância em duas chamadas; `WithTag(default(DefHandle))` devolve vazia sem exceção; chamar `OfType("item")` duas vezes devolve a mesma instância (montada no boot, não refiltrada) e não aloca (`Is.Not.AllocatingGCMemory()`); a lista devolvida não aceita escrita (cast para `IList` e `Add` lança)

### catalogo-003

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogAliasTests.cs`: must exist and pass

**GIVEN** o apelido `item.espada_ferro → item.espada_longa_ferro`, **WHEN** se consulta `item.espada_ferro`, **THEN** volta a definição de `item.espada_longa_ferro` (AC 10)

- Given: catálogo Pronto com `item.espada_longa_ferro` e a tabela de apelidos `item.espada_ferro → item.espada_longa_ferro`
- When: `Resolve("item.espada_ferro", "teste")`
- Then: o handle é igual ao de `Resolve("item.espada_longa_ferro", "teste")` e `Get<T>` devolve a definição cujo `id` é `item.espada_longa_ferro`; nenhum erro no log (`LogAssert.NoUnexpectedReceived()`)
- Edge cases: cadeia de 2 saltos (`a → b → item.espada_longa_ferro`) resolve para o mesmo handle (achatamento); cadeia com exatamente 8 saltos resolve; ciclo (`x → y → x`) ou 9 saltos chegando ao boot deixam o apelido sem handle e caem no caminho de ausente (handle inválido, erro de ausente no log, sem exceção nem laço infinito); `OfType("item")` não lista o ID antigo como definição a mais

### catalogo-004

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogMissingIdTests.cs`: must exist and pass

**GIVEN** o catálogo Pronto, **WHEN** se consulta `item.nao_existe`, **THEN** volta "ausente", o jogo não lança exceção e o log registra o ID e quem pediu (AC 8)

- Given: catálogo Pronto sem `item.nao_existe`
- When: `Resolve("item.nao_existe", "Inventario.Teste")`
- Then: `Assert.DoesNotThrow`; handle com `IsValid == false`; `LogAssert.Expect(LogType.Error, new Regex("item\\.nao_existe.*Inventario\\.Teste"))` (ID e solicitante no texto do log do módulo, não no `IDiagnosticSink`)
- Given: o mesmo catálogo
- When: `TryGet<ItemDefTeste>("item.nao_existe", out def, "Inventario.Teste")` e `Get<ItemDefTeste>(default)`
- Then: `TryGet` devolve `false` com `def == null` e registra o mesmo erro; `Get` devolve `null` sem exceção
- Edge cases: `Resolve(null, ...)` e `Resolve("", ...)` devolvem inválido sem exceção; `requester` nulo não lança e o log ainda traz o ID; o caminho de acerto (`Resolve` de ID existente) não aloca (`Is.Not.AllocatingGCMemory()`) e não escreve log

### catalogo-005

- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Catalog/ContentCatalogStateTests.cs`: must exist and pass

**GIVEN** o banco ainda não inicializado, **WHEN** um sistema consulta qualquer ID, **THEN** volta "ausente" com o log "consulta antes do boot" (AC 9)

- Given: `new ContentCatalog(...)` sem `Build`
- When: `Resolve("item.espada_longa_ferro", "teste")`, `TryGet<ItemDefTeste>(...)`, `OfType("item")` e `WithTag(default)`
- Then: estado `NotInitialized`; `Resolve` devolve handle inválido, `TryGet` devolve `false`, as listas vêm vazias (não `null`); nenhuma exceção; `LogAssert.Expect(LogType.Error, new Regex("consulta antes do boot"))` para cada chamada, com o ID e o solicitante quando houver
- Edge cases: depois de `Build`, o mesmo `Resolve` funciona e não registra o log; duas instâncias seguidas (uma montada, outra nova) — a nova nasce em `NotInitialized` (nenhum estado estático); só três estados observáveis (`NotInitialized`, `Ready`, `Failed`, ADR-004 §5b), sem "Carregando"

## Smoke Test Scope

Compilar em batchmode. Rodar EditMode e PlayMode com XML, sem falhas nem casos ignorados. Executar Check-Assemblies e Test-CheckAssemblies. Conferir os testes de alocação depois da integração. Não há cena nem mudança visual. O teste de GC mede o Editor, sem inferir resultado em IL2CPP.

## Saída

Todos os critérios cobertos, sem regressões ou bugs bloqueantes. Parecer do qa-lead, com registro das decisões de compatibilidade nas stories.
