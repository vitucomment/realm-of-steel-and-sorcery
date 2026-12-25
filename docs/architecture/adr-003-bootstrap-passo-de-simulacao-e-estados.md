# ADR-003: Bootstrap, passo fixo de simulação e estados de jogo

## Status
Accepted

## Date
2026-12-24

## Last Verified
2026-12-25 (lote pós-stories). Verificação anterior: 2026-12-24 — contra Unity 6000.7.1f1 (referência local) e o GDD 59 aprovado em 71a91c6.

## Decision Makers
Igris (Claude Code), por delegação de Victor em 2026-12-24. Revisão: unity-specialist e technical-director (gate TD-ADR).
Vereditos: unity-specialist: BLOQUEADO (Transform simulado × visual) → corrigido. TD-ADR: CONCERNS → itens 1–7 fechados; ajustes finais de texto aplicados (2026-12-24).

## Summary
O jogo precisa de um dono único para o estado global, os relógios, a pausa e a ordem do passo de combate, sem singletons estáticos e sem depender do recarregamento de domínio. Decidimos uma cena persistente com uma raiz de composição que injeta os serviços, uma máquina de estados com fila de transições, e um **laço de simulação próprio em passo fixo de 1/60 s de tempo de jogo** que executa a ordem do GDD 5, com física em modo `Script` sincronizada dentro do passo e interpolação aplicada só a um filho visual de cada ator.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Core |
| **Layer** | Foundation |
| **Knowledge Risk** | HIGH — 6.6 passou a entrar no Play Mode sem recarregar domínio em projetos novos; 6.7 tornou o Input System pacote do núcleo |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md` (6.6: sem recarga de domínio; 6.7: Input System core), `breaking-changes.md`, `deprecated-apis.md` (Input legado), `current-best-practices.md`, `modules/input.md`, `modules/physics.md` (não cobre `simulationMode`) |
| **Post-Cutoff APIs Used** | Nenhuma API nova. Comportamentos pós-corte relevantes: Play Mode sem recarga de domínio (6.6) e Input System como pacote do núcleo (6.7, resumo). `Physics.simulationMode = SimulationMode.Script`, `Physics.Simulate`, `Physics.SyncTransforms`, `RuntimeInitializeLoadType.SubsystemRegistration`, `DefaultExecutionOrder` existem antes do corte, mas **não estão na referência local**: verificar no 6.7. `ActorId` não usa `GetInstanceID` (substituído por `EntityId` desde 6.4) |
| **Verification Required** | (1) `SimulationMode.Script` com `autoSyncTransforms` desligado e `Physics.SyncTransforms()` na etapa 3b deixa `CharacterController.Move` e as consultas de varredura coerentes no 6.7. (2) Entrar no Play Mode duas vezes seguidas sem recarga de domínio não vaza estado (teste do critério de zerar). (3) `SceneManager.LoadSceneAsync(..., LoadSceneMode.Additive)` e descarga mantêm a cena persistente. (4) Troca de mapas de ação do Input System por estado sem perder o atalho de pausa; desativar um mapa dispara `canceled` sem gerar pedido. (5) Callbacks de entrada com `ctx.time` atribuem o aperto ao passo correto a 30, 60 e 144 fps. (6) Active Input Handling = Input System |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | Nenhuma. Este ADR é a raiz do grafo: define as etapas do passo, que os ADRs 001 (lote de acertos, etapas 4–6) e 002 (`ActionPlayer.Tick`, etapa 3) ocupam. Eles dependem deste, não o contrário. *(Emenda de 2026-12-24, revisão independente C1.)* |
| **Enables** | ADR-004 (catálogo: inicializado primeiro pelo Bootstrap); ADRs de câmera, VFX e áudio (relógios e interpolação) |
| **Blocks** | Épicos de Bootstrap (59), Debug (56), Input (1) e de qualquer sistema com tempo de jogo |
| **Ordering Note** | Emendado pelo ADR-007 (composição por instaladores, Debug fora da lista). ADR-002 deixou o tamanho do passo para este ADR; aqui ele vira fixo. Os GDDs que testam a 30 e 60 Hz (Locomoção F2/F5) continuam válidos: a simulação é sempre 60 Hz, a taxa de renderização varia. *(Emenda de 2026-12-25, aceite do ADR-013)* Emendado pelo ADR-013 (UI de runtime): etapa 7 do `LateUpdate` (`IUiFrameDriver.LateTick`), gestos de pausa e de abrir o inventário no mapa `sistema`, mapa `ui` ligado só com tela aberta (§4 e §5) |

## Context

### Problem Statement
O GDD 59 exige um dono único do estado global, dois relógios (tempo de jogo e tempo real de interface), pausa por pedidos com motivos, escala de tempo combinada por pedidos (F1), passo manual de debug de 1/60 s, inicialização ordenada por dados e nenhum estado estático. O GDD 5 (regra 15) e o ADR-001 exigem uma ordem fixa por passo para que o mesmo aperto produza o mesmo resultado em qualquer taxa de quadros. Falta decidir quem executa esse passo e com que tamanho.

### Constraints
- Unity 6000.7.1f1; Play Mode sem recarga de domínio por padrão (6.6+).
- Padrão do projeto: injeção de dependência, nada de singletons estáticos.
- Nenhum sistema altera `Time.timeScale` diretamente (GDD 59, regra 10).
- Combate em quadros de referência de 60 Hz; janela de parry com precisão de 1/60 s.
- PC; monitores de 60 a 144 Hz ou mais.

### Requirements
- Máquina de estados Inicialização, Menu principal, Carregando, Jogando, Derrota, Encerrando, Erro, com fila e prioridade (regra 7).
- Pausa como modificador com contagem de pedidos (regra 8).
- `escala_tempo_jogo` por F1; passo manual F5 só sob pausa exclusiva de debug.
- Serviços ordenados por dados, obrigatórios e opcionais.
- Transição de cena por F2 com prontidão e `t_exibicao`.
- Ordem do passo do GDD 5 regra 15.

## Decision

### 1. Cena persistente e raiz de composição
A cena `Bootstrap` é a primeira do build e nunca descarrega. Ela contém um único `GameRoot` (MonoBehaviour) que, em `Awake`, cria os instaladores de módulo listados por tipo no asset `BootstrapConfig` (`IServiceInstaller`, ADR-007), roda os `Install` nessa ordem (cada um registra fábricas preguiçosas) e então resolve os serviços, injetados por construtor; ciclos são erro com diagnóstico. Só em Editor e build de desenvolvimento, depois disso, roda os `IDevInstaller` dos assemblies `*.DevTools` descobertos por atributo (ADR-007); o Debug (56) não está na lista do `BootstrapConfig`. *(Emendado pelo ADR-007, 2026-12-24.)* Cenas de conteúdo entram e saem com `SceneManager.LoadSceneAsync(..., LoadSceneMode.Additive)`. Objetos de cena recebem dependências por um `SceneContext` da própria cena, que pede ao `GameRoot` os serviços registrados; nenhum `static` guarda estado de jogo. Campos estáticos inevitáveis são zerados num método `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.

### 2. Máquina de estados e fila de transições
`GameStateMachine` (C# puro) é a única que muda o estado. Pedidos entram numa fila e são resolvidos uma vez por quadro de renderização, **antes** do laço de simulação, pela prioridade Encerrar > Erro > Derrota > Carregar cena > pausa. Publica `StateChanged(anterior, novo, motivo)`.

### 3. Relógios
`GameClock` expõe `GameTime` (para na pausa, segue F1) e `UiTime` (tempo real, não escalado). `Time.timeScale` fica em 1 sempre; só nosso relógio escala. Pedidos de lentidão e de pausa são objetos com dono e motivo; F1 é aplicada no início de cada quadro.

### 4. Laço de simulação em passo fixo
`SimulationLoop` roda em `Update` do `GameRoot`, com ordem de execução mais cedo que qualquer script de jogo:

```
acumulador += Time.unscaledDeltaTime × escala_tempo_jogo     (0 na pausa)
passos = 0
enquanto acumulador ≥ 1/60 e passos < max_passos_por_quadro:
    Tick(1/60)          // ordem do GDD 5, regra 15
    acumulador −= 1/60; passos++
se passos == max: descartar o excesso do acumulador e registrar aviso
alpha = acumulador / (1/60)   // para interpolação visual
```

`Tick(dt)`:
0. **Pré-passo do registro de atores** *(emenda do ADR-009)*: liberações e nascimentos pendentes são aplicados, na ordem da fila, antes de qualquer etapa.
1. Input (1) e IA (20) criam pedidos (Input lê o que o Input System acumulou desde o último passo).
2. Arbitragem (5): forçados e buffer, ordens ao 4.
3. `ActionPlayer.Tick` de todos os atores em ordem de `ActorId` (ADR-002): tempo, giro, root motion aplicado pela Locomoção (3) com colisão, eventos em lote. *(Emenda de 2026-12-25, conflito C14: conforme a emenda C5 do ADR-002, o `Tick` só avança o tempo e entrega o root motion local à raiz; o giro é aplicado pela Locomoção (3), dona do yaw, antes do `Move`.)* A Locomoção também integra a velocidade livre dos atores em Livre nesta etapa.
   - **3b.** `Physics.SyncTransforms()` (com `autoSyncTransforms` desligado), para as consultas verem as posições finais. Não há `Physics.Simulate` no MVP: não existem corpos dinâmicos no combate. Quando o VS trouxer ragdoll (19), `Physics.Simulate(dt)` entra nesta subetapa.
4. Golpes (12/22) varrem janelas pelo `ICombatSkeleton` (ADR-002).
5. Dano (15) resolve o lote (ADR-001).
6. Soltura de guarda e enfileiramento dos forçados e dos pedidos feitos durante o passo para o próximo.

A numeração 1–6 é a da regra 15 do GDD 5 e é o valor de `SimStage`; 3b é `SimStage.PhysicsSync`.

**6b `SimStage.EventFlush`** *(emenda do ADR-008, 2026-12-24)*: depois de todos os participantes da etapa 6, o `SimulationLoop` esvazia os canais de eventos de passo (`IStepEventSink<T>`) na ordem fixada nos dados da composição, com buffer duplo (o que nasce em `OnEvents` sai no lote seguinte). Se nenhum passo rodou no quadro (pausa, menu, console), o mesmo flush roda no `LateUpdate`, antes do despachante de apresentação.

A etapa 3 chama `ActionPlayer.Tick(double gameDelta, out RootMotionDelta)` do ADR-002, contrato congelado: este ADR só fornece `gameDelta = 1/60` e a ordem por `ActorId`.

Depois do laço, em `LateUpdate`, numa ordem fixa por `DefaultExecutionOrder` no orquestrador (e não espalhada em scripts):
1. Interpolação visual: cada ator tem uma **raiz de simulação** (Transform com `CharacterController` e hurtboxes lógicas, movida só dentro do `Tick`) e um **filho visual** (malha, `Animator`, peças). Só o filho visual recebe a posição e o giro interpolados entre o penúltimo e o último passo por `alpha`, como deslocamento local relativo à raiz. A raiz nunca é escrita fora do `Tick`.
2. Pose dos atores visíveis: `Pose(t_visual)` com `t_visual = t_acao_anterior + alpha × (t_acao_atual − t_acao_anterior)`, calculado aqui e passado ao ADR-002; a pose nunca escreve no núcleo.
3. Peças de equipamento presas a ossos e efeitos que seguem ossos (leem a pose recém-escrita).
4. Câmera própria (ADR-005), chamada aqui pelo orquestrador, seguindo o filho visual interpolado.
5. Se nenhum passo rodou neste quadro: flush dos eventos de passo (ADR-008) → liberações → nascimentos do registro (ADR-009), nessa ordem.
6. Despachante de apresentação (ADR-006): entrega ao VFX e ao Áudio os pedidos feitos nos passos deste quadro.
7. *(Emenda de 2026-12-25, aceite do ADR-013)* UI (ADR-013 §3): o orquestrador chama `IUiFrameDriver.LateTick()`, que monta o `UiFrame` (tempo real, `GameTime`, pausa, estado) e percorre, em ordem fixa, a pilha de telas e os apresentadores do HUD. Vem depois da câmera (4), para o marcador projetar com a câmera final do quadro, e do despachante (6), para os view models já terem os eventos deste quadro. Nada nas etapas 1 a 6 muda. O `IUiFrameDriver` é o único consumidor de UI que recebe `IGameClock` e `IGameState`.

**Passo manual de debug.** Sob pausa exclusiva de debug, cada F5 aceito executa exatamente um `Tick(1/60)` sem tocar o acumulador e sem ativar o mapa de gameplay; depois dele, `alpha = 1`. O acumulador é `double`.

**Teto de passos.** `max_passos_por_quadro` vem de dados: 5 em release, 16 em desenvolvimento, para o multiplicador de debug 4× (F1) funcionar a 30 fps. Se o teto cortar passos, o Debug (56) mostra o aviso na tela.

**Tempo na Derrota e em estados sem jogo.** `escala_tempo_jogo` também é zero fora de Jogando, por uma fonte interna do `GameClock` ligada ao estado. Ao entrar em Derrota, essa fonte espera `t_congelar_derrota` (0,5 s de tempo real, a dessaturação da art bible) antes de zerar; nesse intervalo o mundo corre a 1× sem input de gameplay.

**Adaptadores de tempo.** Como `Time.timeScale` fica em 1, o que roda no relógio da engine não para sozinho. O `GameTimeBridge` é o **único escritor** de velocidade e pausa nesses componentes, a cada quadro: VFX Graph (`playRate = GameScale × EffectiveSpeed` do ator dono, ou só `GameScale` se solto; instâncias registradas pelo VFX, ADR-006), `ParticleSystem` se houver (`main.simulationSpeed`), `PlayableDirector` de cena, e áudio de mundo por `AudioListener.pause` (fontes de UI com `ignoreListenerPause`; `AudioMixer.updateMode = UnscaledTime`). Rigidbodies, se houver, usam `RigidbodyInterpolation.None`.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`.
- (12) Passo manual e `mult_debug`: `ISimulationDebugControl { bool RequestSingleStep(); float DebugTimeScale { get; } void SetDebugTimeScale(float multiplier); int StepsClippedLastFrame { get; } }` em `Realm.Foundation.Bootstrap`. `RequestSingleStep` só é aceito sob pausa exclusiva de debug (único pedido de pausa ativo com `PauseReason.Debug`); roda um `Tick(1/60)` no próximo `Update`, depois da fila de transições, fora do acumulador, com `alpha = 1`. `SetDebugTimeScale` limita a 0,1–4 e entra como fator da F1. Só `*.DevTools` o resolvem.
- (17) `Time.fixedDeltaTime` não é reservado a ninguém: nenhum código escreve nele, nem o Bootstrap (com `SimulationMode.Script` não tem efeito).
- (18) O orquestrador do `LateUpdate` chama participantes por `ILateFrameParticipant { LateStage Stage { get; } void LateTick(); }` e `LateStage`, em Abstractions; a lista congela na composição. `IUiFrameDriver` (ADR-013) estende esse contrato, porque o Bootstrap não pode referenciar `Realm.Presentation.Ui`.

### 5. Input por estado
O Input System (pacote do núcleo no 6.7) mantém um `InputActionAsset` com mapas `gameplay`, `ui`, `sistema` e `debug`. O `GameStateMachine` ativa os mapas por estado a partir de dados. O Input System roda no modo de atualização padrão (dinâmico, por quadro), porque a interface precisa de entrada na pausa. O Input (1) grava **bordas** (`started`, `performed`, `canceled`) por callback num buffer próprio, com `ctx.time`; a etapa 1 de cada `Tick` consome as bordas com tempo ≤ fim daquele passo (o laço calcula, para cada passo do quadro, o instante real correspondente ao seu fim, interpolando entre o início e o fim do quadro pela fração do acumulador consumida; isso vale também sob lentidão de F1), e cada borda é consumida uma vez só, mesmo com 0 ou vários passos no quadro. Valores contínuos (movimento) são lidos com `ReadValue` no próprio passo. Bordas `canceled` geradas pela desativação de um mapa são descartadas. **Nunca** usar `wasPressedThisFrame` para gameplay. ~~Teclas da pausa vão para o mapa `ui` e nunca chegam ao buffer.~~ *(Emenda de 2026-12-25, aceite do ADR-013)* Os gestos que abrem telas a partir do jogo (menu de pausa e abrir o inventário) vão para o mapa `sistema`, que fica ligado em Jogando e nunca é lido pelo UI Toolkit; continuam fora do buffer de gameplay. O mapa `ui` é o mapa que a navegação nativa do UI Toolkit lê (ações de projeto, `InputSystem.actions`, com os nomes Navigate, Submit, Cancel, Point, Click, ScrollWheel), e por isso fica ligado **só quando há tela no topo da pilha**; com o mapa `ui` ligado em Jogando, WASD e setas navegariam a UI no meio da luta. O `InputActionAsset` deste ADR é atribuído como ações de projeto no Editor (só aceita atribuição em Edit Mode) e, como no player todos os mapas vêm habilitados, o `GameStateMachine` aplica a ativação por estado já no Bootstrap. Os gestos de dentro das telas (abas, ação secundária, fechar) vêm do mapa `ui`; o Input (1) junta as bordas dos dois mapas no `IUiCommandSource` (ADR-007, Abstractions), com consumo único no `LateTick` da UI.

**Soltura de guarda na pausa (GDD 5, regra 15.6).** Ao entrar em pausa, o Input (1) guarda se Defesa estava segurada. Ao sair, se não estiver mais, emite uma borda de soltura com o tempo da retomada, consumida **na etapa 6 do primeiro `Tick`, fora do buffer da arbitragem** (GDD 5, regra 15.6). O relógio não avança na pausa.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`.
- (19 + 29) O instantâneo de entrada do passo e a intenção de movimento moram em Abstractions: `InputStepSnapshot { long StepIndex; float CameraYawDeg; ActorId LockTarget; MoveIntent PlayerIntent; }` com `IInputSnapshotReader { ref readonly InputStepSnapshot Current { get; } }` (implementado pelo Input, montado na etapa 1); `MoveIntent { Float2 DirectionWorldXZ; float Intensity; bool Running; ActorId FacingTarget; }` com `IMoveIntentSink { void SetIntent(ActorId actor, in MoveIntent intent); }` (implementado pela Locomoção; Input e IA chamam na etapa 1). A intenção vale só no passo em que foi dada (sem chamada, zero). Não existe referência `Realm.Core.Input` → `Realm.Core.Locomotion`.
- Soltura de guarda na pausa: vale o texto acima (borda na retomada, consumida na etapa 6); o critério 8 do GDD 1 está desatualizado.

### Architecture Diagram

```
Cena Bootstrap (persistente)
  GameRoot ── instaladores por BootstrapConfig ──► Catálogo(6) → Input(1) → Áudio(52) → …
           └─ só Editor/dev: IDevInstaller descobertos ──► DevTools(56)   (ADR-007)
    ├ GameStateMachine (fila, prioridades, StateChanged)
    ├ GameClock (GameTime, UiTime, pausa, lentidão F1)
    ├ SceneTransitioner (fade, aditivo, prontidão, F2)
    └ SimulationLoop
         Update:  fila de transições → acumulador → Tick(1/60) × n
         LateUpdate: interpolação → Pose() → câmera → flush sem passo → despachante → UI (etapa 7, ADR-013)
Cenas aditivas (arena, zonas) ── SceneContext ── pede serviços ao GameRoot
```

### Key Interfaces

```csharp
public interface IGameClock {
    double GameTime { get; }   double UiTime { get; }
    float GameScale { get; }   // F1
    bool IsPaused { get; }
    IDisposable RequestPause(PauseReason reason);         // Dispose retira o pedido
    IDisposable RequestSlowdown(float value, float gameSeconds);
}
public interface IGameState {
    GameStateId Current { get; }
    void RequestTransition(TransitionRequest request);
    event Action<GameStateId, GameStateId, TransitionReason> StateChanged;
}
/// Sistemas que rodam dentro do passo, registrados com a etapa de 1 a 6.
public interface ISimulationStep { SimStage Stage { get; } void Step(in SimTick tick); }
public readonly struct SimTick { public readonly long Index; public readonly float Dt; /* 1/60 */ }
public interface IReadinessParticipant { string Name { get; } bool IsReady { get; } }
/// Captura a raiz de simulação ao fim de cada Tick; Interpolate escreve só no filho visual.
public interface IInterpolated { void Capture(); void Interpolate(float alpha); }
```

### Implementation Guidelines
- Todo sistema com tempo de jogo **must** rodar dentro de `ISimulationStep.Step` ou ler `IGameClock.GameTime`; **must never** usar `Time.deltaTime`, `Time.time`, `FixedUpdate` ou corrotinas com `WaitForSeconds` para lógica de jogo.
- **Must never** alterar `Time.timeScale` nem `Time.fixedDeltaTime`; a escala é do `GameClock`.
- A física **must** estar em `SimulationMode.Script` com `autoSyncTransforms` desligado; sincronização só na etapa 3b. Exceção única (ADR-010): `ILocomotionTeleport` desliga e religa o `CharacterController` de um ator para escrever a raiz, na etapa 3 ou entre passos.
- **Must never** guardar estado de jogo em campo `static`; o que for inevitável **must** ser zerado em `SubsystemRegistration`.
- Serviços **must** ser C# puro injetado por construtor e testáveis em EditMode; MonoBehaviours são adaptadores finos.
- A fila de transições **must** ser resolvida antes do laço de simulação no mesmo quadro.
- Menus, fades e telas de carga **must** usar `UiTime`.
- *(Emenda de 2026-12-25, aceite do ADR-013)* A UI **must** rodar só na etapa 7 do `LateUpdate`, por `IUiFrameDriver.LateTick`; o mapa `ui` **must** ficar desligado sem tela aberta, e os gestos de pausa e de abrir o inventário **must** estar no mapa `sistema`.
- `max_passos_por_quadro` **must** vir de dados (padrão 5); o excesso é descartado, nunca acumulado.
- Atores **must** separar raiz de simulação e filho visual; `IInterpolated` **must** escrever só no filho visual. **Must never** escrever na raiz fora do `Tick`.
- Gameplay **must** consumir entrada pelo buffer de bordas do Input (1); **must never** usar `wasPressedThisFrame`/`WasPressedThisFrame`.
- Eventos estáticos da engine (`SceneManager.sceneLoaded`/`sceneUnloaded`, `Application.focusChanged`/`quitting`, `InputSystem.onDeviceChange`) **must** ser desinscritos no `Dispose` do serviço e limpos em `SubsystemRegistration`.
- No Editor, apertar Play em qualquer cena **must** iniciar pela cena Bootstrap (`EditorSceneManager.playModeStartScene`), que depois carrega a cena aberta.
- `BootstrapConfig` **must never** ser alterado em runtime.
- `Application.runInBackground` **must** ser `true`, para a perda de foco ser tratada pela regra 16 do GDD 59 e não pelo congelamento da engine.
- `ActorId` **must** ser atribuído pelo registro de atores (ADR-009), nunca por `GetInstanceID`/`EntityId`. *(Emenda de 2026-12-25, conflito C14 da revisão independente: o texto citava "registro de atores (ADR-001)"; o dono do registro e do `ActorId (Slot, Generation)` é o ADR-009 §1. Nenhuma decisão muda.)*

## Alternatives Considered

### Alternative 1: Passo variável no `Update` com `Time.deltaTime` escalado
- **Description**: Um `Tick(dt)` por quadro de renderização.
- **Pros**: Sem interpolação; latência mínima de entrada.
- **Cons**: Resultados de combate dependem da taxa de quadros (varreduras de golpe, integração da locomoção, arredondamento de janelas); passo de 1/144 s e 1/30 s divergem; testes deterministas ficam frágeis; ADR-001 perde reprodutibilidade.
- **Rejection Reason**: O combate é decidido por quadros de 60 Hz; um passo variável cria diferenças de resultado entre máquinas.

### Alternative 2: `FixedUpdate` com `Time.fixedDeltaTime = 1/60` e `Time.timeScale` para pausa e lentidão
- **Description**: Usar o passo fixo da engine.
- **Pros**: Menos código; física automática.
- **Cons**: A ordem entre scripts em `FixedUpdate` depende da ordem de execução da engine e não garante a sequência do GDD 5; pausa e lentidão via `timeScale` afetam UI e áudio e violam a regra 10; passo manual de debug não existe; `fixedDeltaTime` muda com a escala se mal configurado.
- **Rejection Reason**: Perde o controle da ordem e mistura relógio de jogo com relógio de interface.

### Alternative 3: Framework de injeção de terceiros (ex.: VContainer, Zenject)
- **Description**: Contêiner de DI completo.
- **Pros**: Escopos por cena prontos.
- **Cons**: Dependência externa sem garantia no 6.7; o MVP tem ~10 serviços.
- **Rejection Reason**: Uma raiz de composição manual cobre o MVP; reavaliar no Vertical Slice se o número de serviços crescer.

## Consequences

### Positive
- Mesmo resultado de combate em qualquer taxa de quadros; testes de PlayMode com passo fixo reproduzem o jogo.
- Pausa, lentidão e passo de debug saem de um lugar só.
- Sem dependência de recarga de domínio.

### Negative
- Interpolação visual adiciona até 1/60 s de atraso de exibição e exige `IInterpolated` nos atores.
- Física manual: tudo que usa física precisa passar pelo laço.
- Tudo que roda no relógio da engine (partículas, VFX Graph, áudio) precisa do `GameTimeBridge`.
- Atores têm dois níveis de Transform (raiz de simulação e filho visual).
- Em lentidão forte (0,05), passos ficam espaçados; sem interpolação a imagem gaguejaria.

## Risks
- **Espiral da morte com quadros lentos.** Mitigação: `max_passos_por_quadro` e descarte do excesso, com aviso no log de desenvolvimento.
- **Latência de entrada percebida.** Mitigação: bordas com `ctx.time` entram no passo correspondente; medir no Nível 0 (Input 1, CA17).
- **Câmera:** resolvida pelo ADR-005 (câmera própria, sem Cinemachine).
- **Comportamento de `SimulationMode.Script` no 6.7 não verificado localmente.** Mitigação: teste de fumaça no primeiro sprint com `CharacterController` e varreduras.
- **Plugins ou pacotes que assumem `FixedUpdate`.** Mitigação: não usar física de terceiros no MVP; o Cinemachine, se usado, segue em `LateUpdate`.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| bootstrap-e-estados-de-jogo.md | Regras 1–5: cena persistente, ordem por dados, falhas, sem estático, cena inicial | `GameRoot` + `BootstrapConfig`; zerar em `SubsystemRegistration` |
| bootstrap-e-estados-de-jogo.md | Regras 6–7: dono único e fila com prioridade | `GameStateMachine` resolvida antes do laço |
| bootstrap-e-estados-de-jogo.md | Regras 8–10 e F1: pausa por pedidos, relógios, escala por pedidos, passo manual | `GameClock` com pedidos descartáveis; `timeScale` intocado; F5 executa um `Tick` |
| bootstrap-e-estados-de-jogo.md | Regra 11: input por estado, sem teclas da pausa no buffer | Mapas por estado; pedidos só dentro do `Tick` |
| bootstrap-e-estados-de-jogo.md | Regras 12–13 e F2: transição aditiva com prontidão e tela mínima | `SceneTransitioner` com `IReadinessParticipant` e `UiTime` |
| frame-data-e-arbitragem.md | Regra 15: ordem fixa do passo | `Tick` com etapas 1–6 em ordem |
| debug-e-balanceamento.md | Regra 8: passo único de 1/60 s sob pausa exclusiva | `Tick(1/60)` manual sem acumulador |
| locomocao.md | Integração estável a 30 e 60 Hz | Simulação sempre a 60 Hz; renderização livre |

## Performance Implications
- **CPU**: até `max_passos_por_quadro` passos por quadro; a 60 fps, 1 passo. Interpolação: O(atores visíveis).
- **Memory**: um estado anterior por ator interpolado.
- **Load Time**: inicialização sequencial dos serviços; o catálogo domina.
- **Network**: não se aplica.

## Migration Plan
Sem código de jogo na raiz ainda. O projeto Unity em `realm-of-steel-and-sorcery/` recebe a cena `Bootstrap` como cena 0 do build.

## Validation Criteria
- EditMode: F1 (0,1 e pausa → 0), prioridade da fila, F2 (0,6 s → 2,35 s).
- PlayMode: o mesmo roteiro de input gravado produz os mesmos acertos a 30, 60 e 144 fps de renderização, sem aperto perdido nem duplicado.
- PlayMode: a posição da raiz de simulação após N passos é idêntica com e sem interpolação visual ligada.
- PlayMode: na Derrota, o mundo corre 0,5 s e congela; partículas e áudio de mundo param com o jogo pausado.
- PlayMode: entrar duas vezes no Play Mode sem recarga de domínio começa do mesmo estado.
- PlayMode: F5 sob pausa de debug avança exatamente um passo; com perda de foco, nenhum.

## Related
- ADR-001 — resolução de acertos.
- ADR-002 — execução de ações e animação.
- ADR-004 — catálogo de conteúdo.
- ADR-013 — UI de runtime; emenda este ADR na aceitação (etapa 7 e mapas `sistema`/`ui`). *(Emenda de 2026-12-25, aceite do ADR-013)*
- GDDs: `design/gdd/bootstrap-e-estados-de-jogo.md`, `design/gdd/frame-data-e-arbitragem.md`, `design/gdd/debug-e-balanceamento.md`, `design/gdd/input-e-controlador-do-jogador.md`.
