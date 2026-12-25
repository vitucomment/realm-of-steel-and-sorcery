## Architecture Review Report
Date: 2026-12-25
Mode: full
Workflow: full
Engine: Unity 6000.7.1f1 (6.7 LTS), URP 17.7.0
GDDs Reviewed: 22 (MVP; mais systems-index, game-concept e a revisão cruzada lidos como contexto)
ADRs Reviewed: 10 (ADR-001 a ADR-010, todos Proposed)

Nota de receipt: os ADRs já se chamam `adr-NNN-*.md` (o achado E1 de 2026-12-24 está resolvido). O glob padrão resolve os 10 arquivos, e o receipt abaixo foi tirado **depois** das emendas C10–C13 desta revisão.

Reviewed-Content-Hash: docs/architecture/adr-001-resolucao-de-acertos.md c99d2e9bdff00c5fb00901a4af210e1deb96941c
Reviewed-Content-Hash: docs/architecture/adr-002-execucao-de-acoes-e-animacao.md 4430937c92a5089949823f1602f104e0d174d6cb
Reviewed-Content-Hash: docs/architecture/adr-003-bootstrap-passo-de-simulacao-e-estados.md 3969a55d36d4c7203a33ce0152b47e09a1aa68e7
Reviewed-Content-Hash: docs/architecture/adr-004-catalogo-de-conteudo.md 8f0f2b81c434f280afd6c9b6e6a3e7832f3a6565
Reviewed-Content-Hash: docs/architecture/adr-005-camera-propria-e-lock-on.md e6ec470d288626d2fe17ea7483cad6e856a1dc07
Reviewed-Content-Hash: docs/architecture/adr-006-apresentacao-vfx-e-audio.md 8efdadfaddfe77c10096535f3b3c63242ed6bd7b
Reviewed-Content-Hash: docs/architecture/adr-007-estrutura-de-codigo-assemblies-debug-e-testes.md 292b8ebb902b4ccc95b14a6b23549c3aba5d9081
Reviewed-Content-Hash: docs/architecture/adr-008-atributos-recursos-e-eventos-de-passo.md c3a1e2acb4b0e0dceb762efe1ed83355634e4f96
Reviewed-Content-Hash: docs/architecture/adr-009-arbitragem-e-registro-de-atores.md fe1c4a330ea14046e5c8864107e6c2ebdabb31d4
Reviewed-Content-Hash: docs/architecture/adr-010-fisica-camadas-capsulas-e-empurroes.md 2f3b2c1c880f94b9a871f324b8a1584f1e8a7016
Reviewed-Content-Hash: design/gdd/ataque-corpo-a-corpo.md c976c156b603c83bf9b8a3d5b0160b662e0c2cab
Reviewed-Content-Hash: design/gdd/atributos-modificadores-e-recursos.md 6c5cb46755fc8a60a784260f454ae5b3a3a687e2
Reviewed-Content-Hash: design/gdd/audio.md af81623e6c6ed3118ce9916d31ea5aebac93dd38
Reviewed-Content-Hash: design/gdd/banco-de-dados-de-conteudo.md db298731c6cafcaa1de916cdc39715e8b3c3815d
Reviewed-Content-Hash: design/gdd/bootstrap-e-estados-de-jogo.md 3bcf8608cf3e28a3e6b1f0a4ad266e4f59ae706c
Reviewed-Content-Hash: design/gdd/camera-e-lock-on.md 193527827048c07c928c75abe9e9b5514d985e63
Reviewed-Content-Hash: design/gdd/chefes.md 17827ef8904d74c8fd85e87ce620c6144ced9180
Reviewed-Content-Hash: design/gdd/controlador-de-animacao.md 183896a4e6ae5beaee28311de4bd918228a6a615
Reviewed-Content-Hash: design/gdd/dano-e-pipeline-de-acerto.md 0d34b729f1eecf8a2ac98b65ae6e8473ba352926
Reviewed-Content-Hash: design/gdd/debug-e-balanceamento.md 0073eb0f408d6e98c471bc647aeec62e2513e82f
Reviewed-Content-Hash: design/gdd/defesa-esquiva-parry-e-bloqueio.md ef0f730cbe88a01c692bfb11dba48b7fb562b5dc
Reviewed-Content-Hash: design/gdd/equipamento-modular-visivel.md fe93fab96cc74140281503b6320a5648d3e86762
Reviewed-Content-Hash: design/gdd/frame-data-e-arbitragem.md 7198bf349df1dfeb8d2f2b86cb21ba06a9ff3d9f
Reviewed-Content-Hash: design/gdd/game-concept.md 35e7a257ae2572722a56e9b1da1caa4bbab70064
Reviewed-Content-Hash: design/gdd/gdd-cross-review-2026-12-24.md f0a53f3b288bc400c27c214a4c1784dda33c6762
Reviewed-Content-Hash: design/gdd/hud-de-combate.md a1a74cd1b5f662097e7e9fc339c31a5f48b88cf7
Reviewed-Content-Hash: design/gdd/ia-de-inimigos.md 3bfa6c409a70478d1616bb2e5804213254ca3d80
Reviewed-Content-Hash: design/gdd/impacto-hit-stop-e-reacao.md dcf1126c8e78682cdbccbb6184fa4a0adcf7e9a6
Reviewed-Content-Hash: design/gdd/input-e-controlador-do-jogador.md 2403b20cbc7ca23f4524f8baddfb5bf6b1b3ee35
Reviewed-Content-Hash: design/gdd/inventario.md 8a253580e86c7d1c0a9008fc94cdcc2acb0aa5ec
Reviewed-Content-Hash: design/gdd/locomocao.md 9d36d17192a0526c4851afe812318ff4e3766a78
Reviewed-Content-Hash: design/gdd/loot-desenhado.md 96c365df23ed0db8fa179c9479f041bd9537ad73
Reviewed-Content-Hash: design/gdd/postura.md d5703f20cdd3588336ab778d5fa284d58a3b546d
Reviewed-Content-Hash: design/gdd/systems-index.md 5794cdd4be6c9694b027ed7dff39463dd85eee78
Reviewed-Content-Hash: design/gdd/vfx-e-particulas.md 6f856f8363fc20fa77bac8592ecb8626ab1f196d
Reviewed-Content-Hash: docs/architecture/tr-registry.yaml c8f28c491431a51bd420d922d23133165557f974
Reviewed-Content-Hash: docs/architecture/architecture.md 37b2988c40604839fab005d6393ad7b78b450623
Reviewed-Content-Hash: docs/engine-reference/unity/PLUGINS.md 8d99063a63269d629be11e9e00e9f460188b689a
Reviewed-Content-Hash: docs/engine-reference/unity/VERSION.md 7623a61e2447aa82a135dbc29e578c7e2c2a1fc4
Reviewed-Content-Hash: docs/engine-reference/unity/breaking-changes.md 51bc4a52f0f820c8e4cabf983f4591ee8b1305f4
Reviewed-Content-Hash: docs/engine-reference/unity/current-best-practices.md 78f45f8dce6258902954d45285df2acd75d7cb05
Reviewed-Content-Hash: docs/engine-reference/unity/deprecated-apis.md aaf3b541c962471a5f8c839ba497a7776d62912b
Reviewed-Content-Hash: docs/engine-reference/unity/modules/animation.md e0601eeba72565d71e1dd2a8bb267eb966d10a5f
Reviewed-Content-Hash: docs/engine-reference/unity/modules/audio.md 56c04c15cb9a356b87a27df5d0fcf67f18db9302
Reviewed-Content-Hash: docs/engine-reference/unity/modules/input.md 1b64a2381167d17c1b796d4d5f93a7e1fcc651e6
Reviewed-Content-Hash: docs/engine-reference/unity/modules/navigation.md 484a867a2fe1acf86b2071f7950b10afaab8ffab
Reviewed-Content-Hash: docs/engine-reference/unity/modules/networking.md ab0ada43362406731784044326eed68fd25aa3b1
Reviewed-Content-Hash: docs/engine-reference/unity/modules/physics.md 191e8d8d502363a99e80670942d251ef819a3976
Reviewed-Content-Hash: docs/engine-reference/unity/modules/rendering.md 292081320361b18c12715f7ed11dae2a38ba5f2d
Reviewed-Content-Hash: docs/engine-reference/unity/modules/ui.md 87de2ff30ce1c8d9499b6bcf084947201852e6ab
Reviewed-Content-Hash: project.yaml 2ff85a003106a96dafc0a33baabb470c0c311179
Reviewed-Content-Hash: .claude/docs/technical-preferences.md 8effb9e3a155f15c32ef4d0fbc3eda32394ddf1f
Reviewed-Content-Hash: .claude/skills/architecture-review/SKILL.md 8c1dd9d6f27f396e3b769b939de27d780d7c486a
Reviewed-Content-Hash: .claude/skills/architecture-review/references/1-load.md 9a65759ebdbb2cb1f9744775bfed18cb25e76347
Reviewed-Content-Hash: .claude/skills/architecture-review/references/2-extract-requirements.md d08ea0b0e9ab9760b0d8bfe0cd9115f0bc40f8e2
Reviewed-Content-Hash: .claude/skills/architecture-review/references/3-traceability.md bb7b6b65c5e5e5b8869fa692413aa831615dede7
Reviewed-Content-Hash: .claude/skills/architecture-review/references/4-conflicts.md 0d30f8173b23248a32523a365b606dd1ce9642ab
Reviewed-Content-Hash: .claude/skills/architecture-review/references/5-engine.md 9a0de3ccca214e473e9433450462e0c6e57f9de2
Reviewed-Content-Hash: .claude/skills/architecture-review/references/6-document-coverage.md dcce78482ec2ce60048989b6f9d1f797dd0a9a0e
Reviewed-Content-Hash: .claude/skills/architecture-review/references/7-report.md a43e17378df952791974dab5f10d7a98c16156fe
Reviewed-Content-Hash: .claude/skills/architecture-review/references/8-write.md bf6d8946fc7b9e19eda7f65503a5c8f593a0d2b1
Reviewed-Content-Hash: .claude/skills/architecture-review/references/9-handoff.md ade419da14b200ae3bc8d00ed3f2c04707a6275b
Reviewed-Content-Hash: .claude/skills/architecture-review/references/lens-engine.md d7770f2737d185cf51a338aaf550fa01b773fb07

---

> **Revisor independente, segunda rodada.** Este relatório verifica as emendas C1–C5 do commit 24b5ef8 contra o relatório de 2026-12-24 ([architecture-review-2026-12-24.md](architecture-review-2026-12-24.md)) e procura conflitos novos. Modo de automação `guided`, executado em modo autônomo por autorização de Victor: cada pergunta da skill foi respondida com a opção recomendada e registrada em "Decisões autônomas", no fim.

**Frescor.** `review-receipts.sh check` contra o relatório de 2026-12-24 (Mode `full`, Workflow `full`, cobre esta rodada): `CHANGED` os ADRs 002, 003, 005, 007, 008 e 009, os GDDs `dano-e-pipeline-de-acerto.md`, `inventario.md` e `gdd-cross-review-2026-12-24.md`, e o `architecture.md`. Como o `architecture.md` mudou, a skill recomenda revisão completa, que é o que foi pedido. Nenhum `UNRESOLVED` e nenhum `GONE`.

### Traceability Summary
Total requirements: 93 (nenhum TR-ID novo; nenhum texto de requisito mudou)
✅ Covered (Accepted): 0
🟡 Covered (Proposed): 70 (eram 68)
⚠️ Partial: 6 (eram 8)
❌ Gaps: 17 (iguais)

Mudanças na matriz ([requirements-traceability.md](requirements-traceability.md)):
- **TR-animacao-003** (root motion e giro Y): ⚠️ → 🟡. A emenda C5 do ADR-002 fixa a Locomoção como dona do yaw e o delta local à raiz; a emenda C10 desta revisão fecha o caminho de escrita no ADR-010.
- **TR-ataque-001** (varredura da pose anterior à atual): ⚠️ → 🟡. A emenda C4 do ADR-002 fixa a pose local à raiz, e o ADR-010 §5 compõe as duas raízes.
- TR-camera-001, TR-input-002 e TR-framedata-004 perderam a nota "ver conflito C2/C3".
- A emenda do GDD 35 (`marcar_vistas`, reserva de `acessorio`) cabe em TR-inventario-004 ("marca de novo"), que continua ❌ (sem ADR de UI de runtime). Não gera TR novo.

### Coverage Gaps (no ADR exists)
Iguais aos de 2026-12-24; nenhuma emenda criou ou fechou gap.
  ❌ TR-input-003: Input → serviço de vibração (regra 13, **MVP**, Core) · "/architecture-decision ADR-015 Input: remapeamento e vibração" · Input · Engine Risk: MEDIUM
  ❌ TR-input-004: remapeamento persistido (VS) · ADR-015 + Save · MEDIUM
  ❌ TR-atributos-004, TR-inventario-002: persistência (VS) · "/architecture-decision Save/load e versionamento de seções" · LOW
  ❌ TR-equipamento-001, -002, -003, -005 · "/architecture-decision ADR-012 Equipamento modular" · Rendering/Animation · MEDIUM (`gpuSkinning` → `meshDeformation` no 6.7)
  ❌ TR-ia-001, -002, -003, -005 · "/architecture-decision ADR-011 IA" · Navigation · **HIGH** (`NavWorld`/`NavQueryBuffer` no 6.7; `com.unity.ai.navigation` fora do manifesto)
  ❌ TR-loot-002, -003 · "/architecture-decision ADR-014 Interação e coleta" · LOW
  ❌ TR-hud-001, -004 · "/architecture-decision ADR-013 HUD" · UI · MEDIUM
  ❌ TR-inventario-004 · ADR-013 ampliado para "UI de runtime: HUD, telas de sistema e inventário" · MEDIUM

**Gaps em Foundation/Core:** só TR-input-003 (vibração, MVP). Continua pequeno demais para sustentar um FAIL sozinho, mas tem de ter ADR antes do épico de Input/Impacto.

### Cross-ADR Conflicts

Áreas propensas a conflito: `docs/consistency-failures.md` não existe.

#### Situação de C1–C5 (relatório de 2026-12-24)

| Conflito | Situação | Evidência |
|---|---|---|
| **C1** Ciclo de dependências | ✅ **Resolvido** | `adr-dep-graph.sh`: `ADRS: 10`, nenhum `CYCLE`, nenhum `BLOCKED_BY_CYCLE`, nenhum `NO_DEPS_SECTION`/`UNFILLED_DEPS`. `ORDER: adr-003, adr-004, adr-005, adr-002, adr-007, adr-006, adr-008, adr-009, adr-010, adr-001`, igual à ordem prevista. Os 4 cortes estão nos ADRs 002, 003, 008 e 009, cada um com a justificativa no texto. |
| **C2** Frame data sem engine × `PlayAction` | ✅ **Resolvido** | ADR-002: `IActionCommandSink.PlayAction(ActorId, ActionId, bool)` em Abstractions, `PlayResult` em Shared, `SetLocomotionIntent(Float2)`, diretriz "o 5 nunca referencia `Realm.Foundation.Animation`". ADR-007 §2 e §3 registram a colocação. O ADR-009 chama `PlayAction` de forma genérica, sem citar `IActionPlayer`. |
| **C3** Referência circular Input ↔ Câmera | ✅ **Resolvido nos ADRs**; ⚠️ pendência no `architecture.md` | ADR-005 item 9 e Key Interfaces: `ICameraInputSource` e `ICameraState`/`LockTarget` (sem `Transform`) em Abstractions. ADR-007 §7 proíbe a aresta Input ↔ Camera. **Mas** o ADR-007 §1 e §7 dizem que a matriz de assemblies "sai da coluna Depende de" da arquitetura-mestre, e o `architecture.md` ainda tem `1 ─► 5,3,2` (Input depende da Câmera). Ver C14. |
| **C4** Espaço da pose do `ICombatSkeleton` | ✅ **Resolvido** | ADR-002: pose **local à raiz** em `PoseF`/`QuatF` (Shared), diretriz "must never compor com o Transform do ator", composição pelo Ataque (12) como no ADR-010 §5. `FrameEvent` passa a carregar `PoseF` local. Dois leitores secundários do esqueleto (ADR-005 e ADR-006) não tinham acompanhado a mudança; corrigidos por C11 e C12 abaixo. |
| **C5** Dono do yaw da raiz | ✅ **Resolvido**, completado por C10 | ADR-002: a Locomoção é a dona; ordem (a) `Tick` entrega delta local, (b) giro `YawDeg + clamp(yaw_intencao, ±GetTurnLimit × dt)`, (c) rotação do XZ pela frente nova, (d) `Move`. Unidades batem com o ADR-009 (`GetTurnLimit` em °/s de ação). Faltava, no ADR-010, o caminho de escrita do yaw e o yaw atual no `ILocomotionReader` (C10). |

C6 (máscara `CameraOccluder`) também foi resolvido pela emenda do ADR-005.

#### Conflitos novos

**C10 (novo, pequeno, emenda aplicada) — Caminho de escrita do yaw da raiz**
Type: State ownership / Integration
ADR-002 (emenda C5): a Locomoção escreve o yaw da raiz a cada passo, na etapa 3.
ADR-010 §2: "Escrita da raiz fora do `Move`: só por `Teleport`", e o `Teleport` zera empurrão e velocidade vertical, pula a separação e iguala a raiz anterior à nova. A etapa 3 da §6 não tinha giro. O `ILocomotionReader` só expunha a posição atual, mas o 12 precisa de posição **e yaw** atuais para compor a pose atual (§5).
Impact: escrever o yaw por `Teleport` a cada passo apagaria o empurrão e quebraria a varredura de golpes, porque a raiz anterior ficaria igual à nova. Fora disso, não existia caminho permitido.
Resolution (aplicada, "Emenda de 2026-12-25, revisão independente C10"): ADR-010 §2 ganha "Yaw da raiz por passo" (rotação só em Y da raiz pela Locomoção, antes do `Move`, sem os efeitos do `Teleport`); §6 etapa 3 ganha "guardar raiz anterior (posição e yaw) → giro e rotação do delta"; `ILocomotionReader.GetSimulationYaw`; linha "Amended By". No ADR-002, uma nota diz que a fórmula (b) vale no regime Em ação e que, em Livre e Guarda, vale a F3 do GDD 3 (`vel_giro_livre`, `vel_giro_guarda`). Antes, "para cada ator" com `GetTurnLimit = 0` fora da janela deixaria o ator sem giro andando livre.

**C11 (novo, pequeno, emenda aplicada) — `Anchor` com `Vector3` num assembly sem engine; âncora de osso local**
Type: Integration
ADR-009 moveu a `IPresentationQueue` para `Realm.Foundation.Abstractions` ("contrato igual"). O ADR-007 exige `noEngineReferences: true` nesse assembly. O `Anchor` do ADR-006 usa `World(Vector3)` e `Surface(Vector3, Vector3)`.
Além disso, o ADR-006 resolvia a âncora `Bone` "pelo `ICombatSkeleton`", que agora devolve pose local à raiz (C4).
Impact: Abstractions não compila (mesma classe de C2, que a revisão anterior não pegou aqui). Sem a composição com a raiz, os efeitos presos a ossos sairiam perto da origem do mundo.
Resolution (aplicada): o `Anchor` usa `Float3` (ADR-006, Key Interfaces); `Anchor`, `SignalType` e `ContinuousId` entram na lista de Abstractions do ADR-007; o ADR-006 diz que a âncora `Bone` compõe a pose local com a raiz de simulação do passo.

**C12 (novo, pequeno, emenda aplicada) — Quem lê o `ICameraState` e o esqueleto do alvo**
Type: Integration
ADR-005 item 8 e a diretriz: a simulação usa **só** o instantâneo de entrada. O diagrama do mesmo ADR e o comentário do ADR-007 listavam o Frame data (5) e a Locomoção (3) como leitores diretos do `ICameraState`. A diretriz também mandava usar "o `ICombatSkeleton` do alvo", sem dizer que a pose agora é local.
Resolution (aplicada): o diagrama do ADR-005 e o comentário do ADR-007 passam a dizer "1/10/50 leem; 3 e 5 só pelo instantâneo do 1". A diretriz do ADR-005 diz que o osso do alvo é composto com a raiz dele, lida em `ILocomotionReader`.

**C13 (novo, pequeno, emenda aplicada) — Tipos do `IActionArbiter` declarados no assembly errado**
Type: Integration (assemblies)
ADR-009, Key Interfaces: o `IActionArbiter` (leitura) está no bloco de `Realm.Foundation.Abstractions`, mas `WouldAccept`/`FramesUntilWindowAccepting` recebem `ActionRequest`, que é declarado no bloco de `Realm.Core.FrameData`. `CombatState` e `WindowKind` não têm assembly declarado.
Impact: Abstractions precisaria referenciar o 5, que referencia Abstractions. A Unity recusa essa referência circular (é anterior às emendas; a revisão de 2026-12-24 não pegou).
Resolution (aplicada): `CombatState`, `WindowKind`, `ActionRequest`, `ActionCategory` e `RequestSource` moram em Abstractions, junto do `IActionArbiter` (nota no ADR-009, linha da tabela do ADR-007). `ForcedRequest`, `ForcedKind` e `CombatStateChanged` ficam no 5.

**C14 (novo, não bloqueante para os ADRs, bloqueante para `/create-control-manifest`) — A arquitetura-mestre não acompanhou as emendas**
Type: Integration / documento-fonte
O ADR-007 §1 e §7 tiram a matriz de assemblies (`tools/ci/assembly-matrix.json`) da coluna "Depende de" e da tabela de inversões do `architecture.md`. Esse documento continua na v1.3 e o commit 24b5ef8 só trocou um nome de arquivo nele:
- Dependências: `1 ─► 5,3,2` (Input depende da Câmera), contra a regra Input ↔ Camera do ADR-007 §7 (C3);
- API Boundaries: `IActionPlayer.SetLocomotionIntent(Vector2)` e `PlayAction` sem `ActorId` (C2), `ICombatSkeleton` com `Pose` de mundo (C4), sem `IActionCommandSink`, `ICameraInputSource`, `PoseF`;
- Caminho do quadro, etapa 3: "ActionPlayer.Tick (4): t_acao, **giro**, RootMotionDelta" (C5);
- Invariante 4 ("tipos da engine nos contratos: `Vector2`, `Vector3`, `Pose`…"), que já não vale para os contratos de Abstractions;
- o `IActionArbiter` "provisório" (C8 antigo) e a contagem "64 cobertos / 25 lacunas".
Impact: quem gerar a matriz ou o control manifest a partir do `architecture.md` reintroduz C2, C3 e C4.
Resolution: atualizar o `architecture.md` para v1.4, alinhado às emendas C1–C5 e C10–C13. Não apliquei: a autorização desta revisão cobre emendas de texto em ADRs, não na arquitetura-mestre.

#### Pendências antigas, não bloqueantes (sem mudança)
- **C7**: o ADR-009 §3 e §4 ainda dizem `IActionArbiter.Request`/`RequestForced` (a escrita está em `IActionRequestSink`/`IForcedRequestSink`), o diagrama diz `ActionEnded` e o texto `ActionFinished`, e as diretrizes seguem numeradas 1–6, 12, 13, 7–11.
- **C8**: ver C14.
- **C9**: falta a regra de quando usar evento C# dentro do passo × `IStepEventSink<T>`.
- **ADR-003**: a diretriz final ainda diz "registro de atores (ADR-001)"; o dono é o ADR-009.
- **Orçamento**: IA 0,5 ms (arquitetura) × ≤ 1,0 ms (GDD 20); VFX 1,0 ms para toda a apresentação × ≤ 1,5 ms (GDD 10); Input ≤ 0,1 ms sem linha; ADR-008 "por quadro" × ADR-010 "por passo".
- **Mistura de tipos** (observação): o 12 vai compor `PoseF` (Shared) com `Vector3` do `ILocomotionReader` e o `RootMotionDelta` ainda usa `Vector2`. Compila, porque o 12, a Locomoção e o orquestrador têm engine, mas, se o épico do Ataque decidir pelo 12 sem engine (ADR-010 §5), o `ILocomotionReader` precisa de uma versão em `Float3`.

### ADR Dependency Order
`adr-dep-graph.sh`: 10 ADRs, 28 arestas, nenhum ciclo, nenhum ADR sem seção de dependências.
Foundation (sem dependências):
  1. ADR-003: Bootstrap, passo fixo e estados
Depende da Foundation:
  2. ADR-004: Catálogo (requer 003)
  3. ADR-005: Câmera (requer 003)
  4. ADR-002: Ações e animação (requer 003, 004)
  5. ADR-007: Estrutura de código (requer 003, 004)
Camada seguinte:
  6. ADR-006: VFX e áudio (requer 002, 003, 004, 005)
  7. ADR-008: Atributos e eventos de passo (requer 003, 004, 007)
  8. ADR-009: Arbitragem e registro (requer 002, 003, 004, 007, 008)
  9. ADR-010: Física (requer 002, 003, 005, 007, 009)
  10. ADR-001: Resolução de acertos (requer 003, 007, 008, 009, 010)
⚠️ Todos os ADRs dependem de ADRs ainda `Proposed`. Nenhum pode ser implementado com segurança antes do aceite.

### GDD Revision Flags (Architecture → Design Feedback)
| GDD | Assumption | Reality (from ADR/engine-reference) | Action |
|-----|-----------|--------------------------------------|--------|
| ia-de-inimigos.md (F4 e AC de desempenho) | Orçamento ≤ 1,0 ms por quadro | Arquitetura-mestre: IA 0,5 ms | Alinhar (GDD ou arquitetura) |
| vfx-e-particulas.md (AC 11) | VFX ≤ 1,5 ms | Arquitetura: apresentação inteira 1,0 ms, áudio 0,5 | Alinhar |

O flag de `dano-e-pipeline-de-acerto.md` (VFX/áudio "a partir do acerto resolvido") foi resolvido no commit 24b5ef8: a regra 8 agora diz que o efeito de impacto sai do 18 no estágio 6. Nenhum flag de API de engine contra GDD.

### Engine Compatibility Issues

### Engine Audit Results
Engine: Unity 6000.7.1f1 (6.7 LTS), URP 17.7.0
ADRs with Engine Compatibility section: 10 / 10

Deprecated API References: nenhuma usada. As emendas não introduziram APIs de engine. Elas trocaram tipos da engine (`Vector2`, `Pose`, `Vector3`) por tipos próprios de `Realm.Shared` (`Float2`, `PoseF`, `QuatF`, `Float3`) nos contratos sem engine.

Stale Version References: nenhuma. Os módulos locais escritos para 6.3 continuam sem reverificação para 6.7, como em 2026-12-24.

Post-Cutoff API Conflicts: nenhum.

### Engine Specialist Findings
Lente Unity (`references/lens-engine.md`), aplicada pelo revisor, sem spawn:
1. **C2, C3, C11 e C13 são a mesma família**: contrato num assembly com `noEngineReferences` usando tipo da engine ou de um assembly acima. A regra 6 do `Check-Assemblies.ps1` (ADR-007 §7) pega isso no CI, mas só quando o código existir. Recomendo que a primeira story de Foundation crie `Realm.Shared` e `Realm.Foundation.Abstractions` com **todos** os tipos listados no ADR-007 §2 e compile os dois sozinhos antes de qualquer módulo.
2. **ADR-010, escrita do yaw (C10).** `transform.rotation` na raiz de um `CharacterController` habilitado é seguro: a cápsula é vertical e simétrica em Y, então girar não muda o contato. Com `autoSyncTransforms = false`, a rotação só chega ao PhysX na 3b, e isso não afeta o `Move`, que usa a posição. O comportamento exato do `CharacterController` ao girar entre `Move`s no 6.7 é `unverified` na referência local (`modules/physics.md` é de 6.3). Vale incluir um caso no spike: girar 90° por passo e conferir que o `Move` seguinte parte da mesma posição.
3. **ADR-004** (Addressables fora do manifesto, exceção de carga do 6.2+), **ADR-006** (glifos antes do AA/upscaling final, `unverified`; VFX Graph fora do manifesto), **ADR-010** (justificativa de Static Batching obsoleta no 6.7) e a **falta de um ADR de pipeline de renderização** continuam como em 2026-12-24. Nenhuma emenda tratou esses pontos, e nenhum é bloqueante.
4. **ADR-002**: a camada aditiva Humanoid continua `unverified` (verificação 5). É a maior incerteza de engine dos 10 ADRs e é o alvo do spike em `prototypes/spike-adrs/`, que esta revisão não leu nem alterou.

### Architecture Document Coverage
- **Sistemas:** os 22 sistemas MVP do `systems-index.md` aparecem no mapa de camadas e no Module Ownership (sem mudança).
- **Arquitetura sem GDD:** "Registro de atores" (ADR-009). Continua aceitável.
- **Desatualizado frente aos ADRs emendados:** ver C14. É o achado principal desta fase.
- **Data flow, lacunas:** o caminho de vibração (18 → Input) e o fluxo de coleta Loot → Inventário/Equipamento continuam fora do diagrama.

---

### Verdict: CONCERNS

Motivo: os cinco conflitos bloqueantes de 2026-12-24 (C1–C5) estão resolvidos nos ADRs, e o grafo de dependências tem ordem. Os quatro conflitos novos que encontrei nos ADRs (C10–C13) eram pequenos e se resolveram com emendas de texto. Nenhum mudou uma decisão. Não resta conflito bloqueante entre ADRs.

O veredito não é PASS porque:
1. nenhum ADR está `Accepted`: as 70 coberturas são 🟡, o que limita o veredito a CONCERNS;
2. há 17 gaps e 6 parciais, um deles em Core e no MVP (TR-input-003, vibração);
3. a arquitetura-mestre, que alimenta a matriz de assemblies, está atrás das emendas (C14).

### Blocking Issues (must resolve before PASS)
Nenhum bloqueio de FAIL. Para chegar a PASS:
1. Aceitar os ADRs 001–010 (`/architecture-decision accept`), depois do spike de verificação. Esta revisão não aceitou nenhum.
2. Atualizar o `architecture.md` para v1.4 (C14) antes de `/create-control-manifest` e da matriz de assemblies.
3. Escrever o ADR-015 (vibração, MVP) e os ADRs de feature antes dos épicos correspondentes.

### Required ADRs
Por prioridade, da base para cima:
1. `architecture.md` v1.4 (não é ADR, mas vem antes de tudo o que gera a matriz).
2. ADR de pipeline de renderização (URP, GI Surface Cache × baked, sombras, pós, AA e render scale): antes do Nível 0.
3. ADR-015 Input: vibração (MVP) e remapeamento (VS): TR-input-003, -004.
4. ADR-011 IA: `NavWorld` do 6.7, percepção, decisão escalonada, RNG: TR-ia-001, -002, -003, -005, e a parte de TR-ia-004.
5. ADR-013 UI de runtime: HUD, telas de sistema e inventário: TR-hud-001, -003, -004, TR-bootstrap-006, TR-inventario-004, TR-catalogo-005.
6. ADR-012 Equipamento modular: TR-equipamento-001, -002, -003, -005.
7. ADR-014 Interação e coleta: TR-loot-002, -003.
8. Save/load (VS): TR-atributos-004, TR-inventario-002, a persistência de TR-input-004 e TR-loot-004.

### Vereditos por ADR
| ADR | Veredito | Problemas |
|---|---|---|
| ADR-001 Resolução de acertos | CONCERNS | Formato fora do padrão: sem `## Summary`, `## Last Verified` nem `## Decision Makers`, e texto original reinterpretado por "Nota de leitura" (E2, não bloqueante). C1 resolvido. |
| ADR-002 Ações e animação | CONCERNS | C2, C4 e C5 resolvidos; nota C10 (regimes Livre/Guarda) aplicada. A aditiva Humanoid continua `unverified`. |
| ADR-003 Bootstrap e passo | CONCERNS | C1 resolvido (raiz do grafo). A diretriz ainda cita "ADR-001" como dono do registro de atores (não bloqueante). |
| ADR-004 Catálogo | CONCERNS | Addressables fora do manifesto; exceção de carga do 6.2+; corte do MVP × "must never" (não bloqueantes). |
| ADR-005 Câmera | CONCERNS | C3 e C6 resolvidos; C12 aplicado. |
| ADR-006 VFX e áudio | CONCERNS | C11 aplicado (`Anchor` em `Float3`, âncora de osso composta com a raiz). Glifos × AA final `unverified`; VFX Graph fora do manifesto. |
| ADR-007 Estrutura de código | CONCERNS | Recebeu os contratos de C2, C3, C11 e C13. Depende do `architecture.md` v1.4 para a matriz (C14). |
| ADR-008 Atributos e eventos | CONCERNS | C1 resolvido. C9 e a unidade de orçamento continuam abertos (não bloqueantes). |
| ADR-009 Arbitragem e registro | CONCERNS | C1 e C2 resolvidos; C13 aplicado. C7 continua aberto (não bloqueante). |
| ADR-010 Física | CONCERNS | C4 e C5 fechados com o ADR-002; C10 aplicado. Static Batching obsoleto no 6.7 (não bloqueante). |

### Emendas aplicadas nesta revisão (todas marcadas "Emenda de 2026-12-25, revisão independente Cn")
| Arquivo | Conflito | O que mudou |
|---|---|---|
| `docs/architecture/adr-010-fisica-camadas-capsulas-e-empurroes.md` | C10 | Linha "Amended By"; §2 "Yaw da raiz por passo"; §6 etapa 3 com giro; `ILocomotionReader.GetSimulationYaw` |
| `docs/architecture/adr-002-execucao-de-acoes-e-animacao.md` | C10 | Nota: fórmula (b) só em Em ação; Livre/Guarda pela F3 do GDD 3; escrita do yaw pelo ADR-010 §2 |
| `docs/architecture/adr-006-apresentacao-vfx-e-audio.md` | C11 | `Anchor` com `Float3`; âncora `Bone` composta com a raiz |
| `docs/architecture/adr-005-camera-propria-e-lock-on.md` | C12 | Diagrama de leitores do `ICameraState`; diretriz do osso do alvo |
| `docs/architecture/adr-007-estrutura-de-codigo-assemblies-debug-e-testes.md` | C11, C12, C13 | Lista de Abstractions com `Anchor`, `SignalType`, `ContinuousId` e os tipos do `IActionArbiter`; comentário dos leitores do `ICameraState` |
| `docs/architecture/adr-009-arbitragem-e-registro-de-atores.md` | C13 | Nota de colocação dos tipos do `IActionArbiter` |

### Decisões autônomas (modo guided, executado sem o dono)
- **Freshness check**: o relatório anterior cobre esta rodada, mas o `architecture.md` mudou → revisão completa (opção recomendada pela skill, e a pedida).
- **Fase 2**: nenhum requisito novo nem reescrito. A emenda do GDD 35 cabe em TR-inventario-004. Não houve pergunta de ambiguidade.
- **Fase 4**: os conflitos C10–C13 completam emendas já decididas ou colocam tipos no assembly certo, sem mudar decisão nenhuma. Por isso apliquei as emendas de texto, como a instrução da revisão permite. C14 pede mudar a arquitetura-mestre, que está fora dessa autorização; só relatei.
- **Fase 5b**, atualizar o `systems-index` com `Needs Revision`: opção [C], não alterar. Os dois flags que restam são de orçamento, não de mecânica, e a revisão não edita GDDs.
- **Fase 8**: opção [A]. Gravei o relatório e atualizei o `requirements-traceability.md` (2 linhas de ⚠️ para 🟡, notas de C2/C3 tiradas, totais). O `tr-registry.yaml` **não foi alterado**: não há TR novo, reescrito nem deprecado, e a skill só manda escrever nesses casos. O `docs/registry/architecture.yaml` não foi alterado, porque a skill não manda. Ele está atrás das emendas: `play_action` ainda tem `PlayAction(ActionId, bool)` sem `ActorId`, `combat_bone_poses` não diz "local à raiz", e `locomotion_root.write_access` diz "só `Move` ou `Teleport`", sem a escrita do yaw de C10. Recomendo atualizar o registro junto com o `architecture.md` v1.4. `docs/consistency-failures.md` não existe e não foi criado.
- Nenhum ADR teve o status alterado (todos `Proposed`), nenhum GDD foi editado, nada foi feito em `prototypes/`, nenhum commit.
