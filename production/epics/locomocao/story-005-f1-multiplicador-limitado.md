# Story 005: F1 — mult_vel 2.0 limita o trote a 3.8 × 1.3 = 4.94 m/s

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (leitura de atributo pelo ADR-008)
**ADR Decision Summary**: Velocidade livre integrada na etapa 3; o multiplicador vem de `IAttributeReader` (chave `mult_vel_movimento`), lido no instante, O(1) e sem alocação.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: Fórmula pura em EditMode; o leitor de atributos é um dublê.

**Control Manifest Rules (this layer)**:
- Required: ler um atributo é O(1) numa chave limpa e não aloca (ADR-008)
- Forbidden: guardar um valor final de atributo entre passos

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 2 (F1):*

- [ ] **GIVEN** mult_vel 2.0, **THEN** v_alvo de trote = 3.8 × 1.3 = 4.94 m/s.

---

## Implementation Notes

*Do GDD, F1, Core Rules 4 e Edge Cases:*

- `clamp(mult_vel, mult_vel_min, mult_vel_max)` aplicado à v_alvo de F1 e também à F4 (guarda, story 008). O mesmo código e o mesmo teste cobrem o caso de borda "mult_vel 0 é limitado a 0.5" (GDD, Edge Cases): imobilidade total é ação do Frame data, não multiplicador.
- O valor é lido de `IAttributeReader` (`mult_vel_movimento`) a cada passo, no momento do cálculo; nunca guardado entre passos.
- Teste: 2.0 → 4.94; 0 → trote 1.9 (3.8 × 0.5); 1 → 3.8.

---

## Out of Scope

- Chave e definição do atributo: épico atributos

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/SpeedMultiplierTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: F1, mult_vel limitado à faixa 0,5–1,3
  - Given: definição da fábrica e um dublê de `IAttributeReader` que devolve `mult_vel_movimento` = 2,0
  - When: `TargetSpeed` é chamado com intensidade 1 sem `correndo`
  - Then: 4,94 m/s (tolerância 1e-4)
  - Edge cases: mult_vel 0 → 1,9 (piso 0,5); mult_vel 1 → 3,8; mult_vel exatamente 1,3 → 4,94; mult_vel 0,5 → 1,9; o dublê troca o valor entre dois passos e o segundo cálculo usa o valor novo (nada guardado entre passos); `correndo` com mult_vel 2,0 → 5,8 × 1,3 = 7,54

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/SpeedMultiplierTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 004, `production/epics/atributos/story-011-leitura-sem-alocacao.md`, `production/epics/atributos/story-021-definicoes-do-mvp.md`
- Unlocks: story 008
