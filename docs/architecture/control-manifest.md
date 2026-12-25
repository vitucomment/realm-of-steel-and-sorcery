# Control Manifest

> **Engine**: Unity 6.7 LTS (6000.7.1f1), URP 17.7, PhysX, C#
> **Last Updated**: 2026-12-26
> **Manifest Version**: 2026-12-26
> **ADRs Covered**: ADR-001, ADR-002, ADR-003, ADR-004, ADR-005, ADR-006, ADR-007, ADR-008, ADR-009, ADR-010, ADR-013, ADR-015, ADR-016
> **Status**: Active — regenerate with `/create-control-manifest update` when ADRs change

`Manifest Version` é a data em que este manifesto foi gerado. As stories a embutem quando são escritas, e o `/story-readiness` compara a versão da story com esta para achar stories escritas contra regras antigas. Ela é sempre igual a `Last Updated`: a mesma data, para leitores diferentes.

Este manifesto é a referência rápida do programador, tirada dos ADRs Accepted, do registro de arquitetura (`docs/registry/architecture.yaml`, padrões proibidos), da `architecture.md` v1.6, das preferências técnicas e da referência da engine. Os trechos marcados como emenda nos ADRs valem como texto atual. Para o porquê de uma regra, leia o ADR citado. Os nomes entre colchetes `[...]` são os IDs de padrão proibido do registro.

Camadas conforme o mapa da `architecture.md` v1.6: Foundation (59 Bootstrap, 6 Catálogo, 4 Animação, 56 Debug), Core (5 Frame data, 1 Input, 3 Locomoção, 2 Câmera, 58 Atributos, 15 Dano), Feature (12 Ataque, 13 Defesa, 16 Postura, 18 Impacto, 20 IA, 21 Chefes, 35 Inventário, 36 Equipamento, 37 Loot), Presentation (10 VFX, 52 Áudio, 50 HUD, telas de sistema e pipeline de renderização).

---

## Foundation Layer Rules

*Applies to: bootstrap e passo de simulação (59), catálogo de conteúdo (6), execução de ações e animação (4), registro de atores, debug (56)*

### Required Patterns

**Bootstrap, passo e estados (ADR-003)**
- **A cena `Bootstrap` é a primeira do build e nunca descarrega; um único `GameRoot` cria os instaladores listados no `BootstrapConfig`, roda os `Install` e resolve os serviços por construtor** — source: ADR-003 §1 (emendado pelo ADR-007 §4)
- **No Editor, apertar Play em qualquer cena inicia pela cena Bootstrap (`EditorSceneManager.playModeStartScene`)** — source: ADR-003
- **Só o `GameStateMachine` muda o estado; pedidos entram numa fila resolvida uma vez por quadro, antes do laço de simulação, pela prioridade Encerrar > Erro > Derrota > Carregar cena > pausa** — source: ADR-003 §2
- **O `SimulationLoop` roda no `Update` do `GameRoot` em passo fixo de 1/60 s, com acumulador `double` alimentado por `Time.unscaledDeltaTime × escala_tempo_jogo`** — source: ADR-003 §4
- **Ordem do `Tick`: 0 pré-passo do registro de atores → 1 Input e IA → 2 Arbitragem → 3 `ActionPlayer.Tick` + Locomoção, em ordem de `ActorId` → 3b `Physics.SyncTransforms()` → 4 varredura de golpes → 5 Dano → 6 soltura de guarda e forçados → 6b `EventFlush`** — source: ADR-003 §4 (emendas do ADR-008 e do ADR-009)
- **Ordem do `LateUpdate`, fixa no orquestrador: 1 interpolação do filho visual → 2 pose → 3 peças e efeitos presos a ossos → 4 câmera → 5 flush/liberações/nascimentos se nenhum passo rodou → 6 despachante de apresentação → 7 UI (`IUiFrameDriver.LateTick`)** — source: ADR-003 §4 (emenda do aceite do ADR-013)
- **`max_passos_por_quadro` vem de dados (5 em release, 16 em desenvolvimento); o excesso do acumulador é descartado, nunca acumulado** — source: ADR-003
- **A fila de transições é resolvida antes do laço de simulação no mesmo quadro** — source: ADR-003
- **O Input System mantém os mapas `gameplay`, `ui`, `sistema` e `debug`, ativados pelo `GameStateMachine`; o mapa `ui` fica desligado sem tela aberta; pausa e abrir o inventário ficam no mapa `sistema`** — source: ADR-003 §5 (emenda do aceite do ADR-013)
- **`Application.runInBackground = true`** — source: ADR-003
- **O `GameTimeBridge` é o único escritor de `playRate`/velocidade e pausa em VFX Graph, `ParticleSystem`, `PlayableDirector` e áudio de mundo** — source: ADR-003 §4, ADR-006
- **Eventos estáticos da engine (`SceneManager.sceneLoaded`/`sceneUnloaded`, `Application.focusChanged`/`quitting`, `InputSystem.onDeviceChange`) são desinscritos no `Dispose` do serviço e limpos em `SubsystemRegistration`** — source: ADR-003
- **Menus, fades e telas de carga usam `UiTime`** — source: ADR-003

**Registro de atores (ADR-009 §1)**
- **`ActorId` é `(Slot, Generation)`, atribuído só pelo registro de atores** — source: ADR-009 §1, ADR-003
- **Toda etapa que itera atores usa `IActorRegistry.ActiveSlots`, em ordem crescente de slot** — source: ADR-009
- **Slot 0 é o ambiente e slot 1 o jogador; nenhum sistema depende de outro número de slot** — source: ADR-009
- **A ordem de nascimento vem da lista da definição da arena** — source: ADR-009
- **Nascimentos e liberações entram só pela fila do registro, aplicada no pré-passo (etapa 0) ou no `LateUpdate` sem passo** — source: ADR-009, ADR-003

**Catálogo de conteúdo (ADR-004)**
- **Toda definição herda de `Definition`, fica em `Assets/Content/Definitions/<tipo>/` e tem o prefixo do tipo registrado** — source: ADR-004
- **Campos de definição são privados serializados, com getters** — source: ADR-004
- **Uma definição referencia outra só por ID textual (`DefinitionRef`); o validador rejeita campo do tipo `Definition`** — source: ADR-004
- **Referências a malha, textura, clipe, prefab ou áudio são `AssetReferenceT<T>`** — source: ADR-004 §2
- **Sistemas resolvem IDs para `DefHandle` fora do laço de combate e consultam por handle dentro dele** — source: ADR-004
- **A tabela prefixo → tipo é gerada no Editor com `TypeCache` sobre `DefinitionTypeAttribute` e gravada no manifesto** — source: ADR-004
- **Todo build passa pelo `ContentValidator` (erro bloqueia), na ordem validação → manifesto → build de conteúdo Addressables → build do Player, também por Build Profile** — source: ADR-004
- **O catálogo antigo destrói suas cópias (`Object.Destroy`) ao publicar uma recarga e ao sair do Play Mode; recarga só entre passos e só no Editor ou build de desenvolvimento** — source: ADR-004
- **Configuração do Bootstrap e do próprio catálogo é lida por referência direta, fora do catálogo** — source: ADR-004
- **A validação do catálogo checa `cores_emissivas`, `licenca` e `origem`** — source: ADR-006

**Execução de ações e animação (ADR-002)**
- **O tempo de combate vem só de `IActionClock`** — source: ADR-002
- **O `PlayableGraph` usa `DirectorUpdateMode.Manual`; é criado no nascimento do ator e destruído com `graph.Destroy()` no `OnDestroy`; os `AnimationClipPlayable` dos slots são reaproveitados** — source: ADR-002
- **Todo `AnimationClipPlayable` é criado com `SetApplyFootIK(false)`** — source: ADR-002 (emenda de 2026-12-25, spike)
- **O `Animator` fica habilitado, `cullingMode = AlwaysAnimate`, sem `RuntimeAnimatorController`, `applyRootMotion = false`** — source: ADR-002
- **Importação de clipes com root motion: Root Transform Rotation e Position XZ sem Bake Into Pose, Position Y com Bake Into Pose; a ferramenta de trilha rejeita clipe fora disso** — source: ADR-002
- **O núcleo passa ao `SetTime` o tempo já ajustado (loop, trava no fim), sem depender de `loopTime`** — source: ADR-002
- **Mistura em três slots em rodízio (entrando, saindo, congelado)** — source: ADR-002
- **Camada aditiva por `AnimationLayerMixerPlayable.SetLayerAdditive(1, true)`, com clipes autorados contra a pose de guarda** — source: ADR-002
- **IK de pés num `AnimationScriptPlayable` desligável por peso, desligado em ações de combate; liga/desliga pelos dados do job (`GetJobData`/`SetJobData`); atores Generic sem o job Humanoid** — source: ADR-002
- **O núcleo é C# puro, testável em EditMode com relógio injetado** — source: ADR-002
- **`Tick` roda para todos os atores ativos na etapa 3; `Pose()` pode ser pulado fora da tela** — source: ADR-002
- **Eventos saem em ordem crescente de quadro e, no mesmo quadro, na ordem da lista; loops usam o intervalo absoluto de F4** — source: ADR-002
- **A trilha de raiz é regenerada a cada mudança de clipe; o validador rejeita ação com `root_motion` e trilha ausente ou hash divergente** — source: ADR-002
- **Ações de morte congelam no último quadro** — source: ADR-002
- **`ICombatSkeleton` devolve pose local à raiz em `PoseF`; a composição com a raiz atual e a anterior é do Ataque (12)** — source: ADR-002 (emenda C4)
- **O `Tick` entrega o `RootMotionDelta` em espaço local à raiz; giro e rotação do delta são da Locomoção (3)** — source: ADR-002 (emenda C5)
- **A pose visual lê o tempo interpolado fornecido pelo ADR-003** — source: ADR-002, ADR-003
- **Relógio de outro ator só por `IActionClockProvider.Get(ActorId)` (Abstractions); a referência devolvida não é guardada além da iteração** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 5 (ADR-002)
- **Fim de ação entregue por `IActionFinishedSink.OnActionsFinished` no fim da etapa 3, logo depois do lote de `IFrameEventSink` (os dois em Abstractions), ordenado por `ActorId`** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 6, 7 (ADR-002)
- **`RootMotionDelta.PlanarXZ` é `Float2`; a Locomoção alimenta o animador por `IActionPlayer.SetLocomotionState(in LocomotionAnimState)` na etapa 3, depois do `Move`** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 11, 21 (ADR-002)
- **A definição `acao` (`ActionDefinition`) mora em `Realm.Core.FrameData.Authoring` e compõe `ActionAnimationData` (4) e `ActionFrameData` (5); a definição `arena` mora em `Realm.Foundation.Bootstrap.Authoring`, com limites lidos por `IArenaLimits`** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 4, 15 (ADR-002, ADR-007, ADR-009)
- **Passo manual e `mult_debug` só por `ISimulationDebugControl` (Bootstrap): passo aceito só sob pausa exclusiva de debug, multiplicador limitado a 0,1–4; o orquestrador do `LateUpdate` chama participantes por `ILateFrameParticipant`/`LateStage` (Abstractions)** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 12, 18 (ADR-003)
- **DevTools: `IDevInstaller.Install(IDevScope)`; o núcleo publica `IDevRegistry` no escopo de dev e escuta diagnósticos por `IDiagnosticTap.Attach`; sobreposições por `Graphics.RenderMesh` com malha de linhas e material unlit próprio** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 13, 14 (ADR-007)

### Forbidden Approaches

- **Nunca usar `Time.deltaTime`, `Time.time`, `FixedUpdate` ou corrotinas com `WaitForSeconds` para lógica de jogo** — passo variável dá resultados diferentes entre máquinas — source: ADR-003 (Alternative 1)
- **Nunca alterar `Time.timeScale` nem `Time.fixedDeltaTime`** — a escala é do `GameClock`; `FixedUpdate` + `timeScale` mistura relógio de jogo e de interface [engine_timescale_write] — source: ADR-003 (Alternative 2)
- **Nunca usar framework de injeção de terceiros (VContainer, Zenject) no MVP** — a raiz de composição manual basta; reavaliar no VS — source: ADR-003 (Alternative 3)
- **Nunca alterar `BootstrapConfig` em runtime** — source: ADR-003
- **Nunca atribuir `ActorId` por `GetInstanceID`/`EntityId`, nem por contador global sem reuso de slot** — quebra a leitura O(1) e o zero alocação — source: ADR-003, ADR-009 (Alternative 1)
- **Nunca ordenar atores pela hierarquia da cena ou por `GetInstanceID`** — mata o determinismo [actor_order_from_scene] — source: ADR-009 (Alternative 2)
- **Nunca aplicar nascimento ou liberação durante uma etapa** — slots mudariam durante a iteração [spawn_release_mid_stage] — source: ADR-009
- **Nunca guardar `ReadOnlySpan<int> ActiveSlots` nem um slot cru fora da iteração corrente** — referência a ator reaproveitado [raw_slot_storage] — source: ADR-009
- **Nunca ter setter público ou método que altere definição em jogo** — source: ADR-004
- **Nunca ter campo do tipo `Definition` (ou subclasse) dentro de uma definição** — a cópia no Editor apontaria para o original [direct_definition_reference] — source: ADR-004
- **Nunca marcar definições como Addressable, nem referenciar asset pesado diretamente em cena ou definição** — duplica o asset entre Player e bundles — source: ADR-004 (Alternative 3)
- **Nunca usar `Resources.Load` para conteúdo** — source: ADR-004, ADR-007
- **Nunca usar reflexão no boot (IL2CPP) nem estático vivo para a tabela prefixo → tipo** — source: ADR-004
- **Nunca usar JSON/YAML próprio, tabela única por tipo ou planilha como formato de definição** — ScriptableObject em texto já é versionável; um asset por definição isola diffs — source: ADR-004 (Alternatives 1 e 2)
- **Nunca contar timer próprio para uma ação nem ler `Playable.GetTime()` como verdade** — timers paralelos divergem no hit-stop [parallel_action_timer] — source: ADR-002
- **Nunca tocar o grafo por `GameTime` ou `UnscaledGameTime`** — source: ADR-002
- **Nunca usar Animator Controller (Mecanim), `Animator.Play`, `CrossFade`, parâmetros, transições ou `OnAnimatorMove` para gameplay, nem Animator só para locomoção** — viola as regras 3, 7 e 13 do GDD 4 e a regra 4 do GDD 5 — source: ADR-002 (Alternatives 1 e 3)
- **Nunca usar `AnimationEvent`, `StateMachineBehaviour`, Timeline ou o componente legado `Animation` para lógica de jogo** — eventos de clipe se perdem ou duplicam [animation_event_gameplay] — source: ADR-002
- **Nunca usar plugin de animação por código (ex.: Animancer) nem animação em DOTS/Entities** — não remove o núcleo de tempo; custo sem necessidade de escala — source: ADR-002 (Alternatives 2 e 4)
- **Nunca usar Playables Delay (removido no 6.7) nem atrasar playables por API** — o atraso é o núcleo não avançar — source: ADR-002
- **Nunca deixar a pose visual escrever no núcleo** — source: ADR-002, ADR-003
- **Nunca deixar `ICombatSkeleton` compor com o Transform do ator** — a raiz entraria duas vezes ou nenhuma [combat_skeleton_world_pose] — source: ADR-002 (emenda C4)
- **Nunca deixar `ActionPlayer.Tick` escrever rotação ou posição da raiz** [action_tick_writes_root] — source: ADR-002 (emenda C5)
- **Nunca declarar `event` no `IActionClock` (o fim de ação vai por `IActionFinishedSink`)** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 7 (ADR-002)
- **Nunca deixar `Realm.Foundation.Animation` ler `ILocomotionReader` ou qualquer tipo da Locomoção** — seta Foundation → Core — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 21 (ADR-002)
- **Nunca usar `GL.*` em `RenderPipelineManager.endCameraRendering` nem referenciar URP em `Realm.Foundation.DevTools`** — com Render Graph o alvo não é garantido; a matriz proíbe URP fora de Presentation — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 14 (ADR-007)
- **Nunca escrever `Time.fixedDeltaTime`, nem no Bootstrap** — com `SimulationMode.Script` não tem efeito; a regra de `engine_timescale_write` vale para todos — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 17 (ADR-003)

### Performance Guardrails

- **Pose (`Evaluate`) por ator visível**: ≤ 0,15 ms com IK; fatia "Pose dos atores visíveis com IK" de 2,0 ms por quadro (~0,9 ms com 6 atores) — source: ADR-002, architecture.md
- **Memória da animação**: um grafo por ator (dezenas de KB); trilha de raiz ~12 bytes por amostra a 60 Hz — source: ADR-002
- **Catálogo**: montagem única no boot dentro da F2 do GDD 6; consulta O(1) — source: ADR-004
- **Passos por quadro**: no máximo `max_passos_por_quadro`; a 60 fps, 1 passo — source: ADR-003
- **Ferramentas de desenvolvimento**: custo zero no build final — source: ADR-007

---

## Core Layer Rules

*Applies to: arbitragem do Frame data (5), Input (1), Locomoção e física (3), Câmera (2), Atributos e eventos de passo (58), Dano (15)*

### Required Patterns

**Dano e lote de acertos (ADR-001)**
- **O Dano (15) resolve um lote síncrono por passo, na etapa 5; só o resolvedor aplica o pipeline** — source: ADR-001
- **IDs de golpe são atribuídos antes das consultas, percorrendo atores por ID e janelas pela ordem na ficha; ambiente usa atacante 0** — source: ADR-001 §1
- **Contatos de cada golpe e alvo: ponto fraco ativo primeiro, depois menor instante de contato, depois menor índice de hurtbox; o conjunto de alvos consumidos dura até a janela fechar, inclusive para invencíveis** — source: ADR-001 §2
- **Os pacotes são ordenados pela chave da regra 9 do GDD 15 e os estágios resolvem na ordem da regra 5** — source: ADR-001 §3
- **`HitPacket`, `HitResult` e saídas de estágio são `readonly struct` unmanaged em `Realm.Core.Damage`, só com tipos de `Realm.Shared`** — source: ADR-001 (Tipos do lote)
- **Lote e resultados em arrays pré-alocados na composição e reutilizados (`ref results[i]`), sem `List<T>`; capacidade = janelas `golpe` ativas máximas × alvos máximos, provada pelo validador** — source: ADR-001
- **Cada estágio lê `in HitResult soFar` e escreve só a sua parte por `out`; só o 15 monta o `HitResult` e decide os pulos pela tabela** — source: ADR-001 (Estágios)
- **Estágios injetados por construtor no instalador da arena, um implementador por estágio; falta de estágio obrigatório (2, 4 ou 6) ou dois implementadores é erro de composição; registros congelam ao fim da composição** — source: ADR-001
- **Estágio 3: F1 lê `IAttributeReader` no momento da resolução; o piso de fase é aplicado antes de `IResourceWriter.Alter(vida, …, ResourceWriteReason.Damage)`; a morte vem de `ResourceChange.Zeroed`** — source: ADR-001, ADR-008
- **Morte atualizada no lote na hora (`LifeState`); ator `Dead` não recebe mais pacotes no mesmo lote; o 15 envia o forçado Morte por `IForcedRequestSink.RequestForced`** — source: ADR-001
- **Exceção dentro de estágio: em desenvolvimento, falha do passo com o pacote no diagnóstico; em build final, descarta o acerto corrente com diagnóstico e segue o lote** — source: ADR-001
- **Transbordo do lote: assert em desenvolvimento e `DiagnosticCode.HitBatchFull` pelo `IDiagnosticSink`** — source: ADR-001
- **Canais do 15 (`HitResolved`, `ActorDied`, `PhaseThresholdReached`) sem fusão, com `Sequence` e capacidade igual à do lote** — source: ADR-001
- **`ReportDefeat()` no máximo uma vez por passo, ao fechar o lote, se o slot 1 ficou `Dead`; na morte simultânea de jogador e chefe, só Derrota** — source: ADR-001
- **Piso de fase: perda limitada a `max(0, vida − (L + 1))`, trava ligada e `PhaseThresholdReached` publicado uma vez** — source: ADR-001 (Chefes)

**Arbitragem do Frame data (ADR-009 §2–8)**
- **O 5 é o único escritor de `combatState`; os demais leem por `IActionArbiter` ou pelo canal `CombatStateChanged`** — source: ADR-009
- **A idade do buffer é inteira, em quadros de ação, e envelhece depois do `Tick`** — source: ADR-009
- **Forçados valem só no passo seguinte ao pedido (buffer duplo `forcedNext`/`forcedNow`), com prioridade Morte > Reação** — source: ADR-009, ADR-001
- **O 5 chama `PlayAction` da ação forçada antes de gravar Morto ou PosturaQuebrada** — source: ADR-009, ADR-002
- **Janelas de estado (defesa, invencibilidade, super armor) usam `(prevFrame, curFrame]`, ou o ponto `[curFrame, curFrame]` quando `prevFrame == curFrame` (relógio congelado); janelas de início (sinal) usam só `(prevFrame, curFrame]`** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 8 (ADR-009 §5)
- **Zero alocação: estado em arrays por slot, fichas imutáveis pré-montadas** — source: ADR-009
- **O Frame data (5) ordena ações só por `IActionCommandSink` (Abstractions)** — source: ADR-002 (emenda C2), ADR-007
- **`CombatStateChanged` é publicado também em troca de ação sem mudança de enum (`From == To`, `ActionId` novo) e ao ir para Livre com `ActionId.None`** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 9 (ADR-009 §8)
- **Sinal tem uma rota só: `IPresentationQueue.RequestSignal`; o despachante entrega ao `SignalRenderer` e ao Áudio no mesmo quadro** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 10 (ADR-006, ADR-009)
- **Fase da ação por `IActionArbiter.GetPhase`; velocidade da mobilidade por `GetMobilitySpeed`, aplicada em tempo de ação (`gameDelta × EffectiveSpeed`)** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 20, 23 (ADR-009)
- **Intenção de movimento por `IMoveIntentSink.SetIntent(ActorId, in MoveIntent)` e instantâneo por `IInputSnapshotReader`, ambos em Abstractions; a intenção vale só no passo em que foi dada** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 19, 29 (ADR-003 §5)
- **Facção só por `IFactionQuery` (registro de atores); filtro principal no Ataque (12), descarte com diagnóstico no Dano (15); memória de (`golpe_id`, alvo) do 15 em anel de `capacidade_do_lote × duracao_max_janela_golpe_em_passos`** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 22, 24 (ADR-001, ADR-010)

**Atributos, recursos e eventos de passo (ADR-008)**
- **Ler um atributo é O(1) numa chave limpa e não aloca** — source: ADR-008
- **`AttributeService` é `internal`, com implementação explícita; toda escrita de recurso passa por `IResourceWriter.Alter` com um `ResourceWriteReason`** — source: ADR-008
- **Só os assemblies da matriz referenciam `Realm.Core.Attributes.Writing`, que tem `autoReferenced: false`** — source: ADR-008
- **Quem decide morte, quebra ou falta de mana usa o `ResourceChange` devolvido, nunca o evento** — source: ADR-008
- **Inscrições em `IStepEventSink<T>` só na composição; o `SubscriptionToken` é descartado com o contexto** — source: ADR-008 *(estrutura-006: a composição chama `Seal()` nos canais depois de instalar; inscrição depois disso é recusada com `SubscribeAfterSeal`)*
- **Tipos de evento são `unmanaged`, pertencem ao assembly do dono e têm capacidade declarada ou são fundidos por chave** — source: ADR-008
- **Canais de passo esvaziam na subetapa 6b (`EventFlush`) com buffer duplo; sem passo no quadro, no `LateUpdate` antes do despachante** — source: ADR-008, ADR-003
- **Para ordenar, `Array.Sort(arr, 0, n, comparer)` com comparador em cache** — source: ADR-008
- **Modo deus é `SetFloor(SourceId.Debug)` no 58** — source: ADR-008, ADR-001

**Física e Locomoção (ADR-010)**
- **Todo collider de jogo fica numa camada da tabela (6 `Environment`, 7 `EnvironmentNoCamera`, 8 `ActorBody`, 9 `Interactable`, 10 `Hazard`); constantes em `PhysicsLayers` (`Realm.Shared`)** — source: ADR-010 §1
- **Matriz zerada, só 6↔8 e 7↔8 ligados; `ActorBody × ActorBody` desligado; bloqueio e separação entre atores são matemáticos no plano XZ, em ordem de slot** — source: ADR-010
- **`Physics.simulationMode = Script`, `autoSyncTransforms = false`, `queriesHitTriggers = false`, `queriesHitBackfaces = false`, gravados no `DynamicsManager`** — source: ADR-010 §1, ADR-003
- **Ator = raiz de simulação (`CharacterController`, colliders) + filho visual; colliders só na raiz; escala uniforme 1 na raiz** — source: ADR-003, ADR-005, ADR-010
- **`CharacterController.Move` só na etapa 3: uma vez por ator, mais o `Move` curto da separação; `minMoveDistance = 0`; estado de chão vem do `Move` principal** — source: ADR-010
- **A raiz de simulação só é escrita por `Move`, `ILocomotionTeleport` ou pelo yaw da Locomoção na etapa 3, antes do `Move` (ordem giro → rotação do delta → `Move`)** — source: ADR-010 (emendas C10 e C14), ADR-003
- **Toda consulta de física é NonAlloc, com máscara explícita e `QueryTriggerInteraction.Ignore`; buffers pré-alocados de 64 entradas** — source: ADR-010
- **Hitboxes e hurtboxes vêm de `ICombatSkeleton` composta com a raiz pós-`Move`** — source: ADR-010 §5, ADR-002
- **Empurrão pela integral analítica da F5 com o tempo local do ator** — source: ADR-010
- **`Interactable` e `Hazard` usam colliders não-trigger** — source: ADR-010
- **Validador de Editor bloqueia o build: nomes do `TagManager`, matriz conferida em todos os pares, nenhum collider em `Default`, nenhum trigger nas camadas 9 e 10** — source: ADR-010 §1

**Câmera (ADR-005)**
- **A câmera é atualizada só pelo orquestrador, depois da pose (etapa 4 do `LateUpdate`)** — source: ADR-005, ADR-003
- **Na simulação, só o Input (1) lê o `ICameraState` (o publicado no último `LateUpdate`), na etapa 1, ao montar o instantâneo; Frame data e Locomoção leem o yaw pelo instantâneo, nunca direto. A entrada da câmera passa por `ICameraInputSource`** — source: ADR-005 (emendas C3 e C12)
- **Órbita em tempo de interface; seguimento, mistura e retorno em tempo de jogo** — source: ADR-005
- **Ponto de seguimento e pontos de trava ficam no filho visual interpolado** — source: ADR-005
- **Leitores da simulação usam o instantâneo de entrada do passo e a raiz de simulação/`ICombatSkeleton` do alvo, composta com a raiz lida em `ILocomotionReader`** — source: ADR-005 (emenda C12)
- **Linha de visão e colisão da câmera usam só a máscara `CameraOccluder` (só geometria estática); casts com `QueryTriggerInteraction.Ignore`, NonAlloc, pivô recuado e `Physics.CheckSphere` antes** — source: ADR-005
- **Tremor respeita `amp_max` e `config_tremor`** — source: ADR-005
- **Candidato de trava expõe `LockAvailability` (`Lockable`, `PhaseTransition`, `Unlockable`); a entrada da câmera vem de `ICameraInputSource.ConsumeOrbit`/`ConsumeLockPressed`/`ConsumeLockReleased`/`IsLockHeld`, e o gesto F2 é detectado pelo rig; tremor por `RequestShake(in ShakeRequest)` com direção; engajamento por `IEngagementSource` (Abstractions); fade do jogador por `ICameraFadeTarget`** — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 25–28 (ADR-005)

**Input (ADR-003 §5, ADR-015)**
- **Gameplay consome entrada pelo buffer de bordas do Input (1)** — source: ADR-003
- **Só o `RumbleService` (`Realm.Core.Input`) chama `SetMotorSpeeds` e `ResetHaptics`** — source: ADR-015
- **`RumbleService` aplica `min(bruta × escala_vibracao, vibracao_max)` e saída 0 com Teclado+Mouse ativo** — source: ADR-015
- **`RumbleService` escreve no dispositivo só quando o valor muda além de `epsilon_motor` ou na transição para 0; para um controle com `SetMotorSpeeds(0, 0)`; escreve 0 na construção e no `Dispose` e chama `InputSystem.ResetHaptics()` no `Dispose`** — source: ADR-015
- **A escrita no dispositivo fica atrás de `IGamepadMotor` (interno ao Input), trocado por falso nos testes; o `RumbleService` é registrado pelo `InputInstaller`** — source: ADR-015

### Forbidden Approaches

- **Nunca aplicar dano fora do pipeline do 15** — ordem e morte deixam de ser determinísticas [damage_outside_pipeline] — source: ADR-001
- **Nunca aplicar dano na ordem dos contatos ou do callback de física** — a ordem do PhysX não é garantida — source: ADR-001 (Alternative 1)
- **Nunca resolver cada pacote na chegada, sem ordenar** — dependeria da ordem de slot — source: ADR-001 (Alternative 2)
- **Nunca adiar a morte para o fim do passo** — um alvo morto continuaria recebendo golpes — source: ADR-001 (Alternative 3)
- **Nunca implementar estágios como assinantes de evento** — chamadas fixas por interface garantem a ordem — source: ADR-001 (Alternative 4)
- **Nunca deixar um estágio reescrever a anotação de outro** [stage_overwrites_prior_outcome] — source: ADR-001
- **Nunca levar um pacote excedente para o passo seguinte** — dano tardio [hit_packet_carried_to_next_step] — source: ADR-001
- **Nunca inserir dano no lote corrente a partir de um assinante de apresentação** — source: ADR-001 §5
- **Nunca aplicar forçados no mesmo passo em que chegam** — a ordem de slot decidiria trocas de golpes [forced_same_step] — source: ADR-009 (Alternative 5)
- **Nunca pôr o buffer de pedidos no Input (1)** — contradiz o GDD 5 e o TD B4 — source: ADR-009 (Alternative 3)
- **Nunca deixar o 5 reavaliar super armor ou níveis de impacto** — duplicaria a regra do 18 — source: ADR-009 (Alternative 4)
- **Nunca usar `Time` ou o passo real para a idade do buffer** — source: ADR-009
- **Nunca deixar as consultas de `IActionArbiter` mudarem estado** — source: ADR-009
- **Nunca usar LINQ ou closures no passo** — source: ADR-009
- **Nunca deixar o Frame data (5) referenciar `Realm.Foundation.Animation` nem `IActionPlayer`** [frame_data_references_animation_assembly] — source: ADR-002 (emenda C2)
- **Nunca guardar um valor final de atributo entre passos nem recalcular a cada leitura sem cache** [attribute_value_cached_across_steps] — source: ADR-008 (Alternative 1)
- **Nunca escrever recurso fora de `IResourceWriter.Alter`** [resource_write_outside_writer] — source: ADR-008
- **Nunca usar eventos C# síncronos a cada `Alter` nem `event Action` no passo** — quebra a ordem do lote — source: ADR-008 (Alternative 2)
- **Nunca usar token de escrita verificado em runtime no lugar da matriz de assemblies** — source: ADR-008 (Alternative 3)
- **Nunca mudar estado de jogo dentro de `OnEvents` nem guardar o `ReadOnlySpan`** — pedidos feitos ali valem no passo seguinte [game_state_change_in_on_events] — source: ADR-008
- **Nunca inscrever em canal de passo durante o passo** [subscribe_during_step] — source: ADR-008
- **Nunca deixar a lista de modificadores crescer depois que a ficha nasce, nem indexá-la por chave** — source: ADR-008 (Alternative 5)
- **Nunca usar `MakeGenericType`, composição por reflexão sobre genéricos, nem `MemoryExtensions.Sort` sobre `Span`** — source: ADR-008
- **Nunca usar `Default` para collider de jogo** [default_layer_collider] — source: ADR-010
- **Nunca usar hurtboxes/hitboxes como colliders nos ossos nem `Physics.CapsuleCast`/`OverlapCapsuleNonAlloc` sobre ossos renderizados** [physics_hitbox_colliders] — source: ADR-010 (Alternative 1)
- **Nunca deixar `CharacterController` colidir com `CharacterController`** — não cumpre a separação com massa — source: ADR-010 (Alternative 2)
- **Nunca usar `Rigidbody` (inclusive cinemático com `MovePosition`), `Physics.Simulate` ou triggers (`OnTriggerEnter`) para lógica de jogo no MVP** [rigidbody_or_simulate_mvp] — source: ADR-010 (Alternative 3)
- **Nunca usar o Character Controller do Entities** — source: ADR-010 (Alternative 4)
- **Nunca chamar `CharacterController.Move` fora da etapa 3** [charactercontroller_move_outside_stage3] — source: ADR-010
- **Nunca integrar empurrão por Euler** [euler_push_integration] — source: ADR-010
- **Nunca escrever `transform.position` da raiz diretamente** [write_simulation_root_outside_tick] — source: ADR-010, ADR-003
- **Nunca usar `CharacterController.velocity` nem `OnControllerColliderHit`** — source: ADR-010
- **Nunca dar `Update`/`LateUpdate` próprio à câmera** [camera_own_update] — source: ADR-005
- **Nunca deixar a câmera escrever em estado de simulação nem rodar dentro do passo** — source: ADR-005 (Alternative 2)
- **Nunca ler o Transform do ponto de trava ou do filho visual na simulação** [simulation_reads_visual_transform] — source: ADR-005
- **Nunca usar Cinemachine no MVP** — reavaliar para cinemáticas no VS — source: ADR-005 (Alternative 1)
- **Nunca deixar atores ou oclusores móveis na máscara `CameraOccluder`; nunca mover o ponto de seguimento pelo tremor** — source: ADR-005
- **Nunca fazer `Realm.Core.Input` e `Realm.Core.Camera` se referenciarem** — a Unity recusa referência circular [input_camera_cross_reference] — source: ADR-007 §7, ADR-005 (emenda C3)
- **Nunca criar referência entre `Realm.Core.Input` e `Realm.Core.Locomotion`** — intenção e instantâneo passam por Abstractions — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 19, 29 (ADR-007)
- **Nunca deixar o Dano (15) ler a ficha do Frame data** — a fase vem de `IActionArbiter.GetPhase` — source: lote pós-stories, `td-decisoes-2026-12-25-pos-stories.md` item 23 (ADR-009)
- **Nunca usar `wasPressedThisFrame`/`WasPressedThisFrame` no gameplay** — source: ADR-003
- **Nunca parar um controle só com `Gamepad.ResetHaptics()`, nem usar `PauseHaptics`/`ResumeHaptics`** [rumble_resumed_after_pause] — source: ADR-015
- **Nunca chamar API de háptica fora do `RumbleService`** [haptics_outside_rumble_service] — source: ADR-015

### Performance Guardrails

- **Simulação (todos os estágios)**: 2,0 ms por quadro; por passo, locomoção 0,5 + varredura 0,5 + dano 0,3 + atributos 0,2 + arbitragem 0,15 = 1,65 ms — source: architecture.md, ADRs 001, 008, 009, 010
- **Dano (15)**: ≤ 0,3 ms por passo com 20 acertos, zero alocação — source: ADR-001
- **Arbitragem (etapa 2)**: ≤ 0,15 ms com 20 atores; zero alocação em 1000 passos — source: ADR-009
- **Atributos**: ≤ 0,2 ms para 20 fichas com 10 trocas no mesmo passo (F5); ~1 KB por ator — source: ADR-008
- **Locomoção (etapa 3)**: ≤ 0,5 ms por passo com 20 atores (20 `Move` + 190 pares de separação) — source: ADR-010
- **Câmera**: ≤ 0,2 ms por quadro (1 SphereCast + Linecasts por candidato) — source: ADR-005
- **Medição**: custos de simulação medidos só em player de desenvolvimento, Mono e IL2CPP; alocação com `Is.Not.AllocatingGCMemory()` depois de aquecer — source: ADR-008, ADR-009, ADR-001
- **Vibração (`RumbleService`)**: uma comparação por quadro; comando ao dispositivo só na mudança — source: ADR-015

---

## Feature Layer Rules

*Applies to: Ataque (12), Defesa (13), Postura (16), Impacto (18), IA (20), Chefes (21), Inventário (35), Equipamento (36), Loot (37)*

### Required Patterns

- **O Ataque (12) atribui o `golpe_id` (`uint`) antes da varredura e entrega cada pacote por `IHitPacketSink.Submit(in HitPacket)`** — source: ADR-001 (Tipos do lote)
- **O Ataque (12) varre as janelas na etapa 4 com hitboxes do `ICombatSkeleton` compostas com a raiz atual e a anterior (pós-`Move`)** — source: ADR-002 (emenda C4), ADR-010 §5, ADR-003
- **Defesa (13), Postura (16), Impacto (18) e, no VS, Status (17) implementam só a interface do seu estágio (`IDefenseStage`, `IPostureStage`, `IImpactStage`, `IStatusEffectStage`), lendo `in HitResult soFar` e escrevendo só o próprio `out`** — source: ADR-001 (Estágios)
- **No VS, a defesa continua uma só implementação (13), que consulta o 23 por dentro, em ordem explícita** — source: ADR-001
- **A super armor é decidida pelo 18 antes de pedir a reação** — source: ADR-009
- **VFX e áudio do impacto saem do 18 pela `IPresentationQueue`, no estágio 6** — source: ADR-001 (Canais), ADR-006
- **Chefes (21) chamam `IPhaseGuard.Arm`/`Disarm` pelo participante de passo; a chamada vale a partir do próximo estágio 5** — source: ADR-001 (Chefes)
- **IA (20) cria pedidos na etapa 1 do passo** — source: ADR-003 §4
- **Sistemas de jogo pedem efeitos, sons e vibração só por `IPresentationQueue` (`RequestRumble` para vibração), com IDs do catálogo** — source: ADR-006, ADR-015
- **O estado por ator de 58 e 16 vive num serviço do `SceneContext` da arena** — source: ADR-008
- **Inventário (35): `MarkSeen` no máximo uma vez por quadro, só com IDs cuja entrada intersecta a área visível** — source: ADR-013 §7
- **Quem decide quebra de postura ou falta de mana usa o `ResourceChange` devolvido pela escrita** — source: ADR-008

### Forbidden Approaches

- **Nunca devolver `Stop` por parry no estágio de Defesa (13)** — o parry é anotação; quem decide o pulo é o 15 — source: ADR-001
- **Nunca apagar ou reescrever o que outro estágio anotou** [stage_overwrites_prior_outcome] — source: ADR-001
- **Nunca pedir efeito de impacto a partir de quem assina `HitResolved`** — o efeito sairia duas vezes — source: ADR-001 (Canais do 15)
- **Nunca chamar `IPhaseGuard.Arm`/`Disarm` dentro de `OnEvents`** — source: ADR-001, ADR-008
- **Nunca aplicar dano fora do pipeline do 15** [damage_outside_pipeline] — source: ADR-001
- **Nunca usar colliders de osso para hitboxes nem ler ossos renderizados para lógica** [physics_hitbox_colliders] [logic_reads_rendered_bones] — source: ADR-010, ADR-002
- **Nunca deixar o Impacto chamar o serviço de vibração do Input diretamente** — vibração é apresentação, disparada pelo despachante — source: ADR-015 (Alternative 1)
- **Nunca referenciar `Gamepad`, `InputSystem`, `IRumbleOutput` ou o `RumbleService` a partir de sistemas de jogo** [haptics_outside_rumble_service] — source: ADR-015
- **Nunca instanciar prefab, chamar `VisualEffect.Play` ou `AudioSource.Play` diretamente** [direct_presentation_play] — source: ADR-006
- **Nunca limpar o estado `novo` do inventário por foco** — source: ADR-013 §7
- **Nunca guardar estado por ator em campo estático** [static_game_state] — source: ADR-008, ADR-003

### Performance Guardrails

- **Varredura de golpes (12)**: ≤ 0,5 ms por passo com 10 hitboxes e 20 hurtboxes — source: ADR-010, GDD 12
- **IA (decisão escalonada)**: 0,5 ms por quadro (estimativa; ADR-011 ainda não escrito) — source: architecture.md

---

## Presentation Layer Rules

*Applies to: VFX (10), Áudio (52), HUD (50), telas de sistema (59), inventário (35, tela), vibração (envelope), pipeline de renderização*

### Required Patterns

**Apresentação de combate (ADR-006)**
- **Pedidos de VFX, áudio e vibração entram na fila de apresentação com o índice do passo e a âncora resolvida; o despachante os entrega no `LateUpdate` (etapa 6)** — source: ADR-006 §1 (emenda do ADR-015)
- **Efeitos e fontes saem de pools pré-aquecidos no Carregando** — source: ADR-006
- **Efeitos de combate usam VFX Graph; `ParticleSystem` só por exceção registrada, sempre sob o `GameTimeBridge`** — source: ADR-006
- **Orçamento de VFX contábil, por reservas declaradas** — source: ADR-006
- **Glifos de sinal desenhados pelo `SignalRenderer` (Renderer Feature em `AfterRenderingPostProcessing`, Render Graph), que lê o tempo da fonte por `IActionClock`** — source: ADR-006 §3
- **Ordem no `AfterRenderingPostProcessing`: `ProtectedEmissivePass` → `SignalRenderer` → (fora do URP) HUD em UI Toolkit** — source: ADR-006 (emenda do ADR-016), ADR-016 §7, ADR-013 §2
- **Áudio nativo com `AudioMixer`; pausa por `Pause`/`UnPause` e snapshots** — source: ADR-006 §4
- **`playRate` e pausa escritos só pelo `GameTimeBridge`** — source: ADR-006, ADR-003

**Vibração (ADR-015, envelope no despachante)**
- **O `RumbleEnvelope` (8 entradas, C# puro, relógio falso nos testes) chama `IRumbleOutput.SetFrameIntensity` uma vez por `LateUpdate`, inclusive com 0** — source: ADR-015
- **A duração envelhece por `ΔGameTime × EffectiveSpeed` do dono; limitada a `duracao_max_vibracao` na entrada** — source: ADR-015
- **Intensidades simultâneas combinam por máximo** — source: ADR-015
- **Com `IsPaused` ou `GameScale == 0`, o envelope esvazia e descarta os pedidos do quadro; a pausa é checada antes de aceitar pedidos** — source: ADR-015
- **O envelope checa `IActorRegistry.IsAlive(ClockOwner)` a cada quadro e cai para `ActorId.None` se o dono morreu** — source: ADR-015

**UI de runtime (ADR-013)**
- **Toda UI de jogo usa UI Toolkit de runtime em painéis `ScreenSpaceOverlay`: `PS_Hud` (0), `PS_Menus` (100), `PS_Sistema` (200), DevTools (≥ 1000); `ScaleWithScreenSize`, 1920×1080, `match = 1`, tema `RealmTheme.tss`** — source: ADR-013 §1
- **`PanelSettings` e `UIDocument` são assets e prefabs versionados; ferramentas de Editor gravam por `SerializedObject.ApplyModifiedProperties` e salvam o asset** — source: ADR-013
- **Um `UIDocument` por bloco do HUD; mostrar e ocultar por `style.display`** — source: ADR-013 §1
- **A UI roda só em `IUiFrameDriver.LateTick` (etapa 7 do `LateUpdate`); só o `IUiFrameDriver` recebe `IGameClock` e `IGameState`** — source: ADR-013 §3, §4
- **Animação e temporizadores de UI usam `UiFrame.UiDelta`; avisos, tela de evento e recarga usam diferença de `GameTime`** — source: ADR-013 §3
- **A UI escreve só pelos contratos da tabela do §4; as telas escrevem no 59 por `IUiSystemRequests`** — source: ADR-013 §4
- **View models recebem mudanças por `IStepEventSink<T>` e consultas pontuais; consulta por quadro só a `ICameraState`, ao ponto de trava pelo `LockOnRegistry` e ao `IGameClock`** — source: ADR-013
- **Apresentadores escrevem em elementos só quando a `Version` do view model mudou (exceto barras, arco de recarga e marcador)** — source: ADR-013
- **Números dinâmicos por `TextElement.SetText(int)`/`SetText(ReadOnlySpan<char>)`; tamanho de barra por `style.scale`; posição presa ao mundo por `style.translate`** — source: ADR-013
- **Texto exibido vem do `ITextLocalizer` por chave; `TextHandle` resolvido na carga** — source: ADR-013 §8
- **Navegação pelos eventos de navegação do UI Toolkit; gestos de tela por `IUiCommandSource`; confirmação trata `NavigationSubmitEvent` (ou `Button.clicked`)** — source: ADR-013 §9
- **Toda tela declara foco inicial; modais prendem o foco; fechar restaura o foco anterior** — source: ADR-013
- **Textos cabem com +30% (locale `pt-BR-x-30`); nenhum `Label` com largura fixa** — source: ADR-013
- **Elementos, placas e buffers da UI nascem na carga da cena ou na construção da tela** — source: ADR-013
- **Raiz do HUD numa caixa central 16:9 com margens de 5%; marcador e barras finas do alvo numa camada absoluta de tela cheia** — source: ADR-013 §1

**Pipeline de renderização (ADR-016)**
- **URP Forward+, espaço Linear, HDR ligado e tonemapping Neutral em todos os perfis** — source: ADR-016
- **Todo passe próprio implementa `RecordRenderGraph`; todo `UniversalRendererData` criado por script recebe `postProcessData`** — source: ADR-016
- **Luz indireta pelo Adaptive Probe Volume; cenário estático marca só *Contribute GI*** — source: ADR-016, ADR-010 (emenda do ADR-016)
- **Pesos de Volume e mistura de cenários do APV escritos só pelo `IPostFxDirector`, no `LateUpdate`** — source: ADR-016
- **Cores reservadas e âmbar chegam à tela pelo `ProtectedEmissivePass` (só a máscara emissiva, filtro `ReturnShrine` durante a morte) ou pelo `SignalRenderer`** — source: ADR-016 §7
- **Intensidade âmbar por propriedade global (`Shader.SetGlobalFloat`) ou material compartilhado; variação por instância por variante de material ou camada de renderização** — source: ADR-016 §7, §10
- **Recorte de inimigo engajado pelo `EngagedRimPass` (`AfterRenderingOpaques`) e camada `Engaged` em `Renderer.renderingLayerMask`** — source: ADR-016 §7
- **Névoa pelo `RealmFog`** — source: ADR-016 §6
- **SRP Batcher ligado; GPU Resident Drawer em modo instanciado em todos os perfis; LOD com cross-fade por dithering** — source: ADR-016 §10
- **Anti-aliasing SMAA, configurado na câmera** — source: ADR-016 §9
- **Três perfis de qualidade (Alto, Médio, Baixo), cada um com o próprio URP Asset; os invariantes (HDR, Linear, Neutral, Volumes de região e clareza, névoa com recuo, `EngagedRimPass`, `ProtectedEmissivePass`, `SignalRenderer`, sem desfoque de movimento) valem em todos** — source: ADR-016 §9
- **Shaders de substituição dos passes de redesenho suportam `DOTS_INSTANCING_ON`** — source: ADR-016 §7

### Forbidden Approaches

- **Nunca instanciar prefab, chamar `VisualEffect.Play` ou `AudioSource.Play` diretamente** [direct_presentation_play] — source: ADR-006
- **Nunca usar `Instantiate`/`Destroy` de efeitos ou fontes durante a luta** — source: ADR-006
- **Nunca depender de contagem da GPU para o orçamento de VFX** — source: ADR-006
- **Nunca usar `ParticleSystem` (Shuriken) como padrão para todos os efeitos** — desempenho na GPU — source: ADR-006 (Alternative 1)
- **Nunca desenhar glifos de sinal como VFX Graph nem pô-los no orçamento de partículas** — source: ADR-006 (Alternative 2)
- **Nunca usar FMOD ou Wwise no MVP** — reavaliar no VS — source: ADR-006 (Alternative 3)
- **Nunca escalar `pitch` do áudio pelo tempo de jogo** — source: ADR-006
- **Nunca deixar o `SignalRenderer` contar timer próprio** — source: ADR-006
- **Nunca usar duração de vibração em tempo real (`Time.deltaTime`, `Time.unscaledDeltaTime`) nem timer próprio** — source: ADR-015 (Alternative 2)
- **Nunca parar o motor durante o hit-stop (segurar o nível com a contagem congelada)** — source: ADR-015 (Alternative 3)
- **Nunca somar intensidades de vibração** — source: ADR-015
- **Nunca retomar vibração depois da pausa** [rumble_resumed_after_pause] — source: ADR-015 (Alternative 4)
- **Nunca criar perfis de vibração por ID no catálogo no MVP** — source: ADR-015 (Alternative 5)
- **Nunca usar `Canvas`/UGUI, IMGUI ou painel `WorldSpace` na UI de jogo do MVP** — source: ADR-013 (Alternatives 1 e 3)
- **Nunca criar `PanelSettings` nem atribuir `UIDocument.panelSettings` por código de runtime** [scripted_panel_settings] — source: ADR-013
- **Nunca alternar `UIDocument.enabled` ou o GameObject durante o jogo** — reconstrói a árvore e aloca — source: ADR-013
- **Nunca usar um documento único para todo o HUD** — source: ADR-013 (Alternative 4)
- **Nunca dar `Update`/`LateUpdate`/corrotina própria à lógica de tela, nem ler `Time.deltaTime`/`Time.time` na UI** — source: ADR-013
- **Nunca referenciar `*.Writing` ou `*.DevTools` na UI, nem dar contrato de escrita ao HUD** [ui_writes_simulation] — exceção única: `Realm.Presentation.Menus` referencia os assemblies exatos de `IInventorySeenMarker` e do pedido de equipar, nomeados na matriz — source: ADR-013 §4 (revisão TD)
- **Nunca consultar um sistema a cada quadro fora das exceções** [ui_polls_systems_per_frame] — source: ADR-013
- **Nunca alocar por quadro no HUD em combate: sem `string.Format`, interpolação, concatenação, `ToString()`, LINQ, lambdas capturando ou `new` no `LateTick`** [hud_per_frame_allocation] — source: ADR-013
- **Nunca animar `width`/`left`/`top` por quadro** — source: ADR-013
- **Nunca usar data binding de runtime (`dataSource`, `DataBinding`) no MVP** — source: ADR-013 (Alternative 2)
- **Nunca guardar texto exibido em definições** [display_text_in_definition] — source: ADR-013
- **Nunca adicionar o pacote `com.unity.localization` sem emenda ao ADR-013 e ao ADR-004** — source: ADR-013 (Alternative 5)
- **Nunca ter `EventSystem` em cena** [event_system_in_scene] — source: ADR-013
- **Nunca ler `Keyboard.current`, `Gamepad.current` ou qualquer API do Input System na Presentation** — source: ADR-013
- **Nunca instanciar elemento de HUD durante o combate** — source: ADR-013
- **Nunca sobrescrever `Execute(ScriptableRenderContext, ref RenderingData)` nem usar `CommandBuffer.DrawMesh` fora do Render Graph** [render_pass_compatibility_mode] — source: ADR-016
- **Nunca usar lightmaps, Enlighten ou Surface Cache GI sem ADR substituto; nenhum `UniversalRendererData` com `SurfaceCacheGIRendererFeature`** — source: ADR-016 (Alternatives 1 e 2; emenda do spike)
- **Nunca marcar *Batching Static*; Static Batching desligado nas Player Settings** [static_batching] — source: ADR-016
- **Nunca usar `MaterialPropertyBlock` em renderizador do mundo ou de personagem** — tira do SRP Batcher/GPU Resident Drawer e vaza para os passes de redesenho [world_material_property_block] — source: ADR-016 (emenda do spike)
- **Nunca deixar a simulação ler ou escrever Volume, luz ou camada de renderização** [simulation_touches_rendering] — source: ADR-016
- **Nunca depender de compensação de intensidade contra o grading para cores reservadas** [reserved_color_through_grading] — source: ADR-016 (Alternative 7)
- **Nunca ligar desfoque de movimento, profundidade de campo, granulação, aberração cromática ou lens flare de tela em jogo** [blur_and_lens_postfx] — source: ADR-016
- **Nunca ligar `RenderSettings.fog` nem pôr névoa nos shaders** — source: ADR-016 (Alternative 8)
- **Nunca usar Deferred/Deferred+, TAA/STP como padrão ou MSAA 4×** — source: ADR-016 (Alternatives 4, 5 e 6)
- **Nunca deixar um perfil de qualidade desligar os invariantes do §9** — source: ADR-016
- **Nunca usar câmeras de overlay (camera stacking) sem ADR** — source: ADR-016
- **Nunca usar oclusão pré-calculada** [baked_occlusion_culling] — source: ADR-016

### Performance Guardrails

- **Apresentação (despachante, VFX na CPU, áudio)**: 1,0 ms por quadro; áudio ≤ 0,5 ms — source: ADR-006, architecture.md
- **Glifos**: ≤ 0,1 ms de GPU — source: ADR-006
- **VFX Graph**: dentro de `teto_vfx`/`teto_particulas` (GDD 10); fatia de GPU "Transparentes e VFX Graph" 1,5 ms — source: ADR-006, ADR-016 §8
- **Vibração (envelope)**: O(8) por quadro, < 0,01 ms, sem alocação — source: ADR-015
- **HUD**: ≤ 0,5 ms de CPU por quadro e 0 B de GC por quadro; 0,4 ms de GPU — source: ADR-013 §10, ADR-016 §8
- **Inventário**: buffers para 300 entradas criados na carga — source: ADR-013
- **GPU (1080p, RTX 4050 Laptop, Alto; provisório)**: opacos 5,5; sombras 2,5; SSAO 0,8; névoa 0,3; transparentes e VFX 1,5; pós 1,2; recorte e cores protegidas 0,2; glifos 0,1; HUD 0,4; reserva 4,1 = 16,6 ms — source: ADR-016 §8
- **CPU de render (thread principal; provisório)**: 8,0 ms (culling e GPU Resident Drawer 2,0; projetores de sombra 1,5; Render Graph e setup 1,5; skinning 1,0; Volumes e `PostFxDirector` 0,5; folga 1,5); thread de renderização ≤ 12 ms — source: ADR-016 §8
- **Draw calls (provisório)**: Batches ≤ 3000 e SetPass ≤ 300 no pior caso do Nível 0 — source: ADR-016 §8
- **VRAM**: ≤ ~4,5 GB; dados do APV ≤ 256 MB por cena — source: ADR-016 §8

---

## Global Rules (All Layers)

### Naming Conventions
| Element | Convention | Example | Source |
|---------|-----------|---------|--------|
| Classes | PascalCase | `SimulationLoop` | `naming.classes` in project.yaml |
| Variables | camelCase | `combatState` | `naming.variables` in project.yaml |
| Signals/Events | PascalCase `On<Event>` | `OnActorDied` | `naming.signals` in project.yaml |
| Files | PascalCase | `ActionPlayer.cs` | `naming.files` in project.yaml |
| Scenes | PascalCase | `Bootstrap` | `naming.scenes` in project.yaml |
| Constants | SCREAMING_SNAKE (**UNVERIFIED** no project.yaml; confirmar antes de depender) | `MAX_STEPS` | `naming.constants` in project.yaml |
| Namespaces/assemblies | `Realm.<Camada>.<Módulo>`; nenhum namespace termina em `Debug` (usar `.DevTools`) | `Realm.Core.Damage` | ADR-007 |

### Performance Budgets
| Target | Value | Source |
|--------|-------|--------|
| Framerate | 60 fps | `performance.target_framerate` in project.yaml |
| Frame budget | 16,67 ms (CPU e GPU, cada uma) | `performance.frame_budget_ms` in project.yaml; architecture.md |
| Draw calls | 3000, lido como Batches ≤ 3000 e SetPass ≤ 300 (provisório) | `performance.draw_call_limit` in project.yaml; ADR-016 §8 |
| Memory ceiling | 6144 MB de RAM (provisório); VRAM ≤ ~4,5 GB à parte | `performance.memory_ceiling_mb` in project.yaml; ADR-016 §8 |
| Reserva de CPU | 2,4 ms (GC, picos, Editor) | architecture.md |

### Approved Libraries / Addons
- Nenhuma biblioteca de terceiros aprovada — `technical-preferences.md` não lista nenhuma.
- Pacotes Unity adotados pelos ADRs (não são terceiros): Input System (núcleo no 6.7) — ADR-003; Addressables — ADR-004 (versão compatível com 6000.7.1f1 a verificar); Visual Effect Graph — ADR-006; URP 17.7 — ADR-016; `com.unity.test-framework` 1.9.0 e `com.unity.test-framework.performance` 6.7.0, fixados como `builtin` — ADR-007.
- Rejeitados pelos ADRs: Animancer (ADR-002), VContainer/Zenject (ADR-003), Cinemachine no MVP (ADR-005), FMOD/Wwise (ADR-006), `com.unity.localization` sem emenda (ADR-013).

### Forbidden APIs (Unity 6000.7.1f1)
These APIs are deprecated, removed or forbidden for Unity 6.7 in this project:
- `Input.GetKey`, `Input.GetKeyDown`, `Input.GetMouseButton`, `Input.GetAxis`, `Input.mousePosition` — Input Manager legado; usar o Input System pelo buffer de bordas do Input (1), não `wasPressedThisFrame` (ADR-003)
- `Canvas` (UGUI), componentes `Text`/`Image` de UGUI — UI de jogo é UI Toolkit (ADR-013)
- `CommandBuffer.DrawMesh()`, `OnPreRender()`/`OnPostRender()`, `Camera.SetReplacementShader()` — usar passes em Render Graph (ADR-016)
- `Physics.RaycastAll()` e qualquer consulta que aloca — usar NonAlloc (ADR-010)
- `Rigidbody.velocity` — e todo `Rigidbody` no MVP (ADR-010)
- `Resources.Load()` — conteúdo pelo catálogo e Addressables (ADR-004, ADR-007)
- Componente legado `Animation` / `Animation.Play()` — **e também** `Animator.Play` para gameplay (ADR-002; a substituição sugerida pela referência da engine não vale aqui)
- `WWW`, `Application.LoadLevel()` — usar `UnityWebRequest`, `SceneManager.LoadSceneAsync`
- `PlayerSettings.gpuSkinning` — usar `PlayerSettings.meshDeformation`
- Oclusão pré-calculada (baked occlusion culling) — depreciada no 6.7 (ADR-016)
- Enlighten Realtime GI — depreciado no 6.7; o projeto usa APV (ADR-016)
- Removidos no 6.7 (erro de compilação): Playables Delay (`SetDelay`/`GetDelay`/`IsDelayed`, `OnBehaviourDelay`, `PlayState.Delayed`) — ADR-002; `AudioClip.isReadyToPlay` (usar `loadState`), `AudioSettings.SetDSPBufferSize` (usar `GetConfiguration`/`Reset`) — ADR-006
- Source: `docs/engine-reference/unity/deprecated-apis.md`, `docs/engine-reference/unity/breaking-changes.md` (§ 6.6 → 6.7)

### Cross-Cutting Constraints

**Tempo e estado (ADR-003)**
- Todo sistema com tempo de jogo roda dentro de `ISimulationStep.Step` ou lê `IGameClock.GameTime`; nunca `Time.deltaTime`, `Time.time`, `FixedUpdate` ou `WaitForSeconds` para lógica de jogo — source: ADR-003
- Nunca alterar `Time.timeScale`/`Time.fixedDeltaTime` [engine_timescale_write] — source: ADR-003
- Nunca guardar estado de jogo em campo `static`; o inevitável é zerado em `SubsystemRegistration` (Play Mode sem recarga de domínio desde o 6.6) [static_game_state] — source: ADR-003, ADR-013 (estado de UI)
- Serviços são C# puro injetado por construtor, testáveis em EditMode; MonoBehaviours são adaptadores finos — source: ADR-003, coding-standards
- Simulação separada da apresentação: a simulação nunca lê o filho visual, ossos renderizados ou partículas; a apresentação só lê e pede — source: architecture.md (princípio 2), ADR-003, ADR-005, ADR-016
- Atores separam raiz de simulação e filho visual; `IInterpolated` escreve só no filho visual — source: ADR-003

**Estrutura de código, assemblies e testes (ADR-007)**
- Todo código de jogo fica num asmdef `Realm.*` sob `Assets/Game/`; nenhum `.cs` em `Assembly-CSharp` [code_in_assembly_csharp] — source: ADR-007
- Todo asmdef de runtime tem `autoReferenced: false`, referências por nome e uma linha em `tools/ci/assembly-matrix.json`; uma referência nova precisa existir antes na coluna "Depende de" ou na tabela de inversões da arquitetura-mestre — source: ADR-007 §7
- Dependências só para baixo entre camadas (Presentation → Feature → Core → Foundation → `Realm.Shared`) — source: architecture.md, ADR-007
- Um asmdef de runtime nunca referencia `*.DevTools`, `*.Editor`, `*.Authoring` de outro módulo ou `Realm.Tests.*` [runtime_references_devtools_assembly] — source: ADR-007
- Os módulos 5, 13, 15, 16 e 58 (e o registro de atores) mantêm `noEngineReferences: true` e só referenciam assemblies sem engine; contrato consumido por módulo sem engine mora em `Realm.Foundation.Abstractions` ou no próprio módulo — source: ADR-007 §3, ADR-009
- `Realm.Shared`, `Realm.Foundation.Abstractions`, `Realm.Foundation.Events` e `Realm.Foundation.Actors` têm `noEngineReferences: true`; Abstractions contém só interfaces, structs, enums e atributos, sem tipo da engine (`Vector3`, `Quaternion`, `Transform`, `MonoBehaviour` e afins) — source: ADR-007 §3 (matriz de assemblies)
- Contratos em módulos separados `*.Contracts` não são usados no MVP (Abstractions único; dividir se passar de ~30 tipos) — source: ADR-007 (Alternative 4)
- Um assembly por módulo, não por camada — source: ADR-007 (Alternative 1)
- Código de desenvolvimento nunca em `#if` dentro de módulo de runtime (exceção: descoberta de `DevInstaller` no `GameRoot`); `*.DevTools` com `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]`, lendo só por `I<Módulo>DevView` e escrevendo só por canais públicos; nada de `IDebugViewRegistry` no runtime — source: ADR-007 §5 (Alternatives 2 e 3)
- Todo `IServiceInstaller` e `IDevInstaller` tem construtor sem parâmetros, é preservado (`[Preserve]` ou `link.xml` com um `<assembly>` por nome completo, sem curinga) e só registra fábricas — source: ADR-007 (emenda do spike)
- Nunca usar `Resources.Load`, `FindObjectOfType`/`FindFirstObjectByType` ou campos estáticos mutáveis para ligar módulos [static_service_lookup] — source: ADR-007
- Testes ficam sob `Assets/Tests/` (`EditMode`, `PlayMode`); testes de combate usam relógio falso e passo manual, sem `Time`, `WaitForSeconds` ou cena — source: ADR-007 §6
- Zero alocação no passo e no HUD verificada com `Is.Not.AllocatingGCMemory()` (ou `Measure.Method(...).GC()`), com aquecimento; nunca `GC.GetAllocatedBytesForCurrentThread()` — source: ADR-008

**Conteúdo e dados**
- Todo número de design vive numa definição do catálogo, com validação que bloqueia o build — source: architecture.md (princípio 4), ADR-004
- APIs pós-corte entram marcadas e com verificação no primeiro sprint; consultar `docs/engine-reference/unity/` antes de usar qualquer API — source: architecture.md (princípio 5)

---

## Emenda 2026-12-26 (lote pós-stories)

Regras acima marcadas "lote pós-stories" vêm de `docs/architecture/td-decisoes-2026-12-25-pos-stories.md` e das emendas de 2026-12-25 nos ADRs 001, 002, 003, 005, 006, 007, 008, 009, 010 e 013. Também valem, sem regra própria: `Realm.Foundation.Abstractions` não é dividido (pastas por domínio, namespace único; ADR-007 §2); `ElementKey`, `PrimaryStats`, `FactionId`, `ActionFinished` e `ActionId.None` moram em `Realm.Shared`; `IModifierWriter.Add` que substitui tupla existente devolve `true` com a lista cheia (ADR-008). Stories escritas com `Manifest Version` 2026-12-25 que citam esses contratos precisam de ajuste de texto (lista no documento de decisões).

## Notas da geração (2026-12-25)

- **Revisão técnica (TD-MANIFEST): APPROVE** em 2026-12-25 — ver a seção "Revisão TD-MANIFEST (2026-12-25)" abaixo.
- **Entradas da referência da engine deixadas de fora** (não se aplicam a um jogo de PC com URP, sem Entities): DOTS/Entities (`ComponentSystem`, `ComponentDataFromEntity<T>`, write groups, `PlaybackPolicy`), WebGL 1.0, Oculus XR Plugin, Netcode, itens de Android/iOS/XR. **Sem resolução:** `ProcessorInstance.CreationParameters` e `HierarchySearchProvider` (não está claro se o projeto os usa).
- **Melhores práticas da referência não copiadas:** "Async/Await for Asset Loading" (o ADR-004 decide catálogo síncrono e assets pesados sob demanda pelo dono) e as seções de DOTS/Burst/Netcode (fora do escopo dos ADRs).
- **Débito previsto:** se o Addressables falhar no 6.7, o ADR-004 (Risks) admite referência direta só em assets do MVP, com débito registrado; a regra "`AssetReferenceT<T>` sempre" continua valendo até lá.

---

## Revisão TD-MANIFEST (2026-12-25)

**Veredito: APPROVE** (technical-director, com as duas correções abaixo já aplicadas; a versão do manifesto continua 2026-12-25, porque nenhuma regra mudou de sentido em relação aos ADRs).

**Conferência mecânica**
- Padrões proibidos: o registro (`docs/registry/architecture.yaml`) tem **48** entradas em `forbidden_patterns`, todas `active`; as 48 aparecem no manifesto pelo ID, e em cada uma a linha cita o mesmo ADR que o registro. Nenhuma faltando.
- ADRs: os 13 Accepted (001–010, 013, 015, 016) são citados. Nenhuma regra cita ADR Proposed ou inexistente; a única menção a ADR-011 é o orçamento de IA, marcado como estimativa com fonte na `architecture.md`.

**Amostragem contra o texto dos ADRs (conferidas, corretas):** raiz de simulação só na etapa 3 (ADR-010 C10/C14), sem `MaterialPropertyBlock` no mundo (ADR-016), `PanelSettings` serializado (ADR-013), UI escreve só pelos contratos do §4 (ADR-013), vibração só pelo `RumbleService` (ADR-015), Render Graph obrigatório (ADR-016), Input × Câmera sem referência (ADR-007 §7, ADR-005 C3), `link.xml` por nome completo (ADR-007, emenda do spike), `SetApplyFootIK(false)` (ADR-002, emenda do spike), orçamento de locomoção 0,5 ms por passo (ADR-010 §Performance), alocação zero com `Is.Not.AllocatingGCMemory()` (ADR-008).

**Correções aplicadas**
1. Câmera (Core): a regra dizia "leitores do passo usam o `ICameraState`", o que contradiz a emenda C12 do ADR-005 (na simulação, só o Input lê, na etapa 1). Reescrita.
2. Cross-Cutting: faltava a regra de que o próprio `Realm.Foundation.Abstractions` (e Shared, Events, Actors) é `noEngineReferences: true` e só tem interfaces, structs e atributos (ADR-007 §3). Acrescentada.

**Pendente (não bloqueia):** `ProcessorInstance.CreationParameters` e `HierarchySearchProvider` seguem sem resolução (ver notas da geração); orçamento de IA depende do ADR-011.
