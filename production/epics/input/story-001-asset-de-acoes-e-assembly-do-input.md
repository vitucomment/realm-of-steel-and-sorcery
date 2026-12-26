# Story 001: O asset de ações do projeto tem os mapas gameplay, ui, sistema e debug e os esquemas Teclado+Mouse e Controle com os padrões da regra 7, e a classe gerada compila em Realm.Core.Input com o assembly do Input System verificado no 6.7

> **Epic**: Input e controlador do jogador
> **Status**: Complete
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-26

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rules 1, 2, 3 e 7)
**Requirement**: `TR-input-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5, com a emenda do ADR-013), e ADR-007: Estrutura de código, assemblies, debug e testes (§2, código gerado, Verification 6)
**ADR Decision Summary**: Um único `InputActionAsset`, atribuído como ações do projeto pelo Editor, com os mapas `gameplay`, `ui`, `sistema` e `debug`; o mapa `ui` usa os nomes que o UI Toolkit espera e pausa/inventário ficam no `sistema`. A classe gerada mora em `Assets/Game/Core/Input/` para cair em `Realm.Core.Input`, o único asmdef (com Authoring/DevTools) que pode referenciar o assembly do Input System.
**ADR Version**: ADR-003 2026-12-25; ADR-007 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Input System é pacote do núcleo no 6.7 (resumo do upgrade guide); o nome exato do assembly para a matriz não está verificado (ADR-007, Verification 6) e a versão resolvida do `com.unity.inputsystem` no `manifest.json` também não (ADR-015, Verification 4). `InputSystem.actions` só aceita atribuição em Edit Mode (spike do ADR-013): o asset é atribuído e versionado pelo Editor, nunca por runtime. Active Input Handling = Input System (ADR-003, Verification 6).

**Control Manifest Rules (this layer)**:
- Required: gameplay consome entrada pelo buffer de bordas do Input (1)
- Forbidden: `Realm.Core.Input` e `Realm.Core.Camera` nunca se referenciam [input_camera_cross_reference]
- Forbidden: Input Manager legado (`Input.GetKey`, `GetAxis`) — Global Rules, Forbidden APIs
- Guardrail: `Unity.InputSystem` só nas referências de `Realm.Core.Input` e seus Authoring/DevTools (matriz)

---

## Acceptance Criteria

*Do GDD 1 (regras 1, 2, 3 e 7) e ADR-003 §5, escopo desta story:*

- [x] O `InputActionAsset` atribuído como ações do projeto tem os mapas `gameplay`, `ui` (Navigate, Submit, Cancel, Point, Click, ScrollWheel), `sistema` (pausa, inventário) e `debug` (` / F1, F2, F3, F4, F5), os esquemas Teclado+Mouse e Controle com os bindings padrão da regra 7, e a classe C# gerada compila dentro de `Realm.Core.Input`, cujo asmdef referencia o assembly do Input System pelo nome verificado no 6.7 e passa no `Check-Assemblies.ps1`

---

## Implementation Notes

*Do ADR-003 §5, ADR-007 §2 e §7 e ADR-013 §9:*

- Antes de tudo: registrar o nome real do assembly do Input System no 6000.7.1f1 (`Library/ScriptAssemblies` ou o `.asmdef` do pacote) e a versão resolvida em `Packages/manifest.json`; atualizar `tools/ci/assembly-matrix.json` só na linha de externos de `Realm.Core.Input` (a matriz é da story 007 do épico `estrutura`). Guardar a evidência em `production/qa/evidence/`.
- Asmdef `Realm.Core.Input` em `Assets/Game/Core/Input/`, a partir do template da story 009 do `estrutura`: com engine, referências `Realm.Shared`, `Realm.Foundation.Abstractions`, `Realm.Core.FrameData` (para `IActionRequestSink`, se a matriz confirmar) e o Input System. Nunca `Realm.Core.Camera`.
- Gameplay: Mover, Andar, Correr, Fraco, Forte, Esquiva, Defesa, Contramágica (reservada), Slot1–4 (no Controle, acorde LB + X/Y/B/A), Interagir, Trava e Órbita, com os bindings da tabela da regra 7. Inventário e Pausa vão para `sistema`, não para `gameplay` (emenda do ADR-013 ao ADR-003).
- `Generate C# Class` com saída dentro de `Assets/Game/Core/Input/`. O asset fica versionado como ações do projeto em `ProjectSettings`.
- Esta story não liga nem desliga mapas: quem faz isso é o `GameStateMachine` (épico `bootstrap`, story de mapas de ação por estado).
- Teste EditMode carrega o asset e confere mapas, ações, esquemas e um binding por ação de cada esquema contra uma tabela constante (fixture), não contra números soltos.

---

## Out of Scope

- Story 002: valores de ajuste e tabela gesto → pedido em dados
- Story 003: buffer de bordas e callbacks
- Ativação de mapas por estado (épico `bootstrap`)
- Remapeamento e sobrescritas (TR-input-004, Vertical Slice)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/Realm.Core.Input.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/RealmInputActions.inputactions`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/RealmInputActions.cs` (gerado)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputActionAssetTests.cs`
- `tools/ci/assembly-matrix.json` (só a linha de externos de `Realm.Core.Input`)
- `production/qa/evidence/` (nome do assembly e versão do pacote verificados)

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: asset de ações com 4 mapas, 2 esquemas, bindings da regra 7 e classe gerada em `Realm.Core.Input`
  - Given: o `InputActionAsset` atribuído como ações do projeto (lido no EditMode por `InputSystem.actions` ou pelo caminho versionado) e uma fixture constante com mapas, ações, esquemas e um binding por ação de cada esquema (tabela da regra 7)
  - When: `InputActionAssetTests` compara o asset com a fixture
  - Then: existem exatamente os mapas `gameplay`, `ui` (Navigate, Submit, Cancel, Point, Click, ScrollWheel), `sistema` (pausa, inventário) e `debug` (` / F1, F2, F3, F4, F5); os esquemas Teclado+Mouse e Controle; cada ação de gameplay tem o binding padrão da fixture em cada esquema; Pausa e Inventário não aparecem em `gameplay`
  - Given: o asmdef `Realm.Core.Input`
  - Then: o projeto compila com `RealmInputActions.cs` dentro de `Assets/Game/Core/Input/`; o asmdef referencia o Input System pelo nome registrado na nota de verificação em `production/qa/evidence/`, não referencia `Realm.Core.Camera`, e `Check-Assemblies.ps1` sai com código 0
  - Edge cases: ação extra ou faltando no asset faz o teste falhar nomeando a ação; binding de movimento sem processor de zona morta (stories 005/006); Contramágica existe mas é reservada; o teste é EditMode puro (sem eventos), então roda em `-batchmode` no CI

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/InputActionAssetTests.cs`: must exist and pass; `Check-Assemblies.ps1` verde com a linha do Input; nota de verificação em `production/qa/evidence/`

**Status**: [x] EditMode 437/437 — production/qa/evidence/sprint-006-editmode.xml

---

## Dependencies

- Depends on: `production/epics/estrutura/story-002-realm-foundation-abstractions.md`, `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`, `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md`
- Unlocks: todas as demais stories deste épico; `production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-006-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 437/437.

## Calls beyond the design

- Asset padrão do projeto movido (com o .meta, mesmo GUID) para Assets/Game/Core/Input/RealmInputActions.inputactions e reescrito; a atribuição de ações do projeto em EditorBuildSettings continua válida sem editar ProjectSettings
- Nomes das ações sem acento para a classe gerada: Contramagica, Orbita, Inventario; debug com Console (crase) e F1–F5
- Slots no Controle como composite OneModifier (LB + face); a disputa LB+X com Fraco fica para a story 003 (buffer de bordas)
- Realm.Tests.EditMode.Core referencia Unity.InputSystem e Realm.Core.Input (linha da matriz ampliada) para testar o asset
- Teste da classe gerada libera o asset com DestroyImmediate: o Dispose gerado usa Destroy, recusado no modo de edição
- Navigate da ui aceita WASD, setas, analógico e d-pad; Point, Click e ScrollWheel só no Teclado+Mouse
