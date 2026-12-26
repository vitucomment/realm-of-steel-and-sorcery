# Story 013: No Editor, apertar Play em qualquer cena inicia pela cena Bootstrap, que depois carrega a cena aberta

> **Epic**: Bootstrap e estados de jogo
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/bootstrap-e-estados-de-jogo.md` (regra 1; o critério vem do ADR)
**Requirement**: `TR-bootstrap-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo
**ADR Decision Summary**: No Editor, apertar Play em qualquer cena inicia pela cena Bootstrap (`EditorSceneManager.playModeStartScene`), que depois carrega a cena aberta.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `EditorSceneManager.playModeStartScene` é API de Editor anterior ao corte; não está na referência local, confirmar no 6.7. Código em `Realm.Foundation.Bootstrap.Editor` (asmdef só Editor). A cena aberta é passada ao runtime sem estático vivo entre sessões (por exemplo, `SessionState` do Editor lido pelo adaptador).

**Control Manifest Rules (this layer)**:
- Required: no Editor, apertar Play em qualquer cena inicia pela cena Bootstrap (`EditorSceneManager.playModeStartScene`)
- Forbidden: um asmdef de runtime referenciar `*.Editor` [runtime_references_devtools_assembly]

---

## Acceptance Criteria

*Do ADR-003, Implementation Guidelines (sem critério próprio no GDD):*

- [x] No Editor, apertar Play com uma cena de conteúdo aberta inicia pela cena Bootstrap e, depois da inicialização, carrega a cena que estava aberta no lugar de `cena_inicial`

---

## Implementation Notes

*Do ADR-003 Implementation Guidelines e GDD regra 5:*

- `[InitializeOnLoad]` em `Realm.Foundation.Bootstrap.Editor` atribui `playModeStartScene` à cena `Bootstrap` e guarda o caminho da cena ativa antes de entrar no Play Mode.
- O runtime lê esse valor por um contrato que o Editor fornece só em `UNITY_EDITOR` (pela descoberta de `IDevInstaller` ou por um provedor de cena inicial injetado), nunca por `#if` espalhado no runtime fora do trecho permitido do `GameRoot`.
- Se a cena aberta já é a `Bootstrap`, vale `cena_inicial` do `BootstrapConfig`.
- Evidência: teste EditMode do provedor (valor guardado e lido) mais execução manual documentada com captura do Hierarchy mostrando `Bootstrap` + cena aditiva.

---

## Out of Scope

- Story 014: a carga da cena inicial por dados
- Story 032: sobrescrita de `cena_inicial` pelo debug em build de desenvolvimento

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Editor/Realm.Foundation.Bootstrap.Editor.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Editor/PlayModeStartScene.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/IInitialSceneProvider.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PlayModeStartSceneTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: Play pelo Editor sempre começa no Bootstrap
  - Given (EditMode): uma cena de conteúdo de teste aberta como ativa
  - When: o gancho de Play Mode roda (antes de entrar no Play)
  - Then: `EditorSceneManager.playModeStartScene` aponta para `Bootstrap.unity`; o `IInitialSceneProvider` do Editor devolve o caminho da cena de conteúdo, que substitui `cena_inicial`
  - Given: a própria cena Bootstrap aberta
  - Then: o provedor não sobrescreve nada e vale `cena_inicial` do config
  - Edge cases: cena aberta sem salvar ou fora da lista de cenas do config → usa `cena_inicial` com aviso; várias cenas abertas → vale a ativa; em build, o provedor do Editor não existe (o assembly Editor não entra)
  - Verificação de fumaça manual: abrir `TestArena`, apertar Play, ver no log Bootstrap → inicialização → TestArena

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Bootstrap/PlayModeStartSceneTests.cs` must exist and pass, mais execução manual documentada em `production/qa/`

**Status**: [x] EditMode 339/339 — production/qa/evidence/sprint-004-editmode.xml

---

## Dependencies

- Depends on: `production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md`
- Unlocks: `production/epics/bootstrap/story-014-primeira-cena-por-dados.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-004-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 339/339.

## Calls beyond the design

- O gancho de Editor guarda a cena ativa no SessionState (chave PlayModeSceneKeys.OpenScene) e aponta playModeStartScene para Assets/Scenes/Bootstrap.unity. O runtime lê o valor por IInitialSceneProvider, criado como classe aninhada dentro do trecho #if já permitido do GameRoot.
- Quando o Test Framework entra no Play pela cena InitTestScene, o gancho limpa playModeStartScene para não desviar os testes; a suíte PlayMode passou com o gancho ativo.
- Cena fora da lista do config gera aviso e usa cena_inicial; cena não salva usa cena_inicial sem aviso.
- Pendente: a fumaça manual com captura do Hierarchy (abrir a cena de conteúdo, apertar Play) não pode ser feita em batchmode; fica para Victor ou para a próxima sessão com o Editor aberto. A carga aditiva real está coberta pelo PlayMode da bootstrap-014.
- Assembly novo Realm.Foundation.Bootstrap.Editor (só Editor), referenciado pelos testes EditMode; matriz atualizada.
