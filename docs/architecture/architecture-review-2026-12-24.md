## Architecture Review Report
Date: 2026-12-24
Mode: full
Workflow: full
Engine: Unity 6000.7.1f1 (6.7 LTS), URP 17.7.0
GDDs Reviewed: 22 (MVP; mais systems-index, game-concept e a revisão cruzada lidos como contexto)
ADRs Reviewed: 10 (ADR-001 a ADR-010, todos Proposed)

Nota de receipt: o glob padrão `docs/architecture/adr-*.md` não acha nenhum arquivo (os ADRs se chamam `ADR-*.md`, achado E1). Por isso os ADRs foram carimbados também pelo glob `docs/architecture/ADR-*.md`. A próxima verificação de frescor precisa incluir os dois globs, ou os arquivos precisam ser renomeados antes dela.

Reviewed-Content-Hash: docs/architecture/adr-001-resolucao-de-acertos.md c99d2e9bdff00c5fb00901a4af210e1deb96941c
Reviewed-Content-Hash: docs/architecture/adr-002-execucao-de-acoes-e-animacao.md 616ac64b55a8d932a3e77a182bdf7c69a5d12862
Reviewed-Content-Hash: docs/architecture/adr-003-bootstrap-passo-de-simulacao-e-estados.md 1524d0dc77f2896821679c11e216f6653289e8db
Reviewed-Content-Hash: docs/architecture/adr-004-catalogo-de-conteudo.md 8f0f2b81c434f280afd6c9b6e6a3e7832f3a6565
Reviewed-Content-Hash: docs/architecture/adr-005-camera-propria-e-lock-on.md fbc2a3cce57f669b14c9183d25fec7cbec86aa47
Reviewed-Content-Hash: docs/architecture/adr-006-apresentacao-vfx-e-audio.md 79e351b145f305fa11d994ca4006b9d049f1532d
Reviewed-Content-Hash: docs/architecture/adr-007-estrutura-de-codigo-assemblies-debug-e-testes.md 10543d6615f607d0504983c5139a30978b76f884
Reviewed-Content-Hash: docs/architecture/adr-008-atributos-recursos-e-eventos-de-passo.md 4f072b76af94c7cbbed1015faf11a76ce93e79f1
Reviewed-Content-Hash: docs/architecture/adr-009-arbitragem-e-registro-de-atores.md 919dc65fff78a4c919d4e717b0b470619952f0fe
Reviewed-Content-Hash: docs/architecture/adr-010-fisica-camadas-capsulas-e-empurroes.md cc09aacc10b5a8ebf892f0d4795da6cfcf5b3087
Reviewed-Content-Hash: design/gdd/ataque-corpo-a-corpo.md c976c156b603c83bf9b8a3d5b0160b662e0c2cab
Reviewed-Content-Hash: design/gdd/atributos-modificadores-e-recursos.md 6c5cb46755fc8a60a784260f454ae5b3a3a687e2
Reviewed-Content-Hash: design/gdd/audio.md af81623e6c6ed3118ce9916d31ea5aebac93dd38
Reviewed-Content-Hash: design/gdd/banco-de-dados-de-conteudo.md db298731c6cafcaa1de916cdc39715e8b3c3815d
Reviewed-Content-Hash: design/gdd/bootstrap-e-estados-de-jogo.md 3bcf8608cf3e28a3e6b1f0a4ad266e4f59ae706c
Reviewed-Content-Hash: design/gdd/camera-e-lock-on.md 193527827048c07c928c75abe9e9b5514d985e63
Reviewed-Content-Hash: design/gdd/chefes.md 17827ef8904d74c8fd85e87ce620c6144ced9180
Reviewed-Content-Hash: design/gdd/controlador-de-animacao.md 183896a4e6ae5beaee28311de4bd918228a6a615
Reviewed-Content-Hash: design/gdd/dano-e-pipeline-de-acerto.md 50e120d6522885db754e82cda51dafb828fb9741
Reviewed-Content-Hash: design/gdd/debug-e-balanceamento.md 0073eb0f408d6e98c471bc647aeec62e2513e82f
Reviewed-Content-Hash: design/gdd/defesa-esquiva-parry-e-bloqueio.md ef0f730cbe88a01c692bfb11dba48b7fb562b5dc
Reviewed-Content-Hash: design/gdd/equipamento-modular-visivel.md fe93fab96cc74140281503b6320a5648d3e86762
Reviewed-Content-Hash: design/gdd/frame-data-e-arbitragem.md 7198bf349df1dfeb8d2f2b86cb21ba06a9ff3d9f
Reviewed-Content-Hash: design/gdd/game-concept.md 35e7a257ae2572722a56e9b1da1caa4bbab70064
Reviewed-Content-Hash: design/gdd/gdd-cross-review-2026-12-24.md 9e114e2bb98da82139e487e86f9486e07cc48c28
Reviewed-Content-Hash: design/gdd/hud-de-combate.md a1a74cd1b5f662097e7e9fc339c31a5f48b88cf7
Reviewed-Content-Hash: design/gdd/ia-de-inimigos.md 3bfa6c409a70478d1616bb2e5804213254ca3d80
Reviewed-Content-Hash: design/gdd/impacto-hit-stop-e-reacao.md dcf1126c8e78682cdbccbb6184fa4a0adcf7e9a6
Reviewed-Content-Hash: design/gdd/input-e-controlador-do-jogador.md 2403b20cbc7ca23f4524f8baddfb5bf6b1b3ee35
Reviewed-Content-Hash: design/gdd/inventario.md d3a403d8e346d5df61a4c22e4bdf3479367b96b5
Reviewed-Content-Hash: design/gdd/locomocao.md 9d36d17192a0526c4851afe812318ff4e3766a78
Reviewed-Content-Hash: design/gdd/loot-desenhado.md 96c365df23ed0db8fa179c9479f041bd9537ad73
Reviewed-Content-Hash: design/gdd/postura.md d5703f20cdd3588336ab778d5fa284d58a3b546d
Reviewed-Content-Hash: design/gdd/systems-index.md 5794cdd4be6c9694b027ed7dff39463dd85eee78
Reviewed-Content-Hash: design/gdd/vfx-e-particulas.md 6f856f8363fc20fa77bac8592ecb8626ab1f196d
Reviewed-Content-Hash: docs/architecture/tr-registry.yaml c8f28c491431a51bd420d922d23133165557f974
Reviewed-Content-Hash: docs/architecture/architecture.md d297c9174b36cb2f8ae556119855ab646de0e003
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

> **Revisor independente.** Este relatório foi produzido por um agente que não escreveu nenhum dos ADRs, por pedido de Victor. Modo de automação `guided`, executado em modo autônomo por autorização dele: cada pergunta da skill foi respondida com a opção recomendada e registrada em "Decisões autônomas", no fim.

### Traceability Summary
Total requirements: 93 (89 da linha de base provisória, IDs mantidos, + 4 novos)
✅ Covered (Accepted): 0
🟡 Covered (Proposed): 68
⚠️ Partial: 8
❌ Gaps: 17

Matriz completa: [requirements-traceability.md](requirements-traceability.md). Registro: `tr-registry.yaml` v2 (93 entradas, `registry.sh validate` sem erros).

**Correções à linha de base provisória** (`tr-baseline-provisorio.md`, que diz "64 cobertos / 25 GAP"):
- 7 requisitos marcados GAP já são cobertos pelos ADRs 007 e 008, que os citam por ID: TR-atributos-001, -002, TR-inventario-001, TR-debug-001, -004, TR-postura-003, TR-hud-002. A própria arquitetura-mestre (Required ADRs, itens 1 e 2) diz isso, mas a linha de base e a contagem "64/25" não foram atualizadas.
- TR-postura-001 apontava para o ADR-003; o dono é o ADR-008.
- Rebaixados para ⚠️ por conflito entre ADRs: TR-ataque-001 (C4) e TR-animacao-003 (C5). Rebaixado por parte sem ADR: TR-loot-004 (persistência VS).
- Elevados de GAP para ⚠️: TR-ia-004 (o ADR-009 já entrega as consultas), TR-hud-003 (o ADR-006 já fixa os glifos abaixo do HUD).
- Novos: TR-camera-005 (fade por dither, GDD 2), TR-bootstrap-006 (telas de sistema navegáveis, GDD 59), TR-catalogo-005 (`chave_nome` e tabela de localização, GDD 6), TR-inventario-004 (tela de inventário do MVP, GDD 35, regra 11). Nenhum ADR, nem o ADR-013 planejado (só HUD), cobre a tecnologia de UI das telas de sistema e do inventário.

### Coverage Gaps (no ADR exists)
  ❌ TR-input-003: input-e-controlador-do-jogador → Input → serviço de vibração (regra 13, **MVP**)
     Suggested ADR: "/architecture-decision ADR-015 Input: remapeamento e vibração" · Domain: Input · Engine Risk: MEDIUM (Input System é pacote do núcleo no 6.7; API de haptics não está na referência local)
  ❌ TR-input-004: Input → remapeamento persistido (VS) · mesmo ADR + Save · Risk: MEDIUM
  ❌ TR-atributos-004, TR-inventario-002: persistência (VS) · "/architecture-decision Save/load e versionamento de seções" · Risk: LOW
  ❌ TR-equipamento-001, -002, -003, -005: religação de skinned meshes por nome de osso, máscara/draw calls, validação de import, ponto de fixação · "/architecture-decision ADR-012 Equipamento modular" · Rendering/Animation · Risk: MEDIUM (`PlayerSettings.gpuSkinning` foi substituído por `meshDeformation` no 6.7, `deprecated-apis.md`)
  ❌ TR-ia-001, -002, -003, -005: NavMesh, percepção, decisão escalonada, RNG com semente · "/architecture-decision ADR-011 IA" · Navigation · Risk: **HIGH** (6.7 tornou `UnityEngine.Experimental.AI` obsoleto; `NavMeshQuery` → `NavWorld` + `NavQueryBuffer` em `Unity.AI.Navigation.LowLevel`, `breaking-changes.md` § 6.6 → 6.7; o pacote `com.unity.ai.navigation` não está no `manifest.json`)
  ❌ TR-loot-002, -003: objetos de coleta e interação · "/architecture-decision ADR-014 Interação e coleta" · Risk: LOW
  ❌ TR-hud-001, -004: HUD em UI Toolkit, acessibilidade e localização · "/architecture-decision ADR-013 HUD" · UI · Risk: MEDIUM (UI Toolkit do 6.7 só em resumo; Localization virou pacote do núcleo: `com.unity.modules.localizationruntime` já está no manifesto)
  ❌ TR-inventario-004: tela de inventário · ampliar o ADR-013 para "UI de runtime: HUD, telas de sistema e inventário" · Risk: MEDIUM

**Gaps em Foundation/Core:** só TR-input-003 (vibração, MVP) é Core e está sem ADR. É pequeno e não sustenta sozinho um FAIL; os outros gaps Core (TR-input-004, TR-atributos-004) são do VS.

### Cross-ADR Conflicts

Áreas propensas a conflito: `docs/consistency-failures.md` não existe, então não há histórico a consultar.

**C1 🔴 BLOQUEANTE — Ciclo de dependências que cobre 9 dos 10 ADRs**
Type: Dependency
`adr-dep-graph.sh` (rodado sobre uma cópia com nomes em minúsculas, ver E1) acha um único componente fortemente conexo com 001, 002, 003, 004, 005, 007, 008, 009 e 010. O 006 fica `BLOCKED_BY_CYCLE`. `ORDER: (none)`. Pares mútuos diretos: ADR-001 ↔ ADR-003, ADR-002 ↔ ADR-003, ADR-008 ↔ ADR-009, ADR-001 ↔ ADR-009.
Impact: nenhuma ordem de implementação pode ser derivada. `/create-epics`, `/story-readiness` e `/gate-check` leem esse grafo. "Aceitar juntos", dito em vários ADRs, resolve a aceitação, não a ordem do código.
Resolution (testada na cópia; o grafo fica acíclico com estes 4 cortes):
  1. ADR-003 `Depends On` → nenhum (001 e 002 passam a "Enables": o 003 só fornece as etapas que eles ocupam).
  2. ADR-002: tirar ADR-001 (a ordem do passo é do 003 e o `ActorId` é do 009).
  3. ADR-008: tirar a frase sobre o ADR-009 da linha `Depends On` (o 009 já emenda o 008).
  4. ADR-009: tirar ADR-001 (o 009 define o registro e o 001 o consome).
  Ordem resultante: 003 → 004 → 005 → 002 → 007 → 006 → 008 → 009 → 010 → 001.

**C2 🔴 BLOQUEANTE — Frame data sem engine não consegue chamar `PlayAction`**
Type: Integration
ADR-007 §3: `Realm.Core.FrameData` (5) tem `noEngineReferences: true` e só referencia Shared, Abstractions e módulos sem engine. Abstractions recebe `IActionClock` (só leitura), e não `IActionPlayer`.
ADR-002, Key Interfaces: `PlayAction` está em `IActionPlayer`, no assembly `Realm.Foundation.Animation` (com engine). A mesma interface expõe `SetLocomotionIntent(Vector2)`, um tipo da engine. Ela é por ator, sem `ActorId`.
ADR-009 §3: o 5 chama `PlayAction(...)` na etapa 2 e lê `PlayResult`.
Impact: o código do 5, como escrito, não compila. Contornar o problema tirando o `noEngineReferences` do 5 quebra a garantia do ADR-007 e o item 6 do `Check-Assemblies.ps1`.
Resolution options:
  1. Criar `IActionCommandSink { PlayResult PlayAction(ActorId, ActionId, bool isCancel); }` em Abstractions, com `PlayResult` em Shared. O ActionPlayer implementa e o 5 consome. Emenda ADR-002, ADR-007 e ADR-009. (Recomendado.)
  2. Dividir o `IActionPlayer` em uma parte sem engine (ordens, velocidade local) e outra com engine (intenção `Vector2`, que pode virar `Float2`).

**C3 🔴 BLOQUEANTE — Referência circular entre Input (1) e Câmera (2)**
Type: Dependency / Integration
Arquitetura-mestre (Dependências): `1 ─► 5,3,2`. O Input lê `ICameraState.Yaw` e o alvo travado para o instantâneo do passo.
ADR-005 item 9: o rig da câmera lê órbita, trava e gesto "a partir de um buffer de bordas e deltas de quadro **mantido pelo Input (1)**". Isso é 2 → 1. O ADR-007 §7 ainda restringe `Unity.InputSystem` a `Realm.Core.Input`, então a câmera não pode ler o Input System por conta própria.
Impact: com um asmdef por módulo (ADR-007), `Realm.Core.Input` ↔ `Realm.Core.Camera` é uma referência circular, e a Unity recusa isso. Nenhum dos dois módulos compila.
Resolution options:
  1. Pôr o contrato do buffer de entrada da câmera (`ICameraInputSource`: bordas e delta de órbita, tipos simples) em Abstractions. O Input implementa e a câmera consome. (Recomendado.)
  2. Inverter: a câmera expõe um sink para o qual o Input empurra, e o `ICameraState` vai para Abstractions. Ele usa `LockTarget` com `ActorId`, sem `Transform`. Já o `ILockOnCandidate` tem `Transform` e fica na câmera.

**C4 🔴 BLOQUEANTE — Espaço da pose do `ICombatSkeleton` e da raiz anterior**
Type: Integration contract
ADR-002 (Key Interfaces e Decisão): `ICombatSkeleton.GetBone/GetBonePrevious` devolve a posição lógica do osso "trilha de combate **×** Transform simulado", ou seja, já composta com a raiz, em espaço de mundo.
ADR-010 §5: o Ataque compõe a pose do `ICombatSkeleton` com a raiz. A pose atual vai com a raiz atual; a anterior vai com a raiz pós-`Move` do passo anterior, lida em `ILocomotionReader.GetPreviousSimulationPose`. Isso supõe uma pose local à raiz.
Impact: há dois jeitos de implementar e os dois quebram a varredura. Se o 4 compõe e o 12 compõe de novo, a raiz entra duas vezes. Se o 4 compõe a pose anterior com a raiz **atual**, aparece justamente o erro que o ADR-010 descreve: um atacante que avança por root motion varre errado. A detecção de golpes é o coração do Pilar 2.
Resolution: emendar o ADR-002 para dizer que `ICombatSkeleton` devolve pose **local à raiz** e que a composição com a raiz atual e a anterior é do 12, como no ADR-010. Aproveitar a mesma emenda para decidir o tipo: `UnityEngine.Pose` ou `Float3` mais rotação em Shared. Hoje o `HitPacket` usa `Float3` (ADR-001) e o 12 "pode ser sem engine" (ADR-010).

**C5 🔴 BLOQUEANTE — Quem aplica o giro do ator (yaw da raiz)**
Type: State ownership
ADR-002, "Ordem dentro do passo": no `Tick` do ActionPlayer, para cada ator, "(2) aplicar o giro permitido pela janela `giro` (5, regra 11); (3) … rotacioná-lo pela frente **já girada**". O `IActionPlayer`, porém, não recebe alvo de giro.
ADR-009 §5: "Giro e mobilidade são consultados pela **Locomoção (3)** na etapa 3, **depois do `Tick`**: `GetTurnLimit`". O alvo vem do instantâneo de entrada.
ADR-010 §2 e §6: só a Locomoção escreve a raiz (por `Move`/`Teleport`). A etapa 3 da Locomoção lista root motion, mobilidade, empurrão e gravidade, e nada sobre rotação.
Impact: dois donos possíveis para a rotação da raiz. Se o giro é aplicado depois do `Tick`, o `RootMotionDelta` daquele passo foi rotacionado pela frente antiga, contra o que o ADR-002 exige. Além disso, o `RootMotionDelta.YawDeg` (giro do clipe) e o giro por janela não têm regra de soma.
Resolution: fixar num ADR (emenda do ADR-010 ou do ADR-002) que a Locomoção é a dona do yaw da raiz e a ordem por ator dentro da etapa 3: (a) `Tick` do 4 avança o tempo; (b) a Locomoção aplica `YawDeg` mais o giro limitado por `GetTurnLimit`; (c) rotaciona o delta XZ pela frente nova; (d) chama `Move`. Isso exige separar o `Tick` em avanço e entrega do delta, ou fazer o 4 devolver o delta em espaço local à raiz.

**C6 (não bloqueante) — Nome da máscara de oclusão da câmera**
Type: Integration
ADR-005 (Decisão, itens 5–6, e Guidelines) usa a máscara `CameraOccluder`. A matriz do ADR-010 §1 não tem essa camada: a câmera consulta `Environment` e `EnvironmentNoCamera` existe para não ocluir. O ADR-010 não lista "Amends ADR-005".
Resolution: emendar o ADR-005 para dizer que "máscara `CameraOccluder`" é `1 << PhysicsLayers.Environment`.

**C7 (não bloqueante) — Texto interno do ADR-009 contradiz a própria Key Interfaces**
§3 e §4 dizem `IActionArbiter.Request` e `IActionArbiter.RequestForced`, mas a Key Interfaces define o `IActionArbiter` só como leitura e põe a escrita em `IActionRequestSink`/`IForcedRequestSink`. O diagrama diz `ActionEnded` e o texto, `ActionFinished`. As diretrizes estão numeradas 1–6, 12, 13, 7–11.

**C8 (não bloqueante) — A arquitetura-mestre ficou para trás do ADR-009**
`architecture.md`, API Boundaries: o `IActionArbiter` "provisório" tem um único `Request` para voluntário e forçado. O ADR-009 fechou o contrato de outra forma. O documento diz v1.3 "alinhada aos ADRs 009 e 010", mas o bloco não foi atualizado.

**C9 (não bloqueante) — Padrões de evento em dois níveis**
O ADR-002 usa `event Action<ActorId, ActionId> ActionFinished` e `IFrameEventSink` em lote no fim da etapa 3. O ADR-008 fixa `IStepEventSink<T>` na 6b para observadores, e o `ICameraState.LockChanged` (ADR-005) é um evento C# comum. São dois níveis legítimos (dentro do passo × observadores), mas nenhum ADR escreve a regra que diz qual usar. Recomendo uma linha no ADR-008.

**Orçamento de quadro (não bloqueante, arquitetura × GDDs)**
- IA: a arquitetura reserva 0,5 ms; o GDD 20 (F4 e AC) fixa ≤ 1,0 ms por quadro com 20 inimigos.
- VFX: a arquitetura dá 1,0 ms para toda a apresentação (áudio 0,5); o GDD 10, AC 11, fixa VFX ≤ 1,5 ms (meta 0,6).
- Input: o GDD 1 fixa ≤ 0,1 ms, sem linha no orçamento.
- Com os valores dos GDDs, a reserva cai de 2,4 ms para cerca de 0,8 ms com 1 passo. Com 2 passos, que a arquitetura já aceita consumir da reserva (1,3 ms), fica negativa.
- Os ADRs 008 (F5: "por quadro") e 010 ("por passo") também misturam unidades.

### ADR Dependency Order
Grafo atual: **sem ordem** (C1). Ordem recomendada depois dos 4 cortes de C1:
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
| dano-e-pipeline-de-acerto.md (seção de VFX/áudio, linha ~205) | "o Impacto (18) pede VFX e Áudio **a partir do 'acerto resolvido'**" | ADR-001 (Canais de passo do 15): o 18 pede pela `IPresentationQueue` **no estágio 6**; quem assina `HitResolved` não pede efeito de impacto. A regra 8 do mesmo GDD já foi emendada; esta frase ficou para trás | Revisar texto |
| ia-de-inimigos.md (F4 e AC de desempenho) | Orçamento ≤ 1,0 ms por quadro | Arquitetura-mestre, orçamento consolidado: IA 0,5 ms | Alinhar (GDD ou arquitetura) |
| vfx-e-particulas.md (AC 11) | VFX ≤ 1,5 ms | Arquitetura: apresentação inteira 1,0 ms, áudio 0,5 | Alinhar |

Não há flag de API de engine contra GDD. A mudança de NavMesh do 6.7 (`NavWorld`) não contradiz o GDD 20, que só exige "caminho calculado sem mover o ator". Ela pesa sobre o ADR-011, ainda não escrito.

### Engine Compatibility Issues

### Engine Audit Results
Engine: Unity 6000.7.1f1 (6.7 LTS), URP 17.7.0
ADRs with Engine Compatibility section: 10 / 10

Deprecated API References: nenhuma usada. As citações de `Resources.Load` (ADR-004, ADR-007), `isReadyToPlay`/`SetDSPBufferSize` (ADR-006), `Animator.Play` (ADR-002) e `GetInstanceID` (ADR-003, ADR-009) aparecem todas como proibições.

Stale Version References: nenhuma. Todos os ADRs miram 6000.7.1f1. Ressalva: os ADRs 002–006 e 010 citam módulos locais escritos para 6.3 (`modules/animation.md`, `physics.md`, `audio.md`, `rendering.md`, `plugins/addressables.md`, `plugins/cinemachine.md`), que nunca foram reverificados para 6.7. Os ADRs dizem isso e ligam o risco às verificações.

Post-Cutoff API Conflicts: nenhum entre ADRs. Os ADRs 003, 005 e 010 fazem as mesmas suposições sobre `SimulationMode.Script`, `autoSyncTransforms = false` e `SyncTransforms` na 3b.

**E1 (estrutural, não bloqueante para o conteúdo, bloqueante para as ferramentas)** — Os arquivos se chamam `ADR-NNN-*.md`, com maiúsculas e 3 dígitos. Os scripts do estúdio procuram `adr-*.md` com `find -name`, que diferencia maiúsculas. `adr-dep-graph.sh` informa `ADRS: 0` e `review-receipts.sh` informa `UNRESOLVED: docs/architecture/adr-*.md`. As skills que leem os ADRs por esse glob (`create-control-manifest`, `create-epics`, `story-readiness`, `gate-check`, `architecture-review`) vão concluir "nenhum ADR". Renomear para `adr-0001-…` (ou corrigir os scripts) antes do `/gate-check`.
**E2** — O ADR-001 não tem `## Summary`, `## Last Verified` nem `## Decision Makers`, e o título está fora do padrão ("# ADR 001 · …"). O texto original foi mantido e o retrofit vem acrescentado abaixo, com uma "Nota de leitura" que reinterpreta frases do texto original ("a física fornece contatos", "ordem de cadastro na cena", "preservar os contatos"). Funciona, mas um leitor que pare antes do retrofit implementa a versão errada. Recomendo reescrever a Decisão para que o texto já diga a forma final.

### Engine Specialist Findings
Lente Unity (`references/lens-engine.md`), aplicada pelo revisor, sem spawn:
1. **ADR-004 — Addressables ausente e falha de carga não tratada.** Não há `com.unity.addressables` no `manifest.json`. O ADR marca a versão como não verificada (verificação 1), o que está certo. Ele não trata a mudança do 6.2+, em que uma falha de carga lança exceção em vez de devolver nulo (`breaking-changes.md`, MEDIUM). O GDD 6, regra 10 ("consulta segura"), e as cargas por `AssetReference` dos sistemas donos precisam de uma regra de tratamento. Não bloqueante.
2. **ADR-004 × arquitetura, corte do MVP.** A seção "Viabilidade" da arquitetura planeja "ScriptableObjects por referência direta no primeiro corte". O ADR-004 diz **must never** e só admite referência direta como fallback se a verificação 1 falhar, "com débito registrado". Alinhar: ou o corte vira o fallback registrado do ADR-004, ou o ADR ganha a exceção. Não bloqueante.
3. **ADR-006 — Glifos em `AfterRenderingPostProcessing`.** No URP, esse evento vem antes da passada final (FXAA/upscaling e STP/FSR com render scale < 1). A afirmação "sem pós-processamento" vale para tonemapping, bloom e grading, mas é `unverified` para AA e upscaling finais: o glifo pode sair reamostrado. Acrescentar à verificação (3) a medição com o render scale e o AA do perfil alvo. O pacote VFX Graph também não está no manifesto (verificação 6). Não bloqueante.
4. **ADR-005 — Casts no `LateUpdate` com `SimulationMode.Script`.** Correto como está escrito: as consultas veem o estado da última 3b, e o ADR já pede `CheckSphere` contra a sobreposição inicial do `SphereCast` e um pivô recuado. Confirmado; não há outro achado além de C6.
5. **ADR-010 — Flag Static "por causa da renderização (batching)".** No 6.7 o Static Batching vem desligado em projetos URP novos e é incompatível com Surface Cache GI, que substitui o Enlighten (`deprecated-apis.md` § 6.6 → 6.7, resumo). A justificativa não se sustenta, e **nenhum ADR decide iluminação e GI, a configuração do URP Asset, sombras e pós**, embora a arquitetura reserve 8,0 ms "estimados" para o render e classifique Rendering como HIGH. Recomendo um ADR de pipeline de renderização (URP, GI Surface Cache × baked, sombras, pós, render scale e AA) antes do Nível 0. Não bloqueante para os ADRs atuais.
6. **ADR-003 — Ambiente confirmado no projeto.** `activeInputHandler: 1` (só Input System) e `com.unity.inputsystem 6.7.0` (pacote do núcleo) estão em `ProjectSettings`/`manifest.json`, o que cumpre na prática a verificação (6). `m_EnterPlayModeOptions: 1` confirma o Play Mode sem recarga de domínio. `Physics.simulationMode`/`SyncTransforms` continuam `unverified` na referência local, como o ADR diz.
7. **ADR-002 — Plano B e anti-padrões.** Não há uso de `Animator.Play`, `AnimationEvent` nem `StateMachineBehaviour`, e o Playables Delay removido no 6.7 está proibido explicitamente. A evidência local (`tools/animation/*Check.cs` em 6000.7.1f1) é boa. A camada aditiva Humanoid continua `unverified` (verificação 5) e é a maior incerteza de engine dos 10 ADRs.
8. **ADR-007 — Descoberta de DevTools por `AppDomain.GetAssemblies()`** só em `UNITY_EDITOR || DEVELOPMENT_BUILD`, com `AlwaysLinkAssembly` e `link.xml`. Correto para IL2CPP. Não há uso de `Find*`/`SendMessage`/`DontDestroyOnLoad` nos ADRs.
9. **Para os ADRs futuros:** ADR-011 deve usar a API `NavWorld`/`NavQueryBuffer` do 6.7 e instalar `com.unity.ai.navigation`. ADR-012 deve usar `PlayerSettings.meshDeformation`, porque `gpuSkinning` está obsoleto. ADR-013 deve tratar a Localization como pacote do núcleo.

### Architecture Document Coverage
- **Sistemas:** os 22 sistemas MVP do `systems-index.md` aparecem no mapa de camadas e no Module Ownership.
- **Arquitetura sem GDD:** "Registro de atores" (ADR-009) não tem GDD. É infraestrutura justificada pelo GDD 15, regra 9, e pelo ADR-001. Aceitável; registrar no `systems-index` como subsistema do 59 ou do 5.
- **Data flow, lacunas:** o caminho de vibração (18 → Input, GDD 1, regra 13) e o fluxo de coleta Loot → Inventário/Equipamento atômico (GDD 37) não aparecem. A linha "37 Loot depende de IA (20)" do Module Ownership não está no diagrama de dependências.
- **API boundaries:** o bloco "provisório" do `IActionArbiter` está desatualizado (C8). O `IActionPlayer` não tem contrato alcançável pelos módulos sem engine (C2).
- **Inconsistências internas do `architecture.md`:**
  - a seção ADR Audit (parágrafo depois da tabela) e Required ADRs, item 5, ainda pedem o retrofit do ADR-001, que já foi feito (755cca0);
  - a contagem "64 cobertos / 25 lacunas" está desatualizada (são 68 cobertos por ADR Proposed nesta revisão);
  - a linha `IPresentationQueue` da tabela de inversões ficou fora da tabela (depois do parágrafo "Não são inversões…") e não é renderizada como linha.

---

### Verdict: FAIL

Motivo: cinco conflitos bloqueantes entre ADRs (C1–C5). Quatro tornam o código impossível ou ambíguo como está escrito: C2 e C3 não compilam com a matriz do ADR-007, C4 e C5 deixam dono e contrato ambíguos no caminho golpe → dano. O quinto (C1) impede derivar a ordem de implementação. Mesmo sem eles, o veredito não passaria de CONCERNS: nenhum ADR está `Accepted`, todas as 68 coberturas são 🟡, e há 17 gaps e 8 parciais.

A boa notícia é que nenhum dos bloqueios pede trocar uma decisão. Todos se resolvem com emendas curtas e localizadas. A qualidade geral dos ADRs é alta: verificações explícitas, proibições claras e tratamento cuidadoso das mudanças do 6.7.

### Blocking Issues (must resolve before PASS)
1. **C1**: cortar 4 arestas de `Depends On` (003 → 001/002, 002 → 001, 008 → 009, 009 → 001) e rodar `adr-dep-graph.sh` de novo até sair um `ORDER:`.
2. **C2**: contrato `PlayAction` em Abstractions (emenda dos ADRs 002, 007 e 009).
3. **C3**: quebrar a referência circular entre Input e Câmera com um contrato em Abstractions (emenda dos ADRs 005 e 007 e da arquitetura).
4. **C4**: fixar o espaço da pose do `ICombatSkeleton` (local à raiz) e quem compõe (emenda do ADR-002).
5. **C5**: fixar o dono do yaw da raiz e a ordem por ator na etapa 3 (emenda do ADR-010 ou do 002).
6. **E1** (para as skills seguintes): normalizar os nomes dos arquivos de ADR para `adr-NNNN-*.md`, ou corrigir os scripts.

### Required ADRs
Por prioridade, da base para cima:
1. Emendas C1–C5 nos ADRs existentes (antes de aceitar qualquer um).
2. ADR de pipeline de renderização (URP, GI, sombras, pós, AA/render scale): antes do Nível 0 (achado 5 da lente).
3. ADR-015 Input: vibração (MVP) e remapeamento (VS): TR-input-003, -004.
4. ADR-011 IA: navegação (`NavWorld` do 6.7), percepção, decisão escalonada, RNG: TR-ia-001, -002, -003, -005, e a parte de TR-ia-004.
5. ADR-013 UI de runtime: HUD, telas de sistema e inventário: TR-hud-001, -003, -004, TR-bootstrap-006, TR-inventario-004, TR-catalogo-005.
6. ADR-012 Equipamento modular: TR-equipamento-001, -002, -003, -005.
7. ADR-014 Interação e coleta: TR-loot-002, -003.
8. Save/load (VS): TR-atributos-004, TR-inventario-002, a persistência de TR-input-004 e TR-loot-004.

### Vereditos por ADR
| ADR | Veredito | Problemas |
|---|---|---|
| ADR-001 Resolução de acertos | CONCERNS | C1 (ciclo 001 ↔ 003, 001 ↔ 009) **BLOQUEANTE**; E2 formato e texto original reinterpretado (não bloqueante) |
| ADR-002 Ações e animação | FAIL | C2 `IActionPlayer` inalcançável pelo 5 **BLOQUEANTE**; C4 espaço do `ICombatSkeleton` **BLOQUEANTE**; C5 giro dentro do `Tick` **BLOQUEANTE**; C1 (002 ↔ 003); aditiva Humanoid `unverified` (não bloqueante) |
| ADR-003 Bootstrap e passo | CONCERNS | C1 (depende de 001 e 002, que dependem dele) **BLOQUEANTE**; guideline final cita "registro de atores (ADR-001)" em vez de ADR-009 (não bloqueante); diagrama do `LateUpdate` sem os itens 3, 5 e 6 (não bloqueante) |
| ADR-004 Catálogo | CONCERNS | Addressables fora do manifesto e exceção de carga do 6.2+ não tratada (não bloqueante); conflito com o corte do MVP da arquitetura (não bloqueante); C1 (no ciclo pela 003) |
| ADR-005 Câmera | FAIL | C3 referência circular Input ↔ Câmera **BLOQUEANTE**; C6 máscara `CameraOccluder` × camadas do ADR-010 (não bloqueante) |
| ADR-006 VFX e áudio | CONCERNS | `BLOCKED_BY_CYCLE` (C1); glifos antes do AA/upscaling final `unverified` (não bloqueante); VFX Graph fora do manifesto (não bloqueante); orçamento de VFX × GDD 10 (não bloqueante) |
| ADR-007 Estrutura de código | CONCERNS | É a matriz contra a qual C2 e C3 falham. O ADR está certo, mas precisa receber os contratos novos em Abstractions. C1 (no ciclo) |
| ADR-008 Atributos e eventos | CONCERNS | C1 (008 ↔ 009) **BLOQUEANTE**; unidade de orçamento "por quadro" × "por passo" (não bloqueante); falta a regra de quando usar evento C# × `IStepEventSink` (C9, não bloqueante) |
| ADR-009 Arbitragem e registro | FAIL | C2 (chama `PlayAction` de um módulo sem engine) **BLOQUEANTE**; C5 (giro consultado pela Locomoção depois do `Tick`) **BLOQUEANTE**; C1 (009 ↔ 001, 009 ↔ 008); C7 texto × interfaces (não bloqueante) |
| ADR-010 Física | CONCERNS | C4 (composição com a raiz anterior supõe pose local) e C5 (não declara a rotação da raiz) **BLOQUEANTES em conjunto com o ADR-002**; justificativa de Static Batching obsoleta no 6.7 (não bloqueante); C6 |

### Decisões autônomas (modo guided, executado sem o dono)
- Freshness check: `RECEIPT: NONE` (não há relatório anterior) → revisão completa.
- Glob `adr-*.md` não acha os arquivos `ADR-*.md` → li os ADRs pelo nome real e rodei `adr-dep-graph.sh` numa cópia com nomes em minúsculas no scratchpad. Os originais não foram tocados. Registrado como E1.
- Os IDs provisórios da linha de base foram mantidos como permanentes (regra 2 da Fase 2; o registro estava vazio). Não houve pergunta de ambiguidade.
- Fase 5b, atualizar o `systems-index` com `Needs Revision`: escolhida a opção [C], não alterar. A instrução da revisão proíbe editar os GDDs, e os três flags são de texto e orçamento, não de mecânica.
- Fase 8: escolhida a opção [A], gravar os três arquivos. `docs/consistency-failures.md` não existe e não foi criado, conforme a skill.
- Nenhum ADR teve status alterado, nenhum ADR ou GDD foi editado, nenhum commit foi feito.
