# Evidencia: estrutura-007 (matriz e Check-Assemblies)

Data: 2026-12-25. Story: `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`.

## Nome do assembly do Input System no 6.7

`Unity.InputSystem` (pacote `com.unity.inputsystem` 6.7.0, `Library/PackageCache/com.unity.inputsystem@4c49d908688c/InputSystem/Unity.InputSystem.asmdef`, campo `name`). Outros asmdefs do pacote: `InputSystemForUI`, `InputSystemForUI.Editor`; nenhum entra na matriz agora.

## Violacao plantada e falha registrada

Copia do `Assets/` do projeto em `C:\Users\victo\AppData\Local\Temp\claude\s\279380544239\scratchpad\s007b\Assets`, com `Unity.InputSystem` acrescentado a `Realm.Foundation.Abstractions.asmdef` (regra 1) e um `Stray.cs` solto em `Assets/` (regra 7). Comando: `Check-Assemblies.ps1 -AssetsPath <copia>`.

```
WARN pureModules: Realm.Core.FrameData sem asmdef correspondente (ainda nao criado?)
WARN pureModules: Realm.Core.Defense sem asmdef correspondente (ainda nao criado?)
WARN pureModules: Realm.Core.Damage sem asmdef correspondente (ainda nao criado?)
WARN pureModules: Realm.Core.Posture sem asmdef correspondente (ainda nao criado?)
WARN pureModules: Realm.Core.Attributes sem asmdef correspondente (ainda nao criado?)
[regra 1] Realm.Foundation.Abstractions: referencia externa Unity.InputSystem fora da matriz
[regra 7] Stray.cs: .cs fora de qualquer asmdef (Assembly-CSharp)
Check-Assemblies: FALHOU (2 violacoes)
EXIT=1
```

Cada regra tambem falha na sua fixture em `tools/ci/tests/fixtures/regra-N/` (e `regra-3-duplicado`, `regra-3-sem-nome`).

## Remocao do TutorialInfo

Na primeira execucao no projeto real, a regra 7 pegou `Assets/TutorialInfo/Readme.cs` e `Assets/TutorialInfo/Editor/ReadmeEditor.cs` (sobra do template da Unity, fora de asmdef). Remocao autorizada por Victor em 2026-12-25; a pasta `Assets/TutorialInfo` foi removida e o check ficou verde.

## Saida do teste final (`powershell -NoProfile -File tools/ci/tests/Test-CheckAssemblies.ps1`)

```
PASS limpo (exit 0)
PASS isencoes (exit 0)
PASS ignorados (exit 0)
PASS template/com-linha (exit 0)
PASS regra-1 (exit 1)
PASS regra-2 (exit 1)
PASS regra-3 (exit 1)
PASS regra-3-duplicado (exit 1)
PASS regra-3-sem-nome (exit 1)
PASS regra-4 (exit 1)
PASS regra-5 (exit 1)
PASS regra-6 (exit 1)
PASS regra-7 (exit 1)
PASS template/sem-linha (exit 1)
Test-CheckAssemblies: tudo passou
EXIT=0
```

## Saida do check no projeto real (limpo)

```
WARN pureModules: Realm.Core.FrameData sem asmdef correspondente (ainda nao criado?)
WARN pureModules: Realm.Core.Defense sem asmdef correspondente (ainda nao criado?)
WARN pureModules: Realm.Core.Damage sem asmdef correspondente (ainda nao criado?)
WARN pureModules: Realm.Core.Posture sem asmdef correspondente (ainda nao criado?)
WARN pureModules: Realm.Core.Attributes sem asmdef correspondente (ainda nao criado?)
Check-Assemblies: OK (9 asmdefs)
EXIT=0
```
