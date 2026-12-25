# Story 022: Uma busca no código do jogo encontra zero usos da classe legada UnityEngine.Input, e o projeto usa só o Input System como Active Input Handling

> **Epic**: Input e controlador do jogador
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/input-e-controlador-do-jogador.md` (Core Rule 1; Acceptance Criterion 15)
**Requirement**: `TR-input-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (§5; Verification 6)
**ADR Decision Summary**: Leitura só pelo Input System; Active Input Handling = Input System; nunca `wasPressedThisFrame` em gameplay.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Com Active Input Handling só no Input System, a classe `Input` legada lança exceção em runtime; a busca estática pega o uso antes do runtime. `PlayerSettings` lido por teste de Editor.

**Control Manifest Rules (this layer)**:
- Required: leitura exclusiva pelo Input System
- Forbidden: `Input.GetKey`/`GetKeyDown`/`GetAxis` (Global Rules, Forbidden APIs); `wasPressedThisFrame` em gameplay (ADR-003)
- Guardrail: checagem no pipeline

---

## Acceptance Criteria

*Do GDD 1, critério 15 (regra 1), escopo desta story:*

- [ ] O script de CI varre `realm-of-steel-and-sorcery/Assets/Game/` e falha ao achar `UnityEngine.Input.`, `Input.Get`, `Input.mousePosition`, `Input.anyKey` ou `wasPressedThisFrame`/`WasPressedThisFrame` (com um arquivo de teste plantado provando que falha); no código atual ele passa com zero ocorrências; e um teste de Editor confirma que Active Input Handling é "Input System Package (New)"

---

## Implementation Notes

*Do ADR-003 §5:*

- Script `tools/ci/Check-LegacyInput.ps1` (padrões em lista, comentários não excluídos de propósito: um uso comentado também é sinal), chamado pelo mesmo passo de CI do `Check-Assemblies.ps1`.
- Exceção nomeada: nenhuma. Se um pacote de terceiros usar a classe legada, ele está fora de `Assets/Game/` e não entra.
- O teste plantado roda contra uma pasta de fixture em `tools/ci/fixtures/`, não contra `Assets/`.

---

## Out of Scope

- Regras de assemblies (story 007 do épico `estrutura`)

---

## Files

- `tools/ci/Check-LegacyInput.ps1`
- `tools/ci/fixtures/legacy-input/LegacyUse.cs.txt`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/ActiveInputHandlingTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: zero Input legado e Active Input Handling só Input System
  - Given: `tools/ci/Check-LegacyInput.ps1` e a fixture plantada em `tools/ci/fixtures/` com um uso de cada padrão (`UnityEngine.Input.`, `Input.Get`, `Input.mousePosition`, `Input.anyKey`, `wasPressedThisFrame`, `WasPressedThisFrame`)
  - When: o script roda contra a fixture
  - Then: sai com código ≠ 0 e lista cada ocorrência
  - When: roda contra `realm-of-steel-and-sorcery/Assets/Game/`
  - Then: sai com 0 e zero ocorrências
  - Given: `ActiveInputHandlingTests` (EditMode)
  - Then: o Active Input Handling lido do `PlayerSettings` é "Input System Package (New)", não "Both"
  - Edge cases: uso comentado também falha (de propósito); pacotes fora de `Assets/Game/` não entram; o script roda no mesmo passo de CI do `Check-Assemblies.ps1`

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: saída do `tools/ci/Check-LegacyInput.ps1` no pipeline (passa no código, falha na fixture); `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Input/ActiveInputHandlingTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/input/story-001-asset-de-acoes-e-assembly-do-input.md`, `production/epics/estrutura/story-007-matriz-e-check-assemblies.md`
- Unlocks: None
