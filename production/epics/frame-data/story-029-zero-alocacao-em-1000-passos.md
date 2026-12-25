# Story 029: Mil passos de arbitragem com buffer, forçados e consultas não alocam memória gerenciada

> **Epic**: Frame data e arbitragem
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: `design/gdd/frame-data-e-arbitragem.md` (regra 15)
**Requirement**: `TR-framedata-004`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (Verification Required 2; Implementation Guideline 11)
**ADR Decision Summary**: Zero alocação em 1000 passos de arbitragem com buffer, forçados e consultas, medido com `Is.Not.AllocatingGCMemory()` depois de aquecer.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: `Is.Not.AllocatingGCMemory()` de `UnityEngine.TestTools.Constraints` (o asmdef de teste tem engine).

**Control Manifest Rules (this layer)**:
- Guardrail: zero alocação em 1000 passos (ADR-009)
- Forbidden: nunca usar LINQ ou closures no passo

---

## Acceptance Criteria

*Do ADR-009, Verification Required 2:*

- [ ] Com 20 atores aquecidos, 1000 passos das etapas 2 e 3 do 5 com pedidos, cancelamentos, forçados, sinais, `CombatStateChanged` e todas as consultas de `IActionArbiter` passam em `Is.Not.AllocatingGCMemory()`

---

## Implementation Notes

*Do ADR-009:*

- Aquecimento: um passo completo de cada caminho antes da asserção.
- Dublês sem alocação (arrays pré-alocados para gravar chamadas).

---

## Out of Scope

- Story 028: custo em ms

---

## Files

- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ArbitrationAllocationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: zero alocação (verificação 2 do ADR-009)
  - Given: 20 atores nascidos, dublês sem alocação (arrays pré-alocados para gravar chamadas e sinais), canal `CombatStateChanged` com assinante aquecido, e um passo completo de cada caminho já executado (aceitação em Livre, cancelamento, combo, forçado, fim de ação, sinal, descarte)
  - When: 1000 passos das etapas 2 e 3 do 5 com esse roteiro cíclico, chamando em cada passo todas as consultas de `IActionArbiter` para todos os atores
  - Then: `Assert.That(() => RunSteps(1000), Is.Not.AllocatingGCMemory())`
  - Edge cases: `Request` e `RequestForced` dentro do laço também medidos; nascimento e liberação entre passos (story 002) incluídos num segundo caso; o roteiro é fixo (sem aleatório)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/FrameData/ArbitrationAllocationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/frame-data/story-013-matriz-de-forcados.md`, `production/epics/frame-data/story-019-sinal-pedido-a-apresentacao.md`, `production/epics/frame-data/story-021-quadros-ate-poder-esquivar.md`, `production/epics/frame-data/story-024-canal-combat-state-changed.md`
- Unlocks: None
