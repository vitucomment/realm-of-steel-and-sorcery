# Story 014: No mesmo passo, a reação forçada vence a esquiva aceitável no buffer, e a quebra de postura vence a reação

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 8; regra 8; Edge Case "reação e quebra no mesmo passo")
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§4)
**ADR Decision Summary**: Um forçado por ator por passo, o de maior prioridade: Morte > Quebra > Reação; entre duas reações, a de maior `impactLevel`, e no empate a primeira recebida. O forçado aplicado pula o voluntário.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: forçados com prioridade Morte > Reação (com a Quebra entre elas, regra 8 do GDD e ADR-009 §4)
- Forbidden: nunca aplicar forçados no mesmo passo em que chegam

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 8:*

- [ ] **GIVEN** no mesmo passo uma reação forçada e uma esquiva aceitável no buffer, **THEN** vence a reação; **GIVEN** uma reação e uma quebra de postura, **THEN** vence a quebra

---

## Implementation Notes

*Do ADR-009 §4:*

- A escolha acontece na gravação em `forcedNext` (comparação simples, sem lista).
- O voluntário perdido não é consumido pela reação: o buffer só é limpo se o novo estado o descarta (story 013).
- Duas reações de `impactLevel` diferentes: vence a maior; iguais: vale a primeira recebida.

---

## Out of Scope

- Story 016: troca de golpes entre dois atores

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ForcedPriorityTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: prioridade no mesmo passo
  - Given: ator em EmAcao dentro de `cancelamento_defesa` com esquiva válida no buffer, e uma Reação forçada recebida no passo anterior
  - When: roda a etapa 2
  - Then: sai só `PlayAction(reação, isCancel: true)`, estado Reagindo; nenhuma ordem de esquiva no passo
  - Given: Reação e Quebra recebidas no mesmo passo (nas duas ordens de chegada)
  - When: roda a etapa 2 seguinte
  - Then: aplica-se a Quebra (estado PosturaQuebrada), uma única `PlayAction`
  - Edge cases: Morte vence Quebra e Reação; duas Reações com `impactLevel` 1 e 3 → vence a 3 em qualquer ordem; duas Reações de nível igual → vale a primeira recebida; a esquiva preterida continua no buffer quando o novo estado é Reagindo

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ForcedPriorityTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-013-matriz-de-forcados.md`
- Unlocks: None
