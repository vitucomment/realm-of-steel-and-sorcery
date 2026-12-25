# Story 010: Um pedido no buffer com idade 5 continua com idade 5 depois de um hit-stop de 0.2 s

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 6; regra 6; Edge Case "pedido no buffer durante o hit-stop")
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§2 "Idade do buffer")
**ADR Decision Summary**: Com o relógio congelado (hit-stop, pausa), o avanço da idade é 0.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; relógio falso congelado por 12 passos (0.2 s a 60 Hz).

**Control Manifest Rules (this layer)**:
- Required: a idade do buffer é inteira, em quadros de ação, e envelhece depois do `Tick`
- Forbidden: nunca usar `Time` ou o passo real para a idade do buffer

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 6:*

- [ ] **GIVEN** um pedido no buffer com idade 5, **WHEN** um hit-stop de 0.2 s congela o ator, **THEN** a idade continua 5 ao descongelar

---

## Implementation Notes

*Do ADR-009 §2:*

- O avanço vem só de `curFrame − prevFrame` (story 003); congelado, é 0. Nada lê `SimTick.Dt`.
- Edge Case de velocidade (build 1.25×): o mesmo cálculo faz o buffer escalar com a ação; não precisa de código extra.

---

## Out of Scope

- Story 007: janelas no hit-stop

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/BufferAgingTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: idade congelada no hit-stop
  - Given: ator em EmAcao fora de janela com um pedido no buffer de idade 5
  - When: o relógio falso fica `IsFrozen` por 12 passos (0.2 s a 60 Hz) e depois volta a avançar
  - Then: a idade é 5 em todos os passos congelados e no primeiro passo após descongelar (antes do avanço desse passo); no passo seguinte com avanço de 1, é 6
  - Edge cases: `SimTick.Dt` diferente durante o congelamento não muda a idade (o teste varia o `dt` passado); pedido criado na etapa 1 de um passo congelado nasce com idade 0 e continua 0 até descongelar; avanço de 2 quadros num passo (queda de taxa ou 1.25×) soma 2

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/BufferAgingTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-003-quadros-do-relogio-apos-o-tick.md`, `production/epics/frame-data/story-008-aceitacao-por-janela-de-cancelamento.md`
- Unlocks: None
