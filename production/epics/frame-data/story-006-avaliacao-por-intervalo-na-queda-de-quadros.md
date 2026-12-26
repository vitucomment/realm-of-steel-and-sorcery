# Story 006: Com invencibilidade [5, 5] e o passo pulando do quadro 4 para o 7, o acerto avaliado nesse passo é invencível

> **Epic**: Frame data e arbitragem
> **Status**: Complete
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 15; Edge Case "taxa cai para 20 fps")
**Requirement**: `TR-framedata-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§5)
**ADR Decision Summary**: Defesa, invencibilidade, super armor e sinal usam o intervalo `(prevFrame, curFrame]`: uma janela que cai inteira entre dois quadros conta como ativa naquele passo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; relógio falso que salta quadros.

**Control Manifest Rules (this layer)**:
- Required: defesa e invencibilidade avaliadas pelo intervalo `(prevFrame, curFrame]`

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 15:*

- [x] **GIVEN** uma invencibilidade [5, 5] (1 quadro), **WHEN** a taxa cai e o passo pula do quadro 4 para o 7, **THEN** um acerto avaliado nesse passo é tratado como invencível (avaliação por intervalo)

---

## Implementation Notes

*Do ADR-009 §5:*

- Interseção de `[inicio, fim]` com `(prevFrame, curFrame]`: ativa se `inicio ≤ curFrame && fim > prevFrame` quando `curFrame > prevFrame`. Com o relógio congelado (`prevFrame == curFrame`, hit-stop), o intervalo é vazio e vale o ponto `[curFrame, curFrame]`: ativa se `inicio ≤ curFrame ≤ fim` (ADR-009 §5, emenda 2026-12-25; decidido pelo Igris 2026-12-25; teste da regra na story 007).
- Na troca de ação, `prevFrame = −1` (story 003), então uma janela no quadro 0 é detectada.
- O mesmo predicado serve `GetSuperArmorLevel` (story 015), janelas de estado; a varredura de sinais (story 019) usa só o intervalo `(prevFrame, curFrame]`, sem o ponto congelado, e com intervalo vazio não dispara; a janela `golpe` continua por `curFrame` (regra do ADR, mínimo de 2 quadros garantido pela validação, story 026).

---

## Out of Scope

- Story 015: super armor; story 019: sinais (usam o mesmo predicado, com teste próprio)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/FrameData/WindowInterval.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/WindowIntervalTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: avaliação por intervalo `(prevFrame, curFrame]`
  - Given: invencibilidade [5, 5] e o relógio falso em 4
  - When: o passo leva o relógio de 4 a 7
  - Then: `IsInvulnerable` é verdadeiro nesse passo (`5 ≤ 7 && 5 > 4`)
  - Then: no passo seguinte (7 → 8) é falso
  - Edge cases: salto de 5 para 7 (janela já passou, `5 > 5` falso) → falso; salto de 3 para 4 (antes da janela) → falso; janela no quadro 0 logo após `PlayAction` (`prevFrame` = −1) → verdadeiro; relógio congelado (`prevFrame` = `curFrame` = 10) com invencibilidade [8, 10] → verdadeiro e com [5, 9] → falso; `IsWindowActive` da janela `golpe` continua por `curFrame` (golpe [5, 6] com salto 4 → 7 é falso, coberto pela regra de 2 quadros da story 026)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/WindowIntervalTests.cs`: must exist and pass

**Status**: [x] EditMode 582/582 — production/qa/evidence/sprint-009-editmode.xml

---

## Dependencies

- Depends on: `production/epics/frame-data/story-005-invencibilidade-quadro-a-quadro.md`
- Unlocks: `production/epics/frame-data/story-015-super-armor-e-quebra.md`, `production/epics/frame-data/story-019-sinal-pedido-a-apresentacao.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: ArbiterWindowTests: invencibilidade [5, 5] com o passo pulando de 4 para 7 é invencível; no passo seguinte não; relógio congelado vale o ponto; janela no quadro 0 detectada na troca; tabela do predicado passing
**Test Evidence**: `production/qa/evidence/sprint-009-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 582/582.

## Calls beyond the design

- IntervalActive: (prev, cur] quando cur > prev, ponto [cur, cur] quando parado; janela de golpe por curFrame
