# Sprint 5 · M1

Fechar os caminhos de falha, tempo e encerramento do Bootstrap e povoar a arena na ordem da lista.

Janela de referência de 2026-12-26 a 2027-01-08. Ordem por dependência.

## Entregas

### [bootstrap-015](../../production/epics/bootstrap/story-015-servico-opcional-falha.md) · 0.5 d · bootstrap-011, bootstrap-014

**GIVEN** um serviço opcional configurado para falhar, **WHEN** o jogo inicia, **THEN** há um aviso no log e o estado chega a Jogando

### [bootstrap-020](../../production/epics/bootstrap/story-020-cena-inexistente.md) · 0.5 d · bootstrap-014

**GIVEN** um pedido para uma cena inexistente, **WHEN** ele é processado, **THEN** o estado vai para Erro "Cena desconhecida" sem carregar nada

### [bootstrap-019](../../production/epics/bootstrap/story-019-timeout-de-prontidao.md) · 0.5 d · bootstrap-014

**GIVEN** um participante de prontidão que nunca responde e `timeout_carregamento` = 10 s no teste, **WHEN** a carga começa, **THEN** aos 10 s (± 1 quadro) o estado vai para Erro e o log nomeia o participante

### [bootstrap-016](../../production/epics/bootstrap/story-016-duracao-da-transicao-f2.md) · 1 d · bootstrap-014

**GIVEN** cargas de 0, 0.3 e 0.5 s, **THEN** sem tela e transições de 0.85, 1.15 e 1.35 s. **GIVEN** carga de 0.6 s com primeiro quadro visível em 0.5 ou 0.55 s, **THEN** a tela aparece por 1.0 s e a transição dura 2.35 ou 2.40 s, respectivamente (± 1 quadro)

### [bootstrap-021](../../production/epics/bootstrap/story-021-encerrar-com-timeout-dos-ouvintes.md) · 0.5 d · bootstrap-018

**GIVEN** um ouvinte de encerramento que leva 10 s e `timeout_encerramento` = 5 s, **WHEN** chega Encerrar, **THEN** o processo fecha aos 5 s (± 1 quadro)

### [bootstrap-022](../../production/epics/bootstrap/story-022-derrota-e-continuar-f3.md) · 1 d · bootstrap-001, 004, 014

**GIVEN** a tela de derrota, **WHEN** "continuar" é apertado em 1.0 s, **THEN** é ignorado. **WHEN** é apertado em 1.6 s, **THEN** a recarga começa. **WHEN** ninguém aperta, **THEN** a recarga começa em 2.5 s

### [atores-013](../../production/epics/atores/story-013-populacao-inicial-na-ordem-da-lista.md) · 1 d · atores-005, atores-012

Em PlayMode, com uma lista de arena [jogador, inimigo A, inimigo B, chefe] e cargas de prefab que terminam em ordem invertida, o passo 0 roda antes do primeiro `Tick` e atribui os slots 1, 2, 3, 4 nessa ordem da lista, e a hierarquia da cena embaralhada não muda o resultado

### [bootstrap-024](../../production/epics/bootstrap/story-024-game-time-bridge.md) · 1.5 d · bootstrap-005, bootstrap-007

A cada quadro, o `GameTimeBridge` escreve `playRate = GameScale × EffectiveSpeed` do dono (ou só `GameScale` se solto) em cada `VisualEffect` registrado, `main.simulationSpeed = GameScale` em cada `ParticleSystem` registrado, a velocidade de cada `PlayableDirector` de cena registrado e `AudioListener.pause = (GameScale == 0)`, com fontes de UI marcadas `ignoreListenerPause`; com pausa, tudo para no mesmo quadro e retoma sem salto

## Capacidade e riscos

6,5 dias estimados. atores-013 cria o DTO ArenaData mínimo (decisão 15 do lote do TD) sem o tipo de definição. bootstrap-024 depende de VFX Graph e Timeline estarem no projeto; se faltarem, o adaptador cobre só o que existir e o resto fica registrado.

## Conclusão

Testes, revisão, evidência e aprovação de QA.
