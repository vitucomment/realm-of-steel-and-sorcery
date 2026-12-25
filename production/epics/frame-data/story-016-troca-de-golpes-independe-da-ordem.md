# Story 016: Dois atores que se acertam no mesmo passo entram os dois em Reagindo no passo seguinte, em qualquer ordem de processamento

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 11; regra 15.6; Edge Case "troca")
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§3–4; Alternative 5 rejeitada)
**ADR Decision Summary**: Forçados valem só no passo seguinte (buffer duplo `forcedNext`/`forcedNow`), então a ordem de slot não decide uma troca de golpes.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: forçados valem só no passo seguinte ao pedido
- Forbidden: nunca aplicar forçados no mesmo passo em que chegam [forced_same_step]

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 11:*

- [ ] **GIVEN** dois atores que se acertam no mesmo passo, **THEN** os dois entram em Reagindo no passo seguinte, independente da ordem em que foram processados (rodar com as duas ordens)

---

## Implementation Notes

*Do ADR-009 §3–4:*

- As "duas ordens" são as duas ordens de chegada dos `RequestForced` (A antes de B e o contrário) e dois arranjos de slot (A no slot 2 e B no 3, e o contrário).
- Ambos em EmAcao na fase ativa; nenhum `PlayAction` de reação sai no passo N.

---

## Out of Scope

- A resolução dos acertos (pipeline do 15)
- Story 030: reprodutibilidade em 100 execuções

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/HitTradeTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: troca de golpes simétrica
  - Given: atores A e B em EmAcao na fase ativa, e `RequestForced(Reação)` para os dois no passo N
  - When: termina o passo N e roda a etapa 2 do N+1
  - Then: no N nenhuma `PlayAction` de reação; no N+1 os dois estão em Reagindo, cada um com uma `PlayAction(reação, isCancel: true)`
  - Then: o resultado é idêntico nas 4 combinações (A antes de B e B antes de A na chegada × A no slot 2/B no 3 e o contrário), e as chamadas saem em ordem crescente de slot
  - Edge cases: um dos dois recebe Quebra em vez de Reação → cada um aplica o seu, sem interferência

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/HitTradeTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-013-matriz-de-forcados.md`
- Unlocks: `production/epics/frame-data/story-030-reprodutibilidade-e-ordem-de-play-action.md`
