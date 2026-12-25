# Story 003: `Move` só na etapa 3, uma vez por ator em ordem de slot, igual a 30 e 60 Hz de render

> **Epic**: Locomoção
> **Status**: Ready
> **Layer**: Core
> **Type**: Integration
> **Estimate**: L
> **Manifest Version**: 2026-12-26
> **Last Updated**: —

## Context

**GDD**: `design/gdd/locomocao.md`
**Requirement**: `TR-locomocao-001`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (com ADR-010 §2 e §6)
**ADR Decision Summary**: Laço próprio de passo fixo de 1/60 s de tempo de jogo; a Locomoção roda na etapa 3, depois do `ActionPlayer.Tick`, em ordem de `ActorId`; `Physics.SyncTransforms()` na 3b; interpolação só no filho visual.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Verificação 1 do ADR-003 e 1–2 do ADR-010: com `SimulationMode.Script`, `autoSyncTransforms = false` e sem `Physics.Simulate`, `CharacterController.Move` colide com parede da camada 6, dois controladores na camada 8 se atravessam e `minMoveDistance = 0` aplica 0,1 mm.

**Control Manifest Rules (this layer)**:
- Required: `CharacterController.Move` só na etapa 3: uma vez por ator, mais o `Move` curto da separação
- Required: a raiz de simulação só é escrita por `Move`, `ILocomotionTeleport` ou pelo yaw na etapa 3 antes do `Move`
- Forbidden: `Move` fora da etapa 3; escrever `transform.position` da raiz; `CharacterController.velocity` e `OnControllerColliderHit`

---

## Acceptance Criteria

*Do TR-locomocao-001 e ADR-010 Engine Compatibility (verificações 1 e 2):*

- [ ] Com um ator recebendo a mesma sequência de intenções por passo, a raiz de simulação percorre a mesma trajetória (posição e yaw idênticos passo a passo) com render a 30 e a 60 Hz; `CharacterController.Move` é chamado só dentro da etapa 3, uma vez por ator por passo, em ordem crescente de slot; o ator para numa parede da camada 6, atravessa outro `CharacterController` da camada 8 pela física (o bloqueio entre atores é da story 016) e um deslocamento de 0,1 mm é aplicado

---

## Implementation Notes

*Do ADR-003 (etapa 3), ADR-010 §2 e §6, ADR-002 (Ordem dentro do passo):*

- `LocomotionSystem : ISimulationStep` registrado pelo `LocomotionInstaller` na etapa 3, depois do passo do `ActionPlayer`; itera `IActorRegistry.ActiveSlots`.
- Ordem por slot (ADR-010 §6): guardar raiz anterior → giro (yaw da raiz) → rotação do delta → deslocamento total (root motion + mobilidade + empurrão + gravidade, cada parcela das stories seguintes) → recorte contra atores (story 016) → `Move` principal. Depois de todos: separação (story 017).
- Estado por slot em arrays pré-alocados (`LocomotionState[]`), indexado por `ActorId.Slot`, criado em `OnSpawned` e limpo em `OnReleased`.
- Contador de `Move` por passo exposto só em desenvolvimento (`ILocomotionDevView`) para o teste conferir "uma vez por ator".
- Teste PlayMode com o `SimulationLoop` real e `Application.targetFrameRate` 30 e 60 (ou o relógio injetável do bootstrap) comparando trajetórias gravadas.

---

## Out of Scope

- Velocidade livre (stories 004–009), root motion (stories 011–013), empurrão (014), recorte e separação (016–017)
- `Physics.SyncTransforms()` na 3b: épico bootstrap

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionSystem.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionState.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Core/Locomotion/LocomotionInstaller.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/LocomotionStepTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: `Move` só na etapa 3, uma vez por ator em ordem de slot, trajetória igual a 30 e 60 Hz de render, colisões básicas
  - Given: cena plana de teste, um ator e uma sequência gravada de 300 intenções (uma por passo, com mudanças de direção), `SimulationLoop` real
  - When: a cena roda com render a 30 Hz e depois a 60 Hz (relógio injetável do bootstrap ou `Application.targetFrameRate`)
  - Then: posição e yaw da raiz de simulação são idênticos passo a passo nas duas execuções (igualdade exata, mesmo índice de passo)
  - Given: três atores ativos nos slots 2, 5 e 9 e o contador de `ILocomotionDevView`
  - When: rodam 60 passos
  - Then: em cada passo o contador registra exatamente um `Move` principal por ator, todos dentro da etapa 3 e na ordem 2, 5, 9 (mais o `Move` curto da separação, contado à parte)
  - Given: ator a 0,5 m de uma parede na camada 6 com intenção contra ela
  - Then: a raiz para na parede e não a atravessa
  - Given: dois atores na camada 8 em rota de colisão, com recorte desligado (dublê da story 016)
  - Then: um atravessa o outro (física não bloqueia ator × ator)
  - Given: um ator parado e um deslocamento pedido de 0,0001 m
  - Then: a posição muda 0,0001 m (± 1e-6)
  - Edge cases: um `Move` chamado fora da etapa 3 dispara assert em desenvolvimento; render a 30 Hz faz dois passos em alguns quadros e o resultado continua igual; ator liberado do slot sai da iteração no passo seguinte

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Core/Locomotion/LocomotionStepTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: story 001, story 002, `production/epics/bootstrap/story-006-simulation-loop-passo-fixo.md`, `production/epics/bootstrap/story-010-composicao-e-ordem-de-inicializacao.md`, `production/epics/atores/story-003-active-slots-em-ordem-crescente.md`, `production/epics/atores/story-015-bind-do-actor-id-na-ativacao.md`
- Unlocks: stories 004–025
