# Sprint 2 · Atores e consultas do catálogo

## Meta do M1

Manter identidades e facções corretas entre passos e recargas, notificar os participantes e consultar conteúdo por tipo, tag e apelido.

Janela de referência de 2026-12-25 a 2027-01-07, antecipada pela conclusão do sprint 1. Capacidade estimada de 7,5 dias. Plano de 6 dias com reserva de 20%. Sem transferência. PR-SPRINT REALISTIC. Sem dependência externa ou cena.

## Entregas

| Story | Dias | Dependências | Aceite |
|---|---:|---|---|
| [atores-007](../../production/epics/atores/story-007-ordem-dos-participantes-de-ciclo-de-vida.md) | 1 | atores-004 | Com participantes registrados na ordem A, B, C, cada nascimento aplicado chama `OnSpawned(actor, kind, archetype)` em A, B, C, e cada liberação aplicada chama `OnReleased(actor)` em C, B, A, com o `ActorId` correto; `OnReleased` roda com o ator ainda vivo e o slot só fica livre depois do último participante; duas liberações na mesma aplicação chamam os participantes na ordem em que foram pedidas |
| [atores-008](../../production/epics/atores/story-008-is-alive-com-id-velho.md) | 0.5 | atores-002, atores-004 | `IsAlive` devolve `false` para um `ActorId` cujo slot foi liberado e reocupado (geração antiga), para um slot livre, para `ActorId.None`, para `default(ActorId)` e para um slot fora de `[0, max_atores)`, e `true` só para o par (slot, geração) corrente de um slot ocupado |
| [atores-009](../../production/epics/atores/story-009-geracao-monotonica-entre-recargas.md) | 0.5 | atores-008 | Dois `ActorRegistry` construídos em sequência com o mesmo `ActorGenerationStore` (simulando recarga da arena) atribuem ao mesmo slot gerações sempre maiores que as do registro anterior, e um `ActorId` emitido pelo primeiro dá `IsAlive == false` no segundo, inclusive para os slots 0 e 1 |
| [atores-010](../../production/epics/atores/story-010-nascimento-e-liberacao-no-meio-do-passo.md) | 1 | atores-004 | Num roteiro gravado de passos com 6 etapas falsas que anotam os slots iterados, um `RequestSpawn` e um `RequestRelease` feitos na etapa 3 do passo N deixam idênticas as sequências de slots das etapas 4–6 do passo N às de um roteiro sem esses pedidos; no passo N+1 o slot liberado aparece ocupado pelo nascimento com geração maior, e o resultado é o mesmo em 100 execuções |
| [atores-011](../../production/epics/atores/story-011-zero-alocacao-do-registro.md) | 0.5 | atores-006, atores-007 | Com registro, participantes falsos e sink aquecidos, 1000 ciclos de `RequestSpawn` + `RequestRelease` + `ApplyPending()` + iteração completa de `ActiveSlots` + `IsAlive` passam em `Is.Not.AllocatingGCMemory()`, incluindo ciclos com recusa por `max_atores` e diagnóstico |
| [atores-018](../../production/epics/atores/story-018-faccao-por-slot-e-ifactionquery.md) | 0.5 | atores-001, atores-004, estrutura-001, estrutura-002 | O `ActorRegistry` implementa `IFactionQuery`: depois da aplicação da fila, `GetFaction(id)` devolve a `FactionId` que veio no `SpawnRequest` do ator vivo `id`; o slot 0 devolve `Neutral` desde a construção; para `ActorId.None`, `default(ActorId)`, geração velha, slot livre ou slot fora de `[0, max_atores)`, devolve `Neutral` sem lançar exceção, e a facção de um slot liberado não vaza para o ator que o reocupa |
| [catalogo-002](../../production/epics/catalogo/story-002-consulta-por-tipo-e-tag.md) | 0.5 | catalogo-001 | **GIVEN** 3 itens com a tag `arma.espada` e 2 sem, **WHEN** se consulta pela tag, **THEN** voltam exatamente os 3. **WHEN** se consulta pelo tipo `item`, **THEN** voltam os 5 (AC 11) |
| [catalogo-003](../../production/epics/catalogo/story-003-resolucao-de-apelido.md) | 0.5 | catalogo-001 | **GIVEN** o apelido `item.espada_ferro → item.espada_longa_ferro`, **WHEN** se consulta `item.espada_ferro`, **THEN** volta a definição de `item.espada_longa_ferro` (AC 10) |
| [catalogo-004](../../production/epics/catalogo/story-004-id-ausente-sem-excecao.md) | 0.5 | catalogo-001 | **GIVEN** o catálogo Pronto, **WHEN** se consulta `item.nao_existe`, **THEN** volta "ausente", o jogo não lança exceção e o log registra o ID e quem pediu (AC 8) |
| [catalogo-005](../../production/epics/catalogo/story-005-consulta-antes-do-boot.md) | 0.5 | catalogo-001 | **GIVEN** o banco ainda não inicializado, **WHEN** um sistema consulta qualquer ID, **THEN** volta "ausente" com o log "consulta antes do boot" (AC 9) |

## Ordem e riscos

Executar cada épico na ordem da tabela, antecipando catalogo-004 à 003 para validar o log de ausentes. Atores e catálogo usam arquivos distintos. Repetir a medição de GC após facções. Migrar o contrato de GetKind na 008 e conferir a nomenclatura dos estados na catalogo-005. A instalação no ciclo real depende de atores-012.

## Conclusão

Plano de QA antes da implementação. Cada critério exige teste, revisão, evidência em XML e registro na story. Smoke e parecer de QA ao final.
