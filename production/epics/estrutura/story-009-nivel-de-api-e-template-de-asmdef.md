# Story 009: Nível de API .NET Standard 2.1 e template de módulo

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Ready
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

- [ ] `PlayerSettings.GetApiCompatibilityLevel(NamedBuildTarget.Standalone)` é .NET Standard 2.1, e o método por trás do menu Realm > Novo módulo cria `Assets/Game/<Camada>/<Módulo>/Realm.<Camada>.<Módulo>.asmdef` com `name` e `rootNamespace` iguais, `autoReferenced: false`, referências sem `GUID:` e opção `noEngineReferences`; camada fora de Foundation/Core/Feature/Presentation, módulo vazio ou com caractere fora de `[A-Za-z0-9]`, ou asmdef já existente não cria nem sobrescreve nada e devolve erro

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

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/estrutura/story-007-matriz-e-check-assemblies.md` (linha da matriz para o asmdef de Editor)
- Unlocks: os épicos de módulo usam o template para criar seus asmdefs
