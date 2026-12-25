# Realm of Steel and Sorcery — Arquitetura-mestre

## Document Status
- Version: 1.6 (histórico abaixo)
- Last Updated: 2026-12-25
- Engine: Unity 6000.7.1f1 (6.7 LTS), URP, C#, PC
- Autor: Igris (Claude Code), por delegação de Victor (modo autônomo, 2026-12-24 e 2026-12-25)
- GDDs Covered: os 22 GDDs do MVP aprovados em 71a91c6 (sistemas 1, 2, 3, 4, 5, 6, 10, 12, 13, 15, 16, 18, 20, 21, 35, 36, 37, 50, 52, 56, 58, 59)
- ADRs Referenced: ADR-001 a ADR-010 (todos Accepted em 2026-12-25), com as emendas C1–C5 (2026-12-24) e C10–C13 (2026-12-25) das revisões independentes; ADR-015 e ADR-016 (Accepted em 2026-12-25), com as emendas do aceite (v1.5); ADR-013 (Accepted em 2026-12-25), com as emendas do aceite e do spike (v1.6)
- Requisitos: [tr-registry.yaml](tr-registry.yaml) (95 TR-IDs permanentes) e matriz em [requirements-traceability.md](requirements-traceability.md). A linha de base [tr-baseline-provisorio.md](tr-baseline-provisorio.md) (89 requisitos, IDs provisórios) fica como histórico.
- Revisões de arquitetura: [2026-12-24](architecture-review-2026-12-24.md) e [2026-12-25](architecture-review-2026-12-25.md), ambas CONCERNS. A v1.4 resolve o C14 da segunda.

**Histórico de versões**

| Versão | Data | Mudança |
|---|---|---|
| 1.0 | 2026-12-24 | Primeira versão (camadas, donos, fluxo, contratos dos ADRs 001–006). |
| 1.1 | 2026-12-24 | Gates TD-ARCHITECTURE e LP-FEASIBILITY aplicados. |
| 1.2 | 2026-12-24 | Alinhada aos ADRs 007 e 008. |
| 1.3 | 2026-12-24 | Alinhada aos ADRs 009 e 010. |
| 1.4 | 2026-12-25 | Conflito C14 da revisão de 2026-12-25: alinhada às emendas dos ADRs, que mandam sobre este documento. **C2**: o 5 ordena o 4 por `IActionCommandSink(ActorId, …)` em Abstractions, e a seta `5 ─► 4` vira dependência de contrato; `SetLocomotionIntent(Float2)`. **C3**: sai a seta Input (1) ─► Câmera (2); os dois se ligam por `ICameraInputSource`/`ICameraState` em Abstractions. **C4**: `ICombatSkeleton` devolve `PoseF` local à raiz, e quem compõe com a raiz é o leitor (12, despachante). **C5/C10**: a Locomoção é a dona do yaw da raiz; o `Tick` entrega o delta local e não gira nada; `ILocomotionReader.GetSimulationYaw`. **C11**: `Anchor` com `Float3` em Abstractions. **C12**: na simulação, só o Input lê `ICameraState`. **C13**: `IActionArbiter` fixado pelo ADR-009, com os tipos da assinatura em Abstractions. Também: invariante 4 reescrita (tipos próprios nos contratos sem engine), tabela de inversões consertada, retrofit do ADR-001 marcado como feito, cobertura pela matriz de 2026-12-25 e contagem do registro (100 entradas). |
| 1.5 | 2026-12-25 | Emendas do aceite dos ADRs 015 e 016. **ADR-015**: `IPresentationQueue` ganha `RequestRumble(in RumbleRequest)` (API Boundaries, contratos de fronteira, inversões e Data Flow), o despachante entrega a vibração ao Input por `IRumbleOutput`, e o ADR-015 aparece como escrito e aceito em Required ADRs (remapeamento separado, VS). **ADR-016**: orçamento de quadro consolidado com a linha "Render 8,0 ms" lida como CPU da thread principal, dividida pelo §8, e a tabela de GPU do §8; ADR-016 entra em Required ADRs e na auditoria; risco de Rendering aponta o ADR-016. |
| 1.6 | 2026-12-25 | Emendas do aceite do ADR-013 (UI de runtime). Module Ownership da Presentation ganha `Realm.Presentation.Ui`, SystemScreens (59) e Menus (35); dependências e contratos de UI (`IUiCommandSource`, `UiGesture`, `InputSchemeKind` em Abstractions; `IUiFrameDriver`, `IUiSystemRequests`, `ITextLocalizer`); caminho do quadro com a etapa 7 do `LateUpdate`; orçamento do HUD (0,5 ms de CPU e 0 B, 0,4 ms de GPU, recursos distintos); Open Question "UI Toolkit ou UGUI" fechada; ADR-013 em Required ADRs, na auditoria e no risco de UI. Também: contagens velhas corrigidas (itens 1–5 de Required ADRs como Accepted, Viabilidade sem o 015 adiado, ADR-001 Accepted na auditoria, registro com 140 entradas, 95 TR-IDs, cobertura 79/3/13). |
- TD-ARCHITECTURE: 2026-12-24 — CONCERNS na v1 (setas para cima não declaradas, coluna de consumo ambígua, 56 Debug referenciando todos, lacunas do registro). Itens 1–4 resolvidos na v1.1; itens 5 e 6 também aplicados. Item 7 (aceitação dos ADRs) segue o caminho normal.
- LP-FEASIBILITY: 2026-12-24 — CONCERNS, sem INFEASIBLE. Volume de infraestrutura antes do primeiro golpe e APIs pós-corte não verificadas. Resposta: spike de verificação antes da aceitação e corte do MVP (seção "Viabilidade").

## Engine Knowledge Gap Summary

O modelo conhece a Unity até ~2022 LTS; a versão fixada (6.7, dezembro de 2026) é posterior ao corte. A referência local foi escrita para 6.3 e só em parte reverificada para 6.7.

| Risco | Domínio | O que muda para nós | Onde foi tratado |
|---|---|---|---|
| HIGH | Animation | Playables Delay removido no 6.7; módulo local recomenda Mecanim e não cobre mixers nem camada aditiva Humanoid | ADR-002 (grafo manual, sem Delay; verificação no 1º sprint) |
| HIGH | Core | Play Mode sem recarga de domínio (6.6+); `EntityId` substitui `InstanceID` (6.4) | ADR-003 (sem estático, `SubsystemRegistration`, `ActorId` próprio) |
| HIGH | Input | Input System vira pacote do núcleo (6.7, resumo) | ADR-003 (bordas por callback) |
| HIGH | Rendering | Render Graph obrigatório no URP (modo de compatibilidade saiu no 6.4); Surface Cache GI substitui Enlighten | ADR-006 (Renderer Feature em Render Graph); *(Emenda de 2026-12-25, aceite do ADR-016)* ADR-016 (pipeline, APV no lugar do Surface Cache GI, passes depois do pós) |
| HIGH | Audio | APIs antigas viraram erro no 6.7 (`isReadyToPlay`, `SetDSPBufferSize`) | ADR-006 |
| MEDIUM | Physics | `SimulationMode.Script`, `SyncTransforms` fora da referência local; `CharacterController.Move` com `Script`, `minMoveDistance = 0`, teleporte com `autoSyncTransforms` desligado | ADR-003 e ADR-010 (verificação) |
| MEDIUM | Navigation | NavMesh não reverificado para 6.7 | ADR pendente (IA) |
| MEDIUM | UI | UI Toolkit de runtime ganhou recursos no 6.7 (resumo); entrada nativa sem `EventSystem`; localização embutida no núcleo | *(Emenda de 2026-12-25, aceite do ADR-013)* ADR-013 (UI Toolkit de runtime, `PanelInputConfiguration` em `Never`, localização embutida com `ReferencedAssetProvider`; spike de 2026-12-25) |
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
| 4 Animação | `t_acao`, `quadro_ref`, cursor de eventos, trilhas de raiz e de combate em uso, grafo de pose | `IActionClock` (Abstractions); implementa `IActionCommandSink` (Abstractions) pelo serviço de ActionPlayers, que encaminha por `ActorId`; `IActionPlayer` (por ator, só para módulos com engine: 3 e 18); `ICombatSkeleton` (`PoseF` **local à raiz**); `RootMotionDelta` **local à raiz**; lote de `FrameEvent` (ADR-002, emendas C2, C4, C5) | Definições `acao` do 6, `IGameClock` do 59. Chamado por 5 (ordens, só por `IActionCommandSink`), 3 (intenção) e 18 (velocidade local) pela própria API; essas chamadas não são dependências do 4. Não gira nem move a raiz | `PlayableGraph` Manual, `AnimationClipPlayable`, `AnimationMixerPlayable`, `AnimationLayerMixerPlayable`, `AnimationScriptPlayable` (HIGH, verificar mixers e aditiva) |
| 56 Debug | Console, painéis, sobreposições, pausa de debug, recarga | `IDevRegistry` (núcleo `Realm.Foundation.DevTools`) e extensões `*.DevTools` por módulo | O núcleo: `IGameClock`, `IContentCatalog`. Cada extensão: o próprio módulo (só pela `internal I<Módulo>DevView`) e o núcleo. Nada de runtime referencia `*.DevTools` | Gizmos/linhas em runtime; `defineConstraints UNITY_EDITOR \|\| DEVELOPMENT_BUILD` (ADR-007) |

### Core

| Módulo | Owns | Exposes | Depende de | Engine APIs (risco) |
|---|---|---|---|---|
| 5 Frame data | Buffer de pedidos por ator (idade inteira em quadros de ação), estado de combate, arbitragem com `forcedNext`/`forcedNow`, consultas por intervalo (prev,cur] | `IActionArbiter` (leitura, em Abstractions, com `CombatState`, `WindowKind`, `ActionRequest`, `ActionCategory` e `RequestSource`, emenda C13), `IActionRequestSink`, `IForcedRequestSink`, canal `CombatStateChanged` (ADR-009) | Só contratos de Abstractions do 4: `IActionClock` e `ActionFinished`, e `IActionCommandSink` para as ordens (emenda C2; **nunca** `Realm.Foundation.Animation` nem `IActionPlayer`). Pedidos do 1/20, forçados do 15/16/18, super armor decidida pelo 18, registro de atores | Nenhuma (`noEngineReferences`, ADR-007) |
| 1 Input | Buffers de bordas (gameplay e câmera), mapas por estado, instantâneo de entrada do passo | Pedidos por categoria ao 5, intenção ao 3; implementa `ICameraInputSource` (Abstractions) para a câmera | Input System; `ICameraState` (Abstractions), lido só na etapa 1 para montar o instantâneo. **Não referencia `Realm.Core.Camera`** (ADR-005 emenda C3, ADR-007 §7) | Input System (HIGH: pacote do núcleo) |
| 3 Locomoção | Velocidade livre, **yaw da raiz** (dona, ADR-002 emenda C5), empurrões (F5 analítica), aplicação de movimento com colisão, bloqueio e separação entre atores em C# (XZ), raiz atual e anterior (posição e yaw) | Intenção publicada ao 4, `ILocomotionReader` (com `GetSimulationYaw`, emenda C10), `IPushSink`, `ILocomotionTeleport` (ADR-010) | `RootMotionDelta` local à raiz (4), intenção (1/20), mobilidade e limite de giro (`GetTurnLimit`/`HasMobility` do 5), empurrão do 18 | `CharacterController.Move` na camada `ActorBody` (MEDIUM, fora do `FixedUpdate`); rotação só em Y da raiz na etapa 3 (ADR-010 §2) |
| 2 Câmera | Órbita, enquadramento, trava, colisão, tremor | Implementa `ICameraState` (Abstractions, alvo por `ActorId`, sem `Transform`); `ICameraShake`, `LockOnRegistry`, `ILockOnCandidate` (no módulo, com `Transform`) | Filho visual do jogador, `ILockOnCandidate`, `ICameraInputSource` (Abstractions). **Não referencia `Realm.Core.Input`** | `Camera`, `Physics.SphereCast`/`Linecast` NonAlloc |
| 58 Atributos | Fichas por ator, modificadores, recursos (vida, mana, postura) | `IAttributeReader`, `IResourceReader`; escrita em `Realm.Core.Attributes.Writing` (`IResourceWriter`, `IModifierWriter`), referência restrita pela matriz; canais `AttributeChanged`/`ResourceChanged` | Definições `atributos` (6) por `IDataCatalog<T>`, Abstractions. Equipamento e efeitos empurram modificadores (seta para baixo) | Nenhuma (`noEngineReferences`, ADR-008) |
| 15 Dano | Pipeline de acerto, ordem do lote, estado Vivo/Morto | Eventos de dano, morte e limiar de fase; interfaces de estágio próprias (`IDefenseStage`, `IPostureStage`, `IImpactStage`, `IPhaseThresholdProvider`) | 5, 58, `IGameOutcomeSink` do 59. Pacotes do 12 chegam pela API do 15; 13, 16, 18 e 21 implementam as interfaces de estágio e se registram (inversão) | Nenhuma |

### Feature

| Módulo | Owns | Exposes | Depende de | Engine APIs (risco) |
|---|---|---|---|---|
| 12 Ataque | Seleção de golpe, hitboxes, varredura (F2), `golpe_id`, composição da pose de combate com a raiz | Pacotes de acerto ao 15, `ICombatShapeQuery` | `ICombatSkeleton` (4, pose local à raiz), raiz atual (`GetSimulationPosition`/`GetSimulationYaw`) e anterior (`GetPreviousSimulationPose`) do 3, janelas (5), definições `golpes` (6). Compõe pose atual ∘ raiz atual e pose anterior ∘ raiz anterior (ADR-010 §5, ADR-002 emenda C4) | Nenhuma (cápsulas matemáticas sobre `ICombatSkeleton`, ADR-010) |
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
| 10 VFX | Pool de `VisualEffect`, orçamento contábil, `SignalRenderer` | — | `IPresentationQueue` e `Anchor` (`Float3`) em Abstractions, `IActionClock`, `ICameraState`. A âncora `Bone` chega em mundo: o despachante compõe a `PoseF` local com a raiz do passo (ADR-006 emenda C11) | VFX Graph (MEDIUM, versão), Renderer Feature Render Graph (HIGH) |
| 52 Áudio | Pool de fontes, barramentos, variação, repetição | — | `IPresentationQueue` | `AudioSource`, `AudioMixer`, `AudioSettings.GetConfiguration`/`Reset` (HIGH) |
| *(Emenda de 2026-12-25, aceite do ADR-013)* UI (base, `Realm.Presentation.Ui`) | `IUiFrameDriver` (etapa 7), `UiFrame`, pilha de telas, `FocusController`, `ITextLocalizer`, `UiScaleService`, `PanelSettings` `PS_Hud`/`PS_Menus`/`PS_Sistema` | `IUiSystemRequests` (só telas de sistema e inventário), `ITextLocalizer`, `IUiScreenStack` | 59 (`IGameClock`/`IGameState`, só no `IUiFrameDriver`), 6, `IUiCommandSource` (Abstractions) | UI Toolkit de runtime, localização embutida (HIGH; spike de 2026-12-25) |
| 50 HUD | Cinco documentos de UI (um por bloco), view models, apresentadores | — | UI base; eventos de 58, 15, 16, 21, 2, 37 por `IStepEventSink<T>`; `ICameraState`, ponto de trava do `LockOnRegistry`; nenhum contrato de escrita | UI Toolkit runtime (ADR-013) |
| *(Emenda de 2026-12-25, aceite do ADR-013)* 59 Telas de sistema (`Realm.Presentation.SystemScreens`) | Carregamento, derrota, erro, pausa | — | UI base (`IUiSystemRequests`) | UI Toolkit runtime (ADR-013) |
| *(Emenda de 2026-12-25, aceite do ADR-013)* 35 Tela de inventário (`Realm.Presentation.Menus`) | Tela de inventário (no VS, Menus 51 e Configurações 53) | — | UI base, leitura do 35 e do 36; exceção nomeada: `IInventorySeenMarker` e o pedido de equipar do ADR-012 | UI Toolkit runtime (ADR-013; `ListView`, verificação 10) |

### Dependências

```
Presentation:  10 VFX ─┐   52 Áudio ─┐   50 HUD, telas 59, Menus 35 ─► UI base ─┐   (v1.6, ADR-013)
                       ▼             ▼                                          ▼
Feature:  12 ─► 15   13 ─► 15   16 ─► 58   18 ─► 4,5,2,59   20 ─► 5,3   21 ─► 20,15,16
          36 ─► 35,58,4   37 ─► 35,36,15
Core:     5 ─► Abs(4)    1 ─► 5,3    3 ─► 4,5    15 ─► 5,58    2 ─► (filho visual)    58 ─► 6
          1 ◄─ Abs ─► 2  (sem aresta direta; ICameraInputSource / ICameraState)
Foundation: 4 ─► 6,59    56 ─► 6,59    6 ─► (manifesto)    59 ─► 6 (inicializa)
```

As setas são referências de código ("depende de"). Nenhuma aponta para camada acima. `Abs(4)` quer dizer: o 5 depende só dos contratos do 4 que moram em `Realm.Foundation.Abstractions` (`IActionClock`, `IActionCommandSink`), nunca do assembly `Realm.Foundation.Animation` (v1.4, emenda C2). Input (1) e Câmera (2) não se referenciam em nenhuma direção (v1.4, emenda C3; a Unity recusa referência circular entre asmdefs). Todo módulo referencia `Realm.Shared` e `Realm.Foundation.Abstractions`; essas setas ficam implícitas.

**Contratos em Abstractions que substituem arestas entre módulos** (ADR-007 §2, §3 e §7):

| Aresta que não existe | Contrato em Abstractions | Quem implementa | Quem consome | ADR |
|---|---|---|---|---|
| 5 ─► 4 (assembly com engine) | `IActionCommandSink.PlayAction(ActorId, ActionId, bool)`, `IActionClock` | 4 (serviço de ActionPlayers) | 5 | ADR-002 emenda C2 |
| 1 ─► 2 | `ICameraState` (com `LockTarget` por `ActorId`) | 2 | 1 (etapa 1), 10, 50 | ADR-005 emendas C3 e C12 |
| 2 ─► 1 | `ICameraInputSource` | 1 | 2 (`LateUpdate`) | ADR-005 emenda C3 |
| Feature/Core ─► Presentation | `IPresentationQueue`, `Anchor` (`Float3`), `SignalType`, `ContinuousId`, `RumbleRequest` *(Emenda de 2026-12-25, aceite do ADR-015)* | fila concreta do ADR-006 (Presentation) | sistemas de jogo | ADR-009, ADR-006 emenda C11, ADR-015 |
| Presentation ─► 1 *(Emenda de 2026-12-25, aceite do ADR-015)* | `IRumbleOutput` (Abstractions) | 1 (`RumbleService`) | despachante do ADR-006, uma vez por `LateUpdate` | ADR-015 |
| Presentation ─► 1 *(Emenda de 2026-12-25, aceite do ADR-013)* | `IUiCommandSource`, `UiGesture`, `InputSchemeKind` (Abstractions): gestos de tela dos mapas `sistema` e `ui`, esquema ativo, rótulo de tecla em `Span<char>` | 1 | UI base (`LateTick`, consumo único) | ADR-013 |
| Leitores ─► 5 (tipos) | `IActionArbiter` com `CombatState`, `WindowKind`, `ActionRequest`, `ActionCategory`, `RequestSource` | 5 | 3, 13, 18, 20, 50, 56 | ADR-009 emenda C13 |

Onde o fluxo de controle sobe, a interface pertence à camada de baixo e a de cima a implementa e registra:

| Fluxo que sobe | Interface (dona) | Quem implementa | ADR que fixa |
|---|---|---|---|
| 15 consulta defesa, postura, efeitos (VS) e impacto | `IDefenseStage`, `IPostureStage`, `IStatusEffectStage`, `IImpactStage` (15), com `in soFar`/`out` e tabela de pulos do 15 | 13, 16, 17, 18 | Retrofit do ADR-001 |
| 15 sinaliza Vitória/Derrota | `IGameOutcomeSink` (59) | 59 implementa; 15 chama para baixo | Retrofit do ADR-001 + ADR-003 |
| 59 roda as etapas do passo | `ISimulationStep` (59) | Todos os sistemas com etapa | ADR-003 |
| Observadores recebem mudanças do domínio | `IStepEventSink<T>` (Abstractions) | 50, 37, 21, DevTools assinam canais dos donos | ADR-008 |
| Feature pede efeitos à Presentation | `IPresentationQueue` (Abstractions, emenda do ADR-009) | 10, 52 consomem; *(Emenda de 2026-12-25, aceite do ADR-015)* a vibração vai do despachante ao Input (1) por `IRumbleOutput` | ADR-006, ADR-015 |
| Registro avisa nascimento e liberação | `IActorLifecycleParticipant` (Abstractions) | 58, 5, 16, 4, 3 e os demais, na ordem dos dados | ADR-009 |

Não são inversões (setas para baixo): Equipamento, efeitos e conjuntos empurram modificadores ao 58 (`IModifierWriter`); cada extensão `*.DevTools` referencia o próprio módulo e o núcleo de debug (ADR-007). Contratos consumidos por módulos sem engine (`IActionClock`, `IActionCommandSink`, `IActionArbiter`, `IGameOutcomeSink`, `ISimulationStep`, soltura de guarda, `IDataCatalog<T>`) moram em `Realm.Foundation.Abstractions` (ADR-007).

O ADR-007 transforma esta tabela em referências de assembly; uma referência fora dela é erro de compilação.

## Data Flow

### 1. Caminho do quadro

```
Update (GameRoot, ordem mais cedo)
  fila de transições (59) → GameClock aplica F1 → acumulador
  para cada passo de 1/60:
    0  Registro de atores aplica liberações e nascimentos pendentes (ADR-009)
    1  Input (1) consome bordas até o fim do passo → instantâneo de entrada (copia Yaw e o ActorId do alvo travado
       do ICameraState; único leitor do ICameraState na simulação, emenda C12)
       IA (20) decide (10 Hz escalonado) → pedidos
    2  Frame data (5): forçados do passo anterior, buffer → IActionCommandSink.PlayAction(ActorId, ação, cancel) (4)
    3  Por ActorId crescente (ADR-002 emenda C5; ADR-010 §6 emenda C10):
         ActionPlayer.Tick (4): t_acao, quadro_ref, RootMotionDelta LOCAL À RAIZ (não gira nem move nada)
         → Locomoção (3): guarda raiz anterior (posição e yaw) → giro (Em ação: YawDeg_clipe + clamp(yaw_intencao,
           ±GetTurnLimit × dt); Livre e Guarda: F3 do GDD 3) → escreve o yaw (rotação só em Y, sem Teleport)
           → rotaciona o XZ pela frente nova → recorte XZ com divisão do vão → CC.Move
       depois de todos: separação → Move curto; eventos em lote
    3b Physics.SyncTransforms
    4  Ataque (12) varre hitboxes matemáticas: pose atual do ICombatSkeleton (local à raiz) ∘ raiz atual,
       pose anterior ∘ raiz anterior (ILocomotionReader), subpassos pela F2 → pacotes
    5  Dano (15) resolve lote (ADR-001) → 13, 16, 18, 58; publica dano/morte/limiar
    6  Soltura de guarda; forçados e pedidos do passo vão para o próximo
    6b Flush dos eventos de passo (ADR-008), canais em ordem dos dados, buffer duplo
LateUpdate (orquestrador)
  interpolação do filho visual → Pose (4) com t interpolado → peças e efeitos presos a ossos
  → Câmera (2, lê ICameraInputSource) → se nenhum passo rodou: flush de eventos → liberações → nascimentos (ADR-009)
  → Despachante de apresentação (10, 52; âncora Bone = PoseF local ∘ raiz do passo) → GameTimeBridge
  → 7 UI: IUiFrameDriver.LateTick(UiFrame) — HUD (50), pilha de telas (59, 35) (v1.6, emenda do ADR-013 ao ADR-003)
Depois do LateUpdate (engine): layout e repintura dos painéis PS_Hud (0) → PS_Menus (100) → PS_Sistema (200), por cima do pós e dos glifos
```

| Dado | Produtor → Consumidor | Tipo |
|---|---|---|
| Bordas de entrada | Input System → 1 | Callback → buffer próprio |
| Instantâneo de entrada | 1 → 5, 3, 20 | Estado compartilhado, só leitura no passo |
| Pedidos de ação | 1, 20 → 5 | Chamada síncrona (buffer do 5) |
| Ordem de tocar | 5 → 4 | `IActionCommandSink.PlayAction(ActorId, ActionId, bool)` em Abstractions, síncrona, devolve `PlayResult` (Shared) |
| Root motion | 4 → 3 | Saída do `Tick` (síncrona), em espaço local à raiz; a 3 gira, rotaciona e move |
| Limite de giro e mobilidade | 5 → 3 | `GetTurnLimit`/`HasMobility` do `IActionArbiter`, na etapa 3 depois do `Tick` |
| Eventos de quadro | 4 → 5, `FrameEventPresenter` | Lote ordenado no fim da etapa 3; `PoseF` do osso de emissão local à raiz, composta pelo presenter |
| Ossos de combate | 4 → 12, despachante (10, 52) | Consulta síncrona (`ICombatSkeleton`, `PoseF` local à raiz); o leitor compõe com a raiz |
| Raiz de simulação (posição e yaw, atual e anterior) | 3 → 12, despachante, 20 | `ILocomotionReader` |
| Pacotes de acerto | 12 → 15 | Fila do passo |
| Resultados do pipeline | 15 → 13, 16, 18 (estágios), 15 → 58 (`Alter` síncrono → `ResourceChange`), → 21, 50 | Chamadas em estágios; eventos de passo na 6b |
| Pedidos forçados | 15, 16, 18 → 5 | Fila do próximo passo |
| Pedidos de apresentação | Sistemas → 10, 52; vibração → despachante → 1 *(Emenda de 2026-12-25, aceite do ADR-015)* | Fila entregue no `LateUpdate`; a vibração passa pelo envelope do despachante (tempo de jogo do dono, máximo das entradas, pausa esvazia) e chega ao Input por `IRumbleOutput.SetFrameIntensity`, uma vez por quadro |
| Entrada da câmera | 1 → 2 | `ICameraInputSource` (Abstractions): bordas e delta de órbita de quadro, consumidos uma vez no `LateUpdate` |
| Gestos de tela *(Emenda de 2026-12-25, aceite do ADR-013)* | 1 → UI | `IUiCommandSource`: bordas dos mapas `sistema` (pausa, inventário, ligado em Jogando) e `ui` (só com tela aberta), consumidas uma vez no `LateTick`; a navegação vem do UI Toolkit pelas ações de projeto |
| Escritas da UI *(Emenda de 2026-12-25, aceite do ADR-013)* | UI → 59, 35, 36, 52 | Lista fechada do ADR-013 §4: `IUiSystemRequests` (pausa de menu, quatro transições), `MarkSeen`, pedido de equipar (ADR-012), `RequestSound(Anchor.Ui)`; o HUD não escreve |
| Estado da câmera | 2 → 1, 50, 10 | `ICameraState` (Abstractions), publicado no `LateUpdate`; o 1 o copia para o instantâneo na etapa 1 do passo seguinte. 5, 3 e 20 só pelo instantâneo (emenda C12) |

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
// Realm.Shared (sem engine; ADR-007, emendas C2 e C4 do ADR-002 e ADR-010):
//   Float2 { X, Y }  Float3 { X, Y, Z }  QuatF { X, Y, Z, W }  PoseF { Float3 Position; QuatF Rotation }
//   enum PlayResult { Played, IgnoredDead, UnknownAction }   ActorId (Slot, Generation)   DefHandle, ActionId, CombatBoneId …
// Realm.Foundation.Abstractions (sem engine) — ordens do 5 ao 4, por ator (ADR-002, emenda C2):
public interface IActionCommandSink { PlayResult PlayAction(ActorId actor, ActionId action, bool isCancel); }                                    // ADR-002
// Realm.Foundation.Animation (com engine) — por ator; consumido por 3 e 18, nunca pelo 5:
public interface IActionPlayer : IActionClock { PlayResult PlayAction(ActionId a, bool isCancel); void SetLocomotionIntent(Float2 v);
                                                void PlayAdditiveReaction(ActionId r); void RequestLocalSpeed(SpeedSourceId s, float speed, float secs); }    // ADR-002
/// Pose LOCAL À RAIZ (emenda C4); quem compõe com a raiz é o leitor (12, despachante, FrameEventPresenter).
public interface ICombatSkeleton { PoseF GetBone(CombatBoneId b); PoseF GetBonePrevious(CombatBoneId b); }                                              // ADR-002
/// Local à raiz (emenda C5): o Tick não gira; a Locomoção aplica o giro e rotaciona PlanarXZ pela frente nova.
public readonly struct RootMotionDelta { public readonly Vector2 PlanarXZ; public readonly float YawDeg; }                                              // ADR-002
// Core — Realm.Foundation.Abstractions (sem engine; ADR-005, emendas C3 e C12):
public interface ICameraState { float Yaw { get; } LockTarget? LockedTarget { get; } float LockedDistance { get; } event Action<LockTarget?> LockChanged; }   // 2 implementa; 1, 10, 50 leem
public readonly struct LockTarget { public readonly ActorId Actor; public readonly int LockPointIndex; }                                                  // sem Transform
public interface ICameraInputSource { Float2 ConsumeOrbitDelta(); bool ConsumeLockPressed(); bool ConsumeSwitchGesture(out Float2 direction); }          // 1 implementa; 2 consome
// Core — Realm.Core.Locomotion (com engine; ADR-010, emenda C10):
public interface ILocomotionReader { Vector3 GetSimulationPosition(ActorId a); float GetSimulationYaw(ActorId a);
    void GetPreviousSimulationPose(ActorId a, out Vector3 position, out float yaw); Vector3 GetLocalVelocity(ActorId a); bool IsGrounded(ActorId a); }
public interface IPushSink { void ApplyPush(ActorId a, Vector3 v0); }   public interface ILocomotionTeleport { void Teleport(ActorId a, Vector3 p, float yaw); }
// Presentation — contrato em Realm.Foundation.Abstractions (ADR-009; Anchor com Float3, emenda C11 do ADR-006):
public interface IPresentationQueue { void RequestVfx(DefHandle v, in Anchor a, ContinuousId? h = null); void StopVfx(ContinuousId h);
                                      void RequestSignal(SignalType t, ActorId src, int endFrame); void RequestSound(DefHandle s, in Anchor a);
                                      void RequestRumble(in RumbleRequest r); }                                    // ADR-006; RequestRumble: Emenda de 2026-12-25, aceite do ADR-015
public readonly struct RumbleRequest { public readonly float Intensity; public readonly float Duration; public readonly ActorId ClockOwner; }   // ADR-015
public interface IRumbleOutput { void SetFrameIntensity(float raw01); }    // 1 implementa; só o despachante chama, uma vez por LateUpdate (ADR-015)
// Anchor: Bone(ActorId, CombatBoneId) | World(Float3) | Surface(Float3 point, Float3 normal) | Ui
```

Contratos fixados pelos ADRs 008 e 009 (antes da v1.4, o `IActionArbiter` aparecia aqui como provisório; o ADR-009 o fechou):

```csharp
/// Frame data (5) — fixado pelo ADR-009. Leitura em Realm.Foundation.Abstractions, junto dos tipos da
/// assinatura (CombatState, WindowKind, ActionRequest, ActionCategory, RequestSource; emenda C13).
public interface IActionArbiter {
    CombatState GetState(ActorId actor);   ActionId GetCurrentAction(ActorId actor);   int GetReferenceFrame(ActorId actor);
    bool IsWindowActive(ActorId actor, WindowKind kind);
    bool IsInvulnerable(ActorId actor);    int GetSuperArmorLevel(ActorId actor);      // intervalo (prev, cur]
    float GetTurnLimit(ActorId actor);     bool HasMobility(ActorId actor);            // °/s de ação; lidos pela Locomoção na etapa 3
    bool WouldAccept(ActorId actor, in ActionRequest request);
    int FramesUntilWindowAccepting(ActorId actor, in ActionRequest request);           // -1 se nunca
}
/// Escrita em Realm.Core.FrameData (ForcedRequest, ForcedKind e CombatStateChanged também ficam no 5).
public interface IActionRequestSink { void Request(ActorId actor, in ActionRequest request); }          // 1, 20 → buffer
public interface IForcedRequestSink { void RequestForced(ActorId actor, in ForcedRequest request); }    // 15, 16, 18 → próximo passo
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
2. Chamadas feitas durante um passo que mudariam o estado de outro ator têm efeito no próximo passo, salvo as chamadas em estágios previstas na ordem do passo (5 → 4 por `IActionCommandSink`, 4 → 3 pelo `Tick`, 5 → 3 nas consultas de giro, 12 → 15 → estágios).
3. Nenhuma API de jogo aloca por chamada no combate.
4. *(Reescrita na v1.4.)* Contratos em `Realm.Shared` e `Realm.Foundation.Abstractions` (`noEngineReferences: true`) usam só tipos próprios: `Float2`, `Float3`, `QuatF`, `PoseF`, IDs e enums. Tipos da engine (`Vector2`, `Vector3`, `Transform`) só aparecem em contratos de assemblies com engine: `RootMotionDelta` (4), `ILocomotionReader`, `IPushSink` e `ILocomotionTeleport` (3), `ILockOnCandidate` (2, o único com `Transform`, nunca lido pela simulação). A conversão para `UnityEngine.Pose`/`Vector3` é feita do lado com engine (presenter, despachante, gizmos). Todos esses tipos da engine são estáveis desde antes do corte.

## ADR Audit

| ADR | Engine Compat | Version | GDD Linkage | Conflicts | Valid |
|---|---|---|---|---|---|
| ADR-001: Resolução de acertos | ✅ (retrofit) | ✅ | ✅ (retrofit) | Emenda GDD 15 e 59 (Derrota por `IGameOutcomeSink`), tabela de inversões (fase vira seta para baixo), ADR-010 (texto da física) | ✅ (retrofit revisado; Accepted em 2026-12-25) |
| ADR-002: Execução de ações e animação | ✅ | ✅ | ✅ | Emendado em 2026-12-24 (C1 dependências; C2 `IActionCommandSink`; C4 pose local; C5 yaw da Locomoção) e 2026-12-25 (C10 regimes de giro) | ✅ |
| ADR-003: Bootstrap, passo fixo e estados | ✅ | ✅ | ✅ | Emendado em 2026-12-24 (C1) e 2026-12-25 (C14: diretriz do registro aponta o ADR-009) | ✅ |
| ADR-004: Catálogo de conteúdo | ✅ | ✅ | ✅ | Nenhum | ✅ |
| ADR-005: Câmera própria e lock-on | ✅ | ✅ | ✅ | Emendado em 2026-12-24 (C3 contratos em Abstractions; C6 máscara = camada 6) e 2026-12-25 (C12 leitores do `ICameraState`) | ✅ |
| ADR-006: VFX e áudio | ✅ | ✅ | ✅ | Emendado em 2026-12-25 (C11 `Anchor` com `Float3`, âncora de osso composta com a raiz; aceite do ADR-015: `RequestRumble` e envelope no despachante; aceite do ADR-016: `ProtectedEmissivePass` antes do `SignalRenderer`) | ✅ |
| ADR-007: Estrutura de código | ✅ | ✅ | ✅ | Emenda ADR-003 (composição) e ADR-004 (Authoring). Recebeu a colocação de C2, C3, C11, C12 e C13. A matriz de assemblies sai desta v1.4 | ✅ |
| ADR-008: Atributos, recursos e eventos de passo | ✅ | ✅ | ✅ | Emenda ADR-003 (6b) e GDD 58 regra 8 | ✅ |
| ADR-009: Arbitragem e registro de atores | ✅ | ✅ | ✅ | Emenda ADR-002 (morte, `ActionFinished`), ADR-003 (pré-passo, LateUpdate), ADR-006 (assembly da fila), GDD 5 regra 8. Emendado em 2026-12-25 (C13 tipos do `IActionArbiter` em Abstractions) | ✅ |
| ADR-010: Física, camadas, cápsulas e empurrões | ✅ | ✅ | ✅ | Emenda a linha do Ataque, ADR-003 (exceção do `Teleport`), ADR-007 (`Float3`), GDD 3 (pergunta resolvida, regra 11). Emendado em 2026-12-25 (C10 escrita do yaw, `GetSimulationYaw`; aceite do ADR-016: flag `Static` só *Contribute GI*) | ✅ |
| ADR-015: Vibração do controle *(Emenda de 2026-12-25, aceite do ADR-015)* | ✅ | ✅ | ✅ | Emenda ADR-006 (`RequestRumble`, envelope no despachante) e GDDs 1 e 18 (caminho do pedido, máximo, `duracao_max_vibracao`) | ✅ (Accepted em 2026-12-25) |
| ADR-013: UI de runtime (HUD, telas de sistema, inventário) *(Emenda de 2026-12-25, aceite do ADR-013)* | ✅ | ✅ | ✅ | Emenda ADR-003 (etapa 7; pausa e inventário no mapa `sistema`, mapa `ui` só com tela aberta) e ADR-007 (contratos em Abstractions, asmdefs de UI, exceção de `*.Writing` para Menus). Recebeu as emendas do próprio spike (§1, §5, §8, §9) | ✅ (Accepted em 2026-12-25) |
| ADR-016: Pipeline de renderização *(Emenda de 2026-12-25, aceite do ADR-016)* | ✅ | ✅ | ✅ | Emenda ADR-006 §3 (ordem dos passes), ADR-010 §1 (flag `Static`), este documento (orçamento) e `project.yaml` (`draw_call_limit`). Recebeu as emendas do próprio spike | ✅ (Accepted em 2026-12-25) |

**ADR-001** foi escrito no Codex num formato curto e recebeu o retrofit ao modelo completo (Engine Compatibility, dependências, contratos, requisitos). Aceito em 2026-12-25 com os demais (ADRs 001–010 Accepted).

**Cobertura** (matriz da revisão de 2026-12-25, [requirements-traceability.md](requirements-traceability.md)): de **95** TR-IDs, **79** cobertos por ADR Accepted, **3** parciais e **13** lacunas; todos os ADRs que cobrem (001–010, 013, 015 e 016) estão Accepted. *(Emenda de 2026-12-25, aceite do ADR-013)* Antes da v1.6 dizia 93 / 70 / 6 / 17, com a lacuna TR-input-003 em Foundation/Core, já coberta pelo ADR-015. A contagem antiga (89 provisórios, 64 cobertos, 25 lacunas) era da linha de base [tr-baseline-provisorio.md](tr-baseline-provisorio.md).

## Required ADRs

### Antes de começar a programar (Foundation e Core)
1. ✅ *Escrito e aceito (Accepted em 2026-12-25).* **ADR-007 Estrutura de código: assemblies por módulo, DevTools condicional e testes** — cobre TR-debug-001, TR-debug-004 e a regra "nenhuma seta sobe" desta arquitetura.
2. ✅ *Escrito e aceito (Accepted em 2026-12-25).* **ADR-008 Atributos, recursos, eventos de passo e view models sem alocação** — cobre TR-atributos-001, TR-atributos-002, TR-postura-003, TR-inventario-001 (eventos), TR-hud-002.
3. ✅ *Escrito e aceito (Accepted em 2026-12-25).* **ADR-009 Runtime de arbitragem do Frame data e registro de atores** — cobre TR-framedata-004 e fixa `IActionArbiter` e o `ActorId` do ADR-001.
4. ✅ *Escrito e aceito (Accepted em 2026-12-25).* **ADR-010 Física: camadas de colisão, cápsulas de atores e empurrões** — cobre TR-locomocao-003, TR-locomocao-004; fixa a matriz de camadas usada por 2, 3, 12 e 20 e tira a detecção de golpes do PhysX (emenda da linha do Ataque).
5. ✅ *Feito e aceito (Accepted em 2026-12-25).* **Retrofit do ADR-001** ao modelo completo.

### Antes do sistema correspondente
6. **ADR-011 IA: navegação, percepção, decisão escalonada e RNG** — TR-ia-001 a TR-ia-005.
7. **ADR-012 Equipamento modular, religação de malhas e ponto de fixação da arma** — TR-equipamento-001, 002, 003, 005.
8. ✅ *Escrito e aceito (Accepted em 2026-12-25).* *(Emenda de 2026-12-25, aceite do ADR-013)* **ADR-013 UI de runtime: HUD, telas de sistema e inventário** (UI Toolkit de runtime) — TR-hud-001, 003, 004, TR-bootstrap-006, TR-inventario-004, TR-catalogo-005. A história do equipar espera o ADR-012.
9. **ADR-014 Interação, coleta e objetos de drop** — TR-loot-002, TR-loot-003.
10. ✅ *Escrito e aceito (Accepted em 2026-12-25).* *(Emenda de 2026-12-25, aceite do ADR-015)* **ADR-015 Vibração do controle** — TR-input-003. O remapeamento (TR-input-004), que este item juntava, ficou fora do ADR-015 e vai para um ADR próprio no VS, com a persistência do ADR de save.
10b. ✅ *Escrito e aceito (Accepted em 2026-12-25).* *(Emenda de 2026-12-25, aceite do ADR-016)* **ADR-016 Pipeline de renderização** (URP Forward+, APV, pós por Volume, cores protegidas, orçamento de GPU, perfis de PC) — antes do protótipo visual do Nível 0 e da pintura de albedo e trim sheets (gate-check de 2026-12-25, concern 3).

### Pode adiar (Vertical Slice)
11. **Save/load e versionamento de seções** — TR-atributos-004, TR-inventario-002, persistência de TR-input-004.
12. *(Emenda de 2026-12-25, aceite do ADR-015)* **Remapeamento de controles** — TR-input-004, junto com a persistência do ADR de save.

## Orçamento de quadro consolidado

Alvo: 60 fps em PC, 16,6 ms. Valores de CPU na thread principal; GPU segue a bíblia de arte e o `teto_vfx` do GDD 10. *(Emenda de 2026-12-25, aceite do ADR-016)* A GPU tem tabela própria (abaixo), fixada pelo ADR-016 §8; CPU e GPU rodam em paralelo e cada uma precisa caber nos 16,6 ms.

**CPU, thread principal:**

| Fatia | Orçamento | Fonte | Estado |
|---|---|---|---|
| Simulação (até 2 passos no quadro típico: input, arbitragem, ação, física manual, golpes, dano) | 2,0 ms. Por passo: locomoção 0,5, varredura 0,5, dano 0,3, atributos 0,2, arbitragem 0,15 = 1,65 ms (ADRs 001, 008–010). Com 1 passo por quadro (caso comum a 60 Hz), cabe. Com 2 passos, chega a 3,3 ms: os 1,3 ms excedentes saem da reserva, aceito porque o pior caso já é um quadro atrasado e o ADR-003 limita os passos por quadro. O spike mede os dois casos | Esta arquitetura e ADRs 001, 008–010 | Medir no spike |
| Pose dos atores visíveis com IK | 2,0 ms (≈0,15 ms por ator, ~0,9 ms com 6) | ADR-002, GDD 4 F6 | Medir no spike |
| Câmera | 0,2 ms | ADR-005 | Medir no sprint 1 |
| Apresentação: despachante, VFX (CPU), áudio | 1,0 ms (áudio 0,5) | ADR-006 | Medir no sprint 1 |
| HUD | 0,5 ms (`LateTick` do HUD + trabalho do UI Toolkit no `PS_Hud`), 0 B de GC por quadro | GDD 50, ADR-013 §10 *(Emenda de 2026-12-25, aceite do ADR-013)* | Medir no fim do épico 50 (verificações 3, 4 e 16; isolar antes o baseline de 6153 B por quadro do spike) |
| IA (decisão escalonada) | 0,5 ms | Estimativa | ADR-011 |
| Render (CPU da thread principal: submissão URP, sombras, pós) *(Emenda de 2026-12-25, aceite do ADR-016)* | 8,0 ms, divididos pelo ADR-016 §8: culling e GPU Resident Drawer 2,0; culling dos projetores de sombra 1,5; montagem do Render Graph e setup do URP 1,5; preparação do skinning em lote 1,0; Volumes e `PostFxDirector` 0,5; folga interna 1,5. Os ≈ 60 renderizadores com skinning da armadura modular ficam no SRP Batcher, fora do GPU Resident Drawer | ADR-016 §8 (provisório) | Medir no Nível 0 (V13 do ADR-016) |
| Reserva (GC, picos, Editor) | 2,4 ms | — | — |
| **Total** | **16,6 ms** | | |

*(Emenda de 2026-12-25, aceite do ADR-016)* **Thread de renderização:** ≤ 12 ms (provisório, ADR-016 §8; roda em paralelo, mas precisa caber no quadro).

**GPU (1080p, RTX 4050 Laptop, perfil Alto, pior caso do Nível 0; ADR-016 §8):**

| Fatia | Orçamento | Fonte |
|---|---|---|
| Opacos (Forward+, URP Lit, APV por pixel) | 5,5 ms | Provisório |
| Sombras (luz principal e até 4 adicionais) | 2,5 ms | Provisório |
| SSAO, incluindo o pré-passe de profundidade e normais | 0,8 ms | Provisório |
| Névoa (`RealmFog`) | 0,3 ms | Provisório |
| Transparentes e VFX Graph | 1,5 ms | `teto_vfx` do GDD 10 |
| Pós (bloom, grading, tonemapping, vinheta, SMAA) | 1,2 ms | Provisório |
| Recorte e cores protegidas | 0,2 ms | Provisório |
| Glifos | 0,1 ms | ADR-006 |
| HUD em UI Toolkit | 0,4 ms (GPU; não se confunde com os 0,5 ms de CPU, ADR-013 TD-5) | Provisório |
| Reserva | 4,1 ms | — |
| **Total** | **16,6 ms** | |

**Draw calls e memória (ADR-016 §8, provisórios):** Batches ≤ 3000 e SetPass ≤ 300 no painel de renderização do Profiler, no pior caso do Nível 0 (é a leitura de `draw_call_limit` do `project.yaml`); VRAM ≤ ~4,5 GB (conceito, art bible 8.B), com teto de 256 MB para os dados do APV por cena; `memory_ceiling_mb: 6144` é RAM e continua provisório. Medição: player de desenvolvimento, 60 s de luta com o chefe, registro em `production/qa/evidence/`.

## Viabilidade (resposta ao LP-FEASIBILITY)

**Spike de verificação, 2 a 3 dias, antes de aceitar os ADRs 002, 003 e 006.** Um ator com `PlayableGraph` Manual e mistura de 3 slots, `CharacterController.Move` no passo fixo com `SimulationMode.Script`, carga por Addressables de uma definição e um efeito desenhado pela Renderer Feature em Render Graph. Mede custo por ator e confirma as APIs marcadas como "verificar". Se uma falhar, o ADR correspondente é revisto antes da aceitação.

**Corte do MVP (sem violar os princípios):**
- Catálogo: ScriptableObjects por referência direta no primeiro corte; Addressables entra quando o spike confirmar o pacote (débito já previsto no ADR-004). Formato de definição e validação mantidos.
- Debug (56): console e sobreposição de quadros primeiro; painéis depois.
- Trilhas pré-assadas: ferramenta gera só os clipes do MVP; formato completo mantido.
- IK: só no jogador e no chefe; soldados sem IK (mitigação do ADR-002).
- ADRs 011, 012 e 014 adiados até seus sistemas (o 015 foi escrito e aceito em 2026-12-25, v1.6); Equipamento, Loot e Inventário ficam fora do primeiro corte jogável.
- Inegociáveis: um relógio por ator, simulação separada da apresentação, dados em catálogo.

**Plano B registrado:** se o spike mostrar custo ou instabilidade do grafo manual, usar o grafo manual só no jogador e no chefe e Mecanim com amostragem pelo relógio nos soldados. Só vale com revisão do ADR-002.

**Registro de arquitetura:** 140 entradas *(v1.6; eram 100 na v1.4)*, cobrindo os ADRs 001–010, 013, 015 e 016 (o retrofit do ADR-001 trouxe `life_state`, `phase_guard`, estágios, canais do 15 e `game_outcome`). Na v1.4 (2026-12-25), as entradas `play_action`, `combat_bone_poses`, `locomotion_root`, `root_motion_delta`, `frame_events`, `camera_state`, `combat_state`, `action_arbiter_query`, `combat_state_changed`, `locomotion_read` e `presentation_requests` foram revistas pelas emendas, e entraram o contrato `camera_input` e quatro padrões proibidos (`frame_data_references_animation_assembly`, `input_camera_cross_reference`, `combat_skeleton_world_pose`, `action_tick_writes_root`). Nenhuma entrada pendente.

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
| ~~UI Toolkit ou UGUI para o HUD no 6.7~~ *(Emenda de 2026-12-25, aceite do ADR-013)* Fechada: UI Toolkit de runtime para toda a UI de jogo (ADR-013 §1); UGUI fora do runtime | — |
| Combinar ou não malhas das peças (draw calls × troca rápida) | ADR-012 |
| Valores medidos de custo por ator visível (0,15 ms) e de montagem do catálogo | Primeiro sprint (verificações dos ADRs 002 e 004) |
| Formato e dono do save | Vertical Slice |
| Mistura de tipos no 12: `PoseF` (Shared) composta com `Vector3` do `ILocomotionReader`, e `RootMotionDelta` ainda em `Vector2`. Compila enquanto 12, 3 e 4 têm engine; se o 12 virar módulo sem engine (ADR-010 §5), o `ILocomotionReader` precisa de versão em `Float3` e o `ICombatSkeleton` vai para Abstractions (revisão de 2026-12-25) | Épico do Ataque |
