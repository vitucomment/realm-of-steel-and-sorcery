# Story 021: `ILocomotionReader` devolve a raiz pós-`Move` do passo anterior, guardada antes do giro

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-010: Física: camadas, cápsulas de atores, empurrões e detecção de golpes (§5 e §6)
**ADR Decision Summary**: A Locomoção guarda por slot a raiz pós-`Move` do passo anterior (posição e yaw), antes do giro do passo corrente, e a expõe em `GetPreviousSimulationPose`; o Ataque compõe a pose anterior com essa raiz.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: MEDIUM
**Engine Notes**: PlayMode com `CharacterController` real; leitura depois da etapa 3.

**Control Manifest Rules (this layer)**:
- Required: leitores da simulação usam a raiz de simulação lida em `ILocomotionReader`
- Forbidden: ler o Transform do filho visual na simulação

---

## Acceptance Criteria

*Do ADR-010 §5 e Key Interfaces (`ILocomotionReader`):*

- [ ] Depois da etapa 3 de um passo em que o ator avançou e girou, `GetSimulationPosition` e `GetSimulationYaw` devolvem a raiz pós-`Move` desse passo e `GetPreviousSimulationPose` devolve exatamente a raiz pós-`Move` do passo anterior (posição e yaw anteriores ao giro deste passo), inclusive depois da separação

---

## Implementation Notes

*Do ADR-010 §5, §6 e Key Interfaces:*

- `LocomotionSystem` implementa `ILocomotionReader` (`GetSimulationPosition`, `GetSimulationYaw`, `GetPreviousSimulationPose`, `GetLocalVelocity`, `IsGrounded`), com valores do estado por slot, nunca de `CharacterController.velocity` ou do filho visual.
- A "raiz atual" é a do fim da etapa 3, depois do `Move` curto da separação; a anterior é a do fim da etapa 3 do passo anterior.
- `ActorId` velho (geração diferente) devolve valores neutros e reporta diagnóstico em desenvolvimento.

---

## Out of Scope

- Composição da pose de combate e varredura: épico do Ataque (12, ainda não criado)
- Story 022: o `Teleport` iguala anterior e atual

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/ILocomotionReader.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSystem.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/LocomotionReaderTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `ILocomotionReader` devolve a raiz atual e a anterior guardada antes do giro
  - Given: ator que no passo k termina em (p_k, ψ_k) e no passo k+1 avança 0,1 m e gira 12°
  - When: a etapa 3 do passo k+1 termina
  - Then: `GetSimulationPosition`/`GetSimulationYaw` = raiz pós-`Move` do passo k+1; `GetPreviousSimulationPose` = (p_k, ψ_k) exatos, sem o giro do passo k+1
  - Given: o mesmo ator sobreposto a outro, com a separação movendo-o no fim do passo k
  - Then: a raiz anterior lida no passo k+1 é a posição depois da separação do passo k
  - Edge cases: `ActorId` de geração velha devolve valores neutros e um diagnóstico em desenvolvimento; os valores não vêm de `CharacterController.velocity` nem do filho visual (filho visual deslocado não muda nada); `GetLocalVelocity` e `IsGrounded` coerentes com o mesmo passo

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/LocomotionReaderTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 003, story 007, story 017; `production/epics/atores/story-008-is-alive-com-id-velho.md`
- Unlocks: story 022
