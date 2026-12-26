# Sprint 10 · M1

Pré-condições para ligar os módulos à arena: escrita de recursos e F3 nos atributos, janela no hit-stop, composição, lote cheio e ajustes por dados no dano, descarte das bordas da desativação e o instantâneo de entrada com o MoveIntent no Input.

Janela de referência de 2027-02-05 a 2027-02-19. Ordem por dependência.

## Entregas

### [atributos-010](../../production/epics/atributos/story-010-f3-multiplicador-de-resistencia.md) · 0.5 d · atributos-007

`GetDamageTakenMultiplier` devolve 0,25 para um jogador com modificadores de `resist_fogo` somando 0,9, 0 para um inimigo com `resist_fogo` 1,0 e 2,0 para um ator com `resist_fogo` −1,5 (tolerância 1e-4)

### [atributos-013](../../production/epics/atributos/story-013-alterar-recurso.md) · 1 d · atributos-003, estrutura-004

Com vida 10/200, `Alter(vida, −25, fonte, Damage)` devolve `Before` 10, `After` 0 e `Zeroed` verdadeiro, e o flush seguinte entrega um único `ResourceChanged` desse ator e recurso com `Zeroed` verdadeiro; com vida 150/200, `Alter(vida, +500, fonte, Heal)` devolve `After` 200 e `Zeroed` falso; com vida já em 0, um novo `Alter` negativo devolve `Zeroed` falso (zerou é só a transição, decisão do Igris 2026-12-25)

### [frame-data-007](../../production/epics/frame-data/story-007-janela-continua-no-hit-stop.md) · 0.5 d · frame-data-006

**GIVEN** um hit-stop de 0.1 s no quadro 10 de uma janela [8, 14], **THEN** a janela continua ativa durante todo o hit-stop e termina no quadro 14 do tempo da ação

### [dano-006](../../production/epics/dano/story-006-composicao-dos-estagios.md) · 0.5 d · dano-003, estrutura-006

Montar o resolvedor com `IPostureStage` nulo (e, em casos separados, `IDefenseStage` ou `IImpactStage` nulos) falha com um erro de composição que nomeia o estágio; registrar um segundo `IDefenseStage` falha; `IStatusEffectStage` ausente é aceito; um registro tentado depois do congelamento da composição é recusado com um diagnóstico no `IDiagnosticSink`

### [dano-021](../../production/epics/dano/story-021-lote-cheio-gera-diagnostico.md) · 0.5 d · dano-002

**GIVEN** um resolvedor com capacidade 4 e a política de build final, **WHEN** 5 pacotes são submetidos no mesmo passo, **THEN** um `HitBatchFull` é reportado com o atacante do pacote recusado, os 4 primeiros resolvem e, no passo seguinte sem novos pacotes, nenhum acerto resolve; na política de desenvolvimento, o quinto `Submit` falha o assert

### [dano-022](../../production/epics/dano/story-022-ajustes-do-dano-por-dados.md) · 0.5 d · dano-001

A definição `dano.ajustes` traz `piso_defesa` 0,2, `mult_ponto_fraco` 1,5, `mult_contra` 1,25 e `mult_quebra` 1,5 e é convertida em `DamageTuning` com esses valores; a regra de validação do 15 emite um erro com o ID da definição e o nome do campo para cada valor fora da faixa da F1 (`piso_defesa` fora de 0,1–0,5; `mult_ponto_fraco` fora de 1–3; `mult_contra` fora de 1–2; `mult_quebra` fora de 1–3), e o adaptador `IDefinitionValidator<T>` repassa os erros ao `IValidationContext`

### [input-004](../../production/epics/input/story-004-canceled-da-desativacao-descartado.md) · 0.5 d · input-003, bootstrap-023

Com Defesa apertada há 0,1 s (antes de `t_segurar`), quando o Bootstrap desliga o mapa `gameplay` a borda `canceled` resultante é descartada: nenhum `toque`, `segurar`, `soltar` nem pedido sai, e o reconhecedor do botão volta a Solto sem pedido pendente

### [input-009](../../production/epics/input/story-009-instantaneo-de-entrada-e-correndo.md) · 1 d · input-007, input-008

Em cada passo, a etapa 1 lê o `ICameraState` uma vez e publica um instantâneo com intenção (direção no mundo e intensidade, stories 005–008), marca `correndo`, `Yaw` e `ActorId` do alvo travado; se a câmera mudar o yaw entre a etapa 1 e a etapa 3, os leitores do passo continuam vendo o valor copiado, e o `ICameraState` não é lido de novo até a etapa 1 do passo seguinte

## Capacidade e riscos

5 dias estimados. As stories de instalação na arena (atributos-022, dano-023, frame-data-027) dependem de eventos e canais ainda abertos; este sprint fecha parte dessas pré-condições. A dano-022 cria a primeira definição de dados do Dano, no mesmo padrão do input.ajustes.

## Conclusão

Testes, revisão, evidência e aprovação de QA.
