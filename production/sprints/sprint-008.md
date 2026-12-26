# Sprint 8 · M1

Comportamento de verdade nos módulos do Core: a fórmula F1 dos atributos com multiplicador raro, relógio e fim de ação no Frame data, primeiro curto-circuito do lote de dano, zona morta e teclado no Input, ajuda do console e o ID aposentado no catálogo.

Janela de referência de 2027-01-08 a 2027-01-22. Ordem por dependência.

## Entregas

### [catalogo-010](../../production/epics/catalogo/story-010-validacao-id-aposentado.md) · 0.5 d · catalogo-008

**GIVEN** um ID na lista de aposentados, **WHEN** uma definição nova usa esse ID, **THEN** a validação retorna erro "ID aposentado reutilizado" (AC 3)

### [debug-003](../../production/epics/debug/story-003-comando-ajuda.md) · 0.5 d · debug-002

`ajuda` lista todos os comandos registrados (núcleo e extensões) em ordem alfabética, cada um com a primeira linha da sua ajuda; `ajuda <comando>` mostra a ajuda completa daquele comando; `ajuda <inexistente>` responde "comando desconhecido: <nome>"

### [atributos-003](../../production/epics/atributos/story-003-f1-valor-final.md) · 1 d · atributos-001, atributos-002

Com catálogo de teste injetado, uma ficha com espada (plano 30) e anel (plano 5) em `dano_fisico` e Força (+0,12) e conjunto (+0,20) como percentuais em `mult_dano_fisico` lê `dano_fisico` 35 e `mult_dano_fisico` 1,32, cujo produto é 46,2; com só a espada 20 e Força +0,12, o produto é 22,4 (tolerância 1e-4)

### [atributos-004](../../production/epics/atributos/story-004-multiplicador-raro.md) · 0.5 d · atributos-003

Sobre a ficha do caso da story 003, um modificador `Multiplier` 1,5 em `mult_dano_fisico` faz o produto `dano_fisico × mult_dano_fisico` dar 69,3; removido esse modificador (pela sua fonte), o produto volta a 46,2 (tolerância 1e-4)

### [frame-data-003](../../production/epics/frame-data/story-003-quadros-do-relogio-apos-o-tick.md) · 0.5 d · frame-data-002

Ao processar o lote do fim da etapa 3, o 5 grava `curFrame` = `ReferenceFrame` do relógio do ator e `prevFrame` = o `curFrame` anterior; num passo em que a etapa 2 chamou `PlayAction`, `prevFrame` vale −1; com o relógio congelado, `prevFrame` = `curFrame`

### [frame-data-004](../../production/epics/frame-data/story-004-fim-de-acao-volta-a-livre.md) · 1 d · frame-data-002, frame-data-003

Com o ator em Livre e um pedido válido no buffer, a etapa 2 chama `PlayAction(ação, isCancel: false)` no mesmo passo, grava EmAcao e limpa o buffer; `ActionFinished` com o `currentAction` passa o ator a Livre e o pedido pendente sai na etapa 2 seguinte; `ActionFinished` de outra ação não muda nada

### [dano-003](../../production/epics/dano/story-003-invencivel-encerra-o-acerto.md) · 0.5 d · dano-002

**GIVEN** um `IActionArbiter` falso cujo `IsInvulnerable(alvo)` responde verdadeiro, **WHEN** o lote resolve um acerto nesse alvo, **THEN** nenhum dos estágios 2 a 6 é chamado, a vida do alvo não muda e o `HitResult` sai com `Invulnerable` verdadeiro

### [input-005](../../production/epics/input/story-005-zona-morta-radial-f1.md) · 0.5 d · input-002

**GIVEN** analógico com |v| = 0.5 e os padrões `zona_morta` 0.15 e `zona_externa` 0.05, **THEN** intensidade = 0.4375 ± 0.001. **GIVEN** |v| = 0.1, **THEN** intensidade 0

### [input-006](../../production/epics/input/story-006-movimento-pelo-teclado-f4.md) · 0.5 d · input-002

**GIVEN** W + D apertadas e giro da câmera 0°, **THEN** a intenção tem direção no mundo (0.707, 0, 0.707) ± 0.001 e intensidade 1. **GIVEN** W + S, **THEN** intensidade 0 e direção nula

## Capacidade e riscos

5.5 dias estimados. A atributos-003 tira o `AttributeService` do esqueleto. A frame-data-003 depende do relógio de ação por ator; se o contrato do `SimulationLoop` ainda não expuser o fim real do passo (condição 2 do sprint 7), o relógio entra como valor injetado. A input-004 fica fora porque depende da bootstrap-023 (mapas por estado).

## Conclusão

Testes, revisão, evidência e aprovação de QA.
