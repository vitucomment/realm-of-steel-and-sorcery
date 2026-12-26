# Sprint 7 · M1

Comportamento dos primeiros módulos do Core: chaves e definições dos atributos, ordem determinística do lote de dano, estado por slot do Frame data, dados e buffer de bordas do Input, comandos do DevTools e mais duas validações do catálogo.

Janela de referência de 2026-12-26 a 2027-01-08. Ordem por dependência.

## Entregas

### [catalogo-009](../../production/epics/catalogo/story-009-validacao-formato-de-id.md) · 0.5 d · catalogo-008

**GIVEN** os IDs `Item.Espada`, `item.espada longa`, `item.espáda` e um ID de 65 caracteres, **WHEN** a validação roda, **THEN** cada um gera erro de formato. `item.espada_longa_ferro` passa (AC 2)

### [catalogo-011](../../production/epics/catalogo/story-011-validacao-referencia-inexistente.md) · 0.5 d · catalogo-008

**GIVEN** `ator.chefe_arena` cujo drop aponta para `item.inexistente`, **WHEN** a validação roda, **THEN** ela retorna erro de referência com o caminho do chefe e o ID faltante (AC 4)

### [atributos-002](../../production/epics/atributos/story-002-definicoes-do-catalogo-e-chaves.md) · 1 d · atributos-001

Com um catálogo de teste injetado contendo as chaves da regra 2 do GDD, a classe `guerreiro` e um arquétipo de teste, a montagem atribui a cada `atributo.<nome>` um `AttributeKey` denso de 0 a N−1 e a `vida`, `mana` e `postura` um `ResourceKey`, preenche o `AttributeKeys` injetado por nome uma única vez, e `IDataCatalog<T>` devolve estruturas de runtime imutáveis com tipo (inteiro ou fração), padrão, limites por tipo de ator e marca de exibida de cada chave, e com os primários F14 V12 D10 I6 e as bases 80/60/0 da classe

### [frame-data-002](../../production/epics/frame-data/story-002-estado-por-slot-e-ciclo-de-vida.md) · 0.5 d · atores-003, atores-007, atores-008, frame-data-001

`OnSpawned` deixa o slot do ator em Livre, com `currentAction` nulo, buffer e forçados (`forcedNext`, `forcedNow`) vazios; `OnReleased` devolve o slot ao estado zerado; nenhum dos dois aloca, e um `ActorId` de geração antiga não lê nem escreve o estado do ocupante novo

### [dano-002](../../production/epics/dano/story-002-ordem-deterministica-do-lote.md) · 1 d · atores-001, dano-001

**GIVEN** três acertos no mesmo passo submetidos em ordem aleatória de chegada, **THEN** a ordem de resolução é sempre a mesma (quadro, ID do atacante, ID do alvo, `golpe_id`) em 100 execuções, incluindo um empate nos três primeiros campos (desempate por `golpe_id`) e um pacote ambiental (atacante slot 0)

### [debug-002](../../production/epics/debug/story-002-registro-e-execucao-de-comandos.md) · 1 d · debug-001

`IDevRegistry.AddCommand(nome, ajuda, handler)` registra um comando; executar a linha `nome a b` chama o handler uma vez com os argumentos `[a, b]` e a resposta vai ao histórico do console; um nome repetido é recusado com diagnóstico e o primeiro registro continua valendo; uma linha com nome desconhecido responde "comando desconhecido: <nome>" sem chamar nenhum handler

### [input-002](../../production/epics/input/story-002-definicao-de-dados-do-input.md) · 1 d · input-001

O Input lê da definição de dados `zona_morta` 0.15, `zona_externa` 0.05, `intensidade_andar` 0.5, `t_segurar` 0.25 s, `limiar_atividade` 0.3, `escala_vibracao` 1.0, `vibracao_max` 0.8, `duracao_max_vibracao` 0.5 s e `alternar_correr` falso, e da definição `controle.guerreiro` a tabela ação de input → gesto → pedido da regra 7; trocar um valor na definição muda o comportamento sem recompilar, e nenhum desses números aparece como literal no código do módulo

### [input-003](../../production/epics/input/story-003-buffer-de-bordas-por-passo.md) · 1 d · estrutura-008, input-001

O buffer de bordas, alimentado por callbacks com `ctx.time`, entrega a cada etapa 1 só as bordas com carimbo ≤ fim real daquele passo, cada borda uma única vez: num quadro sem passo nenhuma borda se perde (sai no passo seguinte), num quadro com 3 passos cada borda sai no passo que contém seu carimbo, e o mesmo roteiro de eventos dá a mesma atribuição de passo a 30, 60 e 144 fps

## Capacidade e riscos

6.5 dias estimados. dano-002 e frame-data-002 podem pedir o registro de passos de módulo na composição; se pedirem, ele entra junto. input-003 resolve a disputa LB+X × X do Controle deixada pela input-001. O AttributeService continua esqueleto até a atributos-003 (próximo sprint).

## Conclusão

Testes, revisão, evidência e aprovação de QA.
