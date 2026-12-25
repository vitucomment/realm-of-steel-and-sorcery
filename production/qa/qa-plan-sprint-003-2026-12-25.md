# QA do sprint 3 · 2026-12-25

Unity 6000.7.1f1. Entrada com o sprint anterior aprovado. QL-STORY-READY ADEQUATE.

## bootstrap-001

**GIVEN** o estado Jogando, **WHEN** chegam no mesmo quadro um pedido Carregar cena e um evento de morte do jogador, **THEN** o estado vai para Derrota e o pedido de carga é descartado com registro

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: morte vence carga no mesmo quadro
  - Given: `GameStateMachine` em Jogando, com logger falso
  - When: no mesmo quadro entram um pedido Carregar cena e o evento de morte do jogador (nas duas ordens de chegada, em casos separados)
  - Then: ao resolver a fila, `Current == Derrota`; o transicionador falso não recebeu carga; o logger tem uma entrada de descarte do pedido de carga
  - Edge cases: a mesma ordem de chegada invertida dá o mesmo resultado (prioridade, não FIFO); dois pedidos de carga mais a morte descartam os dois; no quadro seguinte, um novo pedido Carregar cena em Derrota segue a regra da Derrota, sem herdar o descartado

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/GameStateMachineTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## bootstrap-002

**GIVEN** Jogando, **WHEN** o menu de pausa e a perda de foco pedem pausa e depois o foco volta, **THEN** o jogo continua pausado (pedidos_pausa = 1) até o menu ser fechado

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pausa por contagem de pedidos
  - Given: `GameClock` em Jogando, sem pedidos de pausa
  - When: o menu pede pausa (motivo Menu), a perda de foco pede pausa (motivo Foco) e depois o foco volta (o `IDisposable` do Foco é descartado)
  - Then: `pedidos_pausa == 1` e a escala continua 0; só depois de descartar o pedido do Menu `pedidos_pausa == 0` e a escala volta a 1
  - Edge cases: descartar o mesmo `IDisposable` duas vezes não baixa a contagem abaixo do real; foco volta antes do menu abrir (contagem 0 → 1 → 0 → 1); dois ciclos seguidos de perda/volta de foco não acumulam pedidos

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PauseRequestTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## bootstrap-003

**GIVEN** os estados Carregando, Derrota e Menu principal, **WHEN** chega um pedido de pausa, **THEN** ele é descartado e pedidos_pausa continua 0

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pausa recusada fora de Jogando (`[TestCase]` por estado: Carregando, Derrota, MenuPrincipal pelo valor do enum)
  - Given: a máquina no estado do caso, `pedidos_pausa == 0`
  - When: chega um pedido de pausa e a fila é resolvida
  - Then: `pedidos_pausa == 0`, a escala não muda, há um registro de descarte
  - Edge cases: descartar o `IDisposable` devolvido não muda a contagem (fica 0, nunca −1); depois de voltar a Jogando, o pedido antigo não reaparece; um pedido de pausa no mesmo quadro de uma transição para Jogando segue o estado resultante da fila

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PauseOutsidePlayingTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## bootstrap-004

**GIVEN** pedidos de lentidão 0.1 e 0.5, **WHEN** a escala é calculada, **THEN** = 0.1. **GIVEN** um pedido 0.0, **THEN** = 0.05. **GIVEN** pausa ativa, **THEN** = 0 independentemente dos pedidos

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F1, a escala de tempo de jogo (`escala_min_lentidao` 0.05 e `escala_max` 4 vindos de um `BootstrapConfig` de teste; `mult_debug` 1 por `ISimulationDebugControl.DebugTimeScale`)
  - Given: pedidos de lentidão 0.1 e 0.5, sem pausa
  - Then: escala == 0.1 (tolerância 1e-6)
  - Given: um pedido 0.0
  - Then: escala == 0.05
  - Given: pausa ativa com os pedidos acima
  - Then: escala == 0
  - Edge cases: sem pedidos → 1; `mult_debug` 4 com lentidão 1 → 4; `mult_debug` 4 com lentidão 0.5 → 2; `SetDebugTimeScale` com valor fora de 0.1–4 fica limitado à faixa; pedido 1.5 é limitado a 1; dois pedidos 0.1 dão 0.1, não 0.01

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/GameScaleFormulaTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## bootstrap-005

**GIVEN** um pedido de lentidão de 0.2 s em tempo de jogo, **WHEN** a pausa entra aos 0.1 s e dura 5 s, **THEN** ao despausar a lentidão continua por mais 0.1 s

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: a pausa não consome a duração da lentidão (relógio falso, quadros de 1/60 s reais)
  - Given: um pedido de lentidão de 0.2 s de tempo de jogo, com escala da própria lentidão fixada no teste
  - When: aos 0.1 s de `GameTime` a pausa entra e dura 5 s reais
  - Then: durante a pausa `GameTime` não avança; ao despausar o pedido continua ativo e expira quando `GameTime` chega a 0.2 s desde o início (± 1 quadro de jogo), ou seja, mais 0.1 s
  - Edge cases: descartar o `IDisposable` no meio retira o pedido na hora; a expiração é avaliada no início do quadro, antes de F1 (no quadro da expiração a escala já é 1); pausa iniciada no mesmo quadro da expiração não estende o pedido

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/SlowdownDurationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## bootstrap-006

O `SimulationLoop` soma `unscaledDelta × GameScale` a um acumulador `double`, executa `Tick(1/60)` enquanto houver ao menos 1/60 s acumulado e `passos < max_passos_por_quadro`, chama os `ISimulationStep` registrados na ordem das etapas 0, 1, 2, 3, 3b, 4, 5, 6 e 6b (dentro da etapa, na ordem do `BootstrapConfig`), descarta o excesso com aviso quando o teto corta passos, expõe `alpha = acumulador / (1/60)` e não aloca por passo

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: laço de passo fixo (relógio e passos falsos que registram a ordem)
  - Given: escala 1 e um quadro de 1/30 s
  - When: o laço roda
  - Then: 2 `Tick(1/60)`; com quadro de 1/120 s, 0 ticks no primeiro quadro e 1 no segundo; `alpha == acumulador / (1/60)` após cada quadro
  - Given: um passo falso registrado em cada etapa 0, 1, 2, 3, 3b, 4, 5, 6, 6b, dois deles na mesma etapa
  - Then: a chamada segue as etapas nessa ordem e, dentro da etapa, a ordem do `BootstrapConfig`
  - Given: um quadro de 0.5 s com `max_passos_por_quadro` = 4 (config de teste)
  - Then: exatamente 4 ticks, um aviso de passos cortados, acumulador < 1/60 depois
  - Given: laço aquecido
  - Then: `Assert.That(() => loop.Advance(dt), Is.Not.AllocatingGCMemory())`
  - Edge cases: escala 0 → nenhum tick e acumulador parado; escala 0.5 com quadro 1/30 → 1 tick; 600 quadros de 1/60 dão 600 ticks (acumulador `double` sem deriva)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/SimulationLoopTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## bootstrap-007

O orquestrador chama, a cada quadro, as etapas 1 (`IInterpolated.Interpolate(alpha)`), 2 (pose), 3 (peças presas a ossos), 4 (câmera), 5 (flush de eventos → liberações → nascimentos, só se nenhum passo rodou no quadro), 6 (despachante de apresentação) e 7 (`IUiFrameDriver.LateTick`), nessa ordem, sem alocar

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: ordem das etapas do `LateUpdate` (fakes de cada etapa gravando num registro comum)
  - Given: um `ILateFrameParticipant` falso por etapa 1–7 (o da 7 faz o papel do `IUiFrameDriver`), com `alpha` conhecido vindo do laço
  - When: o orquestrador roda um quadro em que nenhum passo rodou
  - Then: o registro é exatamente 1 (`Interpolate(alpha)` com o alpha do laço), 2, 3, 4, 5a flush → 5b liberações → 5c nascimentos, 6, 7 (`LateTick` do participante de UI)
  - Given: um quadro em que ao menos um passo rodou
  - Then: a etapa 5 inteira não é chamada; as demais sim, na mesma ordem
  - Given: orquestrador aquecido
  - Then: `Assert.That(() => orchestrator.LateTick(), Is.Not.AllocatingGCMemory())`
  - Edge cases: etapa sem nenhum inscrito é pulada sem erro; escala 0 (pausa) continua chamando 1, 4, 6 e 7 a cada quadro; vários `IInterpolated` recebem o mesmo alpha

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/LateFrameOrchestratorTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Smoke Test Scope

Compilar em batchmode, repetir EditMode e PlayMode de infraestrutura sem falhas, conferir matriz e fixtures. Exigir evidência de todos os critérios. Sem cena neste lote. Avaliar pausa pelo estado resultante. Confirmar 26 passos cortados em 0,5 s com teto de quatro e zero avisos ao atingir exatamente o teto.
