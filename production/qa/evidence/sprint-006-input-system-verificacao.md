# Verificação do Input System no 6000.7.1f1 (input-001)

Data: 2026-12-26. Verificado pelo Igris no Claude Code.

| Item | Valor | Fonte |
|---|---|---|
| Pacote | `com.unity.inputsystem` 6.7.0, `source: builtin` (pacote do núcleo) | `realm-of-steel-and-sorcery/Packages/manifest.json` linha 6; `packages-lock.json` |
| Nome do assembly de runtime | `Unity.InputSystem` | `Library/ScriptAssemblies/Unity.InputSystem.dll` |
| Outros assemblies do pacote | `Unity.InputSystem.ForUI`, `Unity.InputSystem.ForUI.Editor`, `Unity.InputSystem.TestFramework` | `Library/ScriptAssemblies` |
| Active Input Handling | `activeInputHandler: 1` (só Input System) | `ProjectSettings/ProjectSettings.asset` |
| Ações do projeto | `com.unity.input.settings.actions` aponta para o GUID `052faaac586de48259a63d0c4782560b`, hoje `Assets/Game/Core/Input/RealmInputActions.inputactions` (movido do `Assets/InputSystem_Actions.inputactions` padrão, mesmo GUID) | `ProjectSettings/EditorBuildSettings.asset` |
| Classe gerada | `Assets/Game/Core/Input/RealmInputActions.cs`, namespace `Realm.Core.Input`, pelo `InputActionImporter` (`generateWrapperCode: 1` no .meta) | importação em batchmode, `test-results/import.log` |

Matriz: `Realm.Core.Input` com externo `Unity.InputSystem`; `Realm.Tests.EditMode.Core` também recebe `Unity.InputSystem` para o teste do asset. `Check-Assemblies.ps1`: OK (23 asmdefs).
