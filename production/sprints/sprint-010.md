# Sprint 10 · M1

Primeiro trecho do caminho mínimo até o golpe visível (production/milestones/m1-caminho-minimo.md): relógio de ação e eventos de quadro da animação, aceleração e giro da locomoção, instantâneo de entrada e gesto de toque, escrita de recursos e F1 do dano.

Janela de referência de 2027-02-05 a 2027-02-19. Replanejado em 2026-12-26 depois da decisão do caminho mínimo.

## Entregas

### [animacao-001](../../production/epics/animacao/story-001-acao-termina-no-tempo-e-quadro-certos.md) · 1 d · estrutura-001/002/008/009

**GIVEN** uma ação de 24 quadros de clipe a 30 fps, **WHEN** tocada a velocidade 1 até o fim, **THEN** o aviso "ação terminou" chega em t_acao = 0.8 s (± 1/60 s) e o último quadro_ref reportado é 48 (F2).

### [animacao-002](../../production/epics/animacao/story-002-eventos-de-quadro-nunca-pulam.md) · 1 d · animacao-001

**GIVEN** eventos nos quadros 0, 12 e 14, **WHEN** a ação é avançada com passos que vão de 10 direto para 14, **THEN** disparam 0 (no início), depois 12 e 14 no mesmo passo, nessa ordem (F4). Em loop de 48 quadros, congelar em 46 e avançar até 50 após retomar. Exigir silêncio durante a pausa e eventos 47, 0 e 2 uma vez cada, nessa ordem.

### [locomocao-006](../../production/epics/locomocao/story-006-f2-aceleracao-parada-e-inversao.md) · 1 d · —

**GIVEN** ator parado e intenção de trote, **THEN** alcança 3.8 m/s em 0.24 s ± 1 passo. **WHEN** a intenção zera, **THEN** para em 0.16 s ± 1 passo. Na inversão de +3,8 para −3,8 m/s, cruzar zero em 0,16 s e chegar ao trote oposto em 0,40 s desde o comando, tolerância de um passo.

### [locomocao-007](../../production/epics/locomocao/story-007-f3-giro-de-180-em-0-25-s.md) · 0.5 d · —

**GIVEN** ator virado a norte e intenção para sul, **THEN** o corpo completa 180° em 0.25 s ± 1 passo e o movimento já aponta para sul quando a velocidade volta a subir.

### [input-009](../../production/epics/input/story-009-instantaneo-de-entrada-e-correndo.md) · 1 d · input-007, input-008

Em cada passo, a etapa 1 lê o `ICameraState` uma vez e publica um instantâneo com intenção (direção no mundo e intensidade, stories 005–008), marca `correndo`, `Yaw` e `ActorId` do alvo travado; se a câmera mudar o yaw entre a etapa 1 e a etapa 3, os leitores do passo continuam vendo o valor copiado, e o `ICameraState` não é lido de novo até a etapa 1 do passo seguinte

### [input-010](../../production/epics/input/story-010-toque-sem-segurar-no-quadro-do-aperto.md) · 1 d · input-002, input-003

**GIVEN** o botão de fraco sem `segurar` mapeado em `controle.guerreiro`, **WHEN** apertado com carimbo dentro do passo do quadro 100, **THEN** o pedido `fraco` (origem `input`, ator jogador) chega a `IActionRequestSink.Request` na etapa 1 do quadro 100, sem esperar a soltura

### [atributos-013](../../production/epics/atributos/story-013-alterar-recurso.md) · 1 d · atributos-003, estrutura-004

Com vida 10/200, `Alter(vida, −25, fonte, Damage)` devolve `Before` 10, `After` 0 e `Zeroed` verdadeiro, e o flush seguinte entrega um único `ResourceChanged` desse ator e recurso com `Zeroed` verdadeiro; com vida 150/200, `Alter(vida, +500, fonte, Heal)` devolve `After` 200 e `Zeroed` falso; com vida já em 0, um novo `Alter` negativo devolve `Zeroed` falso (zerou é só a transição, decisão do Igris 2026-12-25)

### [dano-008](../../production/epics/dano/story-008-f1-dano-base.md) · 1 d · dano-003

**GIVEN** atacante com `dano_fisico` 20 e `mult_dano_fisico` 1,12, golpe físico com `mult_golpe` 1,8, alvo com `defesa_fisica` 4 e resistência física 0, sem ponto fraco, contra ou quebra, sem bloqueio, **WHEN** o lote resolve o acerto, **THEN** o dano final é 36 e o `IResourceWriter` falso recebe `Alter(alvo, vida, −36, …, ResourceWriteReason.Damage)`

## Capacidade e riscos

7.5 dias estimados, acima dos sprints anteriores: são as primeiras stories de dois épicos novos (animação e locomoção). Se apertar, a dano-008 passa ao sprint 11. Saíram do plano anterior, para depois do M1 ou trechos seguintes: atributos-010, frame-data-007, dano-006, dano-021, dano-022 e input-004.

## Conclusão

Testes, revisão, evidência e aprovação de QA.
