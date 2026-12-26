# Story 013: A população inicial é aplicada num passo 0 antes do primeiro Tick, com slots na ordem da lista da arena, qualquer que seja a ordem de término das cargas

> **Epic**: Registro de atores e spawner da arena
> **Status**: Complete
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Ponte com a cena / População inicial", e Implementation Guideline 4)
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-009: Runtime de arbitragem do Frame data e registro de atores (`ArenaSpawner` no Bootstrap, ADR-003)
**ADR Decision Summary**: Depois da carga da arena e antes do primeiro `Tick`, o `ArenaSpawner` emite `RequestSpawn` na ordem da lista da arena e o registro aplica um "passo 0" explícito; a ordem de término de cargas assíncronas nunca decide slots.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Risco HIGH do ADR-003 (carga aditiva, Play Mode sem recarga de domínio). O `ArenaSpawner` é MonoBehaviour fino no assembly `Realm.Foundation.Bootstrap`.

**Control Manifest Rules (this layer)**:
- Required: a ordem de nascimento vem da lista da definição da arena
- Forbidden: nunca ordenar atores pela hierarquia da cena ou por `GetInstanceID` [actor_order_from_scene]

---

## Acceptance Criteria

*Do ADR-009 §1 e Implementation Guideline 4, escopo desta story:*

- [x] Em PlayMode, com uma lista de arena [jogador, inimigo A, inimigo B, chefe] e cargas de prefab que terminam em ordem invertida, o passo 0 roda antes do primeiro `Tick` e atribui os slots 1, 2, 3, 4 nessa ordem da lista, e a hierarquia da cena embaralhada não muda o resultado

---

## Implementation Notes

*Do ADR-009 §1:*

- O `ArenaSpawner` lê a lista de nascimento `ArenaData.SpawnList` (entradas `SpawnEntry`: arquétipo, `ActorKind` e ponto de nascimento; decisão 15 do lote do TD) e emite todos os `RequestSpawn` em sequência, sem esperar prefabs prontos; depois pede o `ApplyPending()` do passo 0 e só então libera o primeiro `Tick` (sinal de prontidão do épico `bootstrap`).
- O tipo da definição de arena é do Bootstrap (59): `ArenaDefinition` (prefixo `arena`) em `Realm.Foundation.Bootstrap.Authoring`, com o DTO `ArenaData { MaxActors; SpawnEntry[] SpawnList; MaxActiveHitWindows; MaxTargets }` em `Realm.Foundation.Bootstrap` (decisão 15). O conteúdo da lista é de level-design. Esta story não cria o tipo de definição (é do épico `bootstrap`); o teste usa um `ArenaData` montado em fixture.
- Cada `RequestSpawn` leva no `SpawnRequest` a facção do arquétipo (`FactionId` de Shared), de onde o registro a guarda por slot para o `IFactionQuery` (decisão 22); o `ArenaSpawner` a preenche com o arquétipo.
- Cargas assíncronas simuladas por um carregador falso com ordem de término controlada.

---

## Out of Scope

- Story 014: pool e pré-aquecimento
- Story 015: bind e ativação
- Tipo de definição de arena (`ArenaDefinition`/`ArenaData`): do Bootstrap, épico `bootstrap` (decisão 15)
- Guardar a facção por slot e responder `IFactionQuery` (registro de atores)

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
  - Edge cases: o `SpawnRequest` de cada entrada leva a facção do arquétipo; `RequestSpawn` todos emitidos antes de qualquer carga terminar; nenhum `Tick` roda enquanto o passo 0 não foi aplicado

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ArenaSpawnerInitialPopulationTests.cs`: must exist and pass

**Status**: [x] EditMode 388/388 — production/qa/evidence/sprint-005-editmode.xml

---

## Dependencies

- Depends on: `production/epics/atores/story-005-resultado-do-nascimento-por-sink.md`, `production/epics/atores/story-012-pre-passo-no-tick-e-no-late-update.md`; carga aditiva da arena, prontidão e `ArenaDefinition`/`ArenaData` do épico `production/epics/bootstrap/` (stories em criação)
- Unlocks: `production/epics/atores/story-014-pool-por-arquetipo-em-conteiner-inativo.md`

## Completion Notes

**Completed**: 2026-12-26
**Criteria**: 1/1 passing
**Test Evidence**: `production/qa/evidence/sprint-005-editmode.xml`
**Reviewed by**: implementação e revisão pelo Igris no Claude Code (modo autônomo autorizado por Victor). EditMode 388/388.

## Calls beyond the design

- Evidência de integração: PlayMode 11/11 em production/qa/evidence/sprint-005-playmode.xml (ArenaSpawnerInitialPopulationTests, duas ordens de término e de hierarquia).
- ArenaData e SpawnEntry (arquétipo, ActorKind, ponto como Vector3) criados em Realm.Foundation.Bootstrap como DTO mínimo da decisão 15; ArenaData implementa IArenaLimits. O tipo de definição ArenaDefinition continua fora (catálogo).
- O spawner recebe os serviços da cena por um gancho novo, ISceneContextListener, chamado pelo SceneContext depois do InitializeAll, sem busca global. Facção e carga do prefab vêm de IArchetypeSource (Arena), serviço da cena que o catálogo implementará; no teste, fixture.
- Prontidão: o passo 0 roda na própria carga (OnContextBound), antes de qualquer prefab terminar; IsReady só fica verdadeiro com todas as cargas prontas, e é isso que segura o primeiro Tick (Carregando tem escala zero).
