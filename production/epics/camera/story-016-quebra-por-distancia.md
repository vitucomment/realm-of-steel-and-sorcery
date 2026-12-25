# Story 016: Com a trava ativa, o alvo que passa de 25 m solta a trava, e a 22 m a trava continua

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 10; Edge Cases, Linha de visão e distância; critério 12)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 5)
**ADR Decision Summary**: A regra 10 roda no rig: a trava solta quando o alvo passa de `raio_quebra`, maior que `raio_lockon` para não piscar na borda.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: EditMode; distância jogador–alvo injetada pelo adaptador falso.

**Control Manifest Rules (this layer)**:
- Forbidden: valores de jogo fixos no código
- Guardrail: câmera ≤ 0,2 ms por quadro

---

## Acceptance Criteria

*Do GDD 2, critério 12:*

- [ ] **GIVEN** a trava ativa, **WHEN** a distância jogador–alvo passa de `raio_quebra` (25 m), **THEN** a trava solta nesse mesmo quadro; **WHEN** a distância fica em 22 m (acima de `raio_lockon`, abaixo de `raio_quebra`), **THEN** a trava continua

---

## Implementation Notes

*Do GDD 2, regra 10, Edge Cases e Tuning Knobs:*

- A distância é a mesma publicada em `LockedDistance` (story 021), calculada uma vez por quadro.
- A margem entre `raio_lockon` (20 m) e `raio_quebra` (25 m) é a histerese; o `CameraConfig` deve recusar `raio_quebra < raio_lockon + 3` (faixa segura do Tuning Knobs) com aviso no Editor. Validação no `OnValidate` basta; inclua um caso no teste da configuração se for simples.
- Apertar a tecla de trava com a trava ativa também solta (regra 10); inclua no teste.

---

## Out of Scope

- Story 015: quebra por perda de visão

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnKeeper.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/CameraConfig.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnKeeperTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: quebra por distância
  - Given: trava ativa num alvo a 20 m
  - When: o alvo vai para 25,01 m
  - Then: a trava solta nesse mesmo quadro
  - Given: alvo a 22 m por vários quadros → Then: a trava continua
  - Given: trava ativa e tecla de trava consumida → Then: a trava solta
  - Edge cases: exatamente 25,00 m continua travado; a distância usada é a mesma publicada em `LockedDistance` no quadro; `CameraConfig` com `raio_quebra` < `raio_lockon` + 3 gera aviso no `OnValidate` (caso de teste opcional)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnKeeperTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-011-travar-pela-pontuacao-f1.md`
- Unlocks: None
