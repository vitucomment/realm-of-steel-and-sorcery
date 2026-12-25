# Story 010: Nascimento e liberação pedidos no meio de um passo gravado não alteram a ordem dos demais atores nesse passo, e o slot liberado só é reaproveitado no passo seguinte com geração nova

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 Validation Criteria, item 3)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores
**ADR Decision Summary**: Nascimento e liberação só entre passos; nenhum ator aparece ou some no meio de uma etapa, e um lote de eventos nunca cita um slot já reaproveitado no mesmo passo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro; passo simulado por um laço de teste com etapas falsas, sem `SimulationLoop`.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca aplicar nascimento ou liberação durante uma etapa [spawn_release_mid_stage]
- Required: toda etapa que itera atores usa `IActorRegistry.ActiveSlots`, em ordem crescente de slot

---

## Acceptance Criteria

*Do ADR-009 Validation Criteria, escopo desta story (a parte do registro):*

- [x] Num roteiro gravado de passos com 6 etapas falsas que anotam os slots iterados, um `RequestSpawn` e um `RequestRelease` feitos na etapa 3 do passo N deixam idênticas as sequências de slots das etapas 4–6 do passo N às de um roteiro sem esses pedidos; no passo N+1 o slot liberado aparece ocupado pelo nascimento com geração maior, e o resultado é o mesmo em 100 execuções

---

## Implementation Notes

*Do ADR-009 §1 e Validation Criteria:*

- O "roteiro gravado" é um array fixo de pedidos por (passo, etapa) no próprio teste; o laço chama `ApplyPending()` no início de cada passo, como a etapa 0 do ADR-003.
- A parte do critério do ADR que fala da "ordem de `PlayAction` dos demais atores" só é verificável com a arbitragem: fica para o épico `frame-data`. Aqui a ordem observável é a de `ActiveSlots` em cada etapa.
- Determinismo: sem aleatório nem tempo; as 100 execuções comparam a sequência anotada inteira.

---

## Out of Scope

- Ordem de `PlayAction` (épico `frame-data`)
- Story 012: chamada real pela etapa 0

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryMidStepTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pedidos no meio do passo não mudam a ordem do passo
  - Given: roteiro fixo de 3 passos, 6 etapas falsas que anotam os slots iterados em `ActiveSlots`; inimigos nos slots 2, 3, 4 e nenhum slot livre abaixo do que será liberado; o laço chama `ApplyPending()` no início de cada passo
  - When: na etapa 3 do passo N, `RequestRelease(slot 3)` e `RequestSpawn(Enemy)`
  - Then: as sequências anotadas nas etapas 4–6 do passo N são iguais às do roteiro de controle sem pedidos
  - Then: no passo N+1, o slot 3 aparece em todas as etapas com um `ActorId` de geração maior que a do liberado
  - Then: 100 execuções do roteiro produzem a sequência anotada inteira idêntica
  - Edge cases: nascimento sem liberação no meio do passo aparece só no N+1; liberação sem nascimento some só no N+1; a ordem de `PlayAction` fica para o épico `frame-data`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryMidStepTests.cs`: must exist and pass

**Status**: [x] EditMode 225/225 — production/qa/evidence/sprint-002-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-004-fila-liberacoes-antes-de-nascimentos.md`
- Unlocks: None

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-002-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- Roteiro de seis etapas simulado em 100 execuções. O loop de produção depende de bootstrap.
