# Story 007: Matriz de assemblies e Check-Assemblies.ps1

> **Epic**: Estrutura de código, contratos e testes
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (AC 1, só a barreira 1) e ADR-007 §7
**Requirement**: `TR-debug-001` (parcial: barreira 1, referência a `*.DevTools` reprovada no CI; a varredura do build final fica no épico `debug`)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes
**ADR Decision Summary**: `tools/ci/assembly-matrix.json` lista as referências permitidas de cada asmdef, a partir da coluna "Depende de" da arquitetura; `tools/ci/Check-Assemblies.ps1` falha em 7 regras e precisa ser visto falhando.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Verificação 6 do ADR-007: confirmar o nome exato do assembly do Input System no 6.7 (pacote do núcleo) para a lista de externos permitidos. Referências `GUID:` resolvidas pelo `.meta` do asmdef.

**Control Manifest Rules (this layer)**:
- Required: todo asmdef `Realm.*` tem linha na matriz; dependências só para baixo
- Forbidden: runtime referenciando `*.DevTools`, `*.Editor`, `*.Authoring` de outro módulo ou `Realm.Tests.*` [runtime_references_devtools_assembly]
- Forbidden: aresta Input ↔ Camera (ADR-007 §7, ADR-005 C3)

---

## Acceptance Criteria

*Do ADR-007 §7, escopo desta story (revisado no QL-STORY-READY):*

- [x] `tools/ci/Check-Assemblies.ps1` sai com código ≠ 0 e mensagem com o nome do asmdef e o número da regra para cada uma das 7 regras do ADR-007 §7, e com 0 no projeto limpo, conferido por `tools/ci/tests/Test-CheckAssemblies.ps1` (PowerShell 5.1, sem Pester) com uma pasta de fixtures por regra; "tem engine" = asmdef sem `noEngineReferences: true` ou com referência externa `Unity*`/`UnityEngine*`

---

## Implementation Notes

*Do ADR-007 §7:*

- As 7 regras: (1) referência interna ou externa fora da matriz; (2) runtime referenciando `*.DevTools`, `*.Editor` ou `Realm.Tests.*`; (3) asmdef `Realm.*` sem linha na matriz; (4) runtime com `autoReferenced: true`; (5) nome em `InternalsVisibleTo` (lido dos `.cs`) sem asmdef correspondente; (6) módulo 5, 13, 15, 16 ou 58 sem `noEngineReferences: true` ou referenciando assembly com engine; (7) `.cs` fora de qualquer asmdef sob `Assets/`.
- Externos permitidos: `Unity.InputSystem` só para `Realm.Core.Input` e seus Authoring/DevTools; URP e VFX Graph só para Presentation; UI Toolkit e `Unity.Localization` só para os asmdefs de UI do ADR-013 (e o 56, se usar UI Toolkit); `Unity.PerformanceTesting` só para testes; `Unity.RenderPipelines.GPUDriven.Runtime` para quem configura o GPU Resident Drawer (emenda do ADR-016).
- A matriz nasce com as linhas de `Realm.Shared`, `Realm.Foundation.Abstractions`, `Realm.Foundation.Events` e dos asmdefs de teste. Cada épico acrescenta a sua linha ao criar o asmdef, junto com a coluna "Depende de" da `architecture.md`.
- Um caso das fixtures usa um asmdef no padrão do template da story 009: sem linha na matriz falha na regra 3; com a linha, passa.
- **Evidência documental** (não é critério de teste): o primeiro commit do script planta uma violação e registra a falha, e o nome do assembly do Input System no 6.7 é anotado. As duas coisas vão para `production/qa/evidence/estrutura-007-evidence.md`.
- **Desvio registrado:** o teste fica em `tools/ci/tests/`, fora de `Assets/Tests/`, porque é script de CI. O workflow de CI precisa rodar `Test-CheckAssemblies.ps1` e `Check-Assemblies.ps1`; sem isso a story não tem gate.

---

## Out of Scope

- Varredura do build final (Mono `Managed/`, IL2CPP `global-metadata.dat`/`GameAssembly.dll`): épico `debug`
- `link.xml` por nome completo e a validação que o compara com os asmdefs: épico `catalogo` (validador do ADR-004)

---

## Files

- `tools/ci/assembly-matrix.json`
- `tools/ci/Check-Assemblies.ps1`
- `tools/ci/tests/Test-CheckAssemblies.ps1`
- `tools/ci/tests/fixtures/regra-1/` … `regra-7/`, `limpo/`, `template/`
- `.github/workflows/` (passo que roda os dois scripts)
- `production/qa/evidence/estrutura-007-evidence.md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE na 2ª rodada, 2026-12-25):*

- **AC-1**: as 7 regras e o projeto limpo
  - Given: a pasta de fixture de cada regra de 1 a 7
  - When: o script roda
  - Then: exit ≠ 0 e a saída contém o nome do asmdef e "regra N"
  - Given: a fixture limpa
  - Then: exit 0
  - Given: asmdef no padrão da 009 sem linha na matriz
  - Then: a regra 3 falha; com a linha, passa
  - Edge cases: referência `GUID:` resolvida pelo `.meta`; regra 6 dispara para módulo puro referenciando asmdef sem `noEngineReferences` e também para externo `Unity*`; regra 5 lê o `InternalsVisibleTo` de um `.cs`; regra 7 dispara com um `.cs` solto em `Assets/`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `tools/ci/tests/Test-CheckAssemblies.ps1` must exist and pass (desvio aceito do test root da Unity: script de CI)
- Documental: `production/qa/evidence/estrutura-007-evidence.md`

**Status**: [x] Exists — `Test-CheckAssemblies.ps1` 14/14 PASS e `Check-Assemblies.ps1` OK (9 asmdefs) no projeto limpo, rodados no PowerShell 5.1 em 2026-12-25; registro em `production/qa/evidence/estrutura-007-evidence.md`

---

## Dependencies

- Depends on: `production/epics/estrutura/story-001-realm-shared.md`, `production/epics/estrutura/story-002-realm-foundation-abstractions.md`
- Unlocks: `production/epics/estrutura/story-009-nivel-de-api-e-template-de-asmdef.md` (caso de fixture do template)

## Completion Notes
**Completed**: 2026-12-25
**Criteria**: 1/1 passing (as 7 regras do ADR-007 §7 com fixture própria; projeto limpo sai com 0)
**Deviations**: ADVISORY — evidência de teste fora do test root da Unity (script de CI), desvio já aceito na story. ADVISORY — rodado só no Windows PowerShell 5.1; o job `assemblies` do `.github/workflows/tests.yml` (pwsh, windows-latest) ainda não rodou: o primeiro push mostra. ADVISORY — a remoção de `Assets/TutorialInfo` + `Assets/Readme.asset` (exigida pela regra 7, autorizada por Victor em 2026-12-25) entrou por engano no commit 6268c82 da estrutura-004. `pureModules` 13 (Defense) e 16 (Posture) seguem provisórios na matriz.
**Test Evidence**: `tools/ci/tests/Test-CheckAssemblies.ps1`, `production/qa/evidence/estrutura-007-evidence.md`
**Reviewed by**: lead-programmer (LP-CODE-REVIEW CONCERNS → corrigido: regra 6 com Authoring de outro módulo, fixtures faltantes, asserções mais estritas, WARN para pureModules); QL-TEST-COVERAGE (lacunas corrigidas e reconferidas pelo Igris)
