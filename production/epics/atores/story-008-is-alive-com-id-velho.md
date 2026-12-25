# Story 008: IsAlive devolve false para um ActorId de geração velha, de slot livre ou ActorId.None

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 Validation Criteria, "`IsAlive` com um `ActorId` velho devolve `false`", e Risks)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores
**ADR Decision Summary**: `IsAlive(actor)` é verdadeiro só com o slot ocupado e a geração igual; os slots são reaproveitados, então quem guarda um `ActorId` precisa checar `IsAlive`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: C# puro.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca guardar `ReadOnlySpan<int> ActiveSlots` nem um slot cru fora da iteração corrente [raw_slot_storage]
- Required: `ActorId` é `(Slot, Generation)`, atribuído só pelo registro de atores

---

## Acceptance Criteria

*Do ADR-009 Validation Criteria, escopo desta story:*

- [x] `IsAlive` devolve `false` para um `ActorId` cujo slot foi liberado e reocupado (geração antiga), para um slot livre, para `ActorId.None`, para `default(ActorId)` e para um slot fora de `[0, max_atores)`, e `true` só para o par (slot, geração) corrente de um slot ocupado

---

## Implementation Notes

*Do ADR-009 §1, "Escopo e gerações", e Risks:*

- O(1): checagem de faixa, `occupied[slot]` e `generation[slot] == actor.Generation`. Nunca lança exceção.
- O ADR pede assert em desenvolvimento quando um `IsAlive` falso indica uso indevido; isso é do consumidor (quem guardou o ID), não desta consulta, que precisa devolver `false` em silêncio para ser usada como checagem.
- `GetKind` de um `ActorId` que não está vivo devolve um valor neutro documentado (não o kind do ocupante novo).

---

## Out of Scope

- Story 009: gerações entre recargas da arena

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Actors/ActorRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryIsAliveTests.cs`

---

## QA Test Cases

- GetKind de ID inválido retorna ActorKind.None = -1, preservando os quatro valores existentes. Substitui a exceção provisória testada em atores-001.

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `IsAlive` só para o par corrente
  - Given: registro com `max_atores = 8`, inimigo `a` no slot 2; `a` liberado e o slot 2 reocupado por `b`
  - Then: `IsAlive(a) == false`, `IsAlive(b) == true`
  - Then: `false` para um slot livre (ex.: `FromSlot(5)` sem ocupante e um `ActorId(5, 1)` montado à mão), `ActorId.None`, `default(ActorId)`, `ActorId(-3, 1)`, `ActorId(8, 1)` e `ActorId(int.MaxValue, 1)`
  - Edge cases: nenhuma dessas chamadas lança exceção; `ActorId(2, b.Generation + 1)` (geração futura) dá `false`; `GetKind(a)` devolve o valor neutro documentado, não o kind de `b`

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryIsAliveTests.cs`: must exist and pass

**Status**: [x] EditMode 225/225 — production/qa/evidence/sprint-002-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-002-menor-slot-livre-e-geracao.md`, `production/epics/atores/story-004-fila-liberacoes-antes-de-nascimentos.md`
- Unlocks: `production/epics/atores/story-009-geracao-monotonica-entre-recargas.md`

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-002-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- ActorKind.None = -1 mantém os tipos existentes. GetKind devolve None para IDs inválidos. Atualizados o contrato e o teste anterior de atores-001.
