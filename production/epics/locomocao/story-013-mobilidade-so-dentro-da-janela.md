# Story 013: Janela `mobilidade` de 1.0 m/s por 0.5 s com intenção cheia soma 0.5 m; fora dela a intenção não move

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-002: Execução de ações e animação por PlayableGraph manual (consulta pelo ADR-009 §5 e §7)
**ADR Decision Summary**: Em ação, o deslocamento é o root motion; a Locomoção consulta `IActionArbiter.GetMobilitySpeed(actor)` (m/s; 0 fora da janela `mobilidade`; `HasMobility` ≡ `GetMobilitySpeed > 0`, emenda do lote 2026-12-25, #20) na etapa 3, depois do `Tick`, e soma a intenção só dentro da janela.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Cálculo puro em EditMode com dublê de `IActionArbiter`.

**Control Manifest Rules (this layer)**:
- Forbidden: deixar as consultas de `IActionArbiter` mudarem estado

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 8 (F5):*

- [ ] **GIVEN** uma ação com janela `mobilidade` de 1.0 m/s por 0.5 s e intenção cheia, **THEN** o deslocamento extra nesse trecho é 0.5 m ± 0.02. **GIVEN** fora da janela, **THEN** a intenção não move o ator.

---

## Implementation Notes

*Do GDD, F5 (termo de mobilidade) e Core Rules 8:*

- Termo: `direção_intenção × m × vel_mobilidade × gameDelta × EffectiveSpeed`, com `vel_mobilidade = GetMobilitySpeed(actor)` (0 fora da janela, então o termo some sozinho). Não ler a ficha do Frame data (o 3 não referencia `Realm.Core.FrameData`).
- `dt` é **tempo de ação** (decisão #20 do TD): `gameDelta × EffectiveSpeed`, como o root motion e o `GetTurnLimit`; o hit-stop congela a mobilidade junto com a ação.

---

## Out of Scope

- Abertura da janela pelo Frame data: frame-data story 018

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSolver.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/MobilityWindowTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

*`GetMobilitySpeed(actor)` está decidido (ADR-009 §5 e §7, emenda 2026-12-25): o teste usa o dublê de `IActionArbiter` com esse método. O `dt` do termo é tempo de ação (decisão #20 do TD).*

- **AC-1**: F5, mobilidade só dentro da janela
  - Given: ação de teste sem root motion, janela `mobilidade` ativa por 30 passos (0,5 s) com 1,0 m/s, intenção cheia para +X
  - When: a ação roda
  - Then: o deslocamento extra durante a janela é 0,5 m ± 0,02 em +X
  - Given: os passos da mesma ação fora da janela, com intenção cheia
  - Then: a intenção não move o ator (deslocamento 0 ± 1e-4 nesses passos)
  - Edge cases: intensidade 0,5 dá 0,25 m; direção da intenção mudando no meio da janela segue a direção do passo; mobilidade somada ao root motion (0,3 m de clipe + 0,5 m) dá 0,8 m ± 0,02; com velocidade de ação 0 (hit-stop) o termo é 0

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Locomotion/MobilityWindowTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 011; `production/epics/frame-data/story-018-mobilidade-so-com-janela.md`
- Unlocks: nenhuma story deste épico
