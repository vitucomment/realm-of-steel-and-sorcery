# Story 008: Asmdefs de teste conformes e execução por linha de comando

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-007 §6)
**Requirement**: N/A — sem TR registrado; Verification Required 3 e 5 do ADR-007
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes
**ADR Decision Summary**: Testes em assemblies por camada sob `Assets/Tests/`, com `overrideReferences` e nunit, `UNITY_INCLUDE_TESTS`, um `Realm.Tests.Support` comum e `Realm.Tests.PlayMode`; a execução em linha de comando tem de relatar `testcasecount > 0`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: `com.unity.test-framework` 1.9.0 e `com.unity.test-framework.performance` 6.7.0 são `builtin` no 6.7 (verificação 5 pendente). `optionalUnityReferences: ["TestAssemblies"]` é proibido. O batchmode falha por lock com o Editor aberto no projeto: rode com o projeto fechado.

**Control Manifest Rules (this layer)**:
- Required: testes sob `Assets/Tests/`; testes de combate com relógio falso e passo manual, sem `Time`, `WaitForSeconds` ou cena
- Forbidden: `optionalUnityReferences: ["TestAssemblies"]`

---

## Acceptance Criteria

*Do ADR-007 §6, escopo desta story (revisado no QL-STORY-READY):*

- [x] Os asmdefs de EditMode por camada referenciam Shared, Abstractions e `Realm.Tests.Support`, e eles, `Realm.Tests.PlayMode` e `Realm.Tests.Support` têm `overrideReferences: true` com `nunit.framework.dll` e `UNITY_INCLUDE_TESTS` (EditMode com `includePlatforms: ["Editor"]`); `Unity.exe -batchmode -runTests -testPlatform EditMode -testResults <xml>` gera XML com `testcasecount > 0` e pelo menos um caso por asmdef de EditMode; o `packages-lock.json` mostra `"source": "builtin"` para os dois pacotes de teste

---

## Implementation Notes

*Do ADR-007 §6:*

- Os asmdefs já existem desde o `/test-setup` (7fbc90d). Esta story os ajusta ao §6, sem recriar.
- `Realm.Tests.Support` referencia **só Shared e Abstractions** por enquanto. A referência a Bootstrap do §6 entra na primeira story do épico `bootstrap`, quando o asmdef existir (emenda de 2026-12-25 no ADR-007 §6).
- As referências aos módulos de cada camada entram nas stories de cada módulo, quando o asmdef dele existir.
- Um teste trivial por asmdef de EditMode (pode ser o da story 001 ou 002 nas camadas onde já houver) garante o `testcasecount` por asmdef. Nomes: classe `[Sistema]Tests`, método `[Cenário]_[Esperado]`.
- Guarde o XML de resultados como evidência.

---

## Out of Scope

- Workflow de CI com game-ci: já configurado (a99dc29); esta story só garante a execução local
- Referência Support → Bootstrap: épico `bootstrap`

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/*/Realm.Tests.EditMode.*.asmdef` (ajustes)
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Realm.Tests.PlayMode.asmdef` (ajustes)
- `realm-of-steel-and-sorcery/Assets/Tests/Support/Realm.Tests.Support.asmdef` (ajustes)
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/<Camada>/TestInfrastructure/*Tests.cs` (testes triviais onde faltarem)
- `production/qa/evidence/estrutura-008-editmode-results.xml`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE na 2ª rodada, 2026-12-25):*

- **AC-1**: conformidade e execução
  - Given: os asmdefs de EditMode por camada, PlayMode e Support
  - Then: os JSONs mostram `overrideReferences: true`, `nunit.framework.dll` e `UNITY_INCLUDE_TESTS`; EditMode tem `includePlatforms: ["Editor"]`; nenhum usa `optionalUnityReferences`
  - Then: `references` de cada asmdef de EditMode contém `Realm.Shared`, `Realm.Foundation.Abstractions` e `Realm.Tests.Support`; `Realm.Tests.Support` referencia só `Realm.Shared` e `Realm.Foundation.Abstractions` (decidido pelo Igris 2026-12-25)
  - Given: `-batchmode -runTests -testPlatform EditMode -testResults <xml>` com o projeto fechado
  - Then: o XML tem `testcasecount > 0` e cada asmdef de EditMode contribui com pelo menos 1 caso
  - Then: o `packages-lock.json` mostra `"source": "builtin"` nos dois pacotes de teste
  - Edge cases: com o Editor aberto no projeto, o batchmode falha por lock (documentar, não é falha da story)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `production/qa/evidence/estrutura-008-editmode-results.xml` (XML da execução) + checagem dos JSONs

**Status**: [x] Exists — `production/qa/evidence/estrutura-008-editmode-results.xml` (89/89 Passed: Core 1, Feature 1, Foundation 86, Presentation 1)

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md`
- Unlocks: None

## Completion Notes
**Completed**: 2026-12-25
**Criteria**: 1/1 passing (AC-1: os 8 itens conferidos pelo QL contra os arquivos)
**Deviations**: ADVISORY — o modo batchmode falha com lock se o Editor estiver com o projeto aberto: feche o Editor antes do comando. ADVISORY — PlayMode não foi rodado (o AC só exige EditMode); o primeiro teste PlayMode precisa de uma execução `-testPlatform PlayMode` própria como evidência. ADVISORY — o commit 6268c82 (estrutura-004) levou por engano a remoção já preparada de `Assets/TutorialInfo`; registrado, sem amend. Nota: o XML mostra `asserts="0"`, que parece ser o jeito como o runner do Unity relata (não verificado); o resultado vem de `result`/`failed`.
**Test Evidence**: `production/qa/evidence/estrutura-008-editmode-results.xml`
**Reviewed by**: lead-programmer (LP-CODE-REVIEW APPROVE); QL-TEST-COVERAGE ADEQUATE

## Calls beyond the design
Mantidas pelo Igris por delegação de Victor (modo automático, 2026-12-25); Victor pode mudar qualquer uma:
- `Realm.Tests.Support` referencia só Shared e Abstractions (sem módulos de produção) · kept 2026-12-25
- Teste trivial `EditModeRunner_DiscoversThisAssembly_RunsTest` em Core, Feature e Presentation para cada asmdef contribuir ≥ 1 caso · kept 2026-12-25
- Referência a `Realm.Foundation.Events` só no asmdef de Foundation; cada módulo acrescenta a sua na própria story · kept 2026-12-25
