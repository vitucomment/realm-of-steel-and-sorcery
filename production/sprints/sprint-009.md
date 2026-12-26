# Sprint 9 · M1

Fecha as regras básicas dos módulos do Core: remoção por fonte, fonte única e limite dos atributos; invencibilidade quadro a quadro e avaliação por intervalo no Frame data; flags que pulam estágios no lote; teclado contra analógico e direção no mundo no Input; mapas de ação por estado no bootstrap.

Janela de referência de 2027-01-22 a 2027-02-05. Ordem por dependência.

## Entregas

### [atributos-005](../../production/epics/atributos/story-005-remover-fonte.md) · 0.5 d · atributos-003

Uma fonte com 4 modificadores em 3 chaves, adicionada a uma ficha que já tinha outros modificadores, ao passar por `RemoveSource` deixa a ficha sem nenhuma entrada daquela fonte, e as 3 chaves leem o mesmo valor que tinham antes da fonte entrar

### [atributos-006](../../production/epics/atributos/story-006-mesma-fonte-conta-uma-vez.md) · 0.5 d · atributos-003

Uma fonte que chama `Add` duas vezes com a mesma `(chave, fonte, operação)` deixa uma única entrada na ficha: com o mesmo valor, a chave lê como se tivesse uma adição; com valor diferente na segunda, a chave lê o segundo valor; a contagem de entradas usadas não cresce na segunda chamada

### [atributos-007](../../production/epics/atributos/story-007-limite-e-marca-no-limite.md) · 0.5 d · atributos-003

Numa ficha de jogador, `mult_vel_acao` (base 1, limite 0,8–1,25 na definição) com percentuais somando +0,6 lê 1,25 e `GetFlags` devolve `AtLimit` ligada; com percentuais somando +0,1 lê 1,1 e `AtLimit` desligada

### [frame-data-005](../../production/epics/frame-data/story-005-invencibilidade-quadro-a-quadro.md) · 0.5 d · frame-data-003

**GIVEN** uma esquiva com invencibilidade [2, 18], **WHEN** avançada quadro a quadro, **THEN** "invencível?" (`IsInvulnerable`) responde não no 1, sim do 2 ao 18 e não no 19

### [frame-data-006](../../production/epics/frame-data/story-006-avaliacao-por-intervalo-na-queda-de-quadros.md) · 0.5 d · frame-data-005

**GIVEN** uma invencibilidade [5, 5] (1 quadro), **WHEN** a taxa cai e o passo pula do quadro 4 para o 7, **THEN** um acerto avaliado nesse passo é tratado como invencível (avaliação por intervalo)

### [dano-004](../../production/epics/dano/story-004-flags-pulam-estagios.md) · 0.5 d · dano-003

**GIVEN** um pacote com a flag `imbloqueavel`, **THEN** o `IDefenseStage` falso não é chamado e o estágio 1 é; **GIVEN** um pacote com `sem_defesa`, **THEN** nem o estágio 1 (`IsInvulnerable`) nem o 2 são chamados; nos dois casos os estágios 3, 4 e 6 rodam e o `DefenseOutcome` anotado é `None`

### [input-007](../../production/epics/input/story-007-teclado-vence-analogico-sem-soma.md) · 0.5 d · input-005, input-006

**GIVEN** WASD com intensidade 1 e o analógico a |v| = 0.4 no mesmo quadro, **THEN** a intenção publicada é a do teclado (direção e intensidade 1), sem soma de vetores; com intensidades iguais, vence o teclado

### [input-008](../../production/epics/input/story-008-direcao-no-mundo-pelo-yaw-f2.md) · 0.5 d · estrutura-001, estrutura-002

**GIVEN** `ICameraState.Yaw` = 90° e o analógico para a frente (d = (0, 1)), **THEN** a direção no mundo da intenção é (1, 0, 0) ± 0.001

### [bootstrap-023](../../production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md) · 1 d · bootstrap-002, bootstrap-010, input-001

A cada `StateChanged` e a cada mudança de pausa ou da pilha de telas, o `GameStateMachine` ativa exatamente os mapas definidos em dados para a situação (Jogando sem pausa: `gameplay` + `sistema`; com pausa: `sistema` + `ui`; Carregando: nenhum além do atalho de sistema de fechar a janela; Derrota: só a ação "continuar"; `debug` junto do mapa ativo só em build de desenvolvimento), e o mapa `ui` fica desligado sempre que não há tela no topo da pilha

## Capacidade e riscos

5 dias estimados. A bootstrap-023 destrava a input-004 (descarte do canceled da desativação de mapa). A dano-005 (parry) fica de fora porque precisa da escrita de recursos (atributos-013). O registro de passos de módulo na composição entra junto com a primeira story que o exigir.

## Conclusão

Testes, revisão, evidência e aprovação de QA.
