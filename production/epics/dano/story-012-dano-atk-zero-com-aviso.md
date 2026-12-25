# Story 012: Um atacante com dano_atk 0 causa dano 0, sem o mínimo de 1, e gera um aviso no IDiagnosticSink

> **Epic**: Dano e pipeline de acerto
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/dano-e-pipeline-de-acerto.md` (Edge Cases, "Se `dano_atk` é 0"; Formulas, F1)
**Requirement**: `TR-dano-???` — sem TR para a F1 (ver story 008)
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-001: Resolução de acertos em um passo de simulação (estágio 3), com ADR-008 (`IDiagnosticSink`)
**ADR Decision Summary**: A F1 do estágio 3 só aplica o mínimo de 1 quando há dano bruto; diagnósticos de dados saem pelo `IDiagnosticSink` injetado, sem debug no runtime.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: diagnóstico pelo `IDiagnosticSink` injetado, sem debug no runtime

---

## Acceptance Criteria

*Do GDD 15, Edge Cases ("arma sem dano, bug de dados"; critério de borda, sem número no GDD):*

- [ ] **GIVEN** atacante com `dano_fisico` 0 e um golpe físico contra alvo sem defesa nem resistência, **THEN** dano final 0, nenhum `Alter` de vida e um diagnóstico com o `ActorId` do atacante; o acerto ainda segue para os estágios 4 e 6

---

## Implementation Notes

- Mesmo ramo final da F1 da story 010 (`apos_bloq > 0`), mas com o aviso: por isso story própria, já que o aviso é comportamento novo.
- O aviso não pode alocar (código + ator + detalhe inteiro, assinatura `Report(DiagnosticCode, ActorId, int)` do ADR-008).
- Um aviso por acerto basta; se o Debug achar ruidoso, a deduplicação é do Debug.

---

## Out of Scope

- A validação de dados das armas (que deveria pegar o 0 antes): épicos de catálogo e equipamento

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Damage/HitBatchResolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `dano_atk` 0 com aviso
  - Given: atacante com `dano_fisico` 0, golpe físico, alvo com `defesa_fisica` 0 e resistência 0, `IDiagnosticSink` falso
  - When: o lote resolve
  - Then: dano final 0, nenhum `Alter` de vida, exatamente um `Report(código, atacante, detalhe)` com o `ActorId` do atacante, e os estágios 4 e 6 chamados
  - Edge cases: `Immune` falso nesse caso (não é imunidade); dois acertos do mesmo atacante com dano 0 no lote geram dois avisos; o aviso não aloca (`Is.Not.AllocatingGCMemory()` sobre o `ResolveBatch` aquecido); `dano_fisico` 0,1 com golpe 1 dá 1 (piso) sem aviso

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Damage/DamageFormulaTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/dano/story-008-f1-dano-base.md`
- Unlocks: —
