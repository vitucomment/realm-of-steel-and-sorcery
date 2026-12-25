# Story 011: Aplicar a fila com nascimentos e liberações e iterar ActiveSlots não aloca memória gerenciada

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 Constraints, "Zero alocação no combate", e Implementation Guideline 11)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (verificação no padrão do ADR-008)
**ADR Decision Summary**: Zero alocação no combate: estado em arrays por slot, sem LINQ nem closures no passo; nascimentos em combate passam pelo registro a cada passo.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: `Is.Not.AllocatingGCMemory()` vem de `UnityEngine.TestTools.Constraints`; funciona porque o asmdef de teste tem engine, embora o módulo não tenha.

**Control Manifest Rules (this layer)**:
- Guardrail: zero alocação no passo verificada com `Is.Not.AllocatingGCMemory()` (ou `Measure.Method(...).GC()`), com aquecimento; nunca `GC.GetAllocatedBytesForCurrentThread()` (Cross-Cutting, ADR-008)

---

## Acceptance Criteria

*Do ADR-009 Constraints e Implementation Guideline 11, escopo desta story:*

- [x] Com registro, participantes falsos e sink aquecidos, 1000 ciclos de `RequestSpawn` + `RequestRelease` + `ApplyPending()` + iteração completa de `ActiveSlots` + `IsAlive` passam em `Is.Not.AllocatingGCMemory()`, incluindo ciclos com recusa por `max_atores` e diagnóstico

---

## Implementation Notes

*Do ADR-009 e do manifesto:*

- Aquecimento antes da asserção (primeira chamada pode compilar/JIT).
- O `IDiagnosticSink` falso do teste não aloca; o real é testado no épico `estrutura`/`debug`.
- Se algo alocar, a correção é no registro (arrays pré-alocados), nunca afrouxar o teste.

---

## Out of Scope

- Custo em player de desenvolvimento (ver relatório do épico: verificação 1 do ADR-009 é da arbitragem)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryAllocationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: zero alocação no caminho do registro
  - Given: registro com `max_atores` pequeno (ex.: 4), participantes falsos, sink falso e `IDiagnosticSink` falso sem alocação; um ciclo de aquecimento completo, incluindo uma recusa
  - When: `Assert.That(() => { for 1000 ciclos: RequestSpawn; RequestRelease; ApplyPending(); foreach slot in ActiveSlots; IsAlive(...) }, Is.Not.AllocatingGCMemory())`
  - Then: passa; os ciclos incluem pedidos recusados por `max_atores` com diagnóstico
  - Edge cases: fila cheia até a capacidade; liberação de ID velho (diagnóstico) dentro do laço; o delegate do assert é criado fora do laço medido

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Foundation/Actors/ActorRegistryAllocationTests.cs`: must exist and pass

**Status**: [x] EditMode 225/225 — production/qa/evidence/sprint-002-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-006-recusa-por-max-atores.md`, `production/epics/atores/story-007-ordem-dos-participantes-de-ciclo-de-vida.md`
- Unlocks: None

## Completion Notes

**Completed**: 2026-12-25
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-002-editmode.xml`
**Reviewed by**: lead-programmer APPROVE, qa-lead ADEQUATE, unity-specialist aprovado.

## Calls beyond the design

- Mil ciclos medidos em EditMode com facções integradas. Não mede CPU de reconstrução dos slots nem IL2CPP.
