# Story 015: Com super armor nível 2, o 5 informa nível 2 ao Impacto, e a quebra de postura é aplicada mesmo com super armor

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (Acceptance Criteria 9, parte do 5; regra 10)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (§4 "Super armor", §5; Implementation Guideline 10)
**ADR Decision Summary**: A super armor é decidida pelo Impacto (18) na hora do pedido de reação, consultando `GetSuperArmorLevel(actor)` (intervalo `(prevFrame, curFrame]`, 0 se nenhuma); golpe absorvido não gera reação ao 5. A quebra ignora a super armor.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Required: super armor avaliada pelo intervalo `(prevFrame, curFrame]`
- Forbidden: nunca deixar o 5 reavaliar super armor ou níveis de impacto

---

## Acceptance Criteria

*Do GDD, Acceptance Criteria 9, na parte que cabe ao 5 (o tranco aditivo e a comparação de níveis são do Impacto 18):*

- [ ] **GIVEN** super armor nível 2 ativa, **THEN** `GetSuperArmorLevel` devolve 2 (e 0 fora da janela); **WHEN** chega uma reação forçada, o 5 a aplica sem comparar níveis; **WHEN** chega uma quebra de postura durante a super armor, **THEN** a quebra é aplicada no passo seguinte

---

## Implementation Notes

*Do ADR-009 §4–5:*

- O 5 não compara `impactLevel` com o nível da janela: se uma reação chega, o 18 já decidiu que ela passa.
- "Impacto 2 → só tranco aditivo" e "impacto 3 → reação normal" (critério 9 do GDD) são testes do épico do Impacto (18), com dublê do 5.
- **Divergência registrada:** a regra 10 do GDD descreve o rebaixamento como se fosse do 5; o ADR-009 §4 põe a decisão no 18. A story segue o ADR (ver relatório do épico).

---

## Out of Scope

- Tranco aditivo e tabela de níveis: Impacto (18), épico Feature

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/SuperArmorTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: super armor no 5 (decisão de absorção no Impacto 18, conforme ADR-009 §4)
  - Given: ação com janela `super_armor` nível 2 em [6, 20]
  - When: o ator está nos quadros 5, 6, 20 e 21
  - Then: `GetSuperArmorLevel` = 0, 2, 2 e 0 (avaliação por intervalo)
  - Given: o ator dentro da janela e uma Reação forçada de qualquer `impactLevel` (1 e 3)
  - Then: o 5 aplica a Reação no passo seguinte, sem comparar níveis
  - Given: o ator dentro da janela e uma Quebra forçada
  - Then: no passo seguinte, `PlayAction(quebra, isCancel: true)` e estado PosturaQuebrada
  - Edge cases: duas janelas de super armor ativas ao mesmo tempo (nível 1 [6, 20] e nível 3 [10, 14]) → `GetSuperArmorLevel` devolve o maior: 1 em 6–9, 3 em 10–14, 1 em 15–20 (decisão do Igris, 2026-12-25); salto de quadros sobre uma janela de 1 quadro conta como ativa; "impacto 2 → só tranco" e "impacto 3 → reação" ficam para o épico do Impacto (18), com dublê do 5

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/SuperArmorTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-006-avaliacao-por-intervalo-na-queda-de-quadros.md`, `production/epics/frame-data/story-013-matriz-de-forcados.md`
- Unlocks: None
