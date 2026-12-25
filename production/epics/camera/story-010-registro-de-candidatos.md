# Story 010: O LockOnRegistry só oferece candidatos registrados, vivos, ativos e marcados como traváveis pelo dono, cada um com seus pontos de trava

> **Epic**: Câmera de terceira pessoa e lock-on
> **Status**: Ready
> **Layer**: Core
> **Type**: Logic
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: `design/gdd/camera-e-lock-on.md` (regra 6; sem critério próprio: base dos critérios 7 a 14)
**Requirement**: `TR-camera-002`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-005: Câmera própria de terceira pessoa com lock-on por candidatos (item 4)
**ADR Decision Summary**: Atores traváveis registram um `ILockOnCandidate` (com `ActorId`, pontos de trava no filho visual, `LockAvailability Availability` e `FrameSize`) no `LockOnRegistry` da cena ao nascer e removem ao morrer ou desativar; o dono marca a disponibilidade (`Lockable`, `PhaseTransition`, `Unlockable`; emenda 2026-12-25, decisão 25).
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: LOW
**Engine Notes**: `ILockOnCandidate` expõe `IReadOnlyList<Transform>`; o registro em si é C# e testável em EditMode com candidatos falsos (Transforms criados em teste e destruídos no TearDown).

**Control Manifest Rules (this layer)**:
- Required: pontos de trava ficam no filho visual interpolado
- Forbidden: ler o Transform do ponto de trava ou do filho visual na simulação [simulation_reads_visual_transform]
- Guardrail: câmera ≤ 0,2 ms por quadro (registro sem alocação na iteração)

---

## Acceptance Criteria

*Do GDD 2, regra 6 e ADR-005 item 4:*

- [ ] **GIVEN** quatro candidatos registrados (um vivo e travável, um com `Availability` diferente de `Lockable`, um removido ao ser liberado e um com o `ActorId` já velho no registro de atores), **WHEN** a câmera pede a lista de elegíveis, **THEN** só o vivo e travável aparece, com todos os seus pontos de trava, em ordem crescente de `ActorId`, e a iteração não aloca

---

## Implementation Notes

*Do ADR-005 item 4 e GDD 2, regra 6:*

- `ILockOnCandidate` fica no módulo da câmera (tem `Transform`), não em Abstractions (emenda C3), com `LockAvailability Availability { get; }` no lugar do booleano `IsLockable` (decisão 25); o enum `LockAvailability { Lockable, PhaseTransition, Unlockable }` também é do módulo. Só `Lockable` entra na lista de elegíveis; a troca de fase (`PhaseTransition`) do alvo já travado é tratada na story 018, lendo `Availability` do alvo atual. `LockOnRegistry` guarda candidatos num array por slot do `ActorId` (capacidade = `max_atores` do registro de atores), sem `List<T>` crescendo.
- Remoção: o candidato sai ao ser liberado. Dois caminhos aceitos: o registro como `IActorLifecycleParticipant` (remove em `OnReleased`) ou o componente do ator registrando e removendo na ativação/desativação do pool. Em qualquer caso, a consulta também confere `IActorRegistry.IsAlive(id)` e `Availability == Lockable` a cada pedido, para cobrir morte antes da liberação.
- Ordem crescente de `ActorId` é o desempate final da F1 (menor ID) e mantém o resultado determinístico.
- O `FrameSize` do ADR corresponde à `altura_alvo` da F3 e à marca "alvo grande" (≥ `altura_chefe`); a fonte é a definição `ator` do Catálogo (6). Aqui só o campo.

---

## Out of Scope

- Story 011: pontuação F1 e travar
- Quem implementa o candidato nos inimigos e chefes (IA 20, Chefes 21)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/ILockOnCandidate.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockAvailability.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Camera/LockOnRegistry.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnRegistryTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: registro de candidatos
  - Given: `LockOnRegistry` com registro de atores falso e quatro candidatos: V (vivo, travável, 2 pontos de trava), N (`Availability` diferente de `Lockable`), R (registrado e depois removido ao ser liberado) e O (`ActorId` com geração velha, `IsAlive` falso)
  - When: a câmera pede a lista de elegíveis
  - Then: só V aparece, com os 2 pontos de trava
  - Given: três candidatos válidos registrados fora de ordem (IDs 7, 2, 5) → Then: a iteração devolve 2, 5, 7
  - Given: registro aquecido → Then: `Assert.That(() => iterar elegíveis, Is.Not.AllocatingGCMemory())`
  - Given: N com `Availability` `Unlockable` e depois `PhaseTransition` → Then: em nenhum dos dois N aparece na lista
  - Edge cases: candidato que morre sem ter sido liberado (IsAlive falso) sai na mesma consulta; registrar o mesmo ator duas vezes não duplica; registro na capacidade (`max_atores`) não cresce; remover um ID ausente não falha
  - Contrato: `ILockOnCandidate.Availability` (emenda 2026-12-25 do ADR-005, decisão 25)

---

## Test Evidence

**Story Type**: Logic
**Required evidence**:
- Logic: `realm-of-steel-and-sorcery/Assets/Tests/EditMode/Core/Camera/LockOnRegistryTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/camera/story-001-orbita-proporcional-a-sensibilidade.md`, `production/epics/atores/story-007-ordem-dos-participantes-de-ciclo-de-vida.md`, `production/epics/atores/story-008-is-alive-com-id-velho.md`
- Unlocks: `production/epics/camera/story-011-travar-pela-pontuacao-f1.md`
