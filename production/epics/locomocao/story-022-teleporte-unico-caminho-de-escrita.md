# Story 022: `Teleport` seguido de `Move` no mesmo passo parte da posição nova e iguala a raiz anterior à nova

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (§2, escrita da raiz fora do `Move`)
**ADR Decision Summary**: `ILocomotionTeleport.Teleport(actor, position, yaw)` é o único caminho de escrita da raiz fora do `Move`: desliga o CC, escreve, religa; zera empurrão e velocidade vertical; pula a separação no passo; grava a raiz anterior igual à nova.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: Verificação 5 do ADR-010: `cc.enabled = false; SetPositionAndRotation; cc.enabled = true` sincroniza só aquele controlador, sem `Physics.SyncTransforms` global, e o `Move` seguinte parte da posição nova.

**Control Manifest Rules (this layer)**:
- Required: a raiz de simulação só é escrita por `Move`, `ILocomotionTeleport` ou pelo yaw da etapa 3
- Forbidden: escrever `transform.position` da raiz diretamente; `Physics.SyncTransforms` global fora da 3b

---

## Acceptance Criteria

*Do ADR-010, Validation Criteria (item 6) e §2:*

- [ ] Um `Teleport(actor, p, yaw)` na etapa 3 seguido do `Move` do mesmo passo parte de `p`; depois dele `GetPreviousSimulationPose` devolve `p` e `yaw`, o empurrão e a velocidade vertical do ator ficam zerados e ele não participa da separação naquele passo; um `Teleport` entre passos (fila do registro) produz o mesmo estado

---

## Implementation Notes

*Do ADR-010 §2:*

- `LocomotionSystem` implementa `ILocomotionTeleport`; chamadas fora da etapa 3 e fora da aplicação da fila do registro são recusadas com diagnóstico (assert em desenvolvimento).
- Usado no nascimento e no reuso do pool (atores stories 014–016), no retorno fora da área (story 023) e pelo DevTools (story 026).
- O yaw da raiz no passo (story 007) **não** é `Teleport`: não zera nada nem iguala a raiz anterior.

---

## Out of Scope

- Varredura de golpes que lê a raiz anterior: épico do Ataque (12, ainda não criado)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/ILocomotionTeleport.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSystem.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/TeleportTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `Teleport` é o único caminho de escrita fora do `Move` e zera o estado
  - Given: ator com empurrão ativo, velocidade vertical ≠ 0 e sobreposto a outro ator
  - When: `Teleport(actor, p, yaw)` na etapa 3, seguido do `Move` do mesmo passo
  - Then: o `Move` parte de `p`; `GetPreviousSimulationPose` devolve `p` e `yaw`; empurrão e velocidade vertical ficam 0; o ator não participa da separação naquele passo (o outro também não é empurrado por ele)
  - Given: o mesmo `Teleport` pedido entre passos pela fila do registro
  - Then: o estado no fim do passo seguinte é idêntico ao do caso anterior
  - Edge cases: `Teleport` fora da etapa 3 e fora da aplicação da fila dispara assert em desenvolvimento e não move; o giro normal do passo (story 007) não zera empurrão nem iguala a raiz anterior; dois `Teleport` no mesmo passo: vale o último

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/TeleportTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 014, story 017, story 021; `production/epics/atores/story-016-liberacao-devolve-ao-pool.md`
- Unlocks: story 023, story 026
