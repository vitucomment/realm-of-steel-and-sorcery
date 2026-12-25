# Sprint 3 · M1

Resolver transições e pausa antes da simulação de passo fixo e ordenar a apresentação do quadro.

Janela de referência de 2026-12-25 a 2027-01-07. Ordem por dependência, sem transferência. PR-SPRINT REALISTIC.

## Entregas

### [bootstrap-001](../../production/epics/bootstrap/story-001-fila-de-transicoes-com-prioridade.md) · 1 d · estrutura-002, estrutura-009

**GIVEN** o estado Jogando, **WHEN** chegam no mesmo quadro um pedido Carregar cena e um evento de morte do jogador, **THEN** o estado vai para Derrota e o pedido de carga é descartado com registro

### [bootstrap-002](../../production/epics/bootstrap/story-002-pausa-por-pedidos-e-foco.md) · 1 d · bootstrap-001

**GIVEN** Jogando, **WHEN** o menu de pausa e a perda de foco pedem pausa e depois o foco volta, **THEN** o jogo continua pausado (pedidos_pausa = 1) até o menu ser fechado

### [bootstrap-003](../../production/epics/bootstrap/story-003-pausa-recusada-fora-de-jogando.md) · 0.5 d · bootstrap-002

**GIVEN** os estados Carregando, Derrota e Menu principal, **WHEN** chega um pedido de pausa, **THEN** ele é descartado e pedidos_pausa continua 0

### [bootstrap-004](../../production/epics/bootstrap/story-004-escala-de-tempo-f1.md) · 0.5 d · bootstrap-002

**GIVEN** pedidos de lentidão 0.1 e 0.5, **WHEN** a escala é calculada, **THEN** = 0.1. **GIVEN** um pedido 0.0, **THEN** = 0.05. **GIVEN** pausa ativa, **THEN** = 0 independentemente dos pedidos

### [bootstrap-005](../../production/epics/bootstrap/story-005-lentidao-em-tempo-de-jogo.md) · 0.5 d · bootstrap-004

**GIVEN** um pedido de lentidão de 0.2 s em tempo de jogo, **WHEN** a pausa entra aos 0.1 s e dura 5 s, **THEN** ao despausar a lentidão continua por mais 0.1 s

### [bootstrap-006](../../production/epics/bootstrap/story-006-simulation-loop-passo-fixo.md) · 2.5 d · bootstrap-004, estrutura-003

O `SimulationLoop` soma `unscaledDelta × GameScale` a um acumulador `double`, executa `Tick(1/60)` enquanto houver ao menos 1/60 s acumulado e `passos < max_passos_por_quadro`, chama os `ISimulationStep` registrados na ordem das etapas 0, 1, 2, 3, 3b, 4, 5, 6 e 6b (dentro da etapa, na ordem do `BootstrapConfig`), descarta o excesso com aviso quando o teto corta passos, expõe `alpha = acumulador / (1/60)` e não aloca por passo

### [bootstrap-007](../../production/epics/bootstrap/story-007-orquestrador-do-late-update.md) · 1 d · bootstrap-006

O orquestrador chama, a cada quadro, as etapas 1 (`IInterpolated.Interpolate(alpha)`), 2 (pose), 3 (peças presas a ossos), 4 (câmera), 5 (flush de eventos → liberações → nascimentos, só se nenhum passo rodou no quadro), 6 (despachante de apresentação) e 7 (`IUiFrameDriver.LateTick`), nessa ordem, sem alocar

## Capacidade e riscos

7.0 dias estimados de 7,5 disponíveis. Avaliar pausa pelo estado resultante. Confirmar 26 passos cortados em 0,5 s com teto de quatro e zero avisos ao atingir exatamente o teto.

## Conclusão

Testes, revisão, evidência, smoke e aprovação de QA.
