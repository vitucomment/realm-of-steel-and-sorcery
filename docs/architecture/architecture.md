# Realm of Steel and Sorcery — Arquitetura-mestre

## Document Status
- Version: 1.3 (v1.1: gates TD-ARCHITECTURE e LP-FEASIBILITY; v1.2: alinhada aos ADRs 007 e 008; v1.3: alinhada aos ADRs 009 e 010)
- Last Updated: 2026-12-24
- Engine: Unity 6000.7.1f1 (6.7 LTS), URP, C#, PC
- Autor: Igris (Claude Code), por delegação de Victor (modo autônomo, 2026-12-24)
- GDDs Covered: os 22 GDDs do MVP aprovados em 71a91c6 (sistemas 1, 2, 3, 4, 5, 6, 10, 12, 13, 15, 16, 18, 20, 21, 35, 36, 37, 50, 52, 56, 58, 59)
- ADRs Referenced: ADR-001 a ADR-010 (todos Proposed)
- Linha de base de requisitos: [tr-baseline-provisorio.md](tr-baseline-provisorio.md) — 89 requisitos, IDs provisórios (registro TR vazio; `/architecture-review` dá os IDs permanentes)
- TD-ARCHITECTURE: 2026-12-24 — CONCERNS na v1 (setas para cima não declaradas, coluna de consumo ambígua, 56 Debug referenciando todos, lacunas do registro). Itens 1–4 resolvidos na v1.1; itens 5 e 6 também aplicados. Item 7 (aceitação dos ADRs) segue o caminho normal.
- LP-FEASIBILITY: 2026-12-24 — CONCERNS, sem INFEASIBLE. Volume de infraestrutura antes do primeiro golpe e APIs pós-corte não verificadas. Resposta: spike de verificação antes da aceitação e corte do MVP (seção "Viabilidade").

## Engine Knowledge Gap Summary

O modelo conhece a Unity até ~2022 LTS; a versão fixada (6.7, dezembro de 2026) é posterior ao corte. A referência local foi escrita para 6.3 e só em parte reverificada para 6.7.

| Risco | Domínio | O que muda para nós | Onde foi tratado |
|---|---|---|---|
| HIGH | Animation | Playables Delay removido no 6.7; módulo local recomenda Mecanim e não cobre mixers nem camada aditiva Humanoid | ADR-002 (grafo manual, sem Delay; verificação no 1º sprint) |
| HIGH | Core | Play Mode sem recarga de domínio (6.6+); `EntityId` substitui `InstanceID` (6.4) | ADR-003 (sem estático, `SubsystemRegistration`, `ActorId` próprio) |
| HIGH | Input | Input System vira pacote do núcleo (6.7, resumo) | ADR-003 (bordas por callback) |
| HIGH | Rendering | Render Graph obrigatório no URP (modo de compatibilidade saiu no 6.4); Surface Cache GI substitui Enlighten | ADR-006 (Renderer Feature em Render Graph) |
| HIGH | Audio | APIs antigas viraram erro no 6.7 (`isReadyToPlay`, `SetDSPBufferSize`) | ADR-006 |
| MEDIUM | Physics | `SimulationMode.Script`, `SyncTransforms` fora da referência local; `CharacterController.Move` com `Script`, `minMoveDistance = 0`, teleporte com `autoSyncTransforms` desligado | ADR-003 e ADR-010 (verificação) |
| MEDIUM | Navigation | NavMesh não reverificado para 6.7 | ADR pendente (IA) |
| MEDIUM | UI | UI Toolkit de runtime ganhou recursos no 6.7 (resumo) | ADR pendente (HUD) |
| MEDIUM | Addressables/VFX Graph | Versões de pacote compatíveis com 6.7 não verificadas | ADR-004, ADR-006 (verificação) |

Correção registrada: a referência local confundia o "Legacy Particle System" (emissores removidos em 2018.3) com o `ParticleSystem` atual. Corrigida em 2026-12-24.

## System Layer Map

```
┌───────────────────────────────────────────────────────────────────────┐
│ PRESENTATION   10 VFX · 52 Áudio · 50 HUD de combate                    │
├───────────────────────────────────────────────────────────────────────┤
│ FEATURE        12 Ataque · 13 Defesa · 16 Postura · 18 Impacto          │
│                20 IA · 21 Chefes · 35 Inventário · 36 Equipamento       │
│                37 Loot                                                  │
├───────────────────────────────────────────────────────────────────────┤
│ CORE           5 Frame data · 1 Input · 3 Locomoção · 2 Câmera          │
│                58 Atributos · 15 Dano                                   │
├───────────────────────────────────────────────────────────────────────┤
│ FOUNDATION     59 Bootstrap (passo, estados, relógios) · 6 Catálogo     │
│                4 Animação (ActionPlayer) · 56 Debug                     │
├───────────────────────────────────────────────────────────────────────┤
│ PLATFORM       Unity 6.7 (URP, Input System, Playables, Physics,        │
│                VFX Graph, AudioMixer, Addressables), Windows            │
└───────────────────────────────────────────────────────────────────────┘
```

**Por que assim.** A camada indica o quão cedo o sistema precisa existir e quem pode depender de quem (só para baixo).
- **Foundation** reúne o que todo o resto chama e que integra a engine: o laço de simulação e os relógios (59), o catálogo (6), o relógio de ação e a pose (4) e as ferramentas de inspeção (56). O Debug fica aqui porque instrumenta todas as camadas e precisa existir antes do primeiro teste jogável; o código dele é condicional e não vai para o build final.
- **Core** é o combate sem conteúdo: arbitragem (5), entrada (1), movimento (3), câmera (2), atributos (58) e o pipeline de dano (15). Nada aqui conhece um golpe ou um inimigo específico.
- **Feature** são as mecânicas que usam o Core com conteúdo: golpes, defesa, postura, impacto, IA, chefes e a economia de equipamento.
- **Presentation** só lê e desenha: efeitos, som e HUD. Nunca escreve em estado de simulação.

**Sistemas em domínios de risco** (Foundation e Core): 4 → Animation HIGH; 59 → Core/Input HIGH; 6 → Addressables MEDIUM; 3 e 15 → Physics MEDIUM; 2 → Physics MEDIUM; 1 → Input HIGH.

**Alternativa considerada:** pôr 4 (Animação) no Core. Rejeitada porque o ADR-002 é dependência de 3, 5, 12, 13, 18 e 20; deixá-lo no Core esconderia que ele precisa vir antes de todo o combate.

## Module Ownership

### Foundation

| Módulo | Owns | Exposes | Depende de | Engine APIs (risco) |
|---|---|---|---|---|
| 59 Bootstrap | Estado de jogo, fila de transições, relógios, pausa, lentidão, laço de simulação, interpolação, `GameTimeBridge` | `IGameState`, `IGameClock`, `ISimulationStep` (registro por etapa), `IReadinessParticipant` | `BootstrapConfig` (referência direta). Recebe Vitória/Derrota pela própria interface `IGameOutcomeSink`, que o 15 chama (seta para baixo) | `SceneManager.LoadSceneAsync` aditivo, `Physics.simulationMode`/`SyncTransforms` (MEDIUM, verificar), `RuntimeInitializeOnLoadMethod` (verificar), `AudioListener.pause` |
| Registro de atores | `ActorId (Slot, Generation)`, slots ativos em ordem, filas de nascimento e liberação, contador de geração monotônico | `IActorRegistry`, `ISpawnResultSink`, `IActorLifecycleParticipant` (Abstractions) | Lista da arena, `ArenaSpawner` (pool por arquétipo) | Nenhuma direta (o spawner usa `Transform` contêiner inativo) |
| 6 Catálogo | Definições, índices, apelidos, handles, versão | `IContentCatalog` | `CatalogManifest` | `ScriptableObject`, `Object.Instantiate`, `AssetReferenceT<T>` (MEDIUM), `IPreprocessBuildWithReport` (verificar), `TypeCache` (Editor) |
| 4 Animação | `t_acao`, `quadro_ref`, cursor de eventos, trilhas de raiz e de combate em uso, grafo de pose | `IActionClock`, `IActionPlayer`, `ICombatSkeleton`, `RootMotionDelta`, lote de `FrameEvent` | Definições `acao` do 6, `IGameClock` do 59. Chamado por 5 (ordens), 3 (intenção) e 18 (velocidade local) pela própria API; essas chamadas não são dependências do 4 | `PlayableGraph` Manual, `AnimationClipPlayable`, `AnimationMixerPlayable`, `AnimationLayerMixerPlayable`, `AnimationScriptPlayable` (HIGH, verificar mixers e aditiva) |
| 56 Debug | Console, painéis, sobreposições, pausa de debug, recarga | `IDevRegistry` (núcleo `Realm.Foundation.DevTools`) e extensões `*.DevTools` por módulo | O núcleo: `IGameClock`, `IContentCatalog`. Cada extensão: o próprio módulo (só pela `internal I<Módulo>DevView`) e o núcleo. Nada de runtime referencia `*.DevTools` | Gizmos/linhas em runtime; `defineConstraints UNITY_EDITOR \|\| DEVELOPMENT_BUILD` (ADR-007) |

### Core

| Módulo | Owns | Exposes | Depende de | Engine APIs (risco) |
|---|---|---|---|---|
| 5 Frame data | Buffer de pedidos por ator (idade inteira em quadros de ação), estado de combate, arbitragem com `forcedNext`/`forcedNow`, consultas por intervalo (prev,cur] | `IActionArbiter` (leitura, em Abstractions), `IActionRequestSink`, `IForcedRequestSink`, canal `CombatStateChanged` (ADR-009) | `IActionClock` e `ActionFinished` (4), pedidos do 1/20, forçados do 15/16/18, super armor decidida pelo 18, registro de atores | Nenhuma direta |
| 1 Input | Buffers de bordas (gameplay e câmera), mapas por estado, instantâneo de entrada do passo | Pedidos por categoria ao 5, intenção ao 3 | Input System, `ICameraState.Yaw` | Input System (HIGH: pacote do núcleo) |
| 3 Locomoção | Velocidade livre, empurrões (F5 analítica), aplicação de movimento com colisão, bloqueio e separação entre atores em C# (XZ), raiz atual e anterior | Intenção publicada ao 4, `ILocomotionReader`, `IPushSink`, `ILocomotionTeleport` (ADR-010) | `RootMotionDelta` (4), intenção (1/20), mobilidade e giro (5), empurrão do 18 | `CharacterController.Move` na camada `ActorBody` (MEDIUM, fora do `FixedUpdate`) |
| 2 Câmera | Órbita, enquadramento, trava, colisão, tremor | `ICameraState`, `ICameraShake`, `LockOnRegistry` | Filho visual do jogador, `ILockOnCandidate` | `Camera`, `Physics.SphereCast`/`Linecast` NonAlloc |
| 58 Atributos | Fichas por ator, modificadores, recursos (vida, mana, postura) | `IAttributeReader`, `IResourceReader`; escrita em `Realm.Core.Attributes.Writing` (`IResourceWriter`, `IModifierWriter`), referência restrita pela matriz; canais `AttributeChanged`/`ResourceChanged` | Definições `atributos` (6) por `IDataCatalog<T>`, Abstractions. Equipamento e efeitos empurram modificadores (seta para baixo) | Nenhuma (`noEngineReferences`, ADR-008) |
| 15 Dano | Pipeline de acerto, ordem do lote, estado Vivo/Morto | Eventos de dano, morte e limiar de fase; interfaces de estágio próprias (`IDefenseStage`, `IPostureStage`, `IImpactStage`, `IPhaseThresholdProvider`) | 5, 58, `IGameOutcomeSink` do 59. Pacotes do 12 chegam pela API do 15; 13, 16, 18 e 21 implementam as interfaces de estágio e se registram (inversão) | Nenhuma |

### Feature

| Módulo | Owns | Exposes | Depende de | Engine APIs (risco) |
|---|---|---|---|---|
| 12 Ataque | Seleção de golpe, hitboxes, varredura (F2), `golpe_id` | Pacotes de acerto ao 15, `ICombatShapeQuery` | `ICombatSkeleton` (4), raiz atual e anterior (3), janelas (5), definições `golpes` (6) | Nenhuma (cápsulas matemáticas sobre `ICombatSkeleton`, ADR-010) |
| 13 Defesa | Regras de esquiva, parry, bloqueio | Respostas ao estágio 2 do 15 | Janelas (5), soltura de guarda (1) | Nenhuma |
| 16 Postura | Regras de postura e quebra | Pedido forçado de quebra (5), canal de fração e estado | Postura (58) via `Writing`, decide a quebra pelo `ResourceChange`; resultado do 15 | Nenhuma |
| 18 Impacto | Hit-stop, níveis de reação, super armor (decide por intervalo, ADR-009) | Pedidos de velocidade local (4), reação forçada (5), empurrão ao 3 (`IPushSink`), tremor (2), lentidão (59) | Resultado do 15, `GetSuperArmorLevel` (5) | Nenhuma |
| 20 IA | Decisão, percepção, navegação, RNG por inimigo | Pedidos ao 5 e intenção ao 3 (mesmas saídas do jogador) | Consultas do 5 (atrasadas), raiz do jogador | NavMesh, consultas físicas nas camadas do ADR-010 (decisão no ADR-011) |
| 21 Chefes | Fase por ator, padrões, ponto fraco | Próximo limiar ao 15, `IsLockable` ao 2 | IA (20), Dano (15), Postura (16) | Nenhuma |
| 35 Inventário | Instâncias de item, marcas `novo`/`equipada` | API de instâncias e eventos | Catálogo (6) | Nenhuma |
| 36 Equipamento | Peças equipadas, troca pendente, malhas | Evento "equipamento mudou" | Inventário (35), Atributos (58), Animação (4) | `SkinnedMeshRenderer` (ADR pendente) |
| 37 Loot | Drops determinísticos, objetos de coleta | Pedidos ao 35 e 36 | Morte (15), IA (20) | Pool de objetos (ADR pendente) |

### Presentation

| Módulo | Owns | Exposes | Depende de | Engine APIs (risco) |
|---|---|---|---|---|
| 10 VFX | Pool de `VisualEffect`, orçamento contábil, `SignalRenderer` | — | `IPresentationQueue`, `IActionClock`, `ICameraState` | VFX Graph (MEDIUM, versão), Renderer Feature Render Graph (HIGH) |
| 52 Áudio | Pool de fontes, barramentos, variação, repetição | — | `IPresentationQueue` | `AudioSource`, `AudioMixer`, `AudioSettings.GetConfiguration`/`Reset` (HIGH) |
| 50 HUD | Documentos de UI, view models | — | Eventos de 58, 15, 16, 21, 2, 37 | UI Toolkit runtime (ADR pendente) |

### Dependências

```
Presentation:  10 VFX ─┐   52 Áudio ─┐   50 HUD ─────────────┐
                       ▼             ▼                        ▼
Feature:  12 ─► 15   13 ─► 15   16 ─► 58   18 ─► 4,5,2,59   20 ─► 5,3   21 ─► 20,15,16
          36 ─► 35,58,4   37 ─► 35,36,15
Core:     5 ─► 4    1 ─► 5,3,2    3 ─► 4,5    15 ─► 5,58    2 ─► (filho visual)    58 ─► 6
Foundation: 4 ─► 6,59    56 ─► 6,59    6 ─► (manifesto)    59 ─► 6 (inicializa)
```

As setas são referências de código ("depende de"). Nenhuma aponta para camada acima. Onde o fluxo de controle sobe, a interface pertence à camada de baixo e a de cima a implementa e registra:

| Fluxo que sobe | Interface (dona) | Quem implementa | ADR que fixa |
|---|---|---|---|
| 15 consulta defesa, postura, efeitos (VS) e impacto | `IDefenseStage`, `IPostureStage`, `IStatusEffectStage`, `IImpactStage` (15), com `in soFar`/`out` e tabela de pulos do 15 | 13, 16, 17, 18 | Retrofit do ADR-001 |
| 15 sinaliza Vitória/Derrota | `IGameOutcomeSink` (59) | 59 implementa; 15 chama para baixo | Retrofit do ADR-001 + ADR-003 |
| 59 roda as etapas do passo | `ISimulationStep` (59) | Todos os sistemas com etapa | ADR-003 |
| Observadores recebem mudanças do domínio | `IStepEventSink<T>` (Abstractions) | 50, 37, 21, DevTools assinam canais dos donos | ADR-008 |

Não são inversões (setas para baixo): Equipamento, efeitos e conjuntos empurram modificadores ao 58 (`IModifierWriter`); cada extensão `*.DevTools` referencia o próprio módulo e o núcleo de debug (ADR-007). Contratos consumidos por módulos sem engine (`IActionClock`, `IGameOutcomeSink`, `ISimulationStep`, soltura de guarda, `IDataCatalog<T>`) moram em `Realm.Foundation.Abstractions` (ADR-007).
| Feature pede efeitos à Presentation | `IPresentationQueue` (Abstractions, emenda do ADR-009) | 10, 52 consomem | ADR-006 |

O ADR-007 transforma esta tabela em referências de assembly; uma referência fora dela é erro de compilação.

## Data Flow

### 1. Caminho do quadro

```
Update (GameRoot, ordem mais cedo)
  fila de transições (59) → GameClock aplica F1 → acumulador
  para cada passo de 1/60:
    0  Registro de atores aplica liberações e nascimentos pendentes (ADR-009)
    1  Input (1) consome bordas até o fim do passo → instantâneo de entrada (inclui Yaw e alvo travado da câmera)
       IA (20) decide (10 Hz escalonado) → pedidos
    2  Frame data (5): forçados do passo anterior, buffer → PlayAction (4)
    3  ActionPlayer.Tick (4) por ActorId: t_acao, giro, RootMotionDelta → Locomoção (3): recorte XZ com divisão do vão → CC.Move → separação → Move curto; eventos em lote
    3b Physics.SyncTransforms
    4  Ataque (12) varre hitboxes matemáticas por ICombatSkeleton ∘ raiz (atual e anterior), subpassos pela F2 → pacotes
    5  Dano (15) resolve lote (ADR-001) → 13, 16, 18, 58; publica dano/morte/limiar
    6  Soltura de guarda; forçados e pedidos do passo vão para o próximo
    6b Flush dos eventos de passo (ADR-008), canais em ordem dos dados, buffer duplo
LateUpdate (orquestrador)
  interpolação do filho visual → Pose (4) com t interpolado → peças e efeitos presos a ossos
  → Câmera (2) → flush de eventos se nenhum passo rodou → Despachante de apresentação (10, 52) → GameTimeBridge
UI Toolkit (50) compõe o HUD depois da câmera
```

| Dado | Produtor → Consumidor | Tipo |
|---|---|---|
| Bordas de entrada | Input System → 1 | Callback → buffer próprio |
| Instantâneo de entrada | 1 → 5, 3, 20 | Estado compartilhado, só leitura no passo |
| Pedidos de ação | 1, 20 → 5 | Chamada síncrona (buffer do 5) |
| Ordem de tocar | 5 → 4 | Chamada síncrona (`PlayResult`) |
| Root motion | 4 → 3 | Saída do `Tick` (síncrona) |
| Eventos de quadro | 4 → 5, `FrameEventPresenter` | Lote ordenado no fim da etapa 3 |
| Ossos de combate | 4 → 12, 10, 52 | Consulta síncrona (`ICombatSkeleton`) |
| Pacotes de acerto | 12 → 15 | Fila do passo |
| Resultados do pipeline | 15 → 13, 16, 18 (estágios), 15 → 58 (`Alter` síncrono → `ResourceChange`), → 21, 50 | Chamadas em estágios; eventos de passo na 6b |
| Pedidos forçados | 15, 16, 18 → 5 | Fila do próximo passo |
| Pedidos de apresentação | Sistemas → 10, 52 | Fila entregue no `LateUpdate` |
| Estado da câmera | 2 → 1, 5, 3, 50, 10 | Publicado no `LateUpdate`, capturado no passo seguinte |

**Threads.** Tudo roda na thread principal. A pose usa Animation Jobs da engine (o job de IK), sem dado de jogo cruzando threads. Nenhum job de gameplay no MVP.

### 2. Eventos sem acoplamento
- Dentro do passo: eventos C# entregues **em lote ordenado no fim da etapa** que os gera (ADR-002); assinantes não chamam de volta com efeito imediato (pedidos vão para o próximo passo).
- Para a apresentação: `IPresentationQueue` (fila, sem retorno).
- Para a UI e observadores: eventos de passo `IStepEventSink<T>` (ADR-008), fundidos por chave nos canais do 58, entregues na 6b; o consumidor monta o próprio view model na Presentation.
- Entre cena e serviços: injeção pelo `SceneContext` (ADR-003). Sem barramento global estático.

### 3. Save/load
Fora do MVP (o Nível 0 recarrega a arena do zero; GDD 59, regra 14). A partir do Vertical Slice, o Save (9) será o dono da serialização; cada sistema dono fornece sua seção com versão e IDs migráveis pelos apelidos do catálogo (GDD 6, regra 9). Estado de instância nunca mora em definição (ADR-004). Requisitos já registrados: TR-atributos-004, TR-inventario-002, TR-input-004 (rebinding). Exige ADR antes do VS.

### 4. Ordem de inicialização

```
Executável → cena Bootstrap → GameRoot.Awake
  1 Catálogo (6)      obrigatório  → Falhou ⇒ Erro
  2 Input (1)         obrigatório
  3 Áudio (52)        obrigatório  (AudioSettings.Reset antes do primeiro som)
  (Debug 56: fora da lista; só Editor/dev, IDevInstaller descobertos depois da composição — ADR-007)
→ Carregando cena inicial (arena): SceneContext injeta serviços;
  participantes de prontidão: atores e grafos (4), pools de VFX (10), clipes (52), NavMesh (20)
→ Jogando
```

## API Boundaries

Contratos já fixados nos ADRs (C#; resumo — a assinatura completa está em cada ADR):

```csharp
// Foundation
public interface IGameState  { GameStateId Current { get; } void RequestTransition(TransitionRequest r); event Action<GameStateId, GameStateId, TransitionReason> StateChanged; }  // ADR-003
public interface IGameClock  { double GameTime { get; } double UiTime { get; } float GameScale { get; } bool IsPaused { get; }
                               IDisposable RequestPause(PauseReason r); IDisposable RequestSlowdown(float v, float s); }                                       // ADR-003
public interface ISimulationStep { SimStage Stage { get; } void Step(in SimTick tick); }                                                                    // ADR-003
public interface IContentCatalog { DefHandle Resolve(string id, string requester); T Get<T>(DefHandle h) where T : Definition; /* … */ }                       // ADR-004
public interface IActionClock { ActionId CurrentAction { get; } double ActionTime { get; } int ReferenceFrame { get; } float EffectiveSpeed { get; } bool IsFrozen { get; } } // ADR-002
public interface IActionPlayer : IActionClock { PlayResult PlayAction(ActionId a, bool isCancel); void SetLocomotionIntent(Vector2 v);
                                                void PlayAdditiveReaction(ActionId r); void RequestLocalSpeed(SpeedSourceId s, float speed, float secs); }    // ADR-002
public interface ICombatSkeleton { Pose GetBone(CombatBoneId b); Pose GetBonePrevious(CombatBoneId b); }                                                    // ADR-002
// Core
public interface ICameraState { float Yaw { get; } LockTarget? LockedTarget { get; } float LockedDistance { get; } event Action<LockTarget?> LockChanged; }   // ADR-005
// Presentation
public interface IPresentationQueue { void RequestVfx(DefHandle v, in Anchor a, ContinuousId? h = null); void StopVfx(ContinuousId h);
                                      void RequestSignal(SignalType t, ActorId src, int endFrame); void RequestSound(DefHandle s, in Anchor a); }            // ADR-006
```

Contratos propostos aqui, a fixar nos ADRs pendentes (marcados **provisório**):

```csharp
/// Frame data (5) — provisório até o ADR de arbitragem.
public interface IActionArbiter {
    void Request(ActorId actor, ActionRequest request);              // voluntário → buffer; forçado → fila do próximo passo
    CombatState GetState(ActorId actor);
    bool IsWindowActive(ActorId actor, WindowKind kind);
    bool WouldAccept(ActorId actor, ActionRequest request);
    int FramesUntilWindowAccepting(ActorId actor, ActionRequest request);  // -1 se nunca
}
/// Atributos (58) — fixado pelo ADR-008. Leitura em Realm.Core.Attributes;
/// escrita em Realm.Core.Attributes.Writing (referência restrita pela matriz do ADR-007).
public interface IAttributeReader { float Get(ActorId a, AttributeKey k); AttributeFlags GetFlags(ActorId a, AttributeKey k);
    int GetBreakdown(ActorId a, AttributeKey k, Span<ModifierView> dst); float GetDamageTakenMultiplier(ActorId a, ElementKey e); }
public interface IResourceReader { ResourceValue Get(ActorId a, ResourceKey r); }
public interface IResourceWriter { ResourceChange Alter(ActorId a, ResourceKey r, float delta, SourceId src, ResourceWriteReason why);
    void SetFloor(ActorId a, ResourceKey r, float floor, SourceId src); }                 // SetFloor: só SourceId.Debug
public interface IModifierWriter { bool Add(ActorId a, in Modifier m); bool AddRange(ActorId a, ReadOnlySpan<Modifier> ms); void RemoveSource(ActorId a, SourceId src); }
/// Eventos de passo (Abstractions) — ADR-008. Entregues na 6b, ou no LateUpdate sem passo.
public interface IStepEventSink<T> where T : unmanaged { void OnEvents(ReadOnlySpan<T> events); }
public interface IStepEventSource<T> where T : unmanaged { SubscriptionToken Subscribe(IStepEventSink<T> sink); }
```

**Invariantes de todos os limites.**
1. Nenhum chamador escreve estado de outro módulo; só pede ao dono.
2. Chamadas feitas durante um passo que mudariam o estado de outro ator têm efeito no próximo passo, salvo as chamadas em estágios previstas na ordem do passo (5 → 4, 4 → 3, 12 → 15 → estágios).
3. Nenhuma API de jogo aloca por chamada no combate.
4. Tipos da engine nos contratos: só `Vector2`, `Vector3`, `Pose`, `Transform` (este só na câmera e no candidato de trava, nunca lido pela simulação). Todos estáveis desde antes do corte.

## ADR Audit

| ADR | Engine Compat | Version | GDD Linkage | Conflicts | Valid |
|---|---|---|---|---|---|
| ADR-001: Resolução de acertos | ✅ (retrofit) | ✅ | ✅ (retrofit) | Emenda GDD 15 e 59 (Derrota por `IGameOutcomeSink`), tabela de inversões (fase vira seta para baixo), ADR-010 (texto da física) | ✅ (retrofit revisado, Proposed) |
| ADR-002: Execução de ações e animação | ✅ | ✅ | ✅ | Nenhum | ✅ |
| ADR-003: Bootstrap, passo fixo e estados | ✅ | ✅ | ✅ | Nenhum | ✅ |
| ADR-004: Catálogo de conteúdo | ✅ | ✅ | ✅ | Nenhum | ✅ |
| ADR-005: Câmera própria e lock-on | ✅ | ✅ | ✅ | Nenhum | ✅ |
| ADR-006: VFX e áudio | ✅ | ✅ | ✅ | Nenhum | ✅ |
| ADR-007: Estrutura de código | ✅ | ✅ | ✅ | Emenda ADR-003 (composição) e ADR-004 (Authoring) | ✅ |
| ADR-008: Atributos, recursos e eventos de passo | ✅ | ✅ | ✅ | Emenda ADR-003 (6b) e GDD 58 regra 8 | ✅ |
| ADR-009: Arbitragem e registro de atores | ✅ | ✅ | ✅ | Emenda ADR-002 (morte, `ActionFinished`), ADR-003 (pré-passo, LateUpdate), ADR-006 (assembly da fila), GDD 5 regra 8 | ✅ |
| ADR-010: Física, camadas, cápsulas e empurrões | ✅ | ✅ | ✅ | Emenda a linha do Ataque, ADR-003 (exceção do `Teleport`), ADR-007 (`Float3`), GDD 3 (pergunta resolvida, regra 11) | ✅ |

**ADR-001** foi escrito no Codex num formato curto, sem Engine Compatibility, dependências nem tabela de requisitos. A decisão continua válida e é usada por 002 e 003; precisa de `/architecture-decision retrofit docs/architecture/adr-001-resolucao-de-acertos.md` antes da aceitação.

**Cobertura.** De 89 requisitos provisórios, **64 cobertos** e **25 lacunas** (v1.3: ADR-009 cobre TR-framedata-004; ADR-010 cobre TR-locomocao-003 e -004) (detalhe em [tr-baseline-provisorio.md](tr-baseline-provisorio.md)).

## Required ADRs

### Antes de começar a programar (Foundation e Core)
1. ✅ *Escrito (Proposed).* **ADR-007 Estrutura de código: assemblies por módulo, DevTools condicional e testes** — cobre TR-debug-001, TR-debug-004 e a regra "nenhuma seta sobe" desta arquitetura.
2. ✅ *Escrito (Proposed).* **ADR-008 Atributos, recursos, eventos de passo e view models sem alocação** — cobre TR-atributos-001, TR-atributos-002, TR-postura-003, TR-inventario-001 (eventos), TR-hud-002.
3. ✅ *Escrito (Proposed).* **ADR-009 Runtime de arbitragem do Frame data e registro de atores** — cobre TR-framedata-004 e fixa `IActionArbiter` e o `ActorId` do ADR-001.
4. ✅ *Escrito (Proposed).* **ADR-010 Física: camadas de colisão, cápsulas de atores e empurrões** — cobre TR-locomocao-003, TR-locomocao-004; fixa a matriz de camadas usada por 2, 3, 12 e 20 e tira a detecção de golpes do PhysX (emenda da linha do Ataque).
5. **Retrofit do ADR-001** ao modelo completo.

### Antes do sistema correspondente
6. **ADR-011 IA: navegação, percepção, decisão escalonada e RNG** — TR-ia-001 a TR-ia-005.
7. **ADR-012 Equipamento modular, religação de malhas e ponto de fixação da arma** — TR-equipamento-001, 002, 003, 005.
8. **ADR-013 HUD em UI Toolkit** — TR-hud-001, 003, 004.
9. **ADR-014 Interação, coleta e objetos de drop** — TR-loot-002, TR-loot-003.
10. **ADR-015 Input: remapeamento e vibração** — TR-input-003, TR-input-004 (a persistência do remapeamento fica para o ADR de save).

### Pode adiar (Vertical Slice)
11. **Save/load e versionamento de seções** — TR-atributos-004, TR-inventario-002, persistência de TR-input-004.

## Orçamento de quadro consolidado

Alvo: 60 fps em PC, 16,6 ms. Valores de CPU na thread principal; GPU segue a bíblia de arte e o `teto_vfx` do GDD 10.

| Fatia | Orçamento | Fonte | Estado |
|---|---|---|---|
| Simulação (até 2 passos no quadro típico: input, arbitragem, ação, física manual, golpes, dano) | 2,0 ms. Por passo: locomoção 0,5, varredura 0,5, dano 0,3, atributos 0,2, arbitragem 0,15 = 1,65 ms (ADRs 001, 008–010). Com 1 passo por quadro (caso comum a 60 Hz), cabe. Com 2 passos, chega a 3,3 ms: os 1,3 ms excedentes saem da reserva, aceito porque o pior caso já é um quadro atrasado e o ADR-003 limita os passos por quadro. O spike mede os dois casos | Esta arquitetura e ADRs 001, 008–010 | Medir no spike |
| Pose dos atores visíveis com IK | 2,0 ms (≈0,15 ms por ator, ~0,9 ms com 6) | ADR-002, GDD 4 F6 | Medir no spike |
| Câmera | 0,2 ms | ADR-005 | Medir no sprint 1 |
| Apresentação: despachante, VFX (CPU), áudio | 1,0 ms (áudio 0,5) | ADR-006 | Medir no sprint 1 |
| HUD | 0,5 ms | GDD 50 | ADR-013 |
| IA (decisão escalonada) | 0,5 ms | Estimativa | ADR-011 |
| Render (submissão URP, sombras, pós) | 8,0 ms | Estimativa | Medir no Nível 0 |
| Reserva (GC, picos, Editor) | 2,4 ms | — | — |
| **Total** | **16,6 ms** | | |

## Viabilidade (resposta ao LP-FEASIBILITY)

**Spike de verificação, 2 a 3 dias, antes de aceitar os ADRs 002, 003 e 006.** Um ator com `PlayableGraph` Manual e mistura de 3 slots, `CharacterController.Move` no passo fixo com `SimulationMode.Script`, carga por Addressables de uma definição e um efeito desenhado pela Renderer Feature em Render Graph. Mede custo por ator e confirma as APIs marcadas como "verificar". Se uma falhar, o ADR correspondente é revisto antes da aceitação.

**Corte do MVP (sem violar os princípios):**
- Catálogo: ScriptableObjects por referência direta no primeiro corte; Addressables entra quando o spike confirmar o pacote (débito já previsto no ADR-004). Formato de definição e validação mantidos.
- Debug (56): console e sobreposição de quadros primeiro; painéis depois.
- Trilhas pré-assadas: ferramenta gera só os clipes do MVP; formato completo mantido.
- IK: só no jogador e no chefe; soldados sem IK (mitigação do ADR-002).
- ADRs 012, 014 e 015 adiados até seus sistemas; Equipamento, Loot e Inventário ficam fora do primeiro corte jogável.
- Inegociáveis: um relógio por ator, simulação separada da apresentação, dados em catálogo.

**Plano B registrado:** se o spike mostrar custo ou instabilidade do grafo manual, usar o grafo manual só no jogador e no chefe e Mecanim com amostragem pelo relógio nos soldados. Só vale com revisão do ADR-002.

**Registro de arquitetura:** 95 entradas, cobrindo os ADRs 001–010 (o retrofit do ADR-001 trouxe `life_state`, `phase_guard`, estágios, canais do 15 e `game_outcome`). Nenhuma entrada pendente.

## Architecture Principles

1. **Um relógio, uma ordem.** Toda lógica de jogo roda no passo fixo de 1/60 s, na ordem do GDD 5; o tempo de uma ação vem só do `IActionClock`. O mesmo input produz o mesmo resultado em qualquer máquina (Pilar 2: golpe com peso precisa ser confiável).
2. **Simulação separada da apresentação.** A simulação nunca lê o que foi desenhado (filho visual, ossos renderizados, partículas); a apresentação só lê e pede. Isso protege o determinismo e deixa VFX, som e HUD trocáveis.
3. **Dados donos, não globais.** Cada estado tem um dono que o escreve; os outros pedem. Serviços por injeção, sem estático, porque a engine não recarrega o domínio entre execuções.
4. **Conteúdo é dado validado.** Todo número de design vive numa definição do catálogo, com faixa declarada pelo GDD dono e validação que bloqueia o build. Ajuste fino sem recompilar.
5. **Verificar antes de confiar na engine.** Toda API pós-corte entra marcada e com verificação no primeiro sprint; a referência local é corrigida quando um revisor encontra erro.

## Open Questions

| Pergunta | Precisa estar resolvida antes de |
|---|---|
| Taxa e escalonamento exatos da decisão da IA (10 Hz entre N inimigos) e orçamento de CPU | ADR-011, épico de IA |
| UI Toolkit ou UGUI para o HUD no 6.7 (o 6.7 trouxe recursos novos ao UI Toolkit, resumo) | ADR-013 |
| Combinar ou não malhas das peças (draw calls × troca rápida) | ADR-012 |
| Valores medidos de custo por ator visível (0,15 ms) e de montagem do catálogo | Primeiro sprint (verificações dos ADRs 002 e 004) |
| Formato e dono do save | Vertical Slice |
