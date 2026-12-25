# Story 015: No OnSpawnResolved, o spawner liga a raiz de simulação ao ActorId pelo componente de bind e só então ativa a instância, que recebe o ActorId injetado

> **Epic**: Registro de atores e spawner da arena
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: S
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Bind")
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (com ADR-003 para a raiz de simulação)
**ADR Decision Summary**: No `OnSpawnResolved`, o spawner liga a raiz de simulação ao `ActorId` por um componente de bind e ativa a instância; nenhum componente do ator lê o `ActorId` em `Awake`/`OnEnable`, e o mapeamento GameObject → ator nunca usa `GetInstanceID`/`EntityId`.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: `GetInstanceID` foi substituído por `EntityId` desde o 6.4; nenhum dos dois é usado aqui. Risco HIGH herdado do ADR-003.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca atribuir `ActorId` por `GetInstanceID`/`EntityId`
- Required: atores separam raiz de simulação e filho visual (Cross-Cutting, ADR-003)

---

## Acceptance Criteria

*Do ADR-009 §1, escopo desta story:*

- [ ] Em PlayMode, quando `OnSpawnResolved(ticket, actorId)` chega, o componente `ActorBinding` da raiz de simulação da instância reservada para o ticket passa a devolver esse `actorId` antes da ativação, e uma sonda no ator que lê o binding em `Awake` e `OnEnable` vê o `ActorId` correto na primeira ativação e no reuso do pool

---

## Implementation Notes

*Do ADR-009 §1:*

- O spawner mantém um array ticket → instância reservada (pré-alocado); o ticket liga pedido e resposta, sem lambda.
- `ActorBinding` (MonoBehaviour fino na raiz de simulação) guarda o `ActorId`; o spawner mantém o mapeamento inverso por slot num array, nunca por `GetInstanceID`/`EntityId`.
- Ordem: bind → mover a instância para fora do contêiner inativo → ativar. A instância é ativada com os participantes já chamados (story 005: o sink é o último).
- Recusa (`ActorId.None`) é a story 016.

---

## Out of Scope

- Story 016: liberação e recusa
- Cápsula e camadas do ator (ADR-010, épico `locomocao`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Arena/ArenaSpawner.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Arena/ActorBinding.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ArenaSpawnerBindTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: bind antes da ativação
  - Given: PlayMode; instância reservada para o ticket T; sonda no ator que lê `ActorBinding` em `Awake` e `OnEnable` e anota o valor
  - When: `OnSpawnResolved(T, id)` chega na aplicação da fila
  - Then: `ActorBinding` devolve `id` e a sonda anotou `id` em `Awake` e em `OnEnable` (nunca `ActorId.None`)
  - Given: o ator liberado e a mesma instância reusada por um nascimento novo `id2`
  - Then: a sonda anota `id2` no `OnEnable` do reuso
  - Edge cases: dois tickets resolvidos na mesma aplicação ligam cada instância ao seu `id`; o mapeamento inverso por slot devolve a instância certa; a sonda é só de teste (componentes reais não leem `ActorId` em `Awake`/`OnEnable`)

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ArenaSpawnerBindTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atores/story-014-pool-por-arquetipo-em-conteiner-inativo.md`
- Unlocks: `production/epics/atores/story-016-liberacao-devolve-ao-pool.md`
