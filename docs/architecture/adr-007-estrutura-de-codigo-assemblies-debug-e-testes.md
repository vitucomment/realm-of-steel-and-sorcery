# ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes

## Status
Accepted

## Date
2026-12-24

## Last Verified
2026-12-25 (lote pós-stories). Verificação anterior: 2026-12-24

## Decision Makers
Igris (Claude Code), por delegação de Victor (modo autônomo, 2026-12-24). Revisão: unity-specialist e technical-director (TD-ADR).

Vereditos: unity-specialist APROVADO COM NOTAS (7 problemas e 6 riscos, todos aplicados nesta versão). TD-ADR CONCERNS (10 itens, todos aplicados; o item 1 era bloqueante e virou o assembly `Realm.Foundation.Abstractions` e o padrão Authoring).

## Summary
A arquitetura-mestre proíbe setas de dependência para cima e exige que as ferramentas de debug (56) não existam no build final, mas nada no projeto impõe isso. Esta decisão cria um assembly por módulo com referências explícitas, conferidas por script contra uma matriz. Os contratos ficam num assembly sem engine, e os dados de autoria em assemblies `*.Authoring`. As ferramentas de desenvolvimento vão para assemblies `*.DevTools`, restritos ao Editor e aos builds de desenvolvimento. Os testes ficam em assemblies por camada dentro de `Assets/Tests/`.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS) |
| **Domain** | Core (scripting e build) |
| **Layer** | Foundation |
| **Knowledge Risk** | MEDIUM. Assembly definitions e Test Framework existem desde antes do corte. O comportamento no 6.7 não foi reverificado: Test Framework 1.9.0, pacotes de teste `builtin`, nome do assembly do Input System como pacote do núcleo. |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`, `current-best-practices.md` (Testing, Command Line — Tests, Debugging), `breaking-changes.md` (6.6 → 6.7: nada sobre asmdef, scripting, IL2CPP ou testes), `realm-of-steel-and-sorcery/Packages/packages-lock.json`, `ProjectSettings/EditorSettings.asset` (domain reload já desligado: `m_EnterPlayModeOptions: 1`), `ProjectSettings/ProjectSettings.asset` (backend só definido para Android; stripping não definido), `project.yaml` |
| **Post-Cutoff APIs Used** | Nenhuma API nova. Comportamento dependente de versão: `com.unity.test-framework` 1.9.0 e `com.unity.test-framework.performance` 6.7.0, ambos `builtin` e hoje puxados só por `com.unity.collections` 6.7.0. |
| **Verification Required** | (1) `defineConstraints: ["UNITY_EDITOR \|\| DEVELOPMENT_BUILD"]` exclui os `*.DevTools` de um build final e os inclui num de desenvolvimento. (2) Cada módulo com `noEngineReferences: true` compila com todas as referências da sua linha na matriz. (3) `-runTests -testPlatform EditMode` acha os testes de `Assets/Tests/EditMode/` com `testcasecount > 0`. (4) Build IL2CPP e build Mono, ambos com stripping Medium, instanciam todos os `IServiceInstaller` e `IDevInstaller`. (5) Os pacotes de teste fixados no `manifest.json` mantêm a versão `builtin`. (6) Nome exato do assembly do Input System no 6.7, para a lista de pacotes permitidos. (7) Custo da descoberta de `DevInstaller` no Editor com o filtro por nome. |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-003 (composição pelo `GameRoot` e `SceneContext`, sem estático, sem domain reload). ADR-004 (definições como ScriptableObject e validação no Editor). Ambos Proposed. |
| **Amends** | **ADR-003**: a composição deixa de ser uma lista de construtores em C# no `GameRoot` e passa a usar instaladores por módulo listados por tipo no `BootstrapConfig`, com fábricas preguiçosas. O Debug (56) sai dessa lista e é descoberto só em desenvolvimento. O texto e o diagrama do ADR-003 são atualizados junto. **ADR-004**: definições lidas por módulos sem engine são ScriptableObjects num assembly `*.Authoring`, que embrulham um tipo de dados simples do módulo. *(Emenda de 2026-12-24, revisão independente C2, C3 e C4.)* **ADR-002**: `IActionCommandSink` entra em Abstractions e `PlayResult` em Shared (C2); `ICombatSkeleton` passa a usar `PoseF`/`QuatF` de Shared (C4); `SetLocomotionIntent` usa `Float2` de Shared (C2). **ADR-005**: `ICameraInputSource` e `ICameraState` (sem `Transform`) entram em Abstractions, e `Realm.Core.Input` e `Realm.Core.Camera` deixam de se referenciar (C3). |
| **Enables** | ADR-008, ADR-009, ADR-010 e o retrofit do ADR-001 (cada interface ganha um assembly dono); `/test-setup`; `/create-control-manifest` |
| **Blocks** | O esqueleto do projeto (primeira story de Foundation) e toda story que crie código em `Assets/Game/` ou testes em `Assets/Tests/` |
| **Ordering Note** | Os primeiros assemblies criados são `Realm.Shared` e `Realm.Foundation.Abstractions`. Nenhum módulo é escrito antes de existirem seu asmdef e sua linha na matriz. ADR-003, ADR-004 e ADR-007 são aceitos juntos. |
| **Amended By** | *(Emenda de 2026-12-25, spike do ADR-016)* Só nota, sem mudança de decisão nem da matriz: o `.asmdef` de quem configura o GPU Resident Drawer por código (Editor ou runtime; `GPUResidentDrawerMode`) precisa referenciar `Unity.RenderPipelines.GPUDriven.Runtime` (ADR-016, Migration Plan, passo 3; `production/qa/evidence/spike-adr016-2026-12-25.md`, achado A5). *(Emenda de 2026-12-25, aceite do ADR-013)* **ADR-013** (UI de runtime): `IUiCommandSource`, `UiGesture` e `InputSchemeKind` entram em Abstractions; asmdefs novos `Realm.Presentation.Ui` (+ `.Editor`), `Realm.Presentation.SystemScreens` e `Realm.Presentation.Menus` entram na matriz; exceção nomeada à proibição de `*.Writing`, só para `Realm.Presentation.Menus` (§2 e §7). *(Emenda de 2026-12-25, estrutura-009)* asmdef `Realm.Tooling.Editor` (template de módulo) entra em §2 e na matriz; `Realm.Tests.EditMode.Foundation` pode referenciá-lo (§6). |

## Context

### Problem Statement
A arquitetura-mestre v1.1 declara:
- quatro camadas;
- uma tabela de inversões (interfaces que pertencem à camada de baixo e que a camada de cima implementa);
- a regra de que nenhuma referência de código aponta para cima.

O GDD 56 exige três coisas: que console, painéis e comandos de trapaça não existam no build final; que uma referência acidental ao debug faça o build falhar, em vez de embutir o debug; e que cada painel leia o sistema por uma interface de leitura publicada pelo próprio sistema. O padrão de codificação exige ainda que todo método público seja testável por injeção.

Sem assemblies, o Unity compila tudo em `Assembly-CSharp`. Ali, qualquer classe enxerga qualquer outra, a regra das camadas vira convenção e cada mudança recompila o projeto inteiro. A decisão precisa vir agora, porque o primeiro arquivo C# já nasce dentro de um assembly, e mover código depois custa `.meta`, namespaces e referências de cena.

### Constraints
- O Unity compila só `Assets/` e `Packages/`. O código fica em `realm-of-steel-and-sorcery/Assets` e os testes em `realm-of-steel-and-sorcery/Assets/Tests` (`project.yaml`).
- Sem singletons estáticos. O domain reload já está desligado neste projeto (`EditorSettings.asset`), conforme o ADR-003.
- Uma pessoa mais agentes de IA. A estrutura precisa ser mecânica, verificável por script e barata de seguir.
- O custo do debug desligado não pode passar de 0,01 ms por quadro (GDD 56, F2).
- Backend do build final (Mono ou IL2CPP) e nível de stripping ainda não decididos. A estrutura precisa funcionar nos dois.

### Requirements
- Toda dependência de código entre módulos é declarada e confere com a coluna "Depende de" da arquitetura-mestre.
- O build final não contém as ferramentas de debug (TR-debug-001).
- Os painéis leem por uma interface de leitura do próprio sistema, sem custo quando desligados (TR-debug-004).
- Os módulos de lógica rodam em testes de Edit Mode sem cena.
- O CI acha todos os testes e detecta referências proibidas.

## Decision

### 1. Um assembly por módulo, com referências explícitas
Cada sistema do mapa de camadas vira uma pasta `Assets/Game/<Camada>/<Módulo>/`, com o asmdef `Realm.<Camada>.<Módulo>` e o namespace de mesmo nome. Todo asmdef de runtime tem `autoReferenced: false`. A flag funciona como trava contra script solto em `Assembly-CSharp`; a regra das camadas vem da matriz. Cada referência segue a coluna **Depende de** da arquitetura-mestre, nunca a de quem chama.

**Por que por módulo e não por camada:**
- `internal` passa a significar "só o módulo", o que impõe "só o dono escreve" também dentro de uma camada.
- A matriz fica exata e pode ser conferida por script.
- A recompilação incremental atinge só o módulo alterado e seus dependentes.

**Nível de compatibilidade de API: .NET Standard 2.1** (Player Settings), para todos os assemblies: garante `Span<T>`, `MathF` e `MidpointRounding` nos módulos sem engine. APIs só do .NET 5+ (por exemplo `MemoryExtensions.Sort` sobre `Span`) não existem e não devem ser usadas.

O custo são cerca de 40 asmdefs, contando Authoring, Editor e DevTools. Cada um é um JSON curto, gerado por um template do Editor que grava as referências **por nome** ("Use GUIDs" desligado).

### 2. Assemblies comuns e padrões
| Assembly | Camada | Conteúdo | Regras |
|---|---|---|---|
| `Realm.Shared` | Base | Tipos de valor e IDs usados por todos: `ActorId`, `DefHandle`, `ActionId`, `FrameEvent`, `SpeedSourceId`, `SourceId` (fonte de modificador e de escrita, ADR-008), chaves de atributo e de recurso; `Float3`, `CapsuleShape` e `PhysicsLayers` (emenda do ADR-010); `Float2`, `QuatF` (quaternion como 4 floats), `PoseF` (`Float3 Position` + `QuatF Rotation`) e `PlayResult` (emenda de 2026-12-24, revisão independente C2 e C4) | `noEngineReferences: true`. Só structs, enums e funções matemáticas próprias (os módulos puros não têm `Mathf` nem `Vector3`). |
| `Realm.Foundation.Abstractions` | Foundation | **Todo contrato que um módulo sem engine consome:** `IServiceInstaller`, `IServiceRegistry`, `IServiceResolver`, `ISimulationStep`, `IStepEventSink<T>`/`IStepEventSource<T>`, `IGameOutcomeSink`, `IActionClock` (só leitura), a fonte de soltura de guarda, `IDataCatalog<T>`, `IDiagnosticSink`, `SubscriptionToken`, `IDevInstaller`, `DevInstallerAttribute`; com o ADR-009: `IActorRegistry`, `IActorLifecycleParticipant`, `ISpawnResultSink`, `SpawnRequest`/`SpawnTicket`/`ActorKind`, `IActionArbiter` (leitura), `IPresentationQueue`; com a emenda de 2026-12-24 (revisão independente C2 e C3): `IActionCommandSink` (ordens do 5 ao 4, por `ActorId`), `ICameraInputSource` (entrada de quadro da câmera, implementada pelo Input) e `ICameraState`/`LockTarget` (estado publicado pela câmera, sem `Transform`); com a emenda de 2026-12-25 (revisão independente C11 e C13): `Anchor` (com `Float3`), `SignalType` e `ContinuousId` da `IPresentationQueue`, e `CombatState`, `WindowKind`, `ActionRequest`, `ActionCategory` e `RequestSource` da assinatura do `IActionArbiter`; *(Emenda de 2026-12-25, aceite do ADR-013)* com o ADR-013: `IUiCommandSource` (gestos de interface que não são navegação, esquema ativo e rótulo de tecla copiado em `Span<char>`, implementado pelo Input), `UiGesture` e `InputSchemeKind`. Abstractions já passou dos cerca de 30 tipos em que este ADR prevê a divisão em `*.Contracts` (Alternative 4); a divisão fica para a próxima revisão de arquitetura | `noEngineReferences: true`. Só interfaces, structs, enums e atributos. *(Emenda de 2026-12-25, QL-STORY-READY do épico `estrutura`: a tabela já listava enums, como `ActorKind`, `SignalType` e `UiGesture`; a regra passa a nomeá-los.)* |
| `Realm.Foundation.Events` | Foundation | `StepEventChannel<T>` (buffer duplo, fusão por chave, diagnóstico), flush da subetapa 6b (ADR-008) | `noEngineReferences: true`. Referencia só Shared e Abstractions. |
| `Realm.Foundation.Actors` | Foundation | Registro de atores (ADR-009): slots, gerações, filas de nascimento e liberação | `noEngineReferences: true`. Referencia só Shared e Abstractions. O `ArenaSpawner` (com engine) fica no Bootstrap. |
| `Realm.Foundation.Bootstrap` (59) | Foundation | `GameRoot`, `SceneContext`, estados, relógios, laço, `GameTimeBridge`, implementações de canais | Implementa os contratos de Abstractions. Nunca referencia um módulo acima. |
| `Realm.Foundation.Catalog` (6), `Realm.Foundation.Animation` (4) | Foundation | Conforme ADR-004 e ADR-002. O `ActionPlayer` implementa `IActionClock` de Abstractions e, pelo serviço que encaminha por `ActorId`, `IActionCommandSink` (emenda C2). `IActionPlayer` continua neste assembly, por ator, consumido só por módulos com engine. | Referenciam Shared, Abstractions e, onde a matriz manda, Bootstrap. |
| *(Emenda de 2026-12-25, aceite do ADR-013)* `Realm.Presentation.Ui` | Presentation | Base de UI do ADR-013: `IUiFrameDriver` (etapa 7 do `LateUpdate`), `UiFrame`, `IUiSystemRequests`, `IUiScreen`/`IUiScreenStack`, `FocusController`, `ITextLocalizer`/`TextHandle`, `UiScaleService` | Com engine (UI Toolkit e localização embutida, `Unity.Localization`). Referencia Shared, Abstractions, Bootstrap (só `IGameClock`/`IGameState`, recebidos apenas pelo `IUiFrameDriver`) e Catálogo. Nunca `Unity.InputSystem`. `.Editor`: `IPreprocessBuildWithReport` que recusa `UIDocument` sem painel ou com `m_PanelSettings: {fileID: 0}`, cena com `EventSystem` e tabela sem marca de pré-carga. |
| *(Emenda de 2026-12-25, aceite do ADR-013)* `Realm.Presentation.Hud` (50), `Realm.Presentation.SystemScreens` (59), `Realm.Presentation.Menus` (35 no MVP; 51 e 53 no VS) | Presentation | HUD, telas de sistema e telas de menu (ADR-013) | Referenciam `Realm.Presentation.Ui`, Shared, Abstractions e os assemblies de leitura dos módulos que exibem. Nenhum referencia `*.Writing` nem `*.DevTools`, **exceto** a exceção nomeada: `Realm.Presentation.Menus`, e só ele, pode referenciar o assembly exato que contém `IInventorySeenMarker` (o 35 decide se é o principal ou um `Realm.Feature.Inventory.Writing` só com esse contrato) e o que o ADR-012 declarar para o pedido de equipar; nenhum desses assemblies pode trazer escrita de atributos, recursos ou itens. O HUD não recebe contrato de escrita. |
| `Realm.<Camada>.<Módulo>.Authoring` | Mesma do módulo | ScriptableObjects das definições do módulo (ADR-004). Cada um embrulha um tipo de dados simples, `[Serializable]`, declarado no módulo. Também guarda o adaptador que registra esses dados no catálogo para `IDataCatalog<T>`. | Com engine. Referencia o módulo e o Catálogo. O módulo nunca referencia o próprio Authoring. |
| `Realm.<Camada>.<Módulo>.Editor` | Editor | Validadores, inspetores, a ferramenta de pré-assar trilhas, `IPreprocessBuildWithReport` | `includePlatforms: ["Editor"]`. Nunca é referenciado por runtime. |
| *(Emenda de 2026-12-25, estrutura-009)* `Realm.Tooling.Editor` | Editor | Ferramentas de autoria do projeto sem módulo dono; hoje o template de módulo (menu `Realm > Novo módulo...`) que grava o asmdef por nome | `includePlatforms: ["Editor"]`, sem referências `Realm.*`. Só `Realm.Tests.EditMode.Foundation` pode referenciá-lo, para testar o template. Dentro de qualquer namespace `Realm.*.Editor`, o nome `Editor` passa a ser o namespace: escreva `UnityEditor.Editor` por extenso. |

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`.
- (1) **Abstractions não é dividido agora.** Fica um assembly, com pastas por domínio (`Composition/`, `Simulation/`, `Actors/`, `Combat/`, `Locomotion/`, `Camera/`, `Presentation/`, `Ui/`, `Diagnostics/`, `DevTools/`) e namespace único `Realm.Foundation.Abstractions`. Gatilho novo da divisão (substitui "~30 tipos" da Alternative 4): recompilação incremental depois de mudar Abstractions > 15 s acima da linha de base, ou mais de 100 tipos. Dividir = mover pastas para asmdefs de domínio, sem mudar namespace.
- Entram em **Realm.Shared**: `ElementKey` (2), `PrimaryStats` (3), `ActionId.None` (9), `ActionFinished` (7), `EventId`, `FactionId` (22).
- Entram em **Abstractions**: `IActionClockProvider` (5), `IFrameEventSink` (6), `IActionFinishedSink` (7), `IDiagnosticTap`, `IDevScope` (13), `IArenaLimits` (15), `ILateFrameParticipant`/`LateStage` (18), `MoveIntent`/`IMoveIntentSink`, `InputStepSnapshot`/`IInputSnapshotReader` (19 + 29), `IFactionQuery` (22), `ActionPhase` (23), `IEngagementSource`, `CameraOrbitInput` (26, 27).
- (4) `ActionDefinition` (`acao`) mora em `Realm.Core.FrameData.Authoring`, compondo DTOs do 4 e do 5; `Realm.Core.FrameData.Editor` referencia `Realm.Foundation.Animation.Editor`.
- (15) `ArenaDefinition` (`arena`) em `Realm.Foundation.Bootstrap.Authoring`; DTO `ArenaData` em `Realm.Foundation.Bootstrap`.

**Padrão Authoring.** Um módulo sem engine nunca vê um `ScriptableObject`. Ele lê os próprios dados por `IDataCatalog<T>.TryGet(DefHandle, out T)`, em que `T` é o tipo simples que ele mesmo declara. O catálogo (ADR-004) continua sendo um ScriptableObject por definição, com o mesmo manifesto, validação e IDs textuais. Só muda o lugar onde a classe ScriptableObject é declarada.

### 3. Módulos de lógica pura sem engine
`Realm.Core.FrameData` (5), `Realm.Core.Damage` (15), `Realm.Core.Attributes` (58), `Realm.Feature.Defense` (13) e `Realm.Feature.Posture` (16) têm `noEngineReferences: true`. Eles referenciam só `Realm.Shared`, `Realm.Foundation.Abstractions` e outros módulos sem engine. Com isso, o compilador garante que a lógica de combate não lê `Transform`, física nem o tempo da engine, e os testes rodam sem cena.

Se um desses módulos precisar de algo que hoje está num assembly com engine, a resposta é mover o contrato para Abstractions, ou o tipo para Shared. Tirar o `noEngineReferences` exige emenda a este ADR.

*(Emenda de 2026-12-24, revisão independente C2.)* Primeiro caso aplicado dessa regra: o Frame data (5) ordena ações ao 4 pela `IActionCommandSink` de Abstractions (`PlayResult PlayAction(ActorId, ActionId, bool isCancel)`, com `PlayResult` em Shared), e não pela `IActionPlayer` de `Realm.Foundation.Animation`, que tem engine.

### 4. Composição: instaladores e fábricas preguiçosas
- Cada módulo de runtime tem um `<Módulo>Installer : IServiceInstaller`. No `Install`, ele só **registra fábricas**: `registry.Register<IAttributeReader>(r => new AttributeService(r.Resolve<IDataCatalog<ArchetypeData>>(), ...))`.
- O `BootstrapConfig` guarda os instaladores em ordem, como `SerializableType`, um tipo próprio que guarda o nome qualificado do tipo e é validado no Editor. O `GameRoot` cria cada instalador pelo tipo, roda todos os `Install` e só então resolve os serviços.
  - A resolução é preguiçosa e única por contexto.
  - Um ciclo de dependências é erro, com a cadeia no diagnóstico.
  - A ordem do `BootstrapConfig` só decide a ordem dos `Install` e dos `ISimulationStep`, nunca a das construções.
- A validação do Editor (ADR-004) recusa o build se um instalador listado não existir, não implementar `IServiceInstaller` ou não tiver construtor sem parâmetros.
- **Stripping.**
  - Todo instalador tem `[UnityEngine.Scripting.Preserve]` na classe e no construtor, quando o assembly tem engine.
  - Um `link.xml` em `Assets/Game/` preserva os tipos `Realm.*.*Installer` de todos os assemblies. Isso cobre os módulos sem engine, que não enxergam `PreserveAttribute`.
    *(Emenda de 2026-12-25, spike de verificação, item 4.)* O curinga no **nome do assembly** (`<assembly fullname="Realm.*">`) não casa com nada no linker do 6.7: com stripping Medium, o `Realm.Core.Attributes` saiu do player e nenhum instalador foi criado. Por isso o `link.xml` lista **cada assembly `Realm.*` pelo nome completo**, e dentro de cada um preserva `<type fullname="Realm.*Installer" preserve="all"/>` (o curinga em `type` funciona). A validação do Editor (ADR-004) compara essa lista com os asmdefs `Realm.*` do projeto e recusa o build se faltar algum. Evidência: `production/qa/evidence/spike-adrs-2026-12-25.md`, builds r2 e r3 em Mono e IL2CPP.
  - Os assemblies `*.DevTools` têm `[assembly: UnityEngine.Scripting.AlwaysLinkAssembly]`, porque nada os referencia.

### 5. Ferramentas de desenvolvimento (`*.DevTools`)
- **Nome.** O sufixo é `.DevTools`, no asmdef e no namespace. Um namespace `*.Debug` sombrearia `UnityEngine.Debug` e quebraria `Debug.Log` em todo código `Realm.*`. É uma regra da linguagem C#, por isso nenhum namespace `Realm` termina em `Debug`.
- **Assemblies.**
  - `Realm.Foundation.DevTools` (56, núcleo): console, registro de painéis e comandos, sobreposições e medição de custo.
  - Uma extensão por módulo, `Realm.<Camada>.<Módulo>.DevTools`: painel, gizmos e comandos daquele módulo.
  - Todos têm `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]` (o `||` dentro de uma entrada é suportado).
- **Leitura.**
  - Cada módulo com painel declara uma `internal interface I<Módulo>DevView`, implementada pelo próprio dono, com as leituras que o painel precisa.
  - O módulo concede `[assembly: InternalsVisibleTo("Realm.<Camada>.<Módulo>.DevTools")]`. A extensão usa **só** essa interface, nunca campos internos. É a regra 4 do GDD 56, literal ("interface de leitura que o próprio sistema publica"). Refatorar o interior do módulo não quebra o painel em silêncio.
  - O compilador não impede a extensão de usar outros membros `internal`. A restrição é imposta por revisão de código, e o `/code-review` a verifica.
- **Escrita.**
  - O debug só escreve pelos canais que o GDD 56 lista e que cada dono declara na própria API pública: modificador com fonte `debug` no 58, pausa com motivo `debug` e multiplicador no 59, imortalidade no 15, alvo de seguimento no 2.
  - Os comandos que chamam esses canais existem só nos `*.DevTools`.
- **Entrada no jogo.**
  - Cada `*.DevTools` declara `[assembly: DevInstaller(typeof(X), Order = n)]`. O núcleo `Realm.Foundation.DevTools` usa `Order = 0`; as extensões, `Order ≥ 100`.
  - Só sob `#if UNITY_EDITOR || DEVELOPMENT_BUILD`, depois da composição, o `GameRoot`:
    1. percorre `AppDomain.CurrentDomain.GetAssemblies()`;
    2. filtra pelo nome começando com `Realm.` e terminando com `.DevTools`, antes de ler qualquer atributo;
    3. lê o `DevInstallerAttribute`;
    4. roda os instaladores na ordem `(Order, nome do assembly)`.
  - Não há estado estático, objeto de debug na cena nem `RuntimeInitializeOnLoadMethod`.
  - O `SceneContext` de teste nunca roda essa descoberta.
- **Custo.** Com todos os painéis fechados, o único custo é a leitura do mapa de teclas de debug (GDD 56, regra 10). Os painéis só leem enquanto estão abertos.
- **Como o build final fica limpo** (duas barreiras, nesta ordem):
  1. O `Check-Assemblies.ps1` (item 7) falha se um asmdef de runtime referenciar `*.DevTools`. Essa é a garantia principal.
  2. Um uso de tipo de um `*.DevTools` em código de runtime não compila no build do Player, porque o assembly não existe ali.

  Uma referência declarada e não usada é descartada em silêncio, e o erro nunca aparece no Editor, onde `UNITY_EDITOR` está definido. Por isso, a barreira 2 sozinha não basta.

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`.
- (13) **Diagnósticos.** O `IDiagnosticSink` do Bootstrap é um distribuidor com anel dos últimos 64 e expõe `IDiagnosticTap { void Attach(IDiagnosticSink listener); void Detach(IDiagnosticSink listener); }`. O núcleo DevTools se anexa no próprio `Install`; o anel é reenviado no `Attach`.
- (13) **Escopo de dev.** `IDevInstaller.Install(IServiceResolver)` passa a `Install(IDevScope scope)`, com `IDevScope : IServiceResolver { void Publish<T>(T instance) where T : class; }`. O `GameRoot` cria o escopo sobre o resolvedor selado (`Resolve` procura primeiro o publicado, depois o runtime). O núcleo (Order 0) publica `IDevRegistry`; as extensões o resolvem. Publicar um tipo já registrado no runtime é erro; o escopo fecha depois do último instalador.
- (14) **Sobreposições.** O núcleo desenha com `Graphics.RenderMesh` (malha dinâmica `MeshTopology.Lines`, material unlit próprio com `ZTest Always`) submetido no `LateUpdate`. Proibido `GL.*` em `RenderPipelineManager.endCameraRendering` e qualquer referência a URP em `Realm.Foundation.DevTools`. Verificar: visível no Game view e no player de desenvolvimento; sem modo de compatibilidade do Render Graph; legível sob o grading, fora das cores protegidas do ADR-016; ausente do build final; custo zero desligado.

### 6. Testes
| Assembly | Pasta (asmdef na raiz) | Referências | Configuração |
|---|---|---|---|
| `Realm.Tests.EditMode.<Camada>` (Foundation, Core, Feature, Presentation) | `Assets/Tests/EditMode/<Camada>/`, com subpastas `<Módulo>/` | Os módulos da camada, Shared, Abstractions, `Realm.Tests.Support`, `UnityEngine.TestRunner`, `UnityEditor.TestRunner` | `overrideReferences: true` com `precompiledReferences: ["nunit.framework.dll"]`; `defineConstraints: ["UNITY_INCLUDE_TESTS"]`; `includePlatforms: ["Editor"]` |
| `Realm.Tests.PlayMode` | `Assets/Tests/PlayMode/`, com subpastas `<Sistema>/` | Os módulos necessários, `Realm.Tests.Support`, `UnityEngine.TestRunner`, `Unity.PerformanceTesting` | `overrideReferences: true` com `nunit.framework.dll`; `UNITY_INCLUDE_TESTS` |
| `Realm.Tests.Support` | `Assets/Tests/Support/` | Shared, Abstractions, Bootstrap *(Emenda de 2026-12-25, QL-STORY-READY do épico `estrutura`: a referência a Bootstrap entra na primeira story do épico `bootstrap`, quando o asmdef existir; até lá, Support referencia só Shared e Abstractions)* | `UNITY_INCLUDE_TESTS`. Contém relógio falso, `SceneContext` de teste, fábricas de dados e gravador de `FrameEvent`. |

- A `/test-setup` gera o primeiro asmdef de teste pelo menu do 6.7 (Create > Testing > Tests Assembly Folder) e usa o resultado como modelo, em vez de seguir convenções antigas. A opção legada `optionalUnityReferences: ["TestAssemblies"]` é proibida.
- *(Emenda de 2026-12-25, estrutura-009)* `Realm.Tests.EditMode.Foundation` também referencia `Realm.Tooling.Editor` (só para os testes do template de módulo); a linha está em `tools/ci/assembly-matrix.json`.
- Cada módulo testado declara `[assembly: InternalsVisibleTo("Realm.Tests.EditMode.<Camada>")]` e, quando for o caso, também o de Play Mode.
- Os nomes seguem `.claude/rules/test-standards.md`: classe `[Sistema]Tests`, método `[Cenário]_[Esperado]`.
- **Testes de determinismo** são o tipo principal no combate. Eles montam o `SimulationLoop` (ADR-003) com relógio falso, entradas gravadas em código e passo de 1/60 s, e comparam vida, postura, eventos e próxima ação depois de N passos. O ADR-001 pede 100 repetições com entradas permutadas. A igualdade de bits de `float` entre Mono e IL2CPP **não** é garantida. Os testes garantem reprodutibilidade dentro do mesmo backend, e um teste de fumaça no Player confere o backend escolhido (Risks).
- As medições de custo usam `Unity.PerformanceTesting` em Play Mode, com o limiar declarado no próprio teste.
- A evidência de visual e de UI continua sendo a captura de tela retida em `production/qa/evidence/`.
- A `/test-setup` acrescenta os dois pacotes de teste ao `manifest.json` (verificação 5) e confere que a execução relata `testcasecount > 0`.

### 7. Matriz permitida e verificação no CI
- `tools/ci/assembly-matrix.json` lista, para cada asmdef, as referências internas permitidas (`Realm.*`) e as externas permitidas (pacotes: `Unity.InputSystem` só para `Realm.Core.Input` e seus Authoring/DevTools; URP e VFX Graph só para Presentation; *(Emenda de 2026-12-25, aceite do ADR-013)* UI Toolkit e `Unity.Localization` só para os asmdefs de UI do ADR-013 (`Realm.Presentation.Ui`, `.Hud`, `.SystemScreens`, `.Menus`) e para o 56 se ele usar UI Toolkit; `Unity.PerformanceTesting` só para testes). A matriz sai da coluna "Depende de" e da tabela de inversões da arquitetura-mestre, e é revisada junto com elas.
- `tools/ci/Check-Assemblies.ps1` lê todos os `*.asmdef` sob `Assets/`. Uma referência `GUID:` é resolvida pelo `.meta` do asmdef. O script falha quando:
  1. uma referência interna ou externa está fora da matriz;
  2. um asmdef de runtime referencia `*.DevTools`, `*.Editor` ou `Realm.Tests.*`;
  3. um asmdef `Realm.*` não tem linha na matriz;
  4. um asmdef de runtime tem `autoReferenced: true`;
  5. um nome citado em `InternalsVisibleTo` não corresponde a um asmdef existente;
  6. um dos módulos 5, 13, 15, 16 ou 58 está sem `noEngineReferences: true`, ou referencia um assembly com engine;
  7. existe um `.cs` fora de qualquer asmdef sob `Assets/` (código em `Assembly-CSharp`).
- O script precisa ser visto falhando. O primeiro commit dele planta uma referência proibida, registra a falha e só então a remove.
- **Verificação do build final** (GDD 56, AC 1): procurar os nomes `Realm.Foundation.DevTools` e os comandos de debug.
  - Em Mono, em `<Player>_Data/Managed/`.
  - Em IL2CPP, em `<Player>_Data/il2cpp_data/Metadata/global-metadata.dat` e em `GameAssembly.dll`.
  - A verificação falha se achar qualquer um deles.
- **Código gerado pelo Input System.** A classe C# gerada a partir do `.inputactions` é gravada dentro de `Assets/Game/Core/Input/` (ou o asset é movido para lá), para que caia em `Realm.Core.Input` e não em `Assembly-CSharp`.
- **Input × Câmera** *(emenda de 2026-12-24, revisão independente C3)*. `Realm.Core.Input` e `Realm.Core.Camera` **não se referenciam** em nenhuma direção: a Unity recusa referência circular entre asmdefs. O Input implementa `ICameraInputSource` e lê `ICameraState`; a Câmera implementa `ICameraState` e lê `ICameraInputSource`; os dois contratos moram em Abstractions. A matriz não tem a aresta Input ↔ Camera, e a regra 1 do `Check-Assemblies.ps1` a recusa.

### Architecture Diagram

```
Assets/
├── Game/
│   ├── Shared/                      Realm.Shared                    (sem engine)
│   ├── Foundation/
│   │   ├── Abstractions/            Realm.Foundation.Abstractions   (sem engine; todos os contratos)
│   │   ├── Bootstrap/               Realm.Foundation.Bootstrap      + .Editor
│   │   ├── Catalog/                 Realm.Foundation.Catalog        + .Editor
│   │   ├── Animation/               Realm.Foundation.Animation      + .Editor (trilhas)
│   │   └── DevTools/                Realm.Foundation.DevTools       [UNITY_EDITOR || DEVELOPMENT_BUILD]
│   ├── Core/        FrameData*, Input, Locomotion, Camera, Attributes*, Damage*
│   ├── Feature/     Attack, Defense*, Posture*, Impact, AI, Bosses, Inventory, Equipment, Loot
│   └── Presentation/ Vfx, Audio, Ui, Hud, SystemScreens, Menus   (Ui, SystemScreens e Menus: emenda de 2026-12-25, aceite do ADR-013)
│        cada módulo: Runtime + opcional .Authoring, .Editor, .DevTools      * = sem engine
├── Tests/
│   ├── EditMode/<Camada>/<Módulo>/  Realm.Tests.EditMode.<Camada>
│   ├── PlayMode/<Sistema>/          Realm.Tests.PlayMode
│   └── Support/                     Realm.Tests.Support
└── Game/link.xml                    preserva *Installer, um <assembly> por nome completo (emenda 2026-12-25)

Referências (setas = "depende de"):
  Presentation ─► Feature ─► Core ─► Foundation ─► Abstractions ─► Shared
  módulo sem engine ─► Abstractions, Shared, outros sem engine           (nada mais)
  *.Authoring ─► módulo + Catalog          *.Editor ─► módulo (+ Authoring)
  *.DevTools  ─► módulo (só I<Módulo>DevView) + Realm.Foundation.DevTools
  Tests ─► módulos (InternalsVisibleTo)    nada de runtime aponta para Authoring*, Editor, DevTools ou Tests
  * exceção: Bootstrap e Catalog carregam Authoring por dados, nunca por referência de código
```

### Key Interfaces

```csharp
// Realm.Foundation.Abstractions (sem engine)
/// Registra as fábricas de um módulo. Um por módulo de runtime.
public interface IServiceInstaller {
    /// Chamado uma vez pelo GameRoot, na ordem do BootstrapConfig. Só registra; não resolve.
    void Install(IServiceRegistry registry);
}
public interface IServiceRegistry {
    /// Fábrica preguiçosa, construída uma vez por contexto na primeira resolução.
    void Register<T>(Func<IServiceResolver, T> factory) where T : class;
}
public interface IServiceResolver {
    T Resolve<T>() where T : class;
}

/// Lê os dados simples das definições de um tipo (padrão Authoring).
public interface IDataCatalog<T> {
    bool TryGet(DefHandle handle, out T data);
}

// Emenda de 2026-12-24, revisão independente C2 e C3 (assinaturas completas nos ADRs donos):
public interface IActionCommandSink { PlayResult PlayAction(ActorId actor, ActionId action, bool isCancel); }   // ADR-002; 5 chama, 4 implementa
public interface ICameraInputSource { /* bordas e delta de órbita de quadro, gestos de trava e troca */ }        // ADR-005; 1 implementa, 2 consome
public interface ICameraState { /* Yaw, LockedTarget (ActorId), LockedDistance, LockChanged */ }               // ADR-005; 2 implementa, 1/10/50 leem; 3 e 5 só pelo instantâneo do 1 (emenda de 2026-12-25, revisão independente C12)

// Realm.Shared, emenda C2 e C4 (sem engine):
// Float2 { X, Y }   QuatF { X, Y, Z, W }   PoseF { Float3 Position; QuatF Rotation }   enum PlayResult { Played, IgnoredDead, UnknownAction }

/// Instalador de desenvolvimento; só existe em assemblies *.DevTools.
public interface IDevInstaller {
    /// Chamado depois da composição, na ordem (Order, nome do assembly).
    /// Emenda 2026-12-25 (lote do TD, decisão 13b): recebe IDevScope em vez de IServiceResolver.
    void Install(IDevScope scope);
}
/// Escopo de dev (decisão 13b): resolve primeiro o publicado, depois o runtime selado.
public interface IDevScope : IServiceResolver {
    void Publish<T>(T instance) where T : class;
}
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class DevInstallerAttribute : Attribute {
    public DevInstallerAttribute(Type installerType) { InstallerType = installerType; }
    public Type InstallerType { get; }
    /// 0 para o núcleo Realm.Foundation.DevTools; 100 ou mais para extensões.
    public int Order { get; set; }
}

// Realm.Foundation.DevTools
/// Painel de um módulo. Lê só enquanto aberto, no LateUpdate (fora da simulação).
public interface IDevPanel {
    string Id { get; }
    void Draw(in DevDrawContext ctx);
}
public interface IDevRegistry {
    void AddPanel(IDevPanel panel);
    void AddCommand(string name, string help, DevCommandHandler handler);
}

// Em cada módulo com painel (exemplo)
internal interface IAttributesDevView {
    int CopySheet(ActorId actor, Span<AttributeDevRow> destination);
}
```

### Implementation Guidelines
1. Todo código de jogo **deve** estar num asmdef `Realm.*` sob `Assets/Game/`. Nenhum `.cs` em `Assembly-CSharp`.
2. Todo asmdef de runtime **deve** ter `autoReferenced: false`, referências por nome e uma linha em `tools/ci/assembly-matrix.json`.
3. Uma referência nova entre asmdefs **deve** existir antes na coluna "Depende de" ou na tabela de inversões da arquitetura-mestre.
4. Um asmdef de runtime **nunca deve** referenciar `*.DevTools`, `*.Editor`, `*.Authoring` de outro módulo ou `Realm.Tests.*`.
5. Os módulos 5, 13, 15, 16 e 58 **devem** manter `noEngineReferences: true` e só referenciar assemblies sem engine.
6. Um contrato consumido por um módulo sem engine **deve** morar em `Realm.Foundation.Abstractions` ou no próprio módulo sem engine.
7. Nenhum namespace `Realm.*` **deve** terminar em `Debug`. Ferramentas de desenvolvimento usam `.DevTools`.
8. Código de desenvolvimento **nunca deve** ficar em `#if` dentro de um módulo de runtime. A única exceção é o trecho do `GameRoot` que descobre os `DevInstaller`.
9. Uma extensão `*.DevTools` **deve** ler o módulo só pela `I<Módulo>DevView` e escrever só pelos canais públicos declarados. Isso é imposto por revisão.
10. Todo `IServiceInstaller` e todo `IDevInstaller` **deve** ter construtor sem parâmetros, ser preservado (`[Preserve]` ou `link.xml`) e só registrar fábricas.
11. Testes **devem** ficar sob `Assets/Tests/`. Testes de combate **devem** usar relógio falso e passo manual, sem `Time`, `WaitForSeconds` ou cena.
12. **Nunca** usar `Resources.Load`, `FindObjectOfType`/`FindFirstObjectByType` ou campos estáticos mutáveis para ligar módulos.

## Alternatives Considered

### Alternative 1: Um assembly por camada
- **Description**: Quatro asmdefs de runtime, mais Shared, Editor, debug e Tests.
- **Pros**: Menos arquivos, e "nada aponta para cima" fica garantido pelo compilador.
- **Cons**:
  - `internal` vale para a camada inteira, então um sistema pode escrever o estado de outro da mesma camada.
  - Qualquer mudança recompila a camada toda.
  - A matriz esconde as dependências entre módulos, justamente onde o TD encontrou setas erradas.
- **Rejection Reason**: Não garante a propriedade do estado (princípio 3 da arquitetura). Dividir depois custa mais do que começar dividido.

### Alternative 2: Tudo em `Assembly-CSharp`, com `#if` para o debug e camadas por revisão
- **Description**: O padrão do Unity.
- **Pros**: Nenhuma configuração.
- **Cons**:
  - Nenhuma garantia de compilação.
  - Um `#if` esquecido embute trapaça no build final.
  - Recompilação total a cada mudança.
- **Rejection Reason**: Viola TR-debug-001 por construção e deixa a arquitetura sem quem a imponha.

### Alternative 3: Registro de view models de debug no runtime (`IDebugViewRegistry`)
- **Description**: Cada sistema publica, no runtime, um objeto de leitura que se inscreve num registro de debug da Foundation. Foi a correção proposta no gate TD-ARCHITECTURE.
- **Pros**: Leitura por contrato público, sem `InternalsVisibleTo`.
- **Cons**: Deixa código só de debug no build final, ou espalha `#if` pelos módulos. Também cria uma API pública que só o debug usa.
- **Rejection Reason**: As extensões `*.DevTools` com uma `internal interface I<Módulo>DevView` cumprem a mesma regra sem deixar debug no build final. O TD aceitou a troca no TD-ADR.

### Alternative 4: Contratos de cada módulo em assemblies `*.Contracts` separados
- **Description**: Em vez de um único Abstractions, cada módulo com engine publicaria seus contratos num `Realm.<Camada>.<Módulo>.Contracts` sem engine.
- **Pros**: Cada contrato fica ao lado do dono, e a matriz mostra exatamente quem consome qual contrato.
- **Cons**: Dobra o número de asmdefs nos módulos com engine. A maioria desses contratos tem duas ou três interfaces.
- **Rejection Reason**: No MVP, um Abstractions único é suficiente e mais barato. Se ele passar de cerca de 30 tipos, ou se um contrato mudar com frequência e recompilar todos, ele é dividido em `*.Contracts`.

## Consequences

### Positive
- O compilador e o script do CI garantem a direção das setas e a propriedade do estado.
- Nenhum comando de debug, painel ou console chega ao build final.
- A lógica de combate roda em testes de Edit Mode sem cena, o que viabiliza os 100 cenários permutados do ADR-001.
- A recompilação incremental atinge só o módulo e seus dependentes.
- A composição é por dados, com dependências resolvidas por fábrica e ciclos detectados com diagnóstico.

### Negative
- São cerca de 40 asmdefs, mais a matriz e o `link.xml` para manter em sincronia com a arquitetura.
- Uma dependência nova exige tocar a arquitetura, a matriz e o asmdef. O atrito é intencional.
- Os módulos sem engine precisam de tipos e funções matemáticas próprias, e as definições deles exigem um assembly Authoring.
- **Os canais de escrita do debug existem no build final**, mesmo sem chamador: imortalidade no 15, fonte `debug` no 58, multiplicador e pausa `debug` no 59, alvo de seguimento no 2. O risco é aceito, porque o jogo é single-player para PC e o vetor serve só a modding. A leitura adotada do GDD 56 (linha 24) é "os comandos, painéis e console não existem no build final; os canais do dono podem existir". O game-designer confirma essa leitura antes da aceitação.
- `InternalsVisibleTo` depende do nome do assembly. O script do CI verifica que todo nome citado existe.

## Risks
- **A restrição `||` não funcionar no 6.7.** Mitigação: verificação 1 no spike. O plano B é um símbolo próprio, `REALM_DEV`, definido no perfil de build de desenvolvimento e sempre no Editor (Player Settings > Scripting Define Symbols), usado como restrição única.
- **Stripping removendo instaladores criados por reflexão** (IL2CPP, ou Mono acima de Minimal). Mitigação: `[Preserve]`, `link.xml` para todos os `*Installer` e `AlwaysLinkAssembly` nos `*.DevTools`; verificação 4 em IL2CPP e em Mono, com stripping Medium. *(2026-12-25: a verificação 4 falhou com curinga no nome do assembly e passou com os nomes por extenso. Risco residual: um módulo novo fora da lista, coberto pela validação do Editor.)*
- **Matriz desatualizada.** Mitigação: o script falha para asmdef sem linha. A revisão da arquitetura inclui a matriz.
- **Testes fora de `Assets/`, ou asmdef de teste mal formado, dando falso "Passed".** Mitigação: diretriz 11, verificação 3 e o modelo gerado pelo menu.
- **Reprodutibilidade entre backends.** Mitigação: o determinismo é garantido dentro do mesmo backend. Um teste de fumaça no Player do backend escolhido compara um cenário gravado com o resultado do Editor. Se divergir, o ADR-001 é revisto (aritmética de ponto fixo nas partes críticas).
- **Custo da descoberta no Editor**, que tem centenas de assemblies. Mitigação: filtrar por nome antes de ler atributos (verificação 7).
- **`AppDomain.CurrentDomain.GetAssemblies()` no caminho do Unity para CoreCLR.** A API continua existindo no .NET moderno, e o risco é baixo. Alternativa registrada: um asset de lista de desenvolvimento, validado no Editor.
- **Assembly do Input System renomeado no 6.7.** Mitigação: verificação 6 antes de preencher a lista de pacotes permitidos.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| debug-e-balanceamento.md | Regra 1: todo o código num assembly restrito a build de desenvolvimento e Editor; o build final não contém console, painéis nem comandos (TR-debug-001) | `*.DevTools` com `defineConstraints: ["UNITY_EDITOR \|\| DEVELOPMENT_BUILD"]`; nenhum runtime os referencia |
| debug-e-balanceamento.md | Edge Case: referência ao debug no build final deve falhar, nunca embutir | `Check-Assemblies.ps1` (barreira principal) e erro de compilação no Player (segunda barreira) |
| debug-e-balanceamento.md | Regra 4: cada painel lê por uma interface de leitura publicada pelo próprio sistema (TR-debug-004) | `internal interface I<Módulo>DevView` implementada pelo dono, visível só à extensão |
| debug-e-balanceamento.md | Regra 10 e F2: debug desligado ≤ 0,01 ms; ligado ≤ 2,0 ms | Painéis só leem quando abertos; medição com `Unity.PerformanceTesting` |
| debug-e-balanceamento.md | AC 1: build final sem o assembly de debug (inspeção e busca por símbolos) | Busca em `Managed/` (Mono) ou `global-metadata.dat` e `GameAssembly.dll` (IL2CPP) |
| debug-e-balanceamento.md | Escrita só pelos canais declarados | Diretriz 9; os canais ficam no build final como risco aceito (Consequences) |
| bootstrap-e-estados-de-jogo.md | Raiz de composição, ordem de serviços por dados, injeção sem singleton estático e sem depender de domain reload (TR-bootstrap-001) | Instaladores listados por tipo no `BootstrapConfig`, fábricas preguiçosas, descoberta de desenvolvimento sem estático |
| frame-data-e-arbitragem.md, dano-e-pipeline-de-acerto.md | Resolução determinística no passo fixo (regra 15 do GDD 5; regra 9 do GDD 15) | Módulos sem engine e testes de determinismo com relógio falso |

## Performance Implications
- **CPU**: Nenhum custo no build final. No de desenvolvimento, a descoberta roda uma vez, filtrada por nome, com custo a medir (verificação 7). Painéis fechados custam só a leitura do mapa de teclas.
- **Memory**: Os assemblies de desenvolvimento ficam fora do build final.
- **Load Time**: Cerca de 40 DLLs pequenas em Mono, ou metadados unificados em IL2CPP. Efeito de carga desprezível, a medir no spike. Recompilação incremental mais curta no Editor.
- **Network**: Não se aplica.

## Migration Plan
Ainda não há código de jogo. `Assets/` tem só o modelo do Unity Hub (`Readme.asset`, `TutorialInfo`, uma cena de exemplo), o `InputSystem_Actions.inputactions` e as pastas vazias `Assets/Tests/EditMode` e `Assets/Tests/PlayMode`.
1. Remover `TutorialInfo` e `Readme.asset`, com confirmação de Victor (é apagar arquivos).
2. Mover o `InputSystem_Actions.inputactions` para `Assets/Game/Core/Input/`, pelo Editor, para preservar o `.meta`.
3. Criar Shared, Abstractions, Bootstrap, Catalog e Animation com seus asmdefs, a matriz e o `link.xml`.
4. Na `/test-setup`, criar os asmdefs de teste a partir do modelo do menu e fixar os pacotes de teste.
5. Criar o `Check-Assemblies.ps1`, vê-lo falhar com uma referência plantada e só então ligá-lo ao CI.
6. Atualizar o ADR-003 (composição e diagrama) e o ADR-004 (padrão Authoring) antes da aceitação conjunta.

## Validation Criteria
- O `Check-Assemblies.ps1` falha em cada um dos sete casos plantados e passa sem eles.
- O build final não contém `Realm.Foundation.DevTools` nem os nomes dos comandos (Mono e IL2CPP). O build de desenvolvimento contém e abre o console.
- `-runTests -testPlatform EditMode` relata `testcasecount > 0` e roda os testes de Frame data e Dano sem cena.
- O teste de desempenho do debug confirma ≤ 0,01 ms desligado e ≤ 2,0 ms ligado com 20 atores (GDD 56, F2).
- Os builds IL2CPP e Mono com stripping Medium instanciam todos os instaladores.
- Uma mudança num módulo Feature não recompila os assemblies de Foundation (observado no log do Editor).

## Related
- ADR-001 (lote de acertos; os 100 cenários dependem desta estrutura)
- ADR-002, ADR-005, ADR-006 (cada um ganha assembly dono e `.Editor` onde há ferramenta; `IActionClock` passa para Abstractions)
- ADR-003 (emendado: composição por instaladores, Debug fora da lista do `BootstrapConfig`)
- ADR-004 (emendado: padrão Authoring)
- ADR-008 (usa Abstractions e o assembly `Writing` com referência restrita)
- ADR-013 (emenda: contratos de UI em Abstractions, asmdefs de UI e exceção nomeada de `*.Writing` para `Realm.Presentation.Menus`) *(Emenda de 2026-12-25, aceite do ADR-013)*
- `docs/architecture/architecture.md` v1.1, seções "Module Ownership", "Dependências", "Data Flow §4" e "Required ADRs"
- `design/gdd/debug-e-balanceamento.md`, `design/gdd/bootstrap-e-estados-de-jogo.md`
