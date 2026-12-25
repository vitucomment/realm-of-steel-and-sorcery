# Evidencia: estrutura-007 (matriz e Check-Assemblies)

Data: 2026-12-25. Story: `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`.

## Nome do assembly do Input System no 6.7

`Unity.InputSystem` (pacote `com.unity.inputsystem` 6.7.0, `Library/PackageCache/com.unity.inputsystem@4c49d908688c/InputSystem/Unity.InputSystem.asmdef`, campo `name`). Outros asmdefs do pacote: `InputSystemForUI`, `InputSystemForUI.Editor`; nenhum entra na matriz agora.

## Violacao plantada e falha registrada

Copia do `Assets/` do projeto em `C:\Users\victo\AppData\Local\Temp\claude\s\279380544239\scratchpad\s007\Assets`, com `Unity.InputSystem` acrescentado a `Realm.Foundation.Abstractions.asmdef` (regra 1) e um `Stray.cs` solto em `Assets/` (regra 7). Comando: `Check-Assemblies.ps1 -AssetsPath <copia>`.

```
[regra 1] Realm.Foundation.Abstractions: referencia externa Unity.InputSystem fora da matriz
[regra 7] Stray.cs: .cs fora de qualquer asmdef (Assembly-CSharp)
[regra 7] TutorialInfo\Editor\ReadmeEditor.cs: .cs fora de qualquer asmdef (Assembly-CSharp)
[regra 7] TutorialInfo\Readme.cs: .cs fora de qualquer asmdef (Assembly-CSharp)
Check-Assemblies: FALHOU (4 violacoes)
EXIT=1
```

(As duas linhas `TutorialInfo` sao violacoes reais da regra 7 do projeto, ver abaixo.) Cada regra tambem falha em sua fixture em `tools/ci/tests/fixtures/regra-N/`.

## Saida do teste (`powershell -NoProfile -File tools/ci/tests/Test-CheckAssemblies.ps1`)

```
PASS limpo (exit 0)
PASS regra-1 (exit 1, regra 1)
PASS regra-2 (exit 1, regra 2)
PASS regra-3 (exit 1, regra 3)
PASS regra-4 (exit 1, regra 4)
PASS regra-5 (exit 1, regra 5)
PASS regra-6 (exit 1, regra 6)
PASS regra-7 (exit 1, regra 7)
PASS template/sem-linha (exit 1, regra 3)
PASS template/com-linha (exit 0)
PASS regra-1 GUID e externo
Test-CheckAssemblies: tudo passou
EXIT=0
```

## Saida do check no projeto real

```
[regra 7] TutorialInfo\Editor\ReadmeEditor.cs: .cs fora de qualquer asmdef (Assembly-CSharp)
[regra 7] TutorialInfo\Readme.cs: .cs fora de qualquer asmdef (Assembly-CSharp)
Check-Assemblies: FALHOU (2 violacoes)
EXIT=1
```

Falha legitima da regra 7: `Assets/TutorialInfo/Readme.cs` e `Assets/TutorialInfo/Editor/ReadmeEditor.cs` (sobra do template da Unity) estao fora de asmdef. Resolucao fica com quem e dono de `Assets/` (remover `TutorialInfo` ou dar asmdef). O check limpo so e verde depois disso; sobre as fixtures, `limpo` sai 0.
