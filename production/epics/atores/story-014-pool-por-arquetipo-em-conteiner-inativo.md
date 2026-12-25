# Story 014: O ArenaSpawner pré-aquece instâncias por arquétipo sob um contêiner inativo na carga da arena, sem Awake/OnEnable antes do bind e sem Instantiate nos nascimentos em combate

> **Epic**: Registro de atores e spawner da arena
> **Status**: Ready
> **Layer**: Foundation
> **Type**: Integration
> **Estimate**: M
> **Manifest Version**: 2026-12-26
> **Last Updated**: 2026-12-25 (lote do TD)

## Context

**GDD**: — (épico sem GDD; fonte: ADR-009 §1, "Pool por arquétipo")
**Requirement**: N/A — sem TR registrado; o registro serve TR-framedata-004 e os TRs de Locomoção e Dano que endereçam atores por `ActorId`
*(Requirement text lives in `docs/architecture/tr-registry.yaml` — read fresh at review time)*

**ADR Governing Implementation**: ADR-003: Bootstrap, passo fixo de simulação e estados de jogo (o `ArenaSpawner`, com engine, mora no Bootstrap) e ADR-009 §1
**ADR Decision Summary**: O `ArenaSpawner` usa instâncias pré-aquecidas na carga da arena, sob um `Transform` contêiner inativo, para que `Awake` e `OnEnable` não rodem antes da hora e nascimentos em combate não chamem `Instantiate`.
**ADR Version**: 2026-12-25

**Engine**: Unity 6000.7.1f1 | **Risk**: HIGH
**Engine Notes**: Instanciar sob pai inativo adia `Awake`/`OnEnable` até a ativação; comportamento antigo da engine, mas **verificar no 6.7** neste teste PlayMode. Play Mode sem recarga de domínio (6.6+): o pool é zerado com a cena, nada estático.

**Control Manifest Rules (this layer)**:
- Forbidden: nunca guardar estado de jogo em campo `static`
- Guardrail: zero alocação por passo de combate (nascimento em combate sem `Instantiate`)

---

## Acceptance Criteria

*Do ADR-009 §1, escopo desta story:*

- [ ] Em PlayMode, depois da carga da arena, o contêiner inativo guarda o número de instâncias por arquétipo pedido pelos dados, e um componente sonda nelas registra zero `Awake`/`OnEnable` até o bind; um nascimento de inimigo pedido durante um passo usa uma instância do pool sem nenhuma chamada a `Object.Instantiate`

---

## Implementation Notes

*Do ADR-009 §1 e ADR-004 (referências de prefab):*

- Contagem por arquétipo vem de dados (`ArenaData.SpawnList` da arena, do Bootstrap; padrão: o máximo simultâneo previsto). Prefabs via `AssetReferenceT<GameObject>` do catálogo; carga fora do passo.
- O spawner instancia com o contêiner como pai, já inativo; a instância nunca é ativada antes do `OnSpawnResolved` (story 015).
- "Sem `Instantiate`" verificado por um contador no ponto único de criação do spawner (o teste falha se ele subir depois da carga) e por `Is.Not.AllocatingGCMemory()` no caminho de nascimento do pool, depois do aquecimento.
- Pool esgotado num nascimento em combate: diagnóstico e recusa (pedido de liberação do `ActorId` recebido), nunca `Instantiate` de emergência.

---

## Out of Scope

- Story 015: bind
- Story 016: devolução ao pool

---

## Files

- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Arena/ArenaSpawner.cs`
- `realm-of-steel-and-sorcery/Assets/Game/Foundation/Bootstrap/Arena/ArchetypePool.cs`
- `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ArchetypePoolTests.cs`

---

## QA Test Cases

*Do qa-lead (QL-STORY-READY ADEQUATE, 2026-12-25):*

- **AC-1**: pool pré-aquecido em contêiner inativo
  - Given: PlayMode; dados de fixture com 2 arquétipos (ex.: 3 e 1 instâncias); prefab de teste com componente sonda que conta `Awake`/`OnEnable`
  - When: a arena termina de carregar
  - Then: o contêiner de cada arquétipo está inativo e tem 3 e 1 filhos; contador da sonda = 0 em todas
  - Given: contador do ponto único de criação do spawner lido depois da carga, e um nascimento aquecido
  - When: um `RequestSpawn` de inimigo dentro de um passo é aplicado
  - Then: o contador de criação não sobe; o caminho de nascimento passa em `Is.Not.AllocatingGCMemory()` com o prefab sonda
  - Edge cases: pool esgotado → diagnóstico e recusa, contador de criação inalterado (sem `Instantiate` de emergência); o "sem `Instantiate`" é provado pelo contador do ponto único, não por interceptar a API

---

## Test Evidence

**Story Type**: Integration
**Required evidence**:
- Integration: `realm-of-steel-and-sorcery/Assets/Tests/PlayMode/Foundation/Bootstrap/ArchetypePoolTests.cs`: must exist and pass

**Status**: [ ] Not yet created

---

## Dependencies

- Depends on: `production/epics/atores/story-013-populacao-inicial-na-ordem-da-lista.md`; carga de prefabs por referência do catálogo (épico `catalogo`) e `SceneContext` da arena do épico `production/epics/bootstrap/` (stories em criação)
- Unlocks: `production/epics/atores/story-015-bind-do-actor-id-na-ativacao.md`
