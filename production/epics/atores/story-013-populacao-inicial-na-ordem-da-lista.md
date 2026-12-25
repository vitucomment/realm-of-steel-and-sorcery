# Story 013: A população inicial é aplicada num passo 0 antes do primeiro Tick, com slots na ordem da lista da arena, qualquer que seja a ordem de término das cargas

> **Epic**: Registro de atores e spawner da arena
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-25
> **Last Updated**: —

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Ponte com a cena / População inicial", e Implementation Guideline 4)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (`ArenaSpawner` no Bootstrap, ADR-003)
**ADR Decision Summary**: Depois da carga da arena e antes do primeiro `Tick`, o `ArenaSpawner` emite `RequestSpawn` na ordem da lista da arena e o registro aplica um "passo 0" explícito; a ordem de término de cargas assíncronas nunca decide slots.
**ADR Version**: 2026-12-24

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Risco HIGH do ADR-003 (carga aditiva, Play Mode sem recarga de domínio). O `ArenaSpawner` é MonoBehaviour fino no assembly `Realm.Foundation.Bootstrap`.

**Control Manifest Rules (this layer)**:
- Required: a ordem de nascimento vem da lista da definição da arena
- Forbidden: nunca ordenar atores pela hierarquia da cena ou por `GetInstanceID` [actor_order_from_scene]

---

## Acceptance Criteria

*Do ADR-009 §1 e Implementation Guideline 4, escopo desta story:*

- [ ] Em PlayMode, com uma lista de arena [jogador, inimigo A, inimigo B, chefe] e cargas de prefab que terminam em ordem invertida, o passo 0 roda antes do primeiro `Tick` e atribui os slots 1, 2, 3, 4 nessa ordem da lista, e a hierarquia da cena embaralhada não muda o resultado

---

## Implementation Notes

*Do ADR-009 §1:*

- O `ArenaSpawner` recebe a lista de nascimento (entradas com `ActorKind` e `DefHandle` do arquétipo) e emite todos os `RequestSpawn` em sequência, sem esperar prefabs prontos; depois pede o `ApplyPending()` do passo 0 e só então libera o primeiro `Tick` (sinal de prontidão do épico `bootstrap`).
- O tipo da definição de arena (lista de nascimento e `max_atores`) não está definido em ADR nem GDD (ver relatório do épico); o teste usa uma lista em fixture, e a story não cria o tipo de definição.
- Cargas assíncronas simuladas por um carregador falso com ordem de término controlada.

---

## Out of Scope

- Story 014: pool e pré-aquecimento
- Story 015: bind e ativação
- Tipo de definição de arena no catálogo (épico `catalogo`)

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Arena/ArenaSpawner.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ArenaSpawnerInitialPopulationTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: população inicial na ordem da lista
  - Given: PlayMode; lista de fixture [jogador, inimigo A, inimigo B, chefe]; carregador falso que conclui as cargas na ordem chefe, B, A, jogador; hierarquia da cena com as raízes em ordem embaralhada
  - When: a arena carrega
  - Then: o passo 0 (aplicação da fila) é anotado antes do primeiro `Tick`; jogador → slot 1, A → 2, B → 3, chefe → 4
  - Then: repetir com outra ordem de término e outra ordem de hierarquia dá os mesmos slots
  - Edge cases: `RequestSpawn` todos emitidos antes de qualquer carga terminar; nenhum `Tick` roda enquanto o passo 0 não foi aplicado

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ArenaSpawnerInitialPopulationTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atores/story-005-resultado-do-nascimento-por-sink.md`, `production/epics/atores/story-012-pre-passo-no-tick-e-no-late-update.md`; carga aditiva da arena e prontidão do épico `production/epics/bootstrap/` (stories em criação)
- Unlocks: `production/epics/atores/story-014-pool-por-arquetipo-em-conteiner-inativo.md`
