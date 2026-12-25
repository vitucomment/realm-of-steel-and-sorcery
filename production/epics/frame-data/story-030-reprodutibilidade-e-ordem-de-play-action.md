# Story 030: A mesma sequência gravada de pedidos produz as mesmas ordens de PlayAction, na mesma ordem de slot, em 100 execuções e com a criação permutada

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (regras 1 e 15)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (Verification Required 3; Implementation Guideline 1)
**ADR Decision Summary**: Reprodutibilidade: a mesma sequência gravada de pedidos produz as mesmas ordens de `PlayAction`, na mesma ordem de slot, em 100 execuções e com a ordem de criação dos pedidos permutada dentro do passo.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; permutações geradas por tabela fixa (sem semente aleatória).

**Control Manifest Rules (this layer)**:
- Required: toda etapa que itera atores usa `IActorRegistry.ActiveSlots` em ordem crescente
- Forbidden: nunca ordenar atores pela hierarquia da cena ou por `GetInstanceID`

---

## Acceptance Criteria

*Do ADR-009, Verification Required 3:*

- [ ] Uma sequência gravada de pedidos voluntários e forçados para vários atores, repetida 100 vezes e com a ordem de criação dos pedidos permutada dentro de cada passo, produz sempre a mesma lista de chamadas `PlayAction(ator, ação, isCancel)`, emitidas em ordem crescente de slot dentro de cada passo

---

## Implementation Notes

*Do ADR-009:*

- O dublê de `IActionCommandSink` grava (passo, slot, ação, isCancel); o teste compara com a lista de referência da primeira execução e confere a ordem de slot.
- Permutação só muda a ordem de chegada; o conteúdo final por ator é o mesmo (para voluntários, o último pedido do ator é o mesmo em todas as permutações).

---

## Out of Scope

- Story 016: troca de golpes (caso particular)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ArbitrationReproducibilityTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: reprodutibilidade e ordem de slot (verificação 3 do ADR-009)
  - Given: uma sequência gravada (fixture constante) de pedidos voluntários e forçados para 6 atores ao longo de 120 passos; dublê de `IActionCommandSink` que grava (passo, slot, ação, isCancel)
  - When: a sequência roda 100 vezes, cada execução com uma permutação determinística da ordem de chegada dentro de cada passo (execução i usa rotação i e inversão quando i é ímpar; sem semente aleatória), preservando o último voluntário de cada ator
  - Then: a lista gravada é idêntica à da execução 0 em todas as 100 execuções
  - Then: dentro de cada passo, os slots das chamadas estão em ordem estritamente crescente
  - Edge cases: duas Reações de mesmo `impactLevel` para o mesmo ator no mesmo passo ficam fora da permutação (a regra "primeira recebida" depende da ordem do lote do ADR-001, que é ordenado); um ator que nasce e outro que morre no meio da sequência não alteram a ordem dos demais

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ArbitrationReproducibilityTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-016-troca-de-golpes-independe-da-ordem.md`, `production/epics/frame-data/story-022-mesmas-decisoes-para-jogador-e-inimigo.md`, `production/epics/atores/story-003-active-slots-em-ordem-crescente.md`
- Unlocks: None
