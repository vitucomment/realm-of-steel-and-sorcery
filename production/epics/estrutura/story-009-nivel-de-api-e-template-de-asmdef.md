# Story 009: Nível de API .NET Standard 2.1 e template de módulo

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: — (épico sem GDD; fonte: ADR-007 §1)
**Requirement**: N/A — sem TR registrado; ADR-007 §1 (nível de API e asmdefs gerados por template)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes
**ADR Decision Summary**: API Compatibility .NET Standard 2.1 para todos os assemblies; os cerca de 40 asmdefs são gerados por um template do Editor que grava referências por nome, com `autoReferenced: false`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Confirmar no 6.7 o nome do valor do enum `ApiCompatibilityLevel` para .NET Standard 2.1 (`NET_Standard` ou `NET_Standard_2_0`/`2_1`) e a API `PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget)` antes de escrever o teste; ver `docs/engine-reference/unity/`.

**Control Manifest Rules (this layer)**:
- Required: todo asmdef de runtime com `autoReferenced: false`, referências por nome e linha na matriz
- Forbidden: namespace `Realm.*` terminando em `Debug`

---

## Acceptance Criteria

*Do ADR-007 §1, escopo desta story (revisado no QL-STORY-READY):*

- [x] `PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget.Standalone)` é .NET Standard 2.1, e o método por trás do menu Realm > Novo módulo cria `Assets/Game/<Camada>/<Módulo>/Realm.<Camada>.<Módulo>.asmdef` com `name` e `rootNamespace` iguais, `autoReferenced: false`, referências sem `GUID:` e opção `noEngineReferences`; camada fora de Foundation/Core/Feature/Presentation, módulo vazio ou com caractere fora de `[A-Za-z0-9]`, ou asmdef já existente não cria nem sobrescreve nada e devolve erro

---

## Implementation Notes

*Do ADR-007 §1, §5 e Implementation Guidelines:*

- O menu fica num assembly de Editor (`Realm.Foundation.DevTools.Editor` não: debug é outra coisa). Use um asmdef `Realm.Shared.Editor` ou `Realm.Tooling.Editor` com `includePlatforms: ["Editor"]`, com linha na matriz (story 007).
- Separe a lógica num método estático testável (`ModuleTemplate.Create(camada, módulo, semEngine, raiz)`) que devolve sucesso/erro; o `MenuItem` só chama esse método. O teste chama o método, não o menu.
- Lembre do sufixo: nenhum módulo pode terminar em `Debug` (Implementation Guideline 7). Incluir essa recusa é opcional, mas recomendado.
- O teste usa uma pasta temporária e a apaga no TearDown (exceção aceita à regra de "sem I/O de arquivo" dos testes unitários).
- Passar no `Check-Assemblies.ps1` é caso de fixture da story 007, não desta.

---

## Out of Scope

- Story 007: checagem do asmdef gerado contra a matriz
- Criação dos asmdefs de cada módulo: épicos de cada módulo (usando este template)

---

## Files

- `realm-of-steel-and-sorcery/ProjectSettings/ProjectSettings.asset` (nível de API)
- `realm-of-steel-and-sorcery/Assets/Game/Tooling/Editor/Realm.Tooling.Editor.asmdef`
- `realm-of-steel-and-sorcery/Assets/Game/Tooling/Editor/ModuleTemplate.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Tooling/Editor/ModuleTemplateWindow.cs` (janela do menu; acrescentado na revisão de 2026-12-25)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Tooling/ModuleTemplateTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE na 2ª rodada, 2026-12-25):*

- **AC-1**: nível de API e template
  - Then: `GetApiCompatibilityLevel(NamedBuildTarget.Standalone)` é o valor .NET Standard 2.1 do 6.7
  - Given: (Core, Damage)
  - When: o método do template roda numa pasta temporária
  - Then: cria `Assets/Game/Core/Damage/Realm.Core.Damage.asmdef` com `name` e `rootNamespace` iguais, `autoReferenced: false` e `references` sem `GUID:`; com a opção ligada, `noEngineReferences: true`
  - Edge cases: camada fora da lista, módulo vazio ou "Da-mage" não criam pasta nem arquivo e devolvem erro; asmdef já existente não é sobrescrito e devolve erro; a pasta temporária é apagada no TearDown

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Tooling/ModuleTemplateTests.cs`: must exist and pass

**Status**: [x] Exists — `ModuleTemplateTests.cs` 34/34 Passed (EditMode batchmode 2026-12-25; 159/159 no total) — `production/qa/evidence/estrutura-006-009-atores-001-editmode-results.xml`

---

## Dependencies

- Depends on: `production/epics/estrutura/story-007-matriz-e-check-assemblies.md` (linha da matriz para o asmdef de Editor)
- Unlocks: os épicos de módulo usam o template para criar seus asmdefs

---

## Completion Notes

*Provisório (2026-12-25, tools-programmer). Story não fechada: falta rodar o EditMode no editor.*

**Calls beyond the design** (decisões não ditas na story):
- Nível de API: `apiCompatibilityLevel: 6` (global) já era `NET_Standard`; o valor 6 = `ApiCompatibilityLevel.NET_Standard` ("Profile that targets .NET Standard 2.1" no `UnityEditor.CoreModule.xml` do 6000.7.1f1) foi confirmado compilando contra o `UnityEditor.CoreModule.dll` instalado. O mapa por plataforma estava vazio (`{}`); gravei `Standalone: 6` explícito para que `GetApiCompatibilityLevel(NamedBuildTarget.Standalone)` não dependa do padrão implícito. Outras plataformas ficam no padrão.
- `raiz` de `ModuleTemplate.Create` é a raiz do projeto (a pasta que contém `Assets/`), e `Assets/` precisa existir; sem ela, erro. Assim o caminho gravado é literalmente `Assets/Game/<Camada>/<Módulo>/...`, como no AC.
- Assinatura: `Create(layer, module, noEngineReferences, projectRoot, IReadOnlyList<string> references = null)` devolve `ModuleTemplateResult` (`Succeeded`, `AsmdefPath`, `Error`). O 5º parâmetro (referências por nome) não está na story; sem ele o critério "referências sem `GUID:`" seria vazio. Há uma sobrecarga `internal` com o gravador de texto injetável (`Action<string, string>`), usada só pelo teste de rollback; para isso `Realm.Tooling.Editor` concede `InternalsVisibleTo("Realm.Tests.EditMode.Foundation")`.
- Validação com `\z` nas regex (não `$`, que aceitaria `"Damage\n"` e `"Realm.Shared\n"`), dividida em camada/módulo, referências e destino.
- Recusas além do AC: módulo começando por dígito (namespace C# inválido), módulo terminando em `Debug` (guideline 7, recomendada na story), referência com caractere fora de nome de assembly (recusa `GUID:`), referência repetida ou ao próprio módulo, e pasta do módulo que já tem outro `.asmdef` (a Unity aceita um por pasta). Camada é comparada com grafia exata (`core` é recusado).
- Gravação atômica: `.tmp` ao lado e `File.Move` (que nunca sobrescreve); em falha (`IOException`, `UnauthorizedAccessException`, `ArgumentException`, `NotSupportedException`), apaga o `.tmp` se for arquivo e só as pastas que a própria chamada criou, se ficaram vazias. Raiz com caractere inválido vira erro, não exceção.
- O template não grava `.meta` (a Unity gera no `AssetDatabase.Refresh`) nem a linha da matriz; a janela lembra de acrescentá-la.
- Menu: `Realm > Novo módulo...` abre `ModuleTemplateWindow` (`internal`, arquivo próprio; camada, módulo, "Sem engine", referências separadas por vírgula, padrão `Realm.Shared, Realm.Foundation.Abstractions`). A criação, o diálogo de erro, o `AssetDatabase.Refresh` e o `Close` rodam em `EditorApplication.delayCall`, fora do `OnGUI`; o caminho do asset é derivado de `projectRoot` com `Path.GetRelativePath`.
- `Layers` e `DefaultReferences` são `ReadOnlyCollection<string>` (não arrays castáveis).
- Formato do asmdef gerado: o mesmo dos asmdefs do projeto (4 espaços, LF, UTF-8 sem BOM, campos na ordem da Unity), com `includePlatforms: []`.
- Asmdef `Realm.Tooling.Editor`: `includePlatforms: ["Editor"]`, `autoReferenced: false`, sem referências; namespace `Realm.Tooling.Editor`. Dentro desse namespace, o identificador `Editor` aponta para o namespace e não para `UnityEditor.Editor`: um inspetor futuro aqui precisa escrever `UnityEditor.Editor`.
- Matriz: linha nova `Realm.Tooling.Editor` (internal/external vazios) e `Realm.Tooling.Editor` acrescentado ao `internal` de `Realm.Tests.EditMode.Foundation`, porque o asmdef de teste passou a referenciá-lo (sem isso a regra 1 falha; a falha foi vista antes da correção).

## Closure (2026-12-25)
**Completed**: 2026-12-25
**Criteria**: 1/1 passing (todos os QA Test Cases + testes extras da revisão: `\n` final, rollback, referências inválidas, pasta de camada existente)
**Deviations**: ADVISORY — sem captura da janela `Realm > Novo módulo...` em `production/qa/evidence/` (story de lógica; a captura exige o Editor com GUI; fazer na primeira vez que o template for usado de verdade). ADVISORY — o teste de nível de API passaria também pelo padrão global (já 6): não prova que a entrada `Standalone: 6` editada à mão é a lida; conferir abrindo Player Settings uma vez. ADVISORY — ADR-007 emendado (§2, §6, Amended By) para `Realm.Tooling.Editor` e a referência dos testes de Foundation. ADVISORY — `InternalsVisibleTo("Realm.Tests.EditMode.Foundation")` em `ModuleTemplate.cs` para o gravador injetável do teste de rollback.
**Test Evidence**: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Tooling/ModuleTemplateTests.cs`
**Reviewed by**: lead-programmer (LP-CODE-REVIEW CONCERNS C1–C4 → corrigidos), QL-TEST-COVERAGE (GAPS G1–G3 → corrigidos; G4 registrado acima; G5 fica para o épico de módulos), engine (CONCERNS: APIs de Editor fora da referência — verificadas empiricamente: compilam contra 6000.7.1f1 e os testes passam no editor; `DisplayDialog`/`Refresh` movidos para `delayCall`)
