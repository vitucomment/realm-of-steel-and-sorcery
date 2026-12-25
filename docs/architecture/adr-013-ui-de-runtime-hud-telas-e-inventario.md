# ADR-013: UI de runtime — HUD, telas de sistema e inventário

## Status
Accepted

## Date
2026-12-25

## Last Verified
2026-12-25 (lote pós-stories). Verificação anterior: 2026-12-25 — contra Unity 6000.7.1f1 (referência local, documentação XML da instalação do editor e pacotes do núcleo do 6.7), os GDDs 50, 35, 59 e 6 aprovados em 71a91c6 com as emendas de 2026-12-24, e as specs de UX `design/ux/hud.md`, `design/ux/inventario.md` e `design/ux/interaction-patterns.md` (Draft de 2026-12-24).

## Decision Makers
Igris (Claude Code), por delegação de Victor em 2026-12-25 (modo autônomo autorizado, sem perguntas; escolhas recomendadas registradas em "Decisões autônomas" no fim). Revisão: unity-specialist e technical-director (gate TD-ADR) feitas pelo próprio autor nos dois papéis: **revisão interna, não independente**. Vereditos: unity-specialist CONCERNS (itens U1–U8, incorporados); TD-ADR CONCERNS (itens T1–T6, incorporados). A revisão independente fica para o `/architecture-review` numa sessão nova.

*(Revisão TD de 2026-12-25)* Duas revisões independentes já foram feitas: a de engine (unity-ui-specialist, CONCERNS, seção "Revisão independente de engine") e a do technical-director (gate TD-ADR, CONCERNS, notas TD-1 a TD-9 aplicadas, seção "Revisão TD independente").

## Summary
HUD de combate (50), telas de sistema do Bootstrap (59: pausa, carregamento, derrota, erro) e a tela de inventário do MVP (35) precisam de uma tecnologia de UI, de um lugar no quadro, de regras de escrita, de orçamento e de localização, e nenhum ADR fixava isso. Decidimos UI Toolkit de runtime em painéis de tela (`ScreenSpaceOverlay`) definidos como assets, um `UIDocument` por bloco, view models próprios alimentados só por eventos de passo (ADR-008) e leituras declaradas, atualizados por apresentadores explícitos numa etapa 7 do `LateUpdate` em tempo real de interface, sem data binding de runtime, sem alocação por quadro no combate, entrada pelas ações de UI do Input System e textos pelo sistema de localização embutido do 6.7.

## Engine Compatibility

| Field | Value |
|-------|-------|
| **Engine** | Unity 6000.7.1f1 (6.7 LTS), URP 17.7.0 |
| **Domain** | UI |
| **Layer** | Presentation |
| **Knowledge Risk** | MEDIUM — UI Toolkit de runtime é estável desde o 6.0 (antes do corte), mas o 6.7 mudou a prioridade de seletores de tema e trouxe gradientes, `z-index` e grid experimental (resumo), e a localização passou a ser sistema embutido do editor (com o pacote `com.unity.localization` 2.0.0 como extensão). A referência local `modules/ui.md` é de 6.3 e não cobre `PanelSettings`, data binding de runtime nem localização |
| **References Consulted** | `docs/engine-reference/unity/VERSION.md`; `modules/ui.md` (6.3); `breaking-changes.md` (6.6 → 6.7: prioridade de tema do UI Toolkit, resumo; UGUI como legado); `deprecated-apis.md` (UGUI, `Text`, `Image`); `current-best-practices.md` (UI Toolkit para runtime; 6.7: Input System e Localization como pacotes do núcleo, resumo). Fora da referência local, como fonte primária da versão instalada (mesmo método do ADR-015): `Editor/Data/Managed/UnityEngine/UnityEngine.UIElementsModule.xml` e `UnityEngine.LocalizationRuntimeModule.xml` (documentação XML da API do 6000.7.1f1); `Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.localization/package.json` e `CHANGELOG.md` (2.0.0) e `com.unity.modules.localizationruntime/package.json` (1.0.0); `com.unity.inputsystem` 6.7.0 `Documentation~/understand-ui-compatibility.md` e `KnownLimitations.md`; `production/qa/evidence/spike-adrs-2026-12-25.md` (ADR-006, item 3) |
| **Post-Cutoff APIs Used** | Confirmadas por nome e assinatura na documentação XML do 6.7 (existência, não comportamento): `TextElement.SetText(int)`, `SetText(ReadOnlySpan<char>)`, `SetText(char[], int, int)` e `SetText(StringBuilder)`, descritas como "sem alocar string gerenciada" (não constam da referência local nem do conhecimento do modelo); módulo embutido `Unity.Localization` (`LocalizationSettings.InitializeAsync`, `PreloadBehavior.PreloadSelectedLocaleAndFallbacks`, `ResourceDatabase.GetLocalizedString(...)` síncrono que devolve `null` sem tabela carregada, `ResourceDatabase.GetTableAsync`, `Locale.FallbackCode`, `SelectedLocaleChanged`, `ReferencedAssetProvider`). Anteriores ao corte, confirmadas por nome no XML do 6.7: `PanelSettings` (`renderMode`, `scaleMode`, `screenMatchMode`, `match`, `referenceResolution`, `sortingOrder`, `themeStyleSheet`), `PanelRenderMode.ScreenSpaceOverlay`, `UIDocument.panelSettings`/`sortingOrder`, `RuntimePanelUtils.CameraTransformWorldToPanel`, `IStyle.display`/`translate`/`scale`, `VisualElement.generateVisualContent`, `Painter2D`, `BaseVerticalCollectionView.virtualizationMethod`/`ScrollToItem`, `NavigationMoveEvent`/`NavigationSubmitEvent`/`NavigationCancelEvent`, `Focusable.Focus`. **Não usadas de propósito:** data binding de runtime (`VisualElement.dataSource`, `DataBinding`), `PanelRenderMode.WorldSpace`, `TabView`, UGUI/`Canvas`, pacote `com.unity.localization` 2.0.0 |
| **Verification Required** | Ver a lista numerada (1)–(14) em "Verification Required (detalhe)" no fim da Decision. Resumo: (1) HUD acima dos glifos do ADR-006 e sem pós-processamento (parte não avaliada do ADR-006, item 3), também com render scale/upscaling, **unverified**; (2) referência de `PanelSettings` serializada no `UIDocument` em build, **unverified** (defeito do spike); (3) zero alocação por quadro no HUD, **unverified**; (4) custo ≤ 0,5 ms, **unverified**; (5) `SetText(int)`/`SetText(ReadOnlySpan<char>)` sem alocação, **unverified**; (6) entrada nativa do UI Toolkit pelas ações de UI do projeto, sem `EventSystem`, com teclado, controle, mouse e remapeamento, **unverified**; (7) localização embutida: pré-carga, consulta síncrona, cadeia de fallback, provedor sem `Resources` nem Addressables, **unverified**; (8)–(14) projeção do marcador, `display: none`, `ListView` virtualizada, atlas de fonte, prioridade de tema do 6.7, arco radial, folga de +30%, todas **unverified**. *(Revisão TD de 2026-12-25)* **Bloqueiam a aceitação** (viáveis no spike, sem o HUD pronto): 1, 2, 6, 7+15, 8 (parte básica) e 9. As demais são validação depois da aceitação, com gatilho de revisão (tabela em "Verification Required (detalhe)") |

## ADR Dependencies

| Field | Value |
|-------|-------|
| **Depends On** | ADR-003 (Accepted): `IGameClock` (`UiTime`, `GameTime`, `IsPaused`, `RequestPause`), `IGameState` (`StateChanged`, `RequestTransition`), mapas de ação por estado, ordem do `LateUpdate`, `SceneContext`. ADR-004 (Accepted): catálogo, `DefHandle`, `IDefinitionValidator<T>`, contrato comum com `chave_nome`. ADR-005 (Accepted): `ICameraState`, `LockOnRegistry`/`ILockOnCandidate` (ponto de trava visual, que só câmera e HUD usam). ADR-006 (Accepted): glifos em `AfterRenderingPostProcessing` sob o HUD; `IPresentationQueue.RequestSound` com `Anchor.Ui` para sons de UI; fontes de UI com `ignoreListenerPause`. ADR-007 (Accepted): um asmdef por módulo, matriz, contratos em `Realm.Foundation.Abstractions`. ADR-008 (Accepted): `IStepEventSink<T>`, flush na 6b ou no `LateUpdate` sem passo, view models na Presentation (TR-hud-002). ADR-001 e ADR-009 (Accepted): canais `HitResolved`, `ActorDied`, `PhaseThresholdReached` e `CombatStateChanged` |
| **Enables** | ADR-012 (Equipamento): fixa o lado da tela que consome o resultado do pedido de equipar. *(Revisão TD de 2026-12-25, TD-6: não há dependência de aceite em nenhuma direção. Este ADR é aceito sem o ADR-012, e a história do "equipar" fica bloqueada até o ADR-012 ser aceito. O ADR-012 **deve** declarar: o contrato do pedido de equipar e desequipar numa interface estreita, que `Realm.Presentation.Menus` referencia sem ganhar escrita de atributos, recursos ou itens; o resultado (aplicado, pendente, descartado com motivo); e o canal "equipamento mudou" entregue na 6b ou no flush sem passo. O ADR-012 não pode depender deste ADR além disso, para o grafo continuar sem ciclo.)* ADR futuro de remapeamento (VS): os rótulos de tecla já saem do Input por contrato. Menus (51), Configurações (53) e Menu principal (55) no VS reaproveitam a infraestrutura `Realm.Presentation.Ui` |
| **Blocks** | Épico do HUD (50); histórias de UI do épico do Bootstrap (59): menu de pausa, carregamento, derrota, erro; história da tela de inventário do épico do Inventário (35); história de localização de nomes do Catálogo (6). Nenhuma história existe ainda em `production/` |
| **Ordering Note** | Ao ser aceito, este ADR **emenda**: o ADR-003 (o `LateUpdate` ganha a etapa 7 "UI", depois do despachante; nada antes dela muda); o ADR-007 (`IUiCommandSource`, `UiGesture` e `InputSchemeKind` entram na lista de Abstractions; novos asmdefs `Realm.Presentation.Ui`, `Realm.Presentation.SystemScreens` e `Realm.Presentation.Menus` entram na matriz). As linhas **Amended By** e o `architecture.md` são atualizados na aceitação, não antes. *(Revisão TD de 2026-12-25, TD-1)* Terceira emenda ao ADR-003, que faltava: o ADR-003 põe as teclas da pausa no mapa `ui`, que ficaria ligado em Jogando, enquanto a navegação nativa do UI Toolkit lê justamente o mapa de UI (§9). Na aceitação, o gesto de pausa e o de abrir o inventário passam para o mapa `sistema` (ligado em Jogando, nunca lido pelo UI Toolkit), e o mapa `ui` fica ligado só quando há tela no topo da pilha. O Input continua gravando essas bordas fora do buffer de gameplay, como o ADR-003 já manda. A história do "equipar" da tela de inventário depende do ADR-012 (resultado do pedido: aplicado, pendente, descartado com motivo); as histórias dos blocos Slots, Chefe, Contexto e estado da postura do HUD dependem de os donos (12, 21, 37, 35, 36, 16) declararem os canais listados na Decision §6 |

## Context

### Problem Statement
Três superfícies de UI do MVP não têm decisão técnica: o HUD de combate (GDD 50: cinco blocos, barras que interpolam em tempo real, marcador preso ao mundo, ≤ 0,5 ms e zero alocação por quadro), as telas de sistema do Bootstrap (GDD 59: pausa, carregamento, derrota, erro, navegáveis por teclado e controle, foco inicial, folga de +30%, em `UiTime`) e a tela de inventário do MVP (GDD 35, regras 8, 10 e 11: abas, foco, selo de novo com `marcar_vistas`, equipar, comparação). O Catálogo (GDD 6) exige que o nome exibido venha de uma tabela de localização por `chave_nome`, fora da definição. A arquitetura-mestre deixa "UI Toolkit ou UGUI no 6.7" como pergunta aberta e o orçamento do HUD sem ADR. Sem esta decisão, cada épico escolheria sozinho onde a UI roda no quadro, como lê a simulação e o que pode escrever, e as specs de UX ficam com 30+ nomes de API "a verificar (ADR-013)".

### Constraints
- **Princípios já fixados** (arquitetura-mestre, princípio 2; ADR-008 §6; ADR-007): a UI só lê view models e eventos do passo e nunca escreve na simulação, exceto por pedidos e operações declarados (ex.: `marcar_vistas` do GDD 35); módulos sem engine usam contratos de `Realm.Foundation.Abstractions`; a UI roda em tempo real e a pausa não a congela; sem alocação por quadro no HUD durante o combate.
- `Time.timeScale` fica sempre em 1 (ADR-003). O relógio da engine é, portanto, tempo real, e só o `GameClock` escala o tempo de jogo.
- `Unity.InputSystem` só pode ser referenciado por `Realm.Core.Input` (ADR-007 §7).
- Nenhum estado em campo `static`; Play Mode sem recarga de domínio (ADR-003).
- Acessibilidade de nível Basic (`design/accessibility-requirements.md`), mais as exceções exigidas pelos GDDs: `escala_ui` 0,8–1,5 com texto nunca abaixo de 100%, contraste ≥ 4,5:1 (texto) e ≥ 3:1 (fronteira das barras), reduzir flashes, nada só por cor.
- PC (Windows), 1280×720 a 2560×1440, 16:9 de referência; teclado e mouse principal, controle Xbox.
- Inventário, Equipamento e Loot ficam fora do primeiro corte jogável (arquitetura-mestre, Viabilidade), mas dentro do MVP.

### Requirements
- TR-hud-001: UI Toolkit de runtime, um documento por bloco, escala de UI, margens de 5%.
- TR-hud-003: ≤ 0,5 ms por quadro; ordem de desenho do overlay em relação ao pós-processamento e aos glifos.
- TR-hud-004: contraste, tamanho de texto, localização de textos.
- TR-bootstrap-006: telas de sistema navegáveis por teclado e controle, foco inicial, +30%, em `UiTime`.
- TR-inventario-004: tela de inventário do MVP alimentada por view model sem alocação.
- TR-catalogo-005: `chave_nome` por definição; textos em tabela de localização fora da definição.
- Complementa TR-hud-002 (ADR-008): view models com eventos, zero alocação por quadro.

## Decision

### 1. Tecnologia: UI Toolkit de runtime em painéis de tela definidos como assets
- Toda UI de jogo (HUD, telas de sistema, inventário e, no VS, menus e configurações) usa **UI Toolkit de runtime**: UXML para estrutura, USS para estilo, um tema `RealmTheme.tss` próprio. UGUI (`Canvas`), IMGUI e TextMeshPro de UGUI ficam fora do runtime de jogo (o Debug 56 decide o próprio, ADR-007).
- **Painéis** (`PanelSettings`), todos `renderMode = ScreenSpaceOverlay`, `scaleMode = ScaleWithScreenSize`, `referenceResolution = 1920×1080`, `screenMatchMode = MatchWidthOrHeight`, `match = 1` (pela altura), mesmo `themeStyleSheet`:

  | Asset | `sortingOrder` | Conteúdo |
  |---|---|---|
  | `PS_Hud` | 0 | Os cinco documentos do HUD (50) e a tela de evento "chefe derrotado" |
  | `PS_Menus` | 100 | Tela de inventário (35) e menu de pausa (59); no VS, Menus (51) e Configurações (53) |
  | `PS_Sistema` | 200 | Carregamento, derrota e erro (59), e o véu do fade de transição de cena |
  | (DevTools, 56) | ≥ 1000 | Se o Debug usar UI Toolkit, acima de tudo; só em Editor/dev |

  Pela altura de referência 1080, o texto autorado a 24 px mede 24 px em 1080p, 32 px em 1440p e 16 px em 720p, exatamente a F2 do GDD 50 na escala 1,0.
- **Assets, nunca montados por script em runtime.** `PanelSettings`, `UIDocument` (em prefabs) e UXML/USS são assets versionados. Nenhum código de runtime cria `PanelSettings` ou atribui `UIDocument.panelSettings`. Ferramenta de Editor que monte prefabs de UI **deve** gravar por `SerializedObject` + `ApplyModifiedProperties` e salvar o asset; uma validação de Editor recusa o build *(Revisão TD de 2026-12-25, TD-4: não pode ser um `IDefinitionValidator<T>`, que no ADR-004 exige `T : Definition` e roda sobre o catálogo; prefabs de UI, cenas com `EventSystem` e marcas de pré-carga das tabelas não são definições. Fica um `IPreprocessBuildWithReport` próprio em `Realm.Presentation.Ui.Editor`, no mesmo padrão do `ContentValidator`, sobre os prefabs listados num `UiManifest` e as cenas do build. O validador de `chave_nome` do §8 continua `IDefinitionValidator`, porque esse valida definições)* se algum `UIDocument` estiver sem `panelSettings` ou apontar para um painel fora da tabela. Motivo: no spike, a referência posta por script de Editor não ficou serializada e o HUD nunca chegou ao painel (`hudPanel=False docPanelSettings=False`, evidência do ADR-006, item 3). *(Emenda de 2026-12-25, spike do ADR-013)* A validação também recusa `m_PanelSettings: {fileID: 0}` (referência nula serializada), e a ferramenta de Editor recarrega o `PanelSettings` por `AssetDatabase.LoadAssetAtPath` **depois** de `EditorSceneManager.NewScene`, que destrói o objeto recém-criado em memória: o `SerializedObject` então grava `fileID: 0` sem erro, e foi assim que saiu a primeira montagem do spike. Nomes serializados no 6.7: `UIDocument.m_PanelSettings`, `UIDocument.sourceAsset` (não `m_SourceAsset`), `PanelSettings.themeUss`. Com a referência gravada pelo asset recarregado, o painel chegou ao player Mono (verificação 2; IL2CPP não avaliado).
- **Um `UIDocument` por bloco** do HUD (Jogador, Slots, Alvo, Chefe, Contexto), todos em `PS_Hud`, ordenados por `UIDocument.sortingOrder`. Cada tela de sistema e a tela de inventário são um documento próprio.
- **Mostrar e ocultar** por `style.display = DisplayStyle.None/Flex` na raiz do documento. **Nunca** desligar `UIDocument.enabled` nem o GameObject durante o jogo: isso reconstrói a árvore visual e aloca (U1). Documentos e elementos nascem na carga e vivem até a descarga da cena.
- **Ultrawide:** a raiz de cada documento do HUD é uma caixa central de proporção 16:9 (largura máxima = 16/9 × altura), centrada; margens de segurança de 5% dentro dela (GDD 50, regra 1; UX HUD, Platform Adaptation).
- **Exceção do marcador (Revisão independente de engine, 2026-12-25):** `CameraTransformWorldToPanel` devolve coordenadas do **painel inteiro**, não da caixa 16:9. O marcador e as barras finas do alvo (E5, E6) **não** ficam dentro da caixa central: ficam numa camada absoluta de tela cheia (`position: absolute; left/top/right/bottom: 0; picking-mode: ignore`) do documento Alvo, com `style.translate` em coordenadas de painel. Dentro da caixa, em ultrawide, o marcador sairia deslocado pelo recuo lateral.

### 2. Ordem de desenho (TR-hud-003)
```
URP: geometria → pós-processamento (tonemapping, bloom, grading, dessaturação da Derrota)
   → SignalRenderer (glifos, Renderer Feature em AfterRenderingPostProcessing, ADR-006 §3)
   → painéis ScreenSpaceOverlay por sortingOrder: PS_Hud (0) → PS_Menus (100) → PS_Sistema (200) → DevTools
```
- *(Revisão TD de 2026-12-25)* Com o ADR-016 (Proposed), o `AfterRenderingPostProcessing` tem o `ProtectedEmissivePass` antes do `SignalRenderer`. A ordem acima não muda: os painéis continuam depois dos dois. O ADR-016 reserva 0,4 ms de GPU ao HUD (§10).
- A UI nunca passa pelo pós-processamento: sem bloom nem grading (art bible 4.6, item 2; GDD 50, lente technical-artist). O HUD fica sempre por cima dos glifos (ADR-006 §3).
- Nenhum painel usa `targetTexture` nem `WorldSpace` no MVP. As barras finas e o marcador do alvo são elementos de tela posicionados por projeção (§5), não painéis no mundo.
- A dessaturação da Derrota é do Volume do mundo; o texto da tela de derrota em `PS_Sistema` não é dessaturado.

### 3. Lugar no quadro e relógios
- A UI roda numa **etapa 7 do `LateUpdate`** do orquestrador (emenda ao ADR-003), depois da câmera (4), do flush de eventos sem passo (5) e do despachante de apresentação (6). Assim o marcador projeta com a câmera final do quadro e os view models já receberam os eventos deste quadro. A UI não tem `Update`/`LateUpdate` próprios espalhados: um único `IUiFrameDriver.LateTick()` chamado pelo orquestrador percorre, em ordem fixa, a pilha de telas e os apresentadores do HUD.
- **Tempo real sempre:** cada `LateTick` recebe um `UiFrame` com `UiDelta` (diferença de `IGameClock.UiTime`), `GameTime`, `IsPaused` e o estado de jogo. A pausa não para a UI: menus, fades, telas de carga, contadores da Derrota e a interpolação das barras (GDD 50, F1: `dt_real`) usam `UiDelta`. Transições USS rodam no relógio da engine, que é tempo real porque `Time.timeScale` = 1.
- **Exceção declarada:** temporizadores que o design amarra ao tempo de jogo contam por diferença de `GameTime`: duração dos avisos (2,5 s) e da tela de evento "chefe derrotado" (UX HUD: "o tempo dos avisos e da Tela de evento congela"), e a recarga dos slots (calculada de `GameTime` contra início e duração recebidos do Ataque).
- O layout do UI Toolkit é resolvido pela engine depois do `LateUpdate`. Tudo o que depende de geometria (detecção de "apareceu na área visível" do inventário) usa o layout do quadro anterior, e a ação correspondente sai no quadro seguinte ao da primeira exibição (GDD 35, Edge Case "no quadro seguinte"; CA 14 "fica parada um quadro").

### 4. Leitura e escrita: view models, apresentadores e pedidos declarados
- **View model** = classe C# simples por bloco ou tela, sem tipos da engine, no assembly da tela. Guarda só a cópia dos últimos valores recebidos (ADR-008 §6), um `int Version` que sobe a cada mudança, e o estado local da tela (aba ativa, foco, rolagem). Recebe dados por `IStepEventSink<T>.OnEvents` (copiando dentro da chamada, nunca guardando o span) e por consultas de leitura **pontuais** (na abertura, na troca de aba, na troca de alvo, na troca de foco), nunca por consulta a cada quadro. Exceções de leitura por quadro, todas sem alocação: `ICameraState` (estado publicado pela câmera no `LateUpdate`), o ponto de trava visual do alvo pelo `LockOnRegistry` (ADR-005: só câmera e HUD usam o ponto visual) e o `IGameClock`.
- **Apresentador** = adaptador com engine que, no `LateTick`, compara a `Version` do view model com a última aplicada e só então escreve nos elementos. Por quadro, só escreve o que anima: largura visual das barras, arco da recarga, posição do marcador.
- **Sem data binding de runtime** (`dataSource`/`DataBinding`) em nenhuma tela do MVP: o custo e a alocação da detecção de mudança no 6.7 não estão na referência local, e um padrão único (apresentador explícito) é mensurável e testável sem cena. Reabrir só por emenda, com medição.
- **Escritas permitidas à UI (lista fechada):**

  | Escrita | Dono | Quem chama | Contrato |
  |---|---|---|---|
  | Pedido e retirada de pausa (motivos "menu de pausa", "menu de jogo") | 59 | Menu de pausa, tela de inventário | `IGameClock.RequestPause(PauseReason)` → `IDisposable` (ADR-003) |
  | Transições "Continuar" (Derrota), "Reiniciar arena", "Sair", "Tentar de novo" (Erro) | 59 | Telas de sistema | `IGameState.RequestTransition` (ADR-003) |
  | `marcar_vistas(ids)` | 35 | Só a tela de inventário | `IInventorySeenMarker.MarkSeen(ReadOnlySpan<long>)` (§7) |
  | Pedidos `equipar`/`desequipar` | 36 | Só a tela de inventário | Contrato do ADR-012 (pendente) |
  | Sons de UI (`som.ui.*`) | 52 | Qualquer tela | `IPresentationQueue.RequestSound(def, Anchor.Ui)` (ADR-006) |

  *(Revisão TD de 2026-12-25, TD-2)* **Superfície de escrita estreita.** `IGameClock` e `IGameState` do ADR-003 juntam leitura e escrita (`RequestPause`, `RequestSlowdown`, `RequestTransition`). Quem recebe um deles para ler o relógio recebe também a escrita, e isso quebraria a regra 9 e o CA 7 do GDD 50. Regra: **só o `IUiFrameDriver`** recebe `IGameClock` e `IGameState`. Ele monta o `UiFrame` (a única forma de o HUD e as telas lerem tempo e estado) e expõe às telas de sistema e ao inventário um `IUiSystemRequests` com só as escritas da tabela: pausa pelos motivos "menu de pausa" e "menu de jogo" e as quatro transições. `RequestSlowdown` nunca é alcançável pela UI. O HUD não recebe nem `IUiSystemRequests` nem `IInventorySeenMarker`.

  *(Revisão TD de 2026-12-25, TD-3)* **Exceção nomeada à proibição de `*.Writing`.** O `MarkSeen` e o pedido de equipar são escritas. Se os donos seguirem o padrão do ADR-008 e os puserem em `*.Writing`, a regra abaixo os proibiria. Por isso: a matriz do ADR-007 permite a `Realm.Presentation.Menus`, e só a ele, o assembly exato que contém `IInventorySeenMarker` (o 35 decide se é o assembly principal ou um `Realm.Feature.Inventory.Writing` só com esse contrato) e o que o ADR-012 declarar para o pedido de equipar. Nenhum desses assemblies pode trazer escrita de atributos, recursos ou itens.

  Qualquer outra escrita é proibida. O compilador ajuda: os asmdefs de UI não podem referenciar `*.Writing` nem `*.DevTools` (matriz do ADR-007); o HUD não tem nenhum dos contratos acima (GDD 50, regra 9) e o teste do CA 7 do GDD 50 confere que o HUD só recebe interfaces de leitura no construtor.

### 5. HUD de combate (50)
- **Barras (E1, E2, E6, E7):** cada barra tem dois elementos (preenchido e perda) cujo tamanho visual é `style.scale` no eixo X com `transform-origin` à esquerda, não `width`: a escala é transformação e não suja o layout (U2). F1 do GDD 50 numa função pura `BarMath.Step(shown, target, dtReal, tau)`, testada em EditMode com as amostras exatas do CA 1. Piscar da postura baixa (≤ 2 Hz) e contorno por classe USS trocada só na mudança de estado; com `reduzir_flashes`, só o contorno.
- **Recarga (E4):** arco radial desenhado por `generateVisualContent` + `Painter2D`, com `MarkDirtyRepaint` só quando a fração muda de um degrau (1/64). Alternativa pronta se a verificação 13 falhar: sequência de 32 quadros de sprite trocados por `style.backgroundImage` a partir de `Background` em cache.
- **Marcador e barras finas do alvo (E5, E6):** a posição vem de `RuntimePanelUtils.CameraTransformWorldToPanel(panel, pontoDeTrava, camera)` e é escrita em `style.translate` (sem layout). Ponto atrás da câmera (produto escalar com a frente da câmera ≤ 0) oculta o elemento, porque a projeção espelharia a posição (U3). Ao `ActorDied` do alvo, o marcador some no mesmo quadro (GDD 50, Edge Cases). *(Emenda de 2026-12-25, spike do ADR-013)* O teste de profundidade é **obrigatório**, e a forma fixada é `camera.WorldToScreenPoint(pontoDeTrava).z < 0` → `display: none` no marcador e nas barras finas. Motivo: com o ponto a z = -10 atrás da câmera, `CameraTransformWorldToPanel` devolveu um ponto **válido e espelhado** (596,4; 360,0), sem nenhum sinal de que estava atrás; sem o teste, o marcador desenhou 251 px (1280x720) e 240 px (1920x1080), com o teste, 0 px. A projeção da frente bateu com o alvo: razão painel/pixel 1,0000, erro de centroide ≤ 0,8 px (`production/qa/evidence/spike-adr013-2026-12-25.md`, item 8).
- **Textos:** nome do chefe, nome do item no prompt e nos avisos são `string` em cache resolvidas pelo localizador (§8) e atribuídas a `Label.text` só no evento que as troca. Texto composto ("Pegou: X") é dois `Label`, nunca concatenação. Números que mudam em combate (VS: números de dano) usam `TextElement.SetText(int)` ou `SetText(ReadOnlySpan<char>)` com buffer próprio; `string.Format`, interpolação e `ToString()` são proibidos no caminho por quadro.
- **Pools:** 3 placas de aviso, 1 marcador, 1 conjunto de barras finas, todos criados na carga.
- **Visibilidade por estado** (GDD 50, regra 8): o apresentador do HUD lê `IGameState.Current` e `IsPaused` do `UiFrame`; pausa e menus ocultam os cinco documentos por `display: none` no mesmo quadro, e despausar os mostra no mesmo quadro (CA 6).
- **Escala de UI:** `UiScaleService` calcula `escala_icone = escala_ui` (mínimo 1,0 em 720p) e `escala_texto = max(1, escala_ui)` (GDD 50, F2) e os apresentadores reescrevem tamanhos inline de ícones, espaçamentos e `fontSize` de uma lista coletada na carga, **só** quando a configuração muda (no MVP, uma vez na carga). Nunca por quadro.

### 6. Canais que o HUD consome
O HUD nunca consulta um sistema a cada quadro para descobrir mudança. Ele assina estes canais (ADR-008). Os que ainda não existem são **requisitos para os donos**; este ADR não os declara por eles, e a história do bloco correspondente fica bloqueada até o canal existir:

| Bloco | Dado | Canal | Situação |
|---|---|---|---|
| Jogador, Alvo | Vida, postura (valor e máximo) | `ResourceChanged` (58) | Existe (ADR-008) |
| Jogador, Alvo | Estado da postura (estável, pressionado, quebrado) | Canal do 16 ou `CombatStateChanged` (5) | **A declarar pelo 16** (UX HUD, OQ 5) |
| Alvo, Chefe | Morte, limiar de fase, acerto resolvido | `ActorDied`, `PhaseThresholdReached`, `HitResolved` (15) | Existem (ADR-001) |
| Alvo | Alvo travado | `ICameraState.LockedTarget` + `LockChanged` | Existe (ADR-005); leitura de estado, não canal de passo |
| Slots | Recarga iniciada (slot, início, duração em tempo de jogo) | Canal do 12 | **A declarar pelo 12** |
| Chefe | Combate ativo, nome-chave, limiares | Canal do 21 | **A declarar pelo 21** |
| Contexto | Foco de coleta (item, prompt) | Canal do 37 | **A declarar pelo 37** |
| Contexto | "Pegou: X", "Equipado: X" | `ItemChanged` (35), "equipamento mudou" (36) | 35 existe (ADR-008); 36 **a declarar pelo ADR-012** |
| Slots, Contexto | Esquema ativo e rótulo da tecla | `IUiCommandSource` (Input 1, §9) | Declarado aqui, implementado pelo 1 |

Ao trocar de alvo, o HUD lê uma vez `IResourceReader.Get(alvo, ...)` para iniciar as barras do alvo e depois segue os eventos filtrando por `ActorId`. *(Revisão TD de 2026-12-25, TD-7: na troca, mostrado, alvo e perda recebem o mesmo valor, sem F1 nem animação de perda, como pede `design/ux/hud.md` E6, "fotografia instantânea", para não sugerir que o novo alvo levou dano.)*

*(Revisão TD de 2026-12-25, TD-8)* **Fora do MVP, registrado:** o Indicador de sinal fora da tela (VS, `design/ux/hud.md` E11 e OQ 2) faria o HUD ouvir o `RequestSignal` da `IPresentationQueue`, que hoje só tem produtores e o despachante como consumidor (ADR-006). Isso pede uma saída de leitura do despachante para o HUD, que este ADR não declara. Fica para uma emenda ao ADR-006 e a este ADR quando o VS decidir o dono do indicador.

### 7. Tela de inventário do MVP (35)
- **Abertura:** o gesto `ToggleInventory` (§9) abre a tela, que pede pausa "menu de jogo" ao 59 no mesmo quadro e a retira no **início** da animação de saída (UX inventário, Transitions). Foco inicial na primeira aba (GDD 35, UI Requirements).
- **Lista:** `ListView` com `virtualizationMethod = FixedHeight` (altura de entrada fixa, desenhada para 2 linhas de nome), `makeItem` cria os elementos uma vez, `bindItem` escreve a partir de um array de structs do view model. Abas por componente próprio (botões focáveis), não `TabView`.
- **Sem alocação com a tela aberta:** o view model pré-aloca, na construção da tela, buffers para `capacidade_inicial` entradas (dado de configuração, padrão 300, a meta da F2 do GDD 35); a consulta ao 35 escreve num `Span` desses buffers (ADR-008 §6). Crescer além da capacidade realoca uma vez, na abertura ou na troca de aba, e registra diagnóstico. Nenhuma alocação por quadro com a tela parada, rolando ou trocando foco.
- **`marcar_vistas`:** a cada `LateTick` com a tela aberta, o apresentador percorre os elementos ligados (`bindItem`), testa a interseção de `worldBound` com a área visível do contêiner de rolagem (a virtualização liga alguns itens fora da vista, que **não** contam como vistos), junta os `id_instancia` com `novo = verdadeiro` ainda não enviados nesta abertura num buffer fixo e faz **no máximo uma chamada por quadro** a `IInventorySeenMarker.MarkSeen`. O selo "● novo" continua visível até fechar, pela cópia local do view model (o 35 não publica evento nessa operação).
- **Equipar e desequipar:** a tela envia o pedido ao 36 e só mostra "Equipado" ao receber o evento "equipamento mudou". Resultado descartado com motivo e consulta de troca pendente são do ADR-012 (UX inventário, OQ 5).
- **Comparação do atributo principal:** lida na troca de foco (`IAttributeReader.Get` do jogador e modificadores da definição), nunca por quadro.

### 8. Localização (TR-catalogo-005, TR-hud-004)
- **Sistema embutido do 6.7** (módulo `com.unity.modules.localizationruntime` 1.0.0, namespace `Unity.Localization`), com tabelas de recursos de texto: `Conteudo` (chaves = `chave_nome` e `descricao_chave` das definições), `UI` (rótulos de HUD e inventário) e `Sistema` (telas do 59). Locale base `pt-BR`; outros locales com `FallbackCode = pt-BR` (GDD 6, Edge Case de localização). Provedor por referência direta ao asset (`ReferencedAssetProvider`), sem `Resources` e sem Addressables.
- **Não adotamos o pacote `com.unity.localization` 2.0.0:** ele é extensão do sistema embutido (CSV/XLIFF, Google Sheets, pseudo-localização) e exige `com.unity.addressables` ≥ 4.0.1, enquanto o projeto fixou 2.10.4 pelo ADR-004 e pelo spike. Reavaliar no VS, junto com a escolha de idiomas.
- **Serviço `ITextLocalizer`** (em `Realm.Presentation.Ui`): resolve `(tabela, chave)` para um `TextHandle` na carga, guarda as strings resolvidas num array e devolve `string` em cache por handle, sem alocar. A configuração usa `PreloadBehavior.PreloadSelectedLocaleAndFallbacks`, que na documentação XML só pré-carrega as tabelas **marcadas para pré-carga no Editor** (Revisão independente de engine, 2026-12-25): as três tabelas (`Conteudo`, `UI`, `Sistema`) devem ser marcadas, e a validação de Editor recusa o build se alguma não estiver. O localizador é **participante de prontidão** (ADR-003) e a arena só sai de Carregando com as tabelas carregadas, porque `GetLocalizedString` síncrono devolve `null` sem a tabela. Troca de locale (VS) publica `LocaleVersion`, e os view models reaquecem os textos fora do combate.
  *(Emenda de 2026-12-25, spike do ADR-013)* O spike derrubou a premissa "sem a marca, `GetLocalizedString` devolve `null`": com o `ReferencedAssetProvider`, a consulta síncrona devolveu texto **antes** de `InitializeAsync` e também na tabela de controle **sem** marca de pré-carga, porque a referência direta ao asset já é síncrona. Consequências: (a) a marca de pré-carga nas três tabelas e a validação que recusa o build sem ela ficam como **cinto de segurança** (protegem contra uma troca futura de provedor, como o `JsonResourceProvider`, que não foi medido), **não** como requisito de correção; a validação continua, sem mudar de forma; (b) o localizador **continua** participante de prontidão, porque `LocalizationSettings.InitializeAsync()` é assíncrono (devolve `Awaitable`) e é ele que escolhe o locale e liga o fallback; (c) não há API pública para a marca nem para o fallback: a marca fica em `LocalizationSettings.m_PreloadTables` (elementos `TableReference`, com `m_TableCollectionName`) e o fallback em `m_AvailableLocales.Array.data[i].m_FallbackCode`; a ferramenta de Editor e a validação do §1 leem e gravam os dois **só por `SerializedObject`**. Outros achados de API para a ferramenta de Editor: a lista de provedores nasce vazia e precisa do `ReferencedAssetProvider` em `m_ResourceDatabase.m_AssetProvider.m_Providers` e em `m_Selected` (por `managedReferenceValue`); `LocalizationEditorSettings.CreateCollection(pasta, nome)` devolve `null` se a pasta termina em `/`. Fallback en → pt-BR, `null` sem fallback e ausência de `Resources` e Addressables no player: confirmados (`production/qa/evidence/spike-adr013-2026-12-25.md`, item 7+15). A verificação 15 perde a cláusula "sem a marca, devolve `null`".
- **Ausência de texto:** sem valor no locale ativo, a cadeia de fallback devolve o pt-BR; sem pt-BR, o build de desenvolvimento mostra `[chave]` (GDD 6, CA 17). O comportamento em release não está definido no GDD 6: este ADR usa o mesmo `[chave]` e registra a pergunta (Open Question do GDD 6, Localização).
- **Validação:** o validador de localização, registrado como `IDefinitionValidator` (ADR-004 §6), avisa (não bloqueia) quando uma `chave_nome` não tem texto pt-BR na tabela `Conteudo` (GDD 6, regra 7). Definições **nunca** guardam texto exibido.
- **Tela de erro sem dependências:** UXML das telas de sistema traz o texto pt-BR como valor padrão dos `Label`; o localizador só o substitui quando estiver pronto. Assim a tela de Erro aparece mesmo se o Catálogo ou a localização falharem na inicialização (GDD 59, regra 3; ADR-004 §5b).
- **Folga de +30%:** nenhum `Label` com largura fixa; contêineres por flex com quebra de linha e regra de colapso das abas (UX inventário, Localization). Uma ferramenta de Editor gera um locale de teste `pt-BR-x-30` com cada texto 30% mais longo, usado nas capturas de aceitação (verificação 14).
- **Fonte:** fonte com atlas estático pré-gerado para os conjuntos de caracteres dos locales suportados, para não rasterizar glifos novos no meio da luta (U4). Fontes finais e licenças são do art-director (art bible 7.A, NOT DECIDED).

### 9. Entrada e foco
- **Navegação nativa do UI Toolkit** pelas ações de UI do projeto: desde 2023.2, o UI Toolkit lê diretamente o mapa de UI das ações do projeto (Input System 6.7.0, `understand-ui-compatibility.md`), sem `EventSystem` nem `InputSystemUIInputModule`. O `InputActionAsset` do ADR-003 é o asset de ações do projeto, e o mapa `ui` segue os nomes de ação que o UI Toolkit espera (Navigate, Submit, Cancel, Point, Click, ScrollWheel). Como o 59 só liga o mapa `ui` fora do gameplay, o HUD nunca recebe entrada. *(Revisão TD de 2026-12-25, TD-1: isso só é verdade com a emenda ao ADR-003 da Ordering Note. Sem ela, o ADR-003 deixa as teclas da pausa no mapa `ui`, ligado em Jogando. Os gestos que abrem telas a partir do jogo (`PauseMenu`, `ToggleInventory`) chegam do mapa `sistema`; os gestos de dentro das telas (abas, secundária, fechar), do mapa `ui`. O `IUiCommandSource` junta as bordas dos dois mapas, e cada borda é consumida uma vez, o que mantém o "aperto fresco" da UX do inventário: o Esc que fecha o inventário não abre a pausa.)* **Nenhuma cena tem `EventSystem`** (a presença de um troca a rota de entrada do UI Toolkit); a validação de Editor recusa o build se encontrar um (U5). A documentação do pacote avisa que, pela rota `InputSystemUIInputModule`, o UI Toolkit só recebe ponteiro e controle, sem teclado (`KnownLimitations.md`), e esse é mais um motivo para não usá-la.
- **Fonte da entrada e conflito na documentação (Revisão independente de engine, 2026-12-25):** a documentação do pacote do 6.7 se contradiz: `understand-ui-compatibility.md` diz que o UI Toolkit 2023.2+ **não** precisa do módulo de entrada, e `KnownLimitations.md` diz que o suporte "requer um `EventSystem`" (texto provavelmente herdado). A API do 6.7 resolve o ponto: `PanelInputConfiguration.panelInputRedirection` tem `Never` ("a entrada nativa do UI Toolkit trata a entrada, haja ou não `EventSystem` ativo"), `AutoSwitch` (padrão sem componente: o `EventSystem` ativo vira a fonte) e `Always` (sem `EventSystem` não há entrada). Decisão: a cena de jogo traz um componente `PanelInputConfiguration` com `panelInputRedirection = Never` e `processWorldSpaceInput` desligado (não há painel `WorldSpace`), de modo que um `EventSystem` perdido numa cena de teste não troque a rota em silêncio; a validação do build continua recusando `EventSystem`. Os nomes exatos dos campos do componente são **unverified** (só a documentação XML foi lida).
- **O asset de ações precisa ser o das ações de todo o projeto:** a entrada nativa lê `InputSystem.actions` (ações de projeto, mapa de UI com Point, Click, Navigate, Submit, Cancel, ScrollWheel). O `InputActionAsset` do ADR-003 deve ser atribuído como ações de projeto, e a ativação de mapas por estado do `GameStateMachine` precisa ligar o mapa de UI que o UI Toolkit enxerga (e só ele); se o mapa `ui` do ADR-003 for um mapa à parte com nomes próprios, a navegação nativa não o verá. Verificação 6.
  *(Emenda de 2026-12-25, spike do ADR-013)* Resultado da verificação 6 no player (sem `EventSystem`, `PanelInputConfiguration` em `Never`): foco inicial, Enter = submit, setas **e** WASD movem o foco, mapa de UI desligado não recebe nada e religado volta, `Submit` remapeado para J vale na navegação. Três regras saem daí: (a) `InputSystem.actions` **só aceita atribuição em Edit Mode** (lança exceção em Play Mode); o asset do ADR-003 é atribuído como ações de projeto pelo Editor e versionado assim, nunca por código de runtime; no player, todos os mapas vêm habilitados, então o `GameStateMachine` desliga os que não valem no estado logo no Bootstrap; (b) a navegação com **teclado funciona**, ao contrário da nota de `KnownLimitations.md` (que vale para a rota do `InputSystemUIInputModule`, não para a entrada nativa); (c) o teste de regressão da navegação roda **no player** ou no Editor com a janela de Game em foco, **nunca em `-batchmode`**: em batchmode `Application.isFocused` é falso e o `InputTestFixture` não entregou nenhum evento (4 Failed, 2 Inconclusive, mesmo com `backgroundBehavior = IgnoreFocus`). Gamepad, mouse e `Never` com `EventSystem` ativo ficaram sem medição válida (item 6 PARCIAL); o Plano B não se aciona. Os nomes de campo do `PanelInputConfiguration` deixam de ser *unverified* (`production/qa/evidence/spike-adr013-2026-12-25.md`, item 6).
- **Telas tratam** `NavigationMoveEvent`, `NavigationSubmitEvent` e `NavigationCancelEvent` (confirmar com o evento de submissão, não com `ClickEvent`, para o controle funcionar). Foco por `Focusable.Focus()`, com um `FocusController` próprio por tela: foco inicial definido, hover move o foco, foco preso dentro de modal (eventos de navegação parados na raiz da tela), foco restaurado ao fechar (padrão "Gestão de foco" da biblioteca de interação).
- **Gestos que não são navegação** (aba anterior/próxima, ação secundária e terciária, abrir/fechar inventário, menu de pausa) chegam por `IUiCommandSource`, contrato em Abstractions implementado pelo Input (1): bordas por callback, consumo único no `LateTick`, sem referência a `Unity.InputSystem` fora do 1. O mesmo contrato dá o esquema ativo e o rótulo da tecla atual de cada ação, copiado num `Span<char>` sem alocar, para os prompts do HUD e as dicas das telas (troca no mesmo quadro, GDD 50 CA 9).
- **Plano B** (se a verificação 6 falhar): navegação própria a partir de `IUiCommandSource` (mover, confirmar, voltar), aplicando `Focus()` por vizinhança espacial calculada pelo `FocusController`. Só o `FocusController` muda; as telas continuam tratando os mesmos eventos de alto nível.

### 10. Orçamento e alocação
- **HUD:** ≤ 0,5 ms por quadro na thread principal, somando o `LateTick` do HUD e o trabalho do UI Toolkit no painel `PS_Hud` (atualização de estilo, layout e repintura), com o chefe, um alvo travado, barras interpolando, recarga ativa e marcador em movimento (GDD 50, F3). Zero bytes de GC por quadro nesse cenário.
- **Telas com o jogo pausado** (inventário, pausa) não entram no orçamento de combate, mas também não alocam por quadro com a tela parada ou navegando; alocação só na construção da tela, na abertura acima da capacidade ou na troca de locale. Consulta do 35 ≤ 0,05 ms para 300 entradas e `marcar_vistas` ≤ 0,05 ms para 20 IDs (GDD 35, F2).
- **Realismo da meta (Revisão independente de engine, 2026-12-25):** o `LateTick` do HUD escrevendo `scale`, `translate` e dois `Label`s por quadro cabe folgado; o risco real está no que a engine faz depois: atualização de estilo/transformação, geração de malha de texto ao trocar `text`/`SetText`, repintura de `generateVisualContent` e o fechamento do lote. Zero byte de GC é plausível para escala/translação, mas **não** garantido para `Painter2D` (o traçado de arco gera geometria) nem para troca de texto; por isso o arco tem a alternativa de sprites e a medição separa o que é do nosso código do que é da engine. Se sobrar alocação atribuível só à engine, ela é registrada e levada ao ADR por emenda; **não** se relaxa a meta em silêncio. ~~O ADR-016 reserva 0,4 ms provisórios ao HUD; o GDD 50 (F3) manda 0,5 ms. Vale o menor dos dois até o orçamento do ADR-016 ser confirmado, e qualquer divergência medida vira emenda a um dos dois.~~ *(Revisão TD de 2026-12-25, TD-5: não há conflito, os dois números medem recursos diferentes. Os 0,5 ms do GDD 50 são **CPU da thread principal**, a linha "HUD 0,5 ms" do orçamento consolidado da `architecture.md`. Os 0,4 ms do ADR-016 §8 são **GPU**, na tabela de GPU daquele ADR, que ainda está Proposed. Os dois valem juntos: CPU ≤ 0,5 ms (verificações 3, 4 e 16) e GPU ≤ 0,4 ms (provisório, medido na V13 do ADR-016). Escolher "o menor" misturava recursos.)*
- **Telas de sistema** (carregamento, derrota, erro) rodam fora do combate; a tela de carregamento não pode atrasar a carga (o indicador anima por USS e não consulta a cena).

### Verification Required (detalhe)

*(Revisão TD de 2026-12-25, TD-9)* **Dois grupos**, com o mesmo critério do ADR-016: bloqueia a aceitação o que testa uma suposição de engine da qual a forma da decisão depende e que dá para medir num projeto de spike, sem o HUD pronto. Custo e alocação do HUD inteiro (3, 4, 16) só podem ser medidos com o HUD construído, que depende deste ADR. Bloqueá-los seria circular, como a V13 do ADR-016.

**Bloqueiam a aceitação (spike):** 1 (HUD sobre os glifos e sem pós, na escala de render 1,0), 2 (painel serializado no Player), 6 (entrada nativa sem `EventSystem`, ações de projeto, mapa de UI só com tela aberta, `PanelInputConfiguration` em `Never`), 7 e 15 juntas (localização embutida: pré-carga, consulta síncrona, fallback, sem `Resources` nem Addressables), 8 básica (projeção, ponto atrás da câmera, camada de tela cheia em 21:9, na escala de render 1,0) e 9 (`display` sem alocar e no mesmo quadro).

**Validação depois da aceitação, com gatilho de revisão:**

| Verificação | Quando | Se falhar |
|---|---|---|
| 1 e 8 com escala de render < 1 e upscaler | Junto com a V7 do ADR-016, antes de liberar o perfil Baixo | Marcador e HUD compensam pela resolução final; se não der, o Baixo fica com escala 1,0 (ADR-016 §9) |
| 3, 4 e 16 (0 B de GC e ≤ 0,5 ms de CPU com o HUD inteiro) | Fim do épico do HUD (50), no Nível 0 | Primeiro as alternativas declaradas (sprites no lugar do `Painter2D`, menos trocas de texto). Alocação ou custo atribuível só à engine: **emenda a este ADR** com a medição, nunca afrouxamento em silêncio. Acima de 0,5 ms com nosso código otimizado: revisão do §5 e do §10 |
| 5 (`SetText` sem alocar) | Antes da primeira história com número dinâmico (VS, números de dano) | Números por sprites de dígitos em pool; revisão da diretriz 9 |
| 10 (`ListView` com 300 entradas) | História da tela de inventário | `ScrollView` com pool próprio; revisão do §7 |
| 11 (atlas estático) | Escolha da fonte final (art-director) | Pré-aquecimento do atlas no Carregando; registro no §8 |
| 12 (prioridade de tema do 6.7) | Primeira tela com o `RealmTheme.tss` | "Legacy theme priority" ligado e registro no §1 |
| 13 (`Painter2D` sem alocar) | História dos slots (E4) | Sequência de sprites (já prevista no §5) |
| 14 (capturas +30% e escalas) | Fecho de cada história de tela | Correção de layout; não revê o ADR |
| 17 (nomes acessíveis) | VS, se o nível de acessibilidade subir | Não bloqueia o MVP |
| *(Emenda de 2026-12-25, spike do ADR-013)* 8 em 21:9 (camada de tela cheia) | Primeira história do bloco Alvo, num monitor ou janela 21:9 real (o Windows limitou a janela de 2560x1080 do spike a 1920x1080) | Marcador fora da caixa 16:9 revisto no §1 |
| *(Emenda de 2026-12-25, spike do ADR-013)* 6 com gamepad, mouse e `Never` + `EventSystem` de teste | Primeira história de tela de sistema (59), no player ou no Editor com foco, nunca em `-batchmode` | Plano B do §9 só para o dispositivo que falhar |
| *(Emenda de 2026-12-25, spike do ADR-013)* 2 em IL2CPP | Primeiro build IL2CPP do projeto | Revisão do §1 (referência do painel) |
| *(Emenda de 2026-12-25, spike do ADR-013)* Baseline de 6153 B por quadro (6173 B em 1920x1080) | Antes de medir 3, 4 e 16 | O spike mediu essa alocação **sem** alternar nada e com delta 0 B do `display`, mas não isolou a fonte (corrotina da sonda ou ciclo do painel no player de desenvolvimento). Medir com laço em `Update`, sem corrotina, contra uma cena sem `UIDocument`; se a fonte for a engine, registrar por emenda antes de julgar o "0 B" das verificações 3, 4 e 16 |
1. **unverified:** HUD em `PS_Hud` desenhado por cima dos glifos do `SignalRenderer` e sem pós-processamento. É a parte não avaliada do ADR-006, item 3; o procedimento manual está no bloco 5 do spike (abrir `PresentationProbe.unity`, pôr o `Panel.asset` no `UIDocument`, conferir a faixa azul sobre o retângulo vermelho). Repetir com render scale < 1 e com o upscaler final do ADR de pipeline de renderização.
2. **unverified:** prefab com `UIDocument` e `PanelSettings` autorados mantém a referência no Player (Mono e IL2CPP), e a validação de Editor recusa um `UIDocument` sem painel.
3. **unverified:** `ProfilerRecorder` "GC Allocated In Frame" (válido no player de desenvolvimento, como no spike) dá 0 B por quadro em 600 quadros de combate com chefe e alvo, depois de 60 de aquecimento.
4. **unverified:** custo do HUD ≤ 0,5 ms no mesmo cenário, medido pelo marcador próprio `Realm.Hud.LateTick` somado aos marcadores de atualização do UI Toolkit (nomes dos marcadores no 6.7 a confirmar).
5. **unverified:** `TextElement.SetText(int)` e `SetText(ReadOnlySpan<char>)` não alocam (a documentação XML diz que não; medir).
6. **unverified:** sem `EventSystem`, setas, WASD, controle e mouse navegam e confirmam nas telas pelas ações de UI do projeto; uma tecla remapeada no mapa `ui` vale na navegação; com o mapa `ui` desligado, nenhuma tela recebe navegação. Se falhar, Plano B do §9. (Revisão independente de engine, 2026-12-25) Conferir também: o asset do ADR-003 atribuído como ações de projeto (`InputSystem.actions`) é o que o UI Toolkit lê; teclado (setas e WASD, se mapeados) navega, o que a nota `KnownLimitations.md` nega para a rota do módulo; com `PanelInputConfiguration` em `Never` e um `EventSystem` de teste ativo, a navegação segue funcionando; confirmar na cena que o mapa de UI só fica ligado fora do gameplay.
7. **unverified:** com `PreloadSelectedLocaleAndFallbacks` e `ReferencedAssetProvider`, as tabelas carregam antes de Jogando, `GetLocalizedString` síncrono devolve texto (não `null`), o fallback en → pt-BR funciona por `FallbackCode`, e nada passa por `Resources` nem Addressables. O módulo vem ligado por padrão (o `manifest.json` do spike já lista `com.unity.modules.localizationruntime` 1.0.0).
8. **unverified:** `CameraTransformWorldToPanel` + `style.translate` posicionam o marcador sem passe de layout, e o ponto atrás da câmera é ocultado. (Revisão independente de engine, 2026-12-25) Repetir com render scale < 1 e com upscaling: `Camera.WorldToScreenPoint` usa o `pixelRect` da câmera, e o painel de sobreposição é composto na resolução final; conferir que o marcador cai sobre o alvo em 1080p com render scale 0,67 e em ultrawide 21:9 (camada de tela cheia do §1).
9. **unverified:** alternar `display` de um documento não aloca e mostra o documento no mesmo quadro.
10. **unverified:** `ListView` `FixedHeight` com 300 entradas: `ScrollToItem` segue o foco; os itens ligados fora da área visível são descartados pelo teste de `worldBound` (CA 14 do GDD 35).
11. **unverified:** nenhuma rasterização de glifo nem alocação de atlas de fonte durante o combate (atlas estático).
12. **unverified:** com a mudança do 6.7 na prioridade de seletores de tema (resumo), o `RealmTheme.tss` desenha como autorado com "Legacy theme priority" desligado.
13. **unverified:** `Painter2D` com repintura por degrau não aloca; senão, sequência de sprites.
14. **unverified:** capturas de todas as telas e do HUD em 720p, 1080p e 1440p, nas escalas 0,8 e 1,5 e no locale `pt-BR-x-30`, sem texto cortado nem sobreposição (GDD 50, CA 10; UX inventário, Localization).
15. **unverified** *(Revisão independente de engine, 2026-12-25)*: as tabelas `Conteudo`, `UI` e `Sistema` marcadas para pré-carga estão carregadas ao fim de Carregando e `GetLocalizedString` síncrono nunca devolve `null` em jogo; sem a marca, devolve `null` (conferir o contrário também). *(Emenda de 2026-12-25, spike do ADR-013: com o `ReferencedAssetProvider`, a tabela sem marca também devolveu texto; a cláusula "sem a marca, devolve `null`" não vale para esse provedor, e a marca fica como cinto de segurança, §8.)*
16. **unverified** *(Revisão independente de engine, 2026-12-25)*: custo e alocação de `TextElement.text` com string em cache e de `SetText(int)` na troca de valor, medidos separando o nosso código (`Realm.Hud.LateTick`) do trabalho da engine; mais o custo total do painel `PS_Hud` com todos os documentos visíveis em escala 1,5.
17. **unverified** *(Revisão independente de engine, 2026-12-25)*: nomes acessíveis nos controles e leitor de tela com UI Toolkit de runtime no 6.7 (pergunta aberta de `design/accessibility-requirements.md`, linha de "Leitor de tela"). Existe `UnityEngine.Accessibility.AssistiveSupport.isScreenReaderEnabled`; a ligação com `VisualElement` não foi confirmada. Não é requisito do MVP (nível Comprehensive), mas rótulos acessíveis nos controles entram desde a primeira tela, como a tabela de acessibilidade pede.

### Architecture Diagram

```
Passo (ADR-003) ── 6b EventFlush ──► IStepEventSink<T> dos view models (copiam e sobem Version)
LateUpdate (orquestrador):
  1 interpolação → 2 pose → 3 peças → 4 câmera → 5 flush sem passo → 6 despachante (VFX, áudio)
  7 UI: IUiFrameDriver.LateTick(UiFrame{UiDelta, GameTime, IsPaused, Estado})
        ├─ HUD (50): apresentadores ─ Version mudou? escreve ─ barras (F1, dt real) ─ marcador (projeção)
        ├─ pilha de telas: SystemScreens (59) / Menus (35 no MVP) ─ FocusController ─ IUiCommandSource
        └─ inventário: visibilidade → MarkSeen (≤ 1 chamada/quadro)
Depois do LateUpdate (engine): layout e repintura dos painéis
Renderização: mundo → pós → glifos (ADR-006) → PS_Hud(0) → PS_Menus(100) → PS_Sistema(200) → DevTools

Escritas da UI (lista fechada): RequestPause / RequestTransition (59) · MarkSeen (35) · equipar (36, ADR-012) · RequestSound(Anchor.Ui) (52)
Textos: ITextLocalizer ── Unity.Localization embutido (tabelas Conteudo, UI, Sistema; pt-BR base) ── chave_nome das definições (6)
```

### Key Interfaces

```csharp
// ── Realm.Foundation.Abstractions (sem engine) ── implementado pelo Input (1); emenda ao ADR-007 na aceitação
public enum InputSchemeKind : byte { KeyboardMouse, Gamepad }
public enum UiGesture : byte { PauseMenu, ToggleInventory, TabPrevious, TabNext, Secondary, Tertiary }
/// Gestos de interface que não são navegação, e rótulos de tecla para prompts.
/// Bordas gravadas por callback no mapa ui; cada borda é consumida uma vez, no LateTick da UI.
public interface IUiCommandSource {
    InputSchemeKind ActiveScheme { get; }
    /// Sobe quando o esquema ativo ou um binding muda; o apresentador relê os rótulos só nessa hora.
    int BindingsVersion { get; }
    bool Consume(UiGesture gesture);
    /// Copia o rótulo atual da ação no destino, sem alocar; devolve o número de caracteres escritos.
    int CopyBindingLabel(UiGesture gesture, Span<char> destination);
}

// ── Realm.Feature.Inventory (35) ── contrato pedido por este ADR; a assinatura final é do épico do 35,
//    que deve manter as propriedades: idempotente, ignora ID removido, não publica evento, O(k) sem alocação.
public interface IInventorySeenMarker { void MarkSeen(ReadOnlySpan<long> instanceIds); }

// ── Realm.Presentation.Ui (com engine) ──
public readonly struct TextHandle { public readonly int Value; public bool IsValid => Value > 0; }
public interface ITextLocalizer : IReadinessParticipant {          // IReadinessParticipant do ADR-003
    TextHandle Resolve(string table, string key);                   // na carga, nunca no combate
    string Get(TextHandle handle);                                  // string em cache; sem alocação
    int LocaleVersion { get; }                                      // sobe na troca de locale (VS)
}
public readonly struct UiFrame {
    public readonly float UiDelta; public readonly double UiTime; public readonly double GameTime;
    public readonly bool IsPaused; public readonly GameStateId State;
}
/// Chamado só pelo orquestrador do LateUpdate, etapa 7 (emenda ao ADR-003).
/// Único dono de IGameClock e IGameState na UI (Revisão TD de 2026-12-25, TD-2).
public interface IUiFrameDriver { void LateTick(); }
/// Escritas da UI no 59, e só elas (tabela do §4). Dada às telas de sistema e ao inventário, nunca ao HUD.
/// (Revisão TD de 2026-12-25, TD-2.)
public interface IUiSystemRequests {
    IDisposable RequestMenuPause(MenuPauseReason reason);   // "menu de pausa" ou "menu de jogo"; Dispose retira
    void RequestTransition(TransitionRequest request);       // só Continuar, Reiniciar arena, Sair, Tentar de novo
}
public enum MenuPauseReason : byte { PauseMenu, GameMenu }
public enum UiScreenLayer : byte { Menus, Sistema }
public interface IUiScreen {
    UiScreenLayer Layer { get; }
    void Show();  void Hide();                  // display: none/flex; nunca UIDocument.enabled
    void Tick(in UiFrame frame);
}
/// Pilha de telas: só o topo recebe navegação e gestos; Sistema fica acima de Menus.
public interface IUiScreenStack { void Push(IUiScreen s); void Remove(IUiScreen s); IUiScreen Top { get; } }

// ── Realm.Presentation.Hud (50) ── função pura da F1 do GDD 50, testada em EditMode
public static class BarMath {
    public static float Step(float shown, float target, float dtReal, float tau);   // shown + (target−shown)(1−e^(−dt/τ))
}
```

**Emenda 2026-12-25 (lote pós-stories)** — decisões em `docs/architecture/td-decisoes-2026-12-25-pos-stories.md`. (18) `IUiFrameDriver` estende `ILateFrameParticipant` (Abstractions, `Stage = LateStage.Ui`), porque o orquestrador do Bootstrap não pode referenciar `Realm.Presentation.Ui`. O épico de base de UI (`Realm.Presentation.Ui`) deve ser criado (`/create-epics layer: presentation`) antes das stories que dependem dele.

### Implementation Guidelines
1. Toda UI de jogo **must** usar UI Toolkit de runtime em painéis `ScreenSpaceOverlay` da tabela do §1; **must never** usar `Canvas`/UGUI, IMGUI ou painel `WorldSpace` no MVP.
2. `PanelSettings` e `UIDocument` **must** ser assets e prefabs versionados; código de runtime **must never** criar `PanelSettings` nem atribuir `UIDocument.panelSettings`. Ferramentas de Editor **must** gravar por `SerializedObject.ApplyModifiedProperties` e salvar o asset.
3. Mostrar e ocultar **must** ser por `style.display`; **must never** alternar `UIDocument.enabled` ou o GameObject durante o jogo.
4. A UI **must** rodar só dentro de `IUiFrameDriver.LateTick`, chamado pelo orquestrador na etapa 7 do `LateUpdate`; **must never** ter `Update`/`LateUpdate`/corrotina própria para lógica de tela.
5. Animação e temporizadores de UI **must** usar `UiFrame.UiDelta`, exceto os declarados no §3 (avisos, tela de evento, recarga), que **must** usar diferença de `GameTime`. **Must never** ler `Time.deltaTime`/`Time.time` na UI.
6. A UI **must** escrever só pelos contratos da tabela do §4; **must never** referenciar `*.Writing`, `*.DevTools` nem chamar escrita de outro módulo. O HUD **must never** receber contrato de escrita. *(Revisão TD de 2026-12-25)* Única exceção: `Realm.Presentation.Menus` referencia os assemblies exatos de `IInventorySeenMarker` e do pedido de equipar (ADR-012), nomeados na matriz. Só o `IUiFrameDriver` recebe `IGameClock` e `IGameState`; as telas escrevem no 59 por `IUiSystemRequests`.
7. View models **must** receber mudanças por `IStepEventSink<T>` e consultas pontuais; **must never** consultar um sistema a cada quadro, exceto `ICameraState`, o ponto de trava pelo `LockOnRegistry` e o `IGameClock`.
8. Apresentadores **must** escrever em elementos só quando a `Version` do view model mudou, exceto barras, arco de recarga e marcador.
9. O HUD **must never** alocar por quadro no combate: sem `string.Format`, interpolação, concatenação, `ToString()`, LINQ, lambdas capturando ou `new` no `LateTick`. Números dinâmicos **must** usar `TextElement.SetText(int)`/`SetText(ReadOnlySpan<char>)`.
10. Tamanho animado de barra **must** ser `style.scale`; posição de elemento preso ao mundo **must** ser `style.translate`; **must never** animar `width`/`left`/`top` por quadro.
11. Data binding de runtime (`dataSource`, `DataBinding`) **must never** ser usado no MVP.
12. Texto exibido **must** vir do `ITextLocalizer` por chave; definições **must never** guardar texto exibido; `TextHandle` **must** ser resolvido na carga.
13. O pacote `com.unity.localization` **must never** ser adicionado sem emenda a este ADR e ao ADR-004 (dependência de Addressables 4.0.1).
14. Cenas **must never** conter `EventSystem`; navegação **must** chegar pelos eventos de navegação do UI Toolkit, e gestos de tela por `IUiCommandSource`. Presentation **must never** ler `Keyboard.current`, `Gamepad.current` ou qualquer API do Input System.
15. Confirmação em tela **must** tratar `NavigationSubmitEvent` (ou `Button.clicked`), não só `ClickEvent`.
16. Toda tela **must** declarar foco inicial; modais **must** prender o foco; fechar **must** restaurar o foco anterior.
17. Nenhum `Label` **must** ter largura fixa; textos **must** caber com +30% (locale `pt-BR-x-30`).
18. A tela de inventário **must** chamar `MarkSeen` no máximo uma vez por quadro, só com IDs cuja entrada intersecta a área visível, e **must never** limpar `novo` por foco.
19. Elementos, placas e buffers da UI **must** nascer na carga da cena ou na construção da tela; o HUD **must never** instanciar elemento no combate.
20. Estado de UI **must never** ficar em campo `static`.

## Alternatives Considered

### Alternative 1: UGUI (`Canvas`) com TextMeshPro para o HUD
- **Description**: HUD e menus em `Canvas` Screen Space Overlay, `Image.fillAmount` para barras e recarga, TextMeshPro para texto, `EventSystem` + `InputSystemUIInputModule`.
- **Pros**: Muito documentado; preenchimento radial pronto (`Image.Type.Filled`); integração com `EventSystem` conhecida.
- **Cons**: A referência local marca UGUI como legado e recomenda UI Toolkit para projetos novos (`deprecated-apis.md`, `current-best-practices.md`); reconstrução de malha do `Canvas` a cada mudança de filho exige divisão em vários canvases para não estourar o orçamento; duas tecnologias de UI no projeto, porque as specs de UX já foram escritas para UI Toolkit (USS, pseudo-classes, `ListView`).
- **Rejection Reason**: Contraria a recomendação da referência para o 6.7 e as specs aprovadas, sem ganho que o UI Toolkit não cubra. Fecha a pergunta aberta "UI Toolkit ou UGUI" da arquitetura-mestre.

### Alternative 2: UI Toolkit com data binding de runtime
- **Description**: View models como fonte de dados (`dataSource`) com propriedades `[CreateProperty]` e `DataBinding` nos UXML; a engine detecta mudanças e atualiza os elementos.
- **Pros**: Menos código de apresentador; UXML declarativo; padrão do UI Toolkit desde o 6.0.
- **Cons**: O custo por quadro da detecção de mudança, a alocação em conversores e o comportamento no 6.7 não estão na referência local; o ritmo de atualização deixa de ser controlado pelo nosso quadro (etapa 7); mais difícil provar "zero alocação" e "≤ 0,5 ms".
- **Rejection Reason**: O orçamento e a alocação do HUD são requisitos de aceitação, e o apresentador explícito é mensurável e testável sem cena. Pode ser reavaliado para menus do VS por emenda, depois de medido.

### Alternative 3: Barras do alvo e marcador como painéis `WorldSpace`
- **Description**: Um painel UI Toolkit no mundo (recurso do 6.2) preso à cabeça do inimigo travado.
- **Pros**: Sem projeção manual; escala com a distância.
- **Cons**: Desenhado na passagem 3D, sofreria pós-processamento (bloom) e oclusão, contra a art bible 4.6 e o GDD 50; um painel extra por alvo; recurso pós-corte sem referência local.
- **Rejection Reason**: Elemento de tela com projeção por `CameraTransformWorldToPanel` mantém o HUD acima do pós e dentro de um painel só.

### Alternative 4: Um documento único para todo o HUD (e um painel único para toda a UI)
- **Description**: Um `UIDocument` com os cinco blocos; um `PanelSettings` para HUD, menus e telas de sistema.
- **Pros**: Menos assets; ordem de desenho trivial.
- **Cons**: Contraria o GDD 50 (um documento por bloco); qualquer mudança de layout num bloco invalida o documento todo; sem separação de `sortingOrder` entre HUD, menus e telas de sistema, a tela de erro ou de carga dependeria da ordem de filhos.
- **Rejection Reason**: Requisito do GDD 50 e camadas de desenho previsíveis.

### Alternative 5: Pacote `com.unity.localization` 2.0.0 (ou tabelas próprias em JSON)
- **Description**: Usar o pacote de localização (tabelas, Smart Strings, pseudo-localização, CSV) ou um formato próprio de tabelas carregado pelo Catálogo.
- **Pros**: O pacote traz pseudo-localização e importação de planilhas; o formato próprio não depende de engine.
- **Cons**: O pacote 2.0.0 exige Addressables ≥ 4.0.1, contra o 2.10.4 fixado pelo ADR-004 e verificado no spike; o formato próprio refaz o que o 6.7 já traz embutido (locales, fallback, tabelas, Smart Strings) e precisa de ferramenta de tradução.
- **Rejection Reason**: O sistema embutido do 6.7 cobre o MVP sem dependência nova; a pseudo-localização vira uma ferramenta de Editor pequena (locale `pt-BR-x-30`).

## Consequences

### Positive
- Uma tecnologia, um lugar no quadro e uma regra de escrita para toda a UI; a pergunta aberta "UI Toolkit ou UGUI" fecha.
- O HUD é verificável: F1 em função pura, view models sem engine testados em EditMode com eventos falsos (CAs 1–9 do GDD 50), orçamento e alocação medidos no player.
- A UI nunca congela na pausa e nunca escreve na simulação fora da lista fechada.
- Localização sem dependência nova e com fallback para pt-BR desde o MVP; a tela de erro funciona mesmo com falha de serviço.
- A lição do spike (referência de `PanelSettings` perdida) vira regra e validação de build.

### Negative
- Mais código de apresentador do que com data binding.
- Projeção do marcador e preenchimento radial feitos à mão.
- Três asmdefs novos de Presentation e um contrato novo em Abstractions para manter na matriz.
- O HUD depende de canais que quatro donos ainda não declararam (16, 12, 21, 37) e a tela de inventário depende do ADR-012; as histórias desses blocos ficam bloqueadas até lá.
- Sem pseudo-localização do pacote, a ferramenta de locale de teste é nossa.

## Risks
- **Entrada nativa do UI Toolkit não cobrir teclado ou remapeamento no 6.7** (U5). Mitigação: verificação 6 no primeiro sprint de UI; Plano B do §9 isolado no `FocusController`.
- **Alocação escondida no UI Toolkit** (repintura, atlas de fonte, texto). Mitigação: verificações 3, 5, 11 e 13; atlas estático; textos trocados só por evento.
- **Custo do layout do UI Toolkit estourar 0,5 ms com escala 1,5 e todos os blocos.** Mitigação: escalas e translações em vez de propriedades de layout; blocos em documentos separados; medir no Nível 0 (verificação 4).
- **Tema do 6.7 mudar a aparência** pela nova prioridade de seletores (resumo). Mitigação: tema próprio como base, verificação 12.
- **Localização embutida diferente do resumo** (provedor, pré-carga, retorno síncrono). Mitigação: verificação 7; o `ITextLocalizer` isola a API, então trocar de provedor muda só o adaptador.
- **`ListView` ligar itens fora da vista e marcar `novo` cedo demais.** Mitigação: teste de `worldBound` contra a área visível (§7), CA 14 do GDD 35 automatizado.
- **Defeito do spike se repetir** (painel não serializado). Mitigação: validação de build do §1 e verificação 2.
- **Revisão só interna.** Mitigação: `/architecture-review` numa sessão nova antes da aceitação.

## GDD Requirements Addressed

| GDD System | Requirement | How This ADR Addresses It |
|------------|-------------|--------------------------|
| hud-de-combate.md | Regra 1: cinco blocos, âncoras relativas, `escala_ui` 0,8–1,5, margens de 5% (TR-hud-001) | Um `UIDocument` por bloco em `PS_Hud`; `ScaleWithScreenSize` pela altura 1080; caixa 16:9 com margens de 5%; `UiScaleService` |
| hud-de-combate.md | Regra 2: view models por bloco (TR-hud-002, com ADR-008) | View models na Presentation com `IStepEventSink<T>` e `Version`; tabela de canais do §6 |
| hud-de-combate.md | Regra 3 e F1: barras com perda e interpolação em tempo real | `BarMath.Step` com `UiDelta`; `style.scale` |
| hud-de-combate.md | Regra 4: marcador e barras finas do alvo | Projeção por `CameraTransformWorldToPanel` + `style.translate`; ponto de trava do `LockOnRegistry` |
| hud-de-combate.md | Regras 5–7: chefe, slots, contexto, fila de avisos | Pools de placas; recarga por `GameTime`; avisos por `GameTime` |
| hud-de-combate.md | Regra 8: visibilidade por estado; CA 6 | `display: none` no mesmo quadro pelo `UiFrame` |
| hud-de-combate.md | Regra 9: o HUD não altera estado; CA 7 | Lista fechada de escritas sem nenhuma para o HUD; construtor só com leitores |
| hud-de-combate.md | Regra 10 e F3: ≤ 0,5 ms, zero alocação (TR-hud-003) | §10; diretrizes 9 e 10; verificações 3 e 4 |
| hud-de-combate.md | Overlay acima do pós e dos sinais (TR-hud-003) | §2: `ScreenSpaceOverlay` depois do `SignalRenderer`; verificação 1 |
| hud-de-combate.md | Regra 11 e F2: contraste, texto ≥ 24 px em 1080p, nada só por cor, reduzir flashes (TR-hud-004) | Referência 1080 pela altura; texto nunca abaixo de 100%; classes USS de estado com contorno; verificação 14 |
| hud-de-combate.md | Regra 12: sem estado estático | Diretriz 20 |
| bootstrap-e-estados-de-jogo.md | UI Requirements: pausa, carregamento, derrota, erro navegáveis, foco inicial, +30% (TR-bootstrap-006) | `Realm.Presentation.SystemScreens` em `PS_Menus`/`PS_Sistema`; navegação nativa e `FocusController`; diretrizes 16 e 17 |
| bootstrap-e-estados-de-jogo.md | Regra 9: menus, fades e telas usam tempo real de interface | Etapa 7 com `UiDelta`; diretriz 5 |
| bootstrap-e-estados-de-jogo.md | Regra 3: tela de Erro com o nome do serviço | Texto pt-BR padrão no UXML, independente de Catálogo e localização |
| bootstrap-e-estados-de-jogo.md | F3 e regra 14: "continuar" na Derrota após `t_derrota_min` | Temporizador da tela em `UiDelta`; `RequestTransition` |
| inventario.md | Regras 10 e 11: abrir com pausa, abas, foco, novo, equipar, comparação (TR-inventario-004) | §7; pausa por `RequestPause` retirada no início da saída |
| inventario.md | Regra 8: `marcar_vistas` na primeira aparição na área visível, ≤ 1 chamada por quadro | §7: teste de `worldBound`, buffer fixo, `IInventorySeenMarker.MarkSeen` |
| inventario.md | F2: consulta de 300 entradas e `marcar_vistas` de 20 IDs ≤ 0,05 ms, sem alocação | Buffers pré-alocados; consulta em `Span` |
| inventario.md | UI Requirements: +30% para localização | Diretriz 17; locale `pt-BR-x-30` |
| banco-de-dados-de-conteudo.md | Regra 1: `chave_nome`, texto na tabela, não na definição (TR-catalogo-005) | Tabela `Conteudo` do sistema embutido; diretriz 12 |
| banco-de-dados-de-conteudo.md | Regra 7: aviso para chave sem texto | Validador de localização como `IDefinitionValidator` |
| banco-de-dados-de-conteudo.md | Edge Case de localização e CA 17: fallback pt-BR, `[chave]` em desenvolvimento | `FallbackCode = pt-BR`; `[chave]` no build de desenvolvimento |

## Performance Implications
- **CPU**: HUD ≤ 0,5 ms por quadro (apresentadores + UI Toolkit no `PS_Hud`); por quadro só barras, arco e marcador. Telas pausadas fora do orçamento de combate, sem alocação por quadro.
- **Memory**: elementos, placas e buffers criados na carga; buffers do inventário para 300 entradas; tabelas de texto do locale ativo e da cadeia de fallback carregadas; atlas de fonte estático (tamanho a medir com a fonte final).
- **Load Time**: localizador como participante de prontidão; pré-carga das tabelas e resolução dos `TextHandle` entram na F2 do GDD 59 (meta de 1,65 s da arena). A construção dos documentos acontece no Carregando.
- **GPU**: painéis de tela com poucos elementos; sem passes extras de pós.
- **Network**: não se aplica.

## Migration Plan
Nenhum código existente. Primeiro sprint de UI: criar `PS_Hud`, `PS_Menus`, `PS_Sistema` e o `RealmTheme.tss` como assets; a validação de Editor do §1 (painel em todo `UIDocument`, nenhum `EventSystem`); o `ITextLocalizer` com as três tabelas; e repetir a parte do HUD do ADR-006, item 3, no spike com o painel autorado. O HUD entra com o épico 50; as telas de sistema com o épico 59; a tela de inventário depois do corte jogável, com os épicos 35 e 36 e o ADR-012.

## Validation Criteria
- EditMode: `BarMath` reproduz o CA 1 do GDD 50 (129,12 em 0,25 s; 154,49 ± 0,1 em 0,75 s a 60 Hz); view models falsos cobrem os CAs 2–7 e 9 do GDD 50.
- PlayMode: abrir a pausa oculta o HUD e despausar o mostra no mesmo quadro (CA 6); o HUD não recebe nenhum contrato de escrita (CA 7).
- PlayMode: CAs 13–15 do GDD 35 (`marcar_vistas`: 12 de 30 visíveis numa chamada; rolagem marca o resto; item novo com a tela aberta marcado no quadro seguinte).
- Player de desenvolvimento: 0 B de GC por quadro e ≤ 0,5 ms no HUD com chefe e alvo (verificações 3 e 4).
- Capturas retidas em `production/qa/evidence/`: HUD em 720p, 1080p e 1440p nas escalas 0,8 e 1,5 (CA 10 do GDD 50); contraste ≥ 4,5:1 e ≥ 3:1 (CA 11); glifo sob o HUD (ADR-006); telas de pausa, carregamento, derrota e erro (CA 22 do GDD 59); inventário no locale `pt-BR-x-30`.
- Navegação: as quatro telas de sistema e o inventário operados só com teclado, só com controle e só com mouse, com foco inicial correto (verificação 6).
- Localização: CA 17 do GDD 6 (fallback pt-BR; `[chave]` em desenvolvimento).

## Related
- Depende de: ADR-001, ADR-003, ADR-004, ADR-005, ADR-006, ADR-007, ADR-008, ADR-009 (todos Accepted).
- Emenda na aceitação: ADR-003 (etapa 7 do `LateUpdate`; *(Revisão TD de 2026-12-25)* gestos de pausa e de abrir o inventário no mapa `sistema`, mapa `ui` só com tela aberta), ADR-007 (contratos em Abstractions, novos asmdefs e *(Revisão TD de 2026-12-25)* a exceção nomeada de `Realm.Presentation.Menus` para os contratos de `MarkSeen` e do pedido de equipar). *(Revisão TD de 2026-12-25)* Abstractions ganha mais três tipos (`IUiCommandSource`, `UiGesture`, `InputSchemeKind`); o ADR-007 prevê dividir em `*.Contracts` quando passar de cerca de 30 tipos, e a lista atual já passou. Fica para a próxima revisão de arquitetura, sem bloquear este ADR.
- *(Revisão TD de 2026-12-25)* ADR-016 (pipeline de renderização, ~~Proposed~~ Accepted em 2026-12-25 — *nota de 2026-12-25, aceite do ADR-013: só o status do 016*): ordem dos passes depois do pós, 0,4 ms de GPU do HUD, upscaler (V7) para as verificações 1 e 8.
- Completa: ADR-006, verificação 3 (parte do HUD); ADR-008, TR-hud-002 (consumo pelos view models).
- Relacionado: ADR-012 (resultado do pedido de equipar, pendente); ADR-015 (Input; o esquema ativo usado nos rótulos é o mesmo que ele rastreia); ADR futuro de remapeamento e de pipeline de renderização (upscaler final na verificação 1).
- GDDs: `design/gdd/hud-de-combate.md`, `design/gdd/inventario.md`, `design/gdd/bootstrap-e-estados-de-jogo.md`, `design/gdd/banco-de-dados-de-conteudo.md`.
- UX: `design/ux/hud.md` (fecha a OQ 4; a OQ 5 vira a tabela do §6), `design/ux/inventario.md` (fecha a OQ 3; a OQ 4 foi fechada pela emenda do GDD 35; a OQ 5 vai para o ADR-012), `design/ux/interaction-patterns.md` (fecha a pergunta de API e a de foco preso em modal), `design/accessibility-requirements.md` (Basic).

## Revisão interna (não independente)

**unity-specialist — CONCERNS, incorporados:** U1 desligar `UIDocument` reconstrói a árvore (→ `display`); U2 animar `width` suja o layout (→ `style.scale`); U3 projeção de ponto atrás da câmera espelha (→ ocultar); U4 atlas dinâmico rasteriza no combate (→ atlas estático, verificação 11); U5 `EventSystem` na cena troca a rota de entrada e a rota do `InputSystemUIInputModule` não leva teclado ao UI Toolkit (→ nenhuma cena com `EventSystem`, verificação 6, Plano B); U6 `PanelSettings` posto por script não serializa (→ assets e validação); U7 `ListView` liga itens fora da vista (→ teste de `worldBound`); U8 pacote de localização arrasta Addressables 4.0.1 (→ sistema embutido).

**technical-director (TD-ADR) — CONCERNS, incorporados:** T1 onde a UI roda no quadro (→ etapa 7, emenda ao ADR-003 na aceitação); T2 escritas da UI sem lista fechada (→ tabela do §4 e matriz); T3 canais faltantes não podem virar leitura por quadro (→ tabela do §6; histórias bloqueadas até os donos declararem); T4 orçamento das telas pausadas (→ fora do combate, mas sem alocação por quadro); T5 contratos de Input para a Presentation sem referenciar `Unity.InputSystem` (→ `IUiCommandSource` em Abstractions); T6 dependência do ADR-012 na tela de inventário (→ Ordering Note).

## Revisão independente de engine (2026-12-25)

**Veredito: CONCERNS, sem bloqueio de aceite**, condicionado às verificações 6, 8 e 15 no spike. Lido: este ADR por inteiro, a documentação XML do 6000.7.1f1 (`UIElementsModule`, `LocalizationRuntimeModule`, `AccessibilityModule`), os `package.json` do módulo de localização e do pacote `com.unity.localization`, a documentação do pacote Input System 6.7, e os ADRs 003, 006, 007 e 016. Nenhum código foi executado.

**Confirmado:** `TextElement.SetText(int)`, `SetText(ReadOnlySpan<char>)` e as demais variantes, "sem alocar string gerenciada"; `RuntimePanelUtils.CameraTransformWorldToPanel`; `PanelSettings.renderMode/scaleMode/screenMatchMode/sortingOrder/themeStyleSheet`, `UIDocument.sortingOrder/panelSettings`; `IStyle.scale/translate/transformOrigin`; `NavigationMove/Submit/CancelEvent`; `Painter2D`; `virtualizationMethod`; `com.unity.modules.localizationruntime` 1.0.0 com `PreloadBehavior`, `ReferencedAssetProvider`, `Locale.FallbackCode`, `ResourceDatabase.GetLocalizedString` síncrono que devolve `null` sem tabela; `com.unity.localization` 2.0.0 depende de `com.unity.addressables` 4.0.1. Coerência com os ADRs 003 (relógios, `UiTime`, etapa pós-despachante), 006 (glifos em `AfterRenderingPostProcessing`, HUD por cima, `Anchor.Ui`), 007 (matriz, Input único dono de `Unity.InputSystem`) e 016 (HUD fora do URP, sem camera stacking), e com o GDD de acessibilidade (piso de 100% de texto, contraste).

**Problemas e correções aplicadas neste ADR:**
1. **Entrada sem `EventSystem` ancorada só em texto contraditório do pacote.** `KnownLimitations.md` exige `EventSystem`; `understand-ui-compatibility.md` diz que não. A API do 6.7 tem `PanelInputConfiguration.panelInputRedirection` (`Never`/`AutoSwitch`/`Always`). Corrigido no §9: componente com `Never`, e verificação 6 ampliada.
2. **Asset de ações:** a navegação nativa lê as ações de projeto (`InputSystem.actions`); o ADR-003 fala de um `InputActionAsset` com mapa `ui` próprio e ativado por estado. Corrigido no §9 (deve ser o asset de projeto e o mapa de UI que o UI Toolkit enxerga) e na verificação 6. É o maior risco de integração.
3. **Marcador dentro da caixa 16:9:** a projeção é em coordenadas do painel inteiro, e a caixa central desloca o marcador em ultrawide. Corrigido no §1 (camada de tela cheia).
4. **Pré-carga:** `PreloadSelectedLocaleAndFallbacks` só carrega tabelas marcadas no Editor. Corrigido no §8 e verificação 15.
5. **Meta de zero alocação e 0,5 ms:** realista para o código nosso (escala, translação, textos em cache); incerta para `Painter2D`, troca de texto e o trabalho interno do painel. O ADR-016 reserva 0,4 ms ao HUD contra 0,5 ms do GDD 50. Registrado no §10 e verificação 16; a meta não foi afrouxada. *(Revisão TD de 2026-12-25: os 0,4 ms são de GPU e os 0,5 ms de CPU; ver TD-5.)*
6. **Acessibilidade:** a pergunta sobre leitor de tela e nomes acessíveis ficava sem registro. Verificação 17 (não bloqueia o MVP).

**Não verificado (continua assim):** comportamento em execução de tudo o que está nas verificações 1–17; os nomes exatos dos campos de `PanelInputConfiguration` além da documentação XML; a documentação do 6.7 sobre prioridade de seletores de tema (só em resumo).

**Decisões autônomas (modo autônomo autorizado por Victor):** painéis por `sortingOrder` 0/100/200; altura de referência 1080 com `match = 1`; recarga por `Painter2D` com sprites como reserva; capacidade inicial do inventário em 300; `[chave]` também em release até o GDD 6 decidir; locale de teste `pt-BR-x-30`; abas por componente próprio em vez de `TabView`.

## Revisão TD independente (2026-12-25)

*(Revisão TD de 2026-12-25)* Gate TD-ADR, feita pelo technical-director como agente próprio, **independente** do autor e do revisor de engine. Foco: coerência com os ADRs 003, 004, 006, 007, 008 e 009 (Accepted) e com o ADR-016 (Proposed); emendas declaradas; lista fechada de escritas; dependências e ciclos; ADR-012; `design/ux/hud.md` e `design/ux/inventario.md`. `adr-dep-graph.sh`: o ADR-013 depende de 001, 003, 004, 005, 006, 007, 008 e 009, todos Accepted, e fica por último na ordem. Não há ciclo, e não há aresta para o ADR-012 (que não existe) nem para o 016.

**Veredito: CONCERNS.** A decisão é sólida: tecnologia, lugar no quadro (etapa 7 depois do despachante, coerente com as etapas 1 a 6 do ADR-003 e com o ADR-015, que não usa a etapa 7), view models por `IStepEventSink<T>` (ADR-008), canais existentes conferidos (`CombatStateChanged` no ADR-009, `HitResolved`/`ActorDied`/`PhaseThresholdReached` no ADR-001, `Anchor.Ui` no ADR-006). Correções aplicadas no texto:

- **TD-1** (ADR-003 × §9) O ADR-003 põe as teclas da pausa no mapa `ui`, que então ficaria ligado em Jogando, e o §9 supunha o mapa `ui` desligado no jogo. A navegação nativa do UI Toolkit receberia Navigate (WASD, setas) durante a luta. Corrigido com uma terceira emenda declarada ao ADR-003: gestos de pausa e de abrir o inventário no mapa `sistema`, mapa `ui` só com tela aberta. `IUiCommandSource` junta os dois mapas.
- **TD-2** (lista fechada furada) `IGameClock` e `IGameState` trazem `RequestPause`, `RequestSlowdown` e `RequestTransition`; o HUD que lesse o relógio receberia escrita, contra a regra 9 e o CA 7 do GDD 50. Corrigido: só o `IUiFrameDriver` os recebe; o HUD lê o `UiFrame`; as telas escrevem por `IUiSystemRequests` (nova interface), e `RequestSlowdown` fica fora do alcance da UI.
- **TD-3** (ADR-007/008) A proibição de `*.Writing` bateria no `MarkSeen` e no pedido de equipar, se os donos seguirem o padrão do ADR-008. Corrigido com uma exceção nomeada na matriz, só para `Realm.Presentation.Menus`.
- **TD-4** (ADR-004) A validação de prefabs, cenas e marcas de pré-carga usava `IDefinitionValidator<T>`, que exige `T : Definition`. Corrigido: `IPreprocessBuildWithReport` próprio em `Realm.Presentation.Ui.Editor`.
- **TD-5** (ADR-016 × GDD 50) "0,4 × 0,5 ms, vale o menor" misturava recursos: 0,4 ms é GPU (ADR-016 §8), 0,5 ms é CPU da thread principal (`architecture.md`). Os dois valem juntos. Corrigido no §10 e anotado na nota 5 da revisão de engine.
- **TD-6** (ADR-012) Os campos Enables e "depende para o equipar" sugeriam dependência nos dois sentidos. Fixado: sem dependência de aceite; a história do equipar espera o ADR-012, que deve declarar uma interface estreita de pedido, o resultado e o canal "equipamento mudou", sem depender deste ADR além disso.
- **TD-7** (`design/ux/hud.md` E6) A troca de alvo inicia as barras sem animação de perda. Explicitado no §6.
- **TD-8** (`design/ux/hud.md` E11, VS) O indicador fora da tela pediria ao HUD ler `RequestSignal`, que hoje só o despachante consome. Registrado como emenda futura ao ADR-006 e a este; não afeta o MVP.
- **TD-9** (verificações) Divisão entre bloqueio de aceite e validação depois do aceite, com gatilho de revisão por item.

Conferido sem problema com `design/ux/inventario.md`: pausa "menu de jogo" pedida ao abrir e retirada no início da saída; Esc fecha só o inventário (consumo único da borda); `marcar_vistas` em lote, no máximo uma chamada por quadro, com teste de área visível; abas próprias em vez de `TabView` (fecha a OQ 3); equipar só mostra "Equipado" ao receber o evento. Com `design/ux/hud.md`: tempos de avisos, tela de evento e recarga em `GameTime`; documento por bloco; caixa 16:9 com exceção para o marcador; OQ 4 fechada e OQ 5 transformada na tabela do §6. Abstractions já passou dos cerca de 30 tipos em que o ADR-007 prevê a divisão; está anotado em Related, sem bloquear este ADR.

**Verificações que bloqueiam a aceitação:** 1, 2, 6, 7+15, 8 básica e 9, no spike.

**O que ainda impede o aceite:** (1) essas verificações, com evidência em `production/qa/evidence/`; (2) a confirmação explícita de Victor (só o technical-director move o status, e só com ela). As emendas ao ADR-003 (etapa 7 e mapas) e ao ADR-007 (contratos, asmdefs, exceção de `Realm.Presentation.Menus`) entram só na aceitação.
