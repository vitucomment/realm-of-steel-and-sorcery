# Story 017: Um build final não contém o assembly de debug nem os comandos

> **Epic**: Debug e balanceamento
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/debug-e-balanceamento.md` (Core Rule 1; Edge Case "build final contém referências ao assembly de debug"; Acceptance Criterion 1 [Build])
**Requirement**: `TR-debug-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-007: Estrutura de código: assemblies por módulo, debug condicional e testes (§5 "Como o build final fica limpo", Validation Criteria)
**ADR Decision Summary**: Duas barreiras: o `Check-Assemblies.ps1` reprova runtime que referencia `*.DevTools` (barreira principal, story 007 do épico `estrutura`), e o uso de tipo de `*.DevTools` em runtime não compila no Player. Esta story acrescenta a verificação do resultado: o build final não contém `Realm.Foundation.DevTools` nem os nomes dos comandos, em Mono e IL2CPP.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: No spike, o DAG de desenvolvimento trouxe `Realm.Foundation.DevTools.dll` e o final não (`production/qa/evidence/spike-adrs-2026-12-25.md`). Em IL2CPP não há DLL no player: a busca é nos metadados (`global-metadata.dat`) e no binário (`GameAssembly.dll`) pelos nomes de tipo e de comando.

**Control Manifest Rules (this layer)**:
- Required: runtime nunca referencia `*.DevTools` [runtime_references_devtools_assembly]
- Forbidden: código de desenvolvimento em `#if` dentro de módulo de runtime (exceto a descoberta no `GameRoot`)
- Guardrail: ferramentas de desenvolvimento com custo zero no build final

---

## Acceptance Criteria

*Do GDD `design/gdd/debug-e-balanceamento.md` (critério 1 [Build]), escopo desta story:*

- [ ] Um build final (sem Development Build), em Mono e em IL2CPP, não contém `Realm.Foundation.DevTools` nem nenhum nome de comando registrado (busca de símbolos e cadeias nos binários e metadados), e um build de desenvolvimento contém o assembly; a verificação roda no pipeline de build e o reprova se achar qualquer um

---

## Implementation Notes

*Do ADR-007 §5 e Validation Criteria:*

- Script `tools/ci/Check-DevToolsStripped.ps1`: recebe a pasta do build, procura `Realm.Foundation.DevTools`, `Realm.*.DevTools` e a lista de nomes de comando; sai com código ≠ 0 ao achar.
- A lista de nomes vem de um arquivo gerado no Editor a partir dos `AddCommand` do núcleo e das extensões (`tools/ci/devtools-command-names.txt`), para não manter à mão. Nomes curtos e comuns (`ir`, `ia`, `mod`) dão falso positivo em busca de cadeia solta: buscar o nome junto da sua ajuda registrada ou com delimitadores (decisão de implementação, registrada na evidência).
- Plantar uma referência de runtime → DevTools e ver o pipeline falhar antes de considerar a story pronta (mesmo padrão da story 007 do épico `estrutura`).
- Build de desenvolvimento: confirmar que o assembly está lá (Mono: DLL em `Managed/`; IL2CPP: tipo nos metadados).

---

## Out of Scope

- Story 007 do épico `estrutura`: `Check-Assemblies.ps1` (barreira 1)
- Story 018: abrir o console num build de desenvolvimento (evidência de UI)

---

## Files

- `tools/ci/Check-DevToolsStripped.ps1`
- `tools/ci/tests/Test-CheckDevToolsStripped.ps1`
- `tools/ci/devtools-command-names.txt` (gerado)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Editor/Realm.Foundation.DevTools.Editor.asmdef` (`includePlatforms: ["Editor"]`, linha nova na matriz)
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/DevTools/Editor/CommandNamesExporter.cs`
- `.github/workflows/` (passo do build final)
- `production/qa/evidence/debug-017-build-final.md`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: build final sem DevTools; build de desenvolvimento com
  - Given: builds final e de desenvolvimento, em Mono e em IL2CPP, e `tools/ci/devtools-command-names.txt` gerado no Editor
  - When: `tools/ci/Check-DevToolsStripped.ps1` roda sobre cada build final
  - Then: código de saída 0; nenhuma ocorrência de `Realm.Foundation.DevTools`, `Realm.*.DevTools` nem de nome de comando (com o delimitador escolhido)
  - When: o script roda em modo "desenvolvimento" sobre os builds de desenvolvimento
  - Then: o assembly é encontrado (Mono: DLL em `Managed/`; IL2CPP: tipo nos metadados)
  - Given: uma referência runtime → DevTools plantada de propósito
  - Then: o pipeline falha (código ≠ 0) e o resultado é guardado na evidência
  - Edge cases: nome curto (`ir`, `ia`, `mod`) não dá falso positivo no build final limpo; arquivo de nomes ausente faz o script falhar, não passar

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `tools/ci/tests/Test-CheckDevToolsStripped.ps1` passando e `production/qa/evidence/debug-017-build-final.md` com o resultado dos builds final e de desenvolvimento, Mono e IL2CPP

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/debug/story-002-registro-e-execucao-de-comandos.md`, `production/epics/debug/story-003-comando-ajuda.md`, `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`
- Unlocks: None
