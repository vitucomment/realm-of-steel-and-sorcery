# Story 025: Em build de desenvolvimento, Realm.Core.Input.DevTools implementa IDevHotkeySource sobre o mapa debug e entrega cada borda Console, Panels, Overlays, DebugPause e Step uma única vez por quadro

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (regra 2, mapa de debug) e `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 2; Interactions: Debug)
**Requirement**: `TR-input-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código, assemblies, debug e testes (§5, `*.DevTools`; matriz de externos), com ADR-003 §5 (mapa `debug`)
**ADR Decision Summary**: Cada módulo pode ter uma extensão `*.DevTools`, restrita a Editor e build de desenvolvimento, registrada no núcleo `Realm.Foundation.DevTools` por `DevInstaller`; `Unity.InputSystem` só é permitido a `Realm.Core.Input` e seus Authoring/DevTools, por isso o núcleo do debug lê os atalhos por `IDevHotkeySource` (decisão de 2026-12-25 na story 004 do épico `debug`) e a implementação real fica aqui.
**ADR Version**: ADR-007 2026-12-24; ADR-003 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `defineConstraints: ["UNITY_EDITOR || DEVELOPMENT_BUILD"]` e `[assembly: UnityEngine.Scripting.AlwaysLinkAssembly]` (ADR-007 §4–5). Teclas do mapa `debug` (story 001): ` ou F1 → Console, F2 → Panels, F3 → Overlays, F4 → DebugPause, F5 → Step. Quem liga o mapa `debug` é o Bootstrap (story 023 do épico `bootstrap`).

**Control Manifest Rules (this layer)**:
- Required: extensão `*.DevTools` lê o módulo só pela `I<Módulo>DevView` e escreve só por canais declarados (ADR-007, diretriz 9)
- Forbidden: runtime referenciando `*.DevTools` [runtime_references_devtools_assembly]
- Guardrail: custo zero no build final

---

## Acceptance Criteria

*Do GDD 56 regra 2, ADR-007 §5 e story 004 do épico `debug`, escopo desta story:*

- [ ] Num build de desenvolvimento (ou Editor) com o mapa `debug` ligado, apertar F2 faz o `IDevHotkeySource` registrado entregar a borda `Panels` em exatamente um quadro, e o mesmo vale para ` / F1 → `Console`, F3 → `Overlays`, F4 → `DebugPause` e F5 → `Step`; com o mapa desligado nenhuma borda sai; e num build final o assembly `Realm.Core.Input.DevTools` não existe

---

## Implementation Notes

*Do ADR-007 §5 e da story 004 do épico `debug`:*

- Asmdef `Realm.Core.Input.DevTools` em `Assets/Game/Core/Input/DevTools/`, referências: `Realm.Core.Input`, `Realm.Foundation.DevTools`, Shared, Abstractions e o Input System (permitido pela matriz para DevTools do Input).
- `InputDevHotkeySource : IDevHotkeySource` com bordas gravadas por callback do mapa `debug` e consumo único por quadro (mesmo padrão do `UiCommandSource`, story 018), registrado pelo `InputDevInstaller` (`[assembly: DevInstaller(..., Order ≥ 100)]`).
- Bordas do mapa `debug` nunca entram no buffer de gameplay.
- Teste PlayMode com `InputTestFixture` (Editor com foco); a exclusão do build final é verificada pela story 017 do épico `debug`.

---

## Out of Scope

- Máquina de estados do debug e efeitos de F4/F5 (épico `debug`, stories 004, 006 e 007)
- Story 026: painel Input

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/DevTools/Realm.Core.Input.DevTools.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/DevTools/InputDevInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Input/DevTools/InputDevHotkeySource.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/InputDevHotkeySourceTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `IDevHotkeySource` sobre o mapa `debug`, consumo único por quadro
  - Adaptador (PlayMode, Editor com foco): `InputTestFixture` com teclado virtual e o mapa `debug` ligado
  - Given: `InputDevHotkeySource` registrado pelo `InputDevInstaller`
  - When: F2 é apertado
  - Then: a borda `Panels` é entregue em exatamente um quadro e não no seguinte; o mesmo para ` e F1 → `Console`, F3 → `Overlays`, F4 → `DebugPause`, F5 → `Step`
  - Given: o mapa `debug` desligado
  - Then: nenhuma borda sai
  - Edge cases: nenhuma dessas bordas entra no buffer de gameplay; ` e F1 no mesmo quadro dão uma borda `Console` por tecla (registrar o comportamento escolhido); a ausência do assembly no build final é verificada pela story 017 do épico `debug`

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Input/InputDevHotkeySourceTests.cs` (Editor com foco): must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-001-asset-de-acoes-e-assembly-do-input.md`, `production/epics/debug/story-001-assembly-nucleo-devtools.md`, `production/epics/debug/story-004-estados-e-atalhos-do-debug.md`, `production/epics/bootstrap/story-023-mapas-de-acao-por-estado.md`
- Unlocks: `production/epics/input/story-026-painel-input-devtools.md`; uso real dos atalhos nas stories 005–007 de `production/epics/debug/`
